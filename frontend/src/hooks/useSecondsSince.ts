import { useEffect, useState } from 'react';

const TICK_INTERVAL_MS = 1000;

export function useSecondsSince(date: Date | null): number | null {
  const [now, setNow] = useState(() => Date.now());

  useEffect(() => {
    const intervalId = setInterval(() => setNow(Date.now()), TICK_INTERVAL_MS);
    return () => clearInterval(intervalId);
  }, []);

  if (date === null) return null;
  return Math.max(0, Math.floor((now - date.getTime()) / 1000));
}