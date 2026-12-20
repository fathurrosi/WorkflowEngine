interface StatusBadgeProps {
  status: string;
}

const STATUS_CLASS: Record<string, string> = {
  DRAFT: 'badge-draft',
  ACTIVE: 'badge-published',
  PUBLISHED: 'badge-published',
  ARCHIVED: 'badge-archived',
  RUNNING: 'badge-running',
  OPEN: 'badge-waiting',
  APPROVED: 'badge-completed',
  COMPLETED: 'badge-completed',
  REJECTED: 'badge-failed',
  CANCELLED: 'badge-cancelled',
  FAILED: 'badge-failed',
};

export function StatusBadge({ status }: StatusBadgeProps) {
  const normalized = (status || '').toUpperCase();
  const cls = STATUS_CLASS[normalized] ?? 'badge-draft';
  return <span className={`badge ${cls}`}>{status}</span>;
}
