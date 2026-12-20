import { useState, type FormEvent } from 'react';
import { Play, X } from 'lucide-react';
import type { WorkflowProfile } from '../types/workflow';

interface StartInstanceModalProps {
  profile: WorkflowProfile;
  onClose: () => void;
  onStart: (refObject: string, refId: string, actor: string) => Promise<void>;
}

export function StartInstanceModal({ profile, onClose, onStart }: StartInstanceModalProps) {
  const [refObject, setRefObject] = useState('PURCHASE_ORDER');
  const [refId, setRefId] = useState('PO-2026-0200');
  const [actor, setActor] = useState('budi.santoso@company.id');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      await onStart(refObject, refId, actor);
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to start instance');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="modal-backdrop">
      <div className="modal-card">
        <div className="modal-header">
          <h3>Start Instance: {profile.profileName}</h3>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Close">
            <X size={18} />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="modal-body">
          {error && <div className="alert-error">{error}</div>}

          <label className="field">
            <span>Reference Object (WF_INSTANCE_REF_OBJECT)</span>
            <input
              value={refObject}
              onChange={(e) => setRefObject(e.target.value)}
              placeholder="e.g. PURCHASE_ORDER"
            />
          </label>

          <label className="field">
            <span>Reference ID (WF_INSTANCE_REF_ID)</span>
            <input
              value={refId}
              onChange={(e) => setRefId(e.target.value)}
              placeholder="e.g. PO-2026-0200"
            />
          </label>

          <label className="field">
            <span>Created By (Actor)</span>
            <input
              required
              value={actor}
              onChange={(e) => setActor(e.target.value)}
              placeholder="user@company.id"
            />
          </label>

          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" disabled={submitting}>
              <Play size={15} /> {submitting ? 'Starting...' : 'Start Instance'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
