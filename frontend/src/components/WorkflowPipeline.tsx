import { ArrowRight, CheckCircle2, CircleDot, ShieldCheck } from 'lucide-react';
import type { WorkflowStep } from '../types/workflow';

interface WorkflowPipelineProps {
  steps: WorkflowStep[];
  activeStepTitle?: string;
}

function StepIcon({ type }: { type?: string | null }) {
  const normalized = (type || '').toUpperCase();
  if (normalized === 'APPROVAL') return <ShieldCheck size={16} />;
  if (normalized === 'END') return <CheckCircle2 size={16} />;
  return <CircleDot size={16} />;
}

export function WorkflowPipeline({ steps, activeStepTitle }: WorkflowPipelineProps) {
  const ordered = [...steps].sort((a, b) => a.seq - b.seq);
  const stepById = new Map(ordered.map((s) => [s.id, s]));

  return (
    <div className="pipeline-container">
      <div className="pipeline-nodes">
        {ordered.map((step, index) => {
          const isCurrent =
            activeStepTitle !== undefined &&
            (step.taskTitleTmpl === activeStepTitle || step.name === activeStepTitle);

          return (
            <div key={step.id} className="pipeline-node-wrapper">
              <div className={`pipeline-node ${isCurrent ? 'node-current' : ''}`}>
                <div className="node-header">
                  <StepIcon type={step.type} />
                  <span className="node-type">
                    #{step.seq} · {step.type || 'TASK'}
                  </span>
                </div>
                <div className="node-title">{step.name}</div>
                <div className="node-meta">
                  {step.roles.length > 0 && (
                    <span className="node-role">
                      Role: {step.roles.map((r) => r.roleName || r.roleType).join(', ')}
                    </span>
                  )}
                  {step.expire > 0 && <span>Expire: {step.expire}d</span>}
                  {step.isParallel && <span>Parallel</span>}
                </div>
              </div>

              {index < ordered.length - 1 && (
                <div className="pipeline-connector">
                  <ArrowRight size={16} />
                </div>
              )}

              {step.rules.length > 0 && (
                <div className="node-transitions">
                  {step.rules.map((rule) => {
                    const target = rule.toStepId ? stepById.get(rule.toStepId) : undefined;
                    return (
                      <span key={rule.id} className="transition-chip">
                        {rule.label}
                        {target ? ` → #${target.seq} ${target.name}` : ' → End'}
                      </span>
                    );
                  })}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
