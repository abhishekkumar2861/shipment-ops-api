import { useState } from 'react';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { fetchShipments } from '../api/shipments';

const PAGE_SIZE = 20;

export function ShipmentsTable() {
    const [page, setPage] = useState(1);

    const { data, isPending, isError, error, isFetching } = useQuery({
        queryKey: ['shipments', { page, pageSize: PAGE_SIZE }],
        queryFn: () => fetchShipments({ page, pageSize: PAGE_SIZE }),
        placeholderData: keepPreviousData,
    });

    if (isPending) return <p>Loading shipments…</p>;
    if (isError) return <p role="alert">Could not load shipments: {error.message}</p>;

    const totalPages = Math.max(1, Math.ceil(data.totalCount / PAGE_SIZE));

    return (
        <>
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
                            <td>{s.status}</td>
                            <td>{s.origin}</td>
                            <td>{s.destination}</td>
                            <td>{s.eta ? new Date(s.eta).toLocaleDateString() : '—'}</td>
                        </tr>
                    ))}
                </tbody>
            </table>

            <div>
                <button onClick={() => setPage((p) => p - 1)} disabled={page <= 1}>
                    Previous
                </button>
                <span>
                    {' '}Page {page} of {totalPages} ({data.totalCount} shipments){' '}
                </span>
                <button onClick={() => setPage((p) => p + 1)} disabled={page >= totalPages}>
                    Next
                </button>
                {isFetching && <span> Loading…</span>}
            </div>
        </>
    );
}