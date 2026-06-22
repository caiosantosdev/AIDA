import { create } from 'zustand';

interface CardGeneratorStore {
  ticketOptions: string[];
  setTicketOptions: (tickets: string[]) => void;
  reset: () => void;
}

export const useCardStore = create<CardGeneratorStore>((set) => ({
  ticketOptions: [],
  setTicketOptions: (tickets) => set({ ticketOptions: tickets }),
  reset: () => set({ ticketOptions: [] }),
}));
