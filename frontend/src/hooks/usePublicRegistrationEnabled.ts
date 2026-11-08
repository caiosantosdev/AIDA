import { useEffect, useState } from 'react';
import { getConfig } from '../services/api';

/**
 * Consulta o backend (fonte da verdade) para saber se o cadastro público está aberto.
 * Retorna `null` enquanto carrega e `false` em caso de falha na consulta.
 */
export function usePublicRegistrationEnabled(): boolean | null {
  const [enabled, setEnabled] = useState<boolean | null>(null);

  useEffect(() => {
    let cancelled = false;
    getConfig()
      .then((config) => {
        if (!cancelled) setEnabled(config.publicRegistrationEnabled);
      })
      .catch(() => {
        if (!cancelled) setEnabled(false);
      });
    return () => {
      cancelled = true;
    };
  }, []);

  return enabled;
}
