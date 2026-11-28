export type VehicleStatus = 'En movimiento' | 'Detenido' | 'Sin señal';

export interface Vehicle {
  vehicle_id: string;
  last_lat: number;
  last_lng: number;
  last_seen: string;
  status: VehicleStatus;
}