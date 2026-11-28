import type { Vehicle } from '../types/vehicle';
import { StatusBadge } from './StatusBadge';

interface VehicleTableProps {
  vehicles: Vehicle[];
}

export function VehicleTable({ vehicles }: VehicleTableProps) {
  if (vehicles.length === 0) {
    return <p className="empty-state">No hay vehículos registrados. Inicia el simulador para ver datos.</p>;
  }

  return (
    <table className="vehicle-table">
      <thead>
        <tr>
          <th>Vehículo</th>
          <th>Estado</th>
          <th>Última transmisión</th>
        </tr>
      </thead>
      <tbody>
        {vehicles.map((vehicle) => (
          <tr key={vehicle.vehicle_id}>
            <td>{vehicle.vehicle_id}</td>
            <td><StatusBadge status={vehicle.status} /></td>
            <td>{formatDateTime(vehicle.last_seen)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function formatDateTime(isoDate: string): string {
  return new Date(isoDate).toLocaleString('es-CO', { dateStyle: 'short', timeStyle: 'medium' });
}