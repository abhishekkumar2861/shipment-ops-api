export type ShipmentStatus =
  | 'Booked'
  | 'InTransit'
  | 'Arrived'
  | 'Delivered'
  | 'Cancelled';

export interface Shipment {
  id: number;
  reference: string;
  status: ShipmentStatus;
  origin: string;
  destination: string;
  departedAt: string | null;
  eta: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface ShipmentFilters {
  status?: ShipmentStatus;
  destination?: string;
  page: number;
  pageSize: number;
}