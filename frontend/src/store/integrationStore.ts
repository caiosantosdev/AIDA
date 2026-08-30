import { create } from 'zustand';
import type { Integration, AddIntegrationPayload, IntegrationStatus } from '../types/api';

const SIMULATION_TICK_MS = 250;
// const SIMULATION_TOTAL_MS = 5000;
const SIMULATION_TOTAL_MS = 100000;
const PROGRESS_STEP = (SIMULATION_TICK_MS / SIMULATION_TOTAL_MS) * 100;

interface AddIntegrationResult {
  success: boolean;
  error?: string;
}

interface IntegrationStore {
  integrations: Integration[];
  addIntegration: (payload: AddIntegrationPayload) => AddIntegrationResult;
  removeIntegration: (id: string) => void;
}

export const useIntegrationStore = create<IntegrationStore>((set, get) => ({
  integrations: [],

  addIntegration: (payload) => {
    const { integrations } = get();

    const isDuplicate = integrations.some(
      (i) => i.platform === payload.platform && i.projectUrl === payload.projectUrl,
    );

    if (isDuplicate) {
      return {
        success: false,
        error: 'Já existe uma integração com esta plataforma e URL de projeto.',
      };
    }

    const id = crypto.randomUUID();

    const newIntegration: Integration = {
      id,
      platform: payload.platform,
      projectUrl: payload.projectUrl,
      apiKey: payload.apiKey,
      accessToken: payload.accessToken,
      status: 'Em Andamento',
      progress: 0,
    };

    set((state) => ({ integrations: [...state.integrations, newIntegration] }));

    const intervalId = setInterval(() => {
      const current = get().integrations.find((i) => i.id === id);

      if (!current) {
        clearInterval(intervalId);
        return;
      }

      const nextProgress = Math.min(current.progress + PROGRESS_STEP, 100);
      const isDone = nextProgress >= 100;
      const nextStatus: IntegrationStatus = isDone ? 'Concluída' : 'Em Andamento';

      set((state) => ({
        integrations: state.integrations.map((i) =>
          i.id === id ? { ...i, progress: nextProgress, status: nextStatus } : i,
        ),
      }));

      if (isDone) clearInterval(intervalId);
    }, SIMULATION_TICK_MS);

    return { success: true };
  },

  removeIntegration: (id) => {
    set((state) => ({
      integrations: state.integrations.filter((i) => i.id !== id),
    }));
  },
}));
