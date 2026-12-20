import { useState, type FormEvent } from 'react';
import { Plus, Trash2, X } from 'lucide-react';
import type { CreateWorkflowProfilePayload, WorkflowProfile } from '../types/workflow';

interface CreateWorkflowModalProps {
  initialProfile?: WorkflowProfile | null;
  onClose: () => void;
  onSave: (payload: CreateWorkflowProfilePayload, existingId?: number) => Promise<void>;
}

interface DraftStep {
  seq: number;
  name: string;
  type: string;
  roleName: string;
  expire: number;
  isParallel: boolean;
}

export function CreateWorkflowModal({ initialProfile, onClose, onSave }: CreateWorkflowModalProps) {
  const [profileName, setProfileName] = useState(initialProfile?.profileName ?? '');
  const [profileStatus, setProfileStatus] = useState(initialProfile?.profileStatus ?? 'ACTIVE');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [steps, setSteps] = useState<DraftStep[]>(
    initialProfile && initialProfile.steps.length > 0
      ? initialProfile.steps.map((s) => ({
          seq: s.seq,
          name: s.name,
          type: s.type || 'TASK',
          roleName: s.roles[0]?.roleName || '',
          expire: s.expire,
          isParallel: s.isParallel,
        }))
      : [
          { seq: 1, name: 'Manager Approval', type: 'APPROVAL', roleName: 'EngineeringManager', expire: 3, isParallel: false },
          { seq: 2, name: 'Finance Verification', type: 'APPROVAL', roleName: 'FinanceLead', expire: 3, isParallel: false },
          { seq: 3, name: 'Completed', type: 'END', roleName: '', expire: 0, isParallel: false },
        ]
  );

  const addStep = () => {
    const nextSeq = steps.length > 0 ? Math.max(...steps.map((s) => s.seq)) + 1 : 1;
    setSteps([
      ...steps,
      { seq: nextSeq, name: `Step ${nextSeq}`, type: 'TASK', roleName: '', expire: 3, isParallel: false },
    ]);
  };

  const removeStep = (index: number) => {
    setSteps(steps.filter((_, i) => i !== index));
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const sorted = [...steps].sort((a, b) => a.seq - b.seq);
      const payload: CreateWorkflowProfilePayload = {
        profileName,
        profileStatus,
        actor: 'ui-designer',
        steps: sorted.map((s, idx) => {
          const nextStep = sorted[idx + 1];
          const rules =
            nextStep && s.type.toUpperCase() !== 'END'
              ? [
                  { label: 'Approve', status: 'APPROVED', wta: false, toStepSeq: nextStep.seq },
                  { label: 'Reject', status: 'REJECTED', wta: false, toStepSeq: null },
                ]
              : [];
          return {
            seq: s.seq,
            name: s.name,
            type: s.type,
            expire: Number(s.expire) || 0,
            taskTitleTmpl: s.name,
            taskDescTmpl: `${profileName} - ${s.name}`,
            isParallel: s.isParallel,
            roles: s.roleName.trim()
              ? [{ roleType: 'ROLE', roleName: s.roleName.trim() }]
              : [],
            rules,
          };
        }),
      };

      await onSave(payload, initialProfile?.id);
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to save workflow profile');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="modal-backdrop">
      <div className="modal-card modal-wide">
        <div className="modal-header">
          <h3>{initialProfile ? 'Edit Workflow Profile' : 'Create Workflow Profile'}</h3>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Close">
            <X size={18} />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="modal-body">
          {error && <div className="alert-error">{error}</div>}

          <div className="form-grid">
            <label className="field">
              <span>Profile Name (WF_PROFILE_NAME)</span>
              <input
                required
                value={profileName}
                onChange={(e) => setProfileName(e.target.value)}
                placeholder="e.g. Leave Request Approval"
              />
            </label>
            <label className="field">
              <span>Profile Status (WF_PROFILE_STATUS)</span>
              <select value={profileStatus} onChange={(e) => setProfileStatus(e.target.value)}>
                <option value="DRAFT">DRAFT</option>
                <option value="ACTIVE">ACTIVE</option>
                <option value="ARCHIVED">ARCHIVED</option>
              </select>
            </label>
          </div>

          <div className="section-header">
            <h4>Steps — TABLE_WF_STEP ({steps.length})</h4>
            <button type="button" className="btn-secondary btn-sm" onClick={addStep}>
              <Plus size={14} /> Add Step
            </button>
          </div>

          <div className="builder-list">
            {steps.map((step, idx) => (
              <div key={idx} className="builder-row">
                <input
                  type="number"
                  value={step.seq}
                  onChange={(e) => {
                    const next = [...steps];
                    next[idx] = { ...step, seq: Number(e.target.value) };
                    setSteps(next);
                  }}
                  placeholder="Seq"
                  required
                />
                <input
                  value={step.name}
                  onChange={(e) => {
                    const next = [...steps];
                    next[idx] = { ...step, name: e.target.value };
                    setSteps(next);
                  }}
                  placeholder="Step Name"
                  required
                />
                <select
                  value={step.type}
                  onChange={(e) => {
                    const next = [...steps];
                    next[idx] = { ...step, type: e.target.value };
                    setSteps(next);
                  }}
                >
                  <option value="TASK">TASK</option>
                  <option value="APPROVAL">APPROVAL</option>
                  <option value="END">END</option>
                </select>
                <input
                  value={step.roleName}
                  onChange={(e) => {
                    const next = [...steps];
                    next[idx] = { ...step, roleName: e.target.value };
                    setSteps(next);
                  }}
                  placeholder="Role (TABLE_WF_ROLE)"
                />
                <button
                  type="button"
                  className="icon-btn danger"
                  onClick={() => removeStep(idx)}
                  disabled={steps.length <= 1}
                  title="Remove step"
                >
                  <Trash2 size={15} />
                </button>
              </div>
            ))}
          </div>

          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" disabled={submitting}>
              {submitting ? 'Saving...' : initialProfile ? 'Update Profile' : 'Save Profile'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
