import { useState } from 'react';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { fetchShipments } from '../api/shipments';
import type { ShipmentStatus } from '../api/types';
import { StatusBadge } from './StatusBadge';

const PAGE_SIZE = 20;

const STATUSES: ShipmentStatus[] = [
    'Booked',
    'InTransit',
    'Arrived',
    'Delivered',
    'Cancelled',
];

const PORTS = [
    { code: 'PORT-RTM', name: 'Rotterdam' },
    { code: 'PORT-MUM', name: 'Mumbai' },
    { code: 'PORT-MAA', name: 'Chennai' },
    { code: 'PORT-SIN', name: 'Singapore' },
    { code: 'PORT-HAM', name: 'Hamburg' },
    { code: 'PORT-LAX', name: 'Los Angeles' },
    { code: 'PORT-NYC', name: 'New York' },
];

export function ShipmentsTable() {
    const [page, setPage] = useState(1);
    const [status, setStatus] = useState<ShipmentStatus | ''>('');
    const [destination, setDestination] = useState('');

    const filters = {
        page,
        pageSize: PAGE_SIZE,
        status: status || undefined,
        destination: destination || undefined,
    };

    const { data, isPending, isError, error, isFetching } = useQuery({
        queryKey: ['shipments', filters],
        queryFn: () => fetchShipments(filters),
        placeholderData: keepPreviousData,
    });

    if (isPending) return <p className="state">Loading shipments…</p>;
    if (isError)
        return (
            <p className="state error" role="alert">
                Could not load shipments: {error.message}
            </p>
        );

    const totalPages = Math.max(1, Math.ceil(data.totalCount / PAGE_SIZE));

    return (
        <>
            <div className="filters">
                <label>
                    Status
                    <select
                        value={status}
                        onChange={(e) => {
                            setStatus(e.target.value as ShipmentStatus | '');
                            setPage(1);
                        }}
                    >
                        <option value="">All</option>
                        {STATUSES.map((s) => (
                            <option key={s} value={s}>{s}</option>
                        ))}
                    </select>
                </label>
                <label>
                    Destination
                    <select
                        value={destination}
                        onChange={(e) => {
                            setDestination(e.target.value);
                            setPage(1);
                        }}
                    >
                        <option value="">All</option>
                        {PORTS.map((p) => (
                            <option key={p.code} value={p.code}>{p.name}</option>
                        ))}
                    </select>
                </label>
            </div>

            <div className="card">
                {data.items.length === 0 ? (
                    <p className="state">No shipments match these filters.</p>
                ) : (
                    <table>
                        <thead>
                            <tr>
                                <th>Reference</th>
                                <th>Status</th>
                                <th>Origin</th>
                                <th>Destination</th>
                                <th>ETA</th>
                            </tr>
                        </thead>
                        <tbody>
                            {data.items.map((s) => (
                                <tr key={s.id}>
                                    <td>{s.reference}</td>
                                    <td><StatusBadge status={s.status} /></td>
                                    <td>{s.origin}</td>
                                    <td>{s.destination}</td>
                                    <td>{s.eta ? new Date(s.eta).toLocaleDateString() : '—'}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <div className="pagination">
                <span>
                    Page {page} of {totalPages} · {data.totalCount} shipments
                    {isFetching && ' · updating…'}
                </span>
                <div className="buttons">
                    <button onClick={() => setPage((p) => p - 1)} disabled={page <= 1}>
                        Previous
                    </button>
                    <button onClick={() => setPage((p) => p + 1)} disabled={page >= totalPages}>
                        Next
                    </button>
                </div>
            </div>
        </>
    );
}