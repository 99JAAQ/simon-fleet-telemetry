import { LastUpdatedLabel } from './components/LastUpdatedLabel';
import { VehicleMap } from './components/VehicleMap';
import { VehicleTable } from './components/VehicleTable';
import { useVehicleUpdates } from './hooks/useVehicleUpdates';

export default function App() {
  const { vehicles, lastUpdated, error, mode } = useVehicleUpdates();

  return (
    <div className="app">
      <header className="app-header">
        <h1>Monitoreo de flota GPS</h1>
        <div className="header-status">
          <LastUpdatedLabel lastUpdated={lastUpdated} />
          <span className="connection-mode">
            {mode === 'sse' ? '● Tiempo real (SSE)' : '○ Consulta cada 5 s (respaldo)'}
          </span>
        </div>
      </header>

      {error && <div className="error-banner" role="alert">{error}</div>}

      <main className="dashboard">
        <section className="panel">
          <h2>Vehículos ({vehicles.length})</h2>
          <VehicleTable vehicles={vehicles} />
        </section>
        <section className="panel">
          <h2>Mapa</h2>
          <VehicleMap vehicles={vehicles} />
        </section>
      </main>
    </div>
  );
}