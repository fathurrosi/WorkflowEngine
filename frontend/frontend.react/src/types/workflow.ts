export interface WorkflowRole {
  id: number;
  stepId: number;
  roleType: string;
  roleName?: string | null;
  roleHandler?: string | null;
}

export interface WorkflowStepRule {
  id: number;
  stepId: number;
  label: string;
  status?: string | null;
  wta: boolean;
  toStepId?: number | null;
}

export interface WorkflowStep {
  id: number;
  profileId: number;
  seq: number;
  name: string;
  type?: string | null;
  handler?: string | null;
  expire: number;
  taskTitleTmpl?: string | null;
  taskDescTmpl?: string | null;
  isParallel: boolean;
  parallelGroupId?: number | null;
  roles: WorkflowRole[];
  rules: WorkflowStepRule[];
}

export interface WorkflowProfile {
  id: number;
  profileName: string;
  profileStatus: string;
  createdDate?: string | null;
  updatedDate?: string | null;
  createdBy?: string | null;
  updatedBy?: string | null;
  steps: WorkflowStep[];
}

export interface WorkflowTaskAssignee {
  taskId: string;
  seq: number;
  type: string;
  value: string;
}

export interface WorkflowTask {
  id: string;
  instanceId?: string | null;
  title: string;
  desc?: string | null;
  startDate?: string | null;
  dueDate?: string | null;
  status?: string | null;
  executorName?: string | null;
  executorComment?: string | null;
  assignees: WorkflowTaskAssignee[];
}

export interface WorkflowInstance {
  id: string;
  profileId: number;
  profileName?: string | null;
  refObject?: string | null;
  refId?: string | null;
  status: string;
  createdDate?: string | null;
  updatedDate?: string | null;
  createdBy?: string | null;
  tasks: WorkflowTask[];
}

export interface CreateWorkflowProfilePayload {
  profileName: string;
  profileStatus?: string;
  actor?: string;
  steps: Array<{
    seq: number;
    name: string;
    type?: string | null;
    expire: number;
    taskTitleTmpl?: string | null;
    taskDescTmpl?: string | null;
    isParallel: boolean;
    roles?: Array<{ roleType: string; roleName?: string | null }>;
    rules?: Array<{ label: string; status?: string | null; wta: boolean; toStepSeq?: number | null }>;
  }>;
}

export interface StartInstancePayload {
  profileId: number;
  refObject?: string;
  refId?: string;
  actor?: string;
}

export interface CompleteTaskPayload {
  taskId?: string;
  ruleId?: number;
  outcome?: string;
  actor?: string;
  comment?: string;
}
