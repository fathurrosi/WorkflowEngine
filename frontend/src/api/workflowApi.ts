import type {
  CompleteTaskPayload,
  CreateWorkflowProfilePayload,
  StartInstancePayload,
  WorkflowInstance,
  WorkflowProfile,
} from '../types/workflow';

const API_BASE = import.meta.env.VITE_API_BASE_URL ?? '';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers ?? {}),
    },
    ...init,
  });

  if (!response.ok) {
    let message = `Request failed with status ${response.status}`;
    try {
      const problem = await response.json();
      message = problem.detail || problem.title || message;
    } catch {
      // Ignore non-JSON error body
    }
    throw new Error(message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  const json = await response.json();
  if (json && typeof json === 'object' && 'success' in json && 'data' in json) {
    return json.data as T;
  }

  return json as T;
}

export const workflowApi = {
  checkHealth: () =>
    request<{ service: string; status: string; timestampUtc: string }>('/health'),

  getProfiles: () =>
    request<WorkflowProfile[]>('/api/v1/workflows'),

  getProfileById: (id: number) =>
    request<WorkflowProfile>(`/api/v1/workflows/${id}`),

  createProfile: (payload: CreateWorkflowProfilePayload) =>
    request<WorkflowProfile>('/api/v1/workflows', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),

  updateProfile: (id: number, payload: CreateWorkflowProfilePayload) =>
    request<WorkflowProfile>(`/api/v1/workflows/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    }),

  publishProfile: (id: number) =>
    request<WorkflowProfile>(`/api/v1/workflows/${id}/publish`, {
      method: 'POST',
    }),

  deleteProfile: (id: number) =>
    request<void>(`/api/v1/workflows/${id}`, {
      method: 'DELETE',
    }),

  getInstances: () =>
    request<WorkflowInstance[]>('/api/v1/instances'),

  startInstance: (payload: StartInstancePayload) =>
    request<WorkflowInstance>('/api/v1/instances', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),

  completeTask: (id: string, payload: CompleteTaskPayload) =>
    request<WorkflowInstance>(`/api/v1/instances/${id}/advance`, {
      method: 'POST',
      body: JSON.stringify(payload),
    }),

  deleteInstance: (id: string) =>
    request<void>(`/api/v1/instances/${id}`, {
      method: 'DELETE',
    }),
};
