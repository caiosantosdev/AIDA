import { create } from 'zustand';

interface CardGeneratorStore {
  ticketOptions: string[];
  setTicketOptions: (tickets: string[]) => void;
  finalTicket: string;
  setFinalTicket: (ticket: string) => void;
  reset: () => void;
}

export const useCardStore = create<CardGeneratorStore>((set) => ({
  ticketOptions: [],
  setTicketOptions: (tickets) => set({ ticketOptions: tickets }),
  finalTicket: '',
  setFinalTicket: (ticket) => set({ finalTicket: ticket }),
  reset: () => set({ ticketOptions: [], finalTicket: '' }),
}));
