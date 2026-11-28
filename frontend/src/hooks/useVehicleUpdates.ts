import { useEffect, useState } from 'react';
import { fetchVehicles, VEHICLES_STREAM_URL } from '../api/vehiclesApi';
import type { Vehicle } from '../types/vehicle';

const POLLING_INTERVAL_MS = 5000;

export type ConnectionMode = 'sse' | 'polling';

export function useVehicleUpdates() {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);
  const [lastUpdated, setLastUpdated] = useState<Date | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [mode, setMode] = useState<ConnectionMode>('sse');

  useEffect(() => {
    let pollingIntervalId: ReturnType<typeof setInterval> | null = null;
    let controller: AbortController | null = null;

    const applyVehicles = (data: Vehicle[]) => {
      setVehicles(data);
      setLastUpdated(new Date());
      setError(null);
    };

    const loadVehicles = async () => {
      controller?.abort();
      controller = new AbortController();

      try {
        applyVehicles(await fetchVehicles(controller.signal));
      } catch (err) {
        if (err instanceof DOMException && err.name === 'AbortError') return;
        setError('No se pudo conectar con la API. Reintentando...');
      }
    };

    const startPolling = () => {
      if (pollingIntervalId !== null) return;
      setMode('polling');
      void loadVehicles();
      pollingIntervalId = setInterval(loadVehicles, POLLING_INTERVAL_MS);
    };

    const stopPolling = () => {
      if (pollingIntervalId === null) return;
      clearInterval(pollingIntervalId);
      pollingIntervalId = null;
    };

    const eventSource = new EventSource(VEHICLES_STREAM_URL);

    eventSource.onopen = () => {
      stopPolling();
      setMode('sse');
      setError(null);
    };

    eventSource.addEventListener('vehicles', (event: MessageEvent<string>) => {
      applyVehicles(JSON.parse(event.data) as Vehicle[]);
    });

    eventSource.onerror = () => {
      setError('Se perdió la conexión en tiempo real. Reintentando...');
      startPolling();
    };

    return () => {
      eventSource.close();
      stopPolling();
      controller?.abort();
    };
  }, []);

  return { vehicles, lastUpdated, error, mode };
}