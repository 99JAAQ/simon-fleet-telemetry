import { useEffect, useState } from 'react';
import { fetchVehicles } from '../api/vehiclesApi';
import type { Vehicle } from '../types/vehicle';

const POLLING_INTERVAL_MS = 5000;

export function useVehiclesPolling() {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let controller: AbortController | null = null;

    const loadVehicles = async () => {
      controller?.abort();
      controller = new AbortController();

      try {
        const data = await fetchVehicles(controller.signal);
        setVehicles(data);
        setLastUpdated(new Date());
        setError(null);
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return;
        setError('No se pudo conectar con la API. Reintentando...');
      }
    };

    void loadVehicles();
    const intervalId = setInterval(loadVehicles, POLLING_INTERVAL_MS);

    return () => {
      clearInterval(intervalId);
      controller?.abort();
    };
  }, []);

  return { vehicles, lastUpdated, error };
}