import type { VehicleStatus } from '../types/vehicle';

export const STATUS_COLORS: Record<VehicleStatus, string> = {
  'En movimiento': '#16a34a',
  'Detenido': '#d97706',
  'Sin señal': '#6b7280',
};