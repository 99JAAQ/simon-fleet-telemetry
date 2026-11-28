import { CircleMarker, MapContainer, Popup, TileLayer } from 'react-leaflet';
import 'leaflet/dist/leaflet.css';
import type { Vehicle } from '../types/vehicle';
import { StatusBadge } from './StatusBadge';
import { STATUS_COLORS } from './statusStyles';

const BOGOTA_CENTER: [number, number] = [4.67, -74.08];
const INITIAL_ZOOM = 12;
const MARKER_RADIUS = 10;

interface VehicleMapProps {
  vehicles: Vehicle[];
}

export function VehicleMap({ vehicles }: VehicleMapProps) {
  return (
    <MapContainer center={BOGOTA_CENTER} zoom={INITIAL_ZOOM} className="vehicle-map">
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
      />
      {vehicles.map((vehicle) => {
        const color = STATUS_COLORS[vehicle.status];
        return (
          <CircleMarker
            key={vehicle.vehicle_id}
            center={[vehicle.last_lat, vehicle.last_lng]}
            radius={MARKER_RADIUS}
            pathOptions={{ color, fillColor: color, fillOpacity: 0.8 }}
          >
            <Popup>
              <strong>{vehicle.vehicle_id}</strong>
              <br />
              <StatusBadge status={vehicle.status} />
            </Popup>
          </CircleMarker>
        );
      })}
    </MapContainer>
  );
}