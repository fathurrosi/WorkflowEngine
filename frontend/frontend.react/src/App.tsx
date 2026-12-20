import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  Activity,
  CheckCircle2,
  Edit3,
  GitMerge,
  Layers,
  Play,
  Plus,
  RefreshCw,
  Send,
  Trash2,
} from 'lucide-react';
import { workflowApi } from './api/workflowApi';
import { CreateWorkflowModal } from './components/CreateWorkflowModal';
import { StartInstanceModal } from './components/StartInstanceModal';
import { StatusBadge } from './components/StatusBadge';
import { WorkflowPipeline } from './components/WorkflowPipeline';
import type {
  CreateWorkflowProfilePayload,
  WorkflowInstance,
  WorkflowProfile,
} from './types/workflow';

type ActiveTab = 'profiles' | 'instances';

export function App() {
  const [activeTab, setActiveTab] = useState<ActiveTab>('profiles');
  const [profiles, setProfiles] = useState<WorkflowProfile[]>([]);
  const [instances, setInstances] = useState<WorkflowInstance[]>([]);
  const [selectedProfileId, setSelectedProfileId] = useState<number | null>(null);
  const [selectedInstId, setSelectedInstId] = useState<string | null>(null);
  const [apiHealthy, setApiHealthy] = useState<boolean | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [editingProfile, setEditingProfile] = useState<WorkflowProfile | null | undefined>(undefined);
  const [startModalProfile, setStartModalProfile] = useState<WorkflowProfile | null>(null);

  const [actor, setActor] = useState('manager@company.id');
  const [comment, setComment] = useState('');
  const [actionBusy, setActionBusy] = useState(false);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [healthRes, profilesRes, instsRes] = await Promise.all([
        workflowApi.checkHealth().then(() => true).catch(() => false),
        workflowApi.getProfiles(),
        workflowApi.getInstances(),
      ]);
      setApiHealthy(healthRes);
      setProfiles(profilesRes);
      setInstances(instsRes);

      if (profilesRes.length > 0 && selectedProfileId === null) {
        setSelectedProfileId(profilesRes[0].id);
      }
      if (instsRes.length > 0 && !selectedInstId) {
        setSelectedInstId(instsRes[0].id);
      }
    } catch (err) {
      setApiHealthy(false);
      setError(
        err instanceof Error
          ? err.message
          : 'Cannot reach WorkflowEngine.Workflow.Api. Make sure the backend is running.'
      );
    } finally {
      setLoading(false);
    }
  }, [selectedProfileId, selectedInstId]);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  const selectedProfile = useMemo(
    () => profiles.find((p) => p.id === selectedProfileId) ?? profiles[0] ?? null,
    [profiles, selectedProfileId]
  );

  const selectedInstance = useMemo(
    () => instances.find((i) => i.id === selectedInstId) ?? instances[0] ?? null,
    [instances, selectedInstId]
  );

  const selectedInstanceProfile = useMemo(
    () =>
      selectedInstance
        ? profiles.find((p) => p.id === selectedInstance.profileId) ?? null
        : null,
    [profiles, selectedInstance]
  );

  const handleSaveProfile = async (
    payload: CreateWorkflowProfilePayload,
    existingId?: number
  ) => {
    const saved = existingId
      ? await workflowApi.updateProfile(existingId, payload)
      : await workflowApi.createProfile(payload);
    await loadData();
    setSelectedProfileId(saved.id);
    setActiveTab('profiles');
  };

  const handlePublish = async (id: number) => {
    setActionBusy(true);
    setError(null);
    try {
      await workflowApi.publishProfile(id);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to publish profile');
    } finally {
      setActionBusy(false);
    }
  };

  const handleDeleteProfile = async (id: number) => {
    setActionBusy(true);
    setError(null);
    try {
      await workflowApi.deleteProfile(id);
      if (selectedProfileId === id) {
        setSelectedProfileId(null);
      }
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to delete profile');
    } finally {
      setActionBusy(false);
    }
  };

  const handleDeleteInstance = async (id: string) => {
    setActionBusy(true);
    setError(null);
    try {
      await workflowApi.deleteInstance(id);
      if (selectedInstId === id) {
        setSelectedInstId(null);
      }
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to delete instance');
    } finally {
      setActionBusy(false);
    }
  };

  const handleStartInstance = async (
    profileId: number,
    refObject: string,
    refId: string,
    startedBy: string
  ) => {
    const started = await workflowApi.startInstance({
      profileId,
      refObject,
      refId,
      actor: startedBy,
    });
    await loadData();
    setSelectedInstId(started.id);
    setActiveTab('instances');
  };

  const handleCompleteTask = async (taskId: string, ruleId?: number, outcome?: string) => {
    if (!selectedInstance) return;
    setActionBusy(true);
    setError(null);
    try {
      await workflowApi.completeTask(selectedInstance.id, {
        taskId,
        ruleId,
        outcome,
        actor,
        comment: comment || undefined,
      });
      setComment('');
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to complete task');
    } finally {
      setActionBusy(false);
    }
  };

  const stats = useMemo(() => {
    const activeProfiles = profiles.filter((p) => p.profileStatus.toUpperCase() === 'ACTIVE').length;
    const runningInstances = instances.filter((i) => i.status.toUpperCase() === 'RUNNING').length;
    const completed = instances.filter((i) => i.status.toUpperCase() === 'COMPLETED').length;
    return {
      totalProfiles: profiles.length,
      activeProfiles,
      runningInstances,
      completed,
    };
  }, [profiles, instances]);

  const openTask = useMemo(
    () => selectedInstance?.tasks.find((t) => (t.status || '').toUpperCase() === 'OPEN') ?? null,
    [selectedInstance]
  );

  const openTaskStepRules = useMemo(() => {
    if (!openTask || !selectedInstanceProfile) return [];
    const matchingStep = selectedInstanceProfile.steps.find(
      (s) => (s.taskTitleTmpl ?? s.name).toLowerCase() === openTask.title.toLowerCase()
    );
    return matchingStep?.rules ?? [];
  }, [openTask, selectedInstanceProfile]);

  return (
    <div className="app-shell">
      <header className="topbar">
        <div className="brand">
          <div className="brand-icon">
            <GitMerge size={20} />
          </div>
          <div>
            <h1>WorkflowEngine</h1>
            <span className="brand-subtitle">SQL Server WORKFLOW DB · TABLE_WF_PROFILE &amp; INSTANCE</span>
          </div>
        </div>

        <div className="topbar-actions">
          <div className={`health-pill ${apiHealthy ? 'healthy' : 'unhealthy'}`}>
            <span className="dot" />
            {apiHealthy === null
              ? 'Checking API...'
              : apiHealthy
              ? 'API Healthy'
              : 'API Offline'}
          </div>
          <button
            type="button"
            className="btn-secondary"
            onClick={() => void loadData()}
            disabled={loading}
          >
            <RefreshCw size={15} className={loading ? 'spin' : ''} /> Refresh
          </button>
          <button
            type="button"
            className="btn-primary"
            onClick={() => setEditingProfile(null)}
          >
            <Plus size={15} /> New Profile
          </button>
        </div>
      </header>

      <main className="main-content">
        {error && <div className="alert-error">{error}</div>}

        <section className="kpi-grid">
          <div className="kpi-card">
            <div className="kpi-label">
              <Layers size={16} /> Workflow Profiles
            </div>
            <div className="kpi-value">{stats.totalProfiles}</div>
          </div>
          <div className="kpi-card">
            <div className="kpi-label">
              <CheckCircle2 size={16} /> Active Profiles
            </div>
            <div className="kpi-value">{stats.activeProfiles}</div>
          </div>
          <div className="kpi-card">
            <div className="kpi-label">
              <Activity size={16} /> Running Instances
            </div>
            <div className="kpi-value">{stats.runningInstances}</div>
          </div>
          <div className="kpi-card">
            <div className="kpi-label">
              <CheckCircle2 size={16} /> Completed Runs
            </div>
            <div className="kpi-value">{stats.completed}</div>
          </div>
        </section>

        <nav className="tabs">
          <button
            type="button"
            className={`tab-btn ${activeTab === 'profiles' ? 'active' : ''}`}
            onClick={() => setActiveTab('profiles')}
          >
            Workflow Profiles ({profiles.length})
          </button>
          <button
            type="button"
            className={`tab-btn ${activeTab === 'instances' ? 'active' : ''}`}
            onClick={() => setActiveTab('instances')}
          >
            Workflow Instances ({instances.length})
          </button>
        </nav>

        {activeTab === 'profiles' ? (
          <div className="workspace-grid">
            <aside className="list-panel">
              {profiles.length === 0 ? (
                <div className="empty-state">No workflow profiles found.</div>
              ) : (
                profiles.map((prof) => (
                  <button
                    key={prof.id}
                    type="button"
                    className={`list-item ${
                      selectedProfile?.id === prof.id ? 'selected' : ''
                    }`}
                    onClick={() => setSelectedProfileId(prof.id)}
                  >
                    <div className="list-item-top">
                      <strong>{prof.profileName}</strong>
                      <StatusBadge status={prof.profileStatus} />
                    </div>
                    <div className="list-item-meta">
                      <span>ID #{prof.id}</span>
                      <span>{prof.steps.length} steps</span>
                      {prof.createdBy && <span>By: {prof.createdBy}</span>}
                    </div>
                  </button>
                ))
              )}
            </aside>

            <section className="detail-panel">
              {selectedProfile ? (
                <>
                  <div className="detail-header">
                    <div>
                      <div className="detail-title-row">
                        <h2>{selectedProfile.profileName}</h2>
                        <StatusBadge status={selectedProfile.profileStatus} />
                      </div>
                      <p className="detail-desc">
                        WF_PROFILE_ID: <code>{selectedProfile.id}</code> · Created by{' '}
                        <strong>{selectedProfile.createdBy || 'system'}</strong>
                      </p>
                    </div>
                    <div className="detail-actions">
                      <button
                        type="button"
                        className="btn-secondary"
                        onClick={() => setEditingProfile(selectedProfile)}
                      >
                        <Edit3 size={15} /> Edit
                      </button>
                      {selectedProfile.profileStatus.toUpperCase() === 'DRAFT' && (
                        <button
                          type="button"
                          className="btn-primary"
                          onClick={() => void handlePublish(selectedProfile.id)}
                          disabled={actionBusy}
                        >
                          Activate
                        </button>
                      )}
                      {selectedProfile.profileStatus.toUpperCase() === 'ACTIVE' && (
                        <button
                          type="button"
                          className="btn-primary"
                          onClick={() => setStartModalProfile(selectedProfile)}
                        >
                          <Play size={15} /> Start Instance
                        </button>
                      )}
                      <button
                        type="button"
                        className="btn-danger"
                        onClick={() => void handleDeleteProfile(selectedProfile.id)}
                        disabled={actionBusy}
                      >
                        <Trash2 size={15} /> Delete
                      </button>
                    </div>
                  </div>

                  <h4>Steps &amp; Rules (TABLE_WF_STEP / TABLE_WF_STEP_RULE)</h4>
                  <WorkflowPipeline steps={selectedProfile.steps} />
                </>
              ) : (
                <div className="empty-state">Select a workflow profile to inspect.</div>
              )}
            </section>
          </div>
        ) : (
          <div className="workspace-grid">
            <aside className="list-panel">
              {instances.length === 0 ? (
                <div className="empty-state">No workflow instances have been started yet.</div>
              ) : (
                instances.map((inst) => (
                  <button
                    key={inst.id}
                    type="button"
                    className={`list-item ${
                      selectedInstance?.id === inst.id ? 'selected' : ''
                    }`}
                    onClick={() => setSelectedInstId(inst.id)}
                  >
                    <div className="list-item-top">
                      <strong>{inst.profileName || `Profile #${inst.profileId}`}</strong>
                      <StatusBadge status={inst.status} />
                    </div>
                    <div className="list-item-meta">
                      {inst.refId && <span>Ref: {inst.refId}</span>}
                      <span>{inst.tasks.length} tasks</span>
                    </div>
                  </button>
                ))
              )}
            </aside>

            <section className="detail-panel">
              {selectedInstance ? (
                <>
                  <div className="detail-header">
                    <div>
                      <div className="detail-title-row">
                        <h2>{selectedInstance.profileName || `Profile #${selectedInstance.profileId}`}</h2>
                        <StatusBadge status={selectedInstance.status} />
                      </div>
                      <p className="detail-desc">
                        Instance: <code>{selectedInstance.id}</code>
                        {selectedInstance.refObject && (
                          <> · Ref: <strong>{selectedInstance.refObject} / {selectedInstance.refId}</strong></>
                        )}
                      </p>
                    </div>
                    <div className="detail-actions">
                      <button
                        type="button"
                        className="btn-danger"
                        onClick={() => void handleDeleteInstance(selectedInstance.id)}
                        disabled={actionBusy}
                      >
                        <Trash2 size={15} /> Delete
                      </button>
                    </div>
                  </div>

                  {selectedInstanceProfile && (
                    <>
                      <h4>Workflow Steps</h4>
                      <WorkflowPipeline
                        steps={selectedInstanceProfile.steps}
                        activeStepTitle={openTask?.title}
                      />
                    </>
                  )}

                  {openTask && (
                    <div className="action-box">
                      <h4>Active Task: {openTask.title}</h4>
                      <div className="form-grid">
                        <label className="field">
                          <span>Executor (Actor)</span>
                          <input
                            value={actor}
                            onChange={(e) => setActor(e.target.value)}
                            placeholder="actor@company.id"
                          />
                        </label>
                        <label className="field">
                          <span>Executor Comment</span>
                          <input
                            value={comment}
                            onChange={(e) => setComment(e.target.value)}
                            placeholder="Approval notes or reason"
                          />
                        </label>
                      </div>

                      <div className="transition-actions">
                        {openTaskStepRules.length > 0 ? (
                          openTaskStepRules.map((rule) => (
                            <button
                              key={rule.id}
                              type="button"
                              className={
                                rule.label.toLowerCase().includes('reject')
                                  ? 'btn-danger'
                                  : 'btn-primary'
                              }
                              onClick={() =>
                                void handleCompleteTask(openTask.id, rule.id, rule.label)
                              }
                              disabled={actionBusy}
                            >
                              <Send size={14} /> {rule.label}
                            </button>
                          ))
                        ) : (
                          <button
                            type="button"
                            className="btn-primary"
                            onClick={() => void handleCompleteTask(openTask.id, undefined, 'COMPLETED')}
                            disabled={actionBusy}
                          >
                            <Send size={14} /> Complete Task
                          </button>
                        )}
                      </div>
                    </div>
                  )}

                  <div className="logs-section">
                    <h4>Tasks (TABLE_WF_TASK)</h4>
                    <div className="log-list">
                      {selectedInstance.tasks.map((task) => (
                        <div key={task.id} className="log-item">
                          <div className="log-main">
                            <StatusBadge status={task.status || 'OPEN'} />
                            <strong>{task.title}</strong>
                            {task.assignees.length > 0 && (
                              <code>
                                ({task.assignees.map((a) => a.value).join(', ')})
                              </code>
                            )}
                          </div>
                          <div className="log-meta">
                            {task.executorName && <span>Executor: {task.executorName}</span>}
                            {task.executorComment && <span>· "{task.executorComment}"</span>}
                            {task.startDate && (
                              <span>· {new Date(task.startDate).toLocaleString()}</span>
                            )}
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>
                </>
              ) : (
                <div className="empty-state">Select a workflow instance to view details.</div>
              )}
            </section>
          </div>
        )}
      </main>

      {editingProfile !== undefined && (
        <CreateWorkflowModal
          initialProfile={editingProfile}
          onClose={() => setEditingProfile(undefined)}
          onSave={handleSaveProfile}
        />
      )}

      {startModalProfile && (
        <StartInstanceModal
          profile={startModalProfile}
          onClose={() => setStartModalProfile(null)}
          onStart={(refObject, refId, startedBy) =>
            handleStartInstance(startModalProfile.id, refObject, refId, startedBy)
          }
        />
      )}
    </div>
  );
}

export default App;
