import type { ShipmentStatus } from '../api/types';

export function StatusBadge({ status }: { status: ShipmentStatus }) {
    return (
        <span className={`badge badge-${status.toLowerCase()}`}>{status}</span>
    );
}