import type { Vehicle } from '../types/vehicle';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export const VEHICLES_STREAM_URL = `${API_BASE_URL}/vehicles/stream`;

export async function fetchVehicles(signal?: AbortSignal): Promise<Vehicle[]> {
  const response = await fetch(`${API_BASE_URL}/vehicles`, { signal });

  if (!response.ok) {
    throw new Error(`La API respondió con estado ${response.status}`);
  }

  return (await response.json()) as Vehicle[];
}