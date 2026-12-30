import type { PagedResult, Shipment, ShipmentFilters } from './types';

const API_URL = import.meta.env.VITE_API_URL;

export async function fetchShipments(
    filters: ShipmentFilters,
): Promise<PagedResult<Shipment>> {
    const params = new URLSearchParams();
    params.set('page', String(filters.page));
    params.set('pageSize', String(filters.pageSize));
    if (filters.status) params.set('status', filters.status);
    if (filters.destination) params.set('destination', filters.destination);

    const response = await fetch(`${API_URL}/api/shipments?${params}`);
    if (!response.ok) {
        throw new Error(`Request failed with status ${response.status}`);
    }
    return response.json();
}