import { LastUpdatedLabel } from './components/LastUpdatedLabel';
import { VehicleMap } from './components/VehicleMap';
import { VehicleTable } from './components/VehicleTable';
import { useVehiclesPolling } from './hooks/useVehiclesPolling';

export default function App() {
  const { vehicles, lastUpdated, error } = useVehiclesPolling();

  return (
    <div className="app">
      <header className="app-header">
        <h1>Monitoreo de flota GPS</h1>
        <LastUpdatedLabel lastUpdated={lastUpdated} />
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