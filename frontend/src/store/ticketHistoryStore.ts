import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import type { TicketHistorySession } from '../types/api';

const TITLE_MAX_LENGTH = 30;

interface TicketHistoryStore {
  sessions: TicketHistorySession[];
  saveSession: (rawTitle: string, tickets: string[]) => void;
  getSession: (id: string) => TicketHistorySession | undefined;
}

export const useTicketHistoryStore = create<TicketHistoryStore>()(
  persist(
    (set, get) => ({
      sessions: [],

      saveSession: (rawTitle, tickets) => {
        const trimmed = rawTitle.trim();
        const title =
          trimmed.length > TITLE_MAX_LENGTH
            ? `${trimmed.slice(0, TITLE_MAX_LENGTH)}…`
            : trimmed;

        const session: TicketHistorySession = {
          id: crypto.randomUUID(),
          title,
          tickets,
          createdAt: new Date().toISOString(),
        };

        // Prepend so the list is newest-first
        set((state) => ({ sessions: [session, ...state.sessions] }));
      },

      getSession: (id) => get().sessions.find((s) => s.id === id),
    }),
    { name: 'ticket-history' },
  ),
);
