import { create } from 'zustand';
import type { TicketOptionSet } from '../types/api';

interface CardGeneratorStore {
  
  ticketSets: TicketOptionSet[];
  setTicketSets: (sets: TicketOptionSet[]) => void;

  // escolha final do usuário entre as opções de ticket geradas
  finalTickets: string[];
  setFinalTickets: (tickets: string[]) => void;

  reset: () => void;
}

export const useCardStore = create<CardGeneratorStore>((set) => ({
  ticketSets: [],
  setTicketSets: (sets) => set({ ticketSets: sets }),
  finalTickets: [],
  setFinalTickets: (tickets) => set({ finalTickets: tickets }),
  reset: () => set({ ticketSets: [], finalTickets: [] }),
}));
