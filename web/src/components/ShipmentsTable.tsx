import { useQuery } from '@tanstack/react-query';
import { fetchShipments } from '../api/shipments';

export function ShipmentsTable() {
    const { data, isPending, isError, error } = useQuery({
        queryKey: ['shipments', { page: 1, pageSize: 20 }],
        queryFn: () => fetchShipments({ page: 1, pageSize: 20 }),
    });

    if (isPending) return <p>Loading shipments…</p>;
    if (isError) return <p role="alert">Could not load shipments: {error.message}</p>;

    return (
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
    );
}