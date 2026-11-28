import { useSecondsSince } from '../hooks/useSecondsSince';

interface LastUpdatedLabelProps {
  lastUpdated: Date | null;
}

export function LastUpdatedLabel({ lastUpdated }: LastUpdatedLabelProps) {
  const secondsAgo = useSecondsSince(lastUpdated);

  if (secondsAgo === null) {
    return <span className="last-updated">Cargando datos...</span>;
  }

  return <span className="last-updated">Última actualización: {formatElapsed(secondsAgo)}</span>;
}

function formatElapsed(seconds: number): string {
  if (seconds === 0) return 'justo ahora';
  if (seconds === 1) return 'hace 1 segundo';
  return `hace ${seconds} segundos`;
}