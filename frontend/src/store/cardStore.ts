import { create } from 'zustand';
import type { TicketOptionSet } from '../types/api';

interface CardGeneratorStore {
  // Raw description the user typed on the Home page — used as history title
  rawInput: string;
  setRawInput: (text: string) => void;

  ticketSets: TicketOptionSet[];
  setTicketSets: (sets: TicketOptionSet[]) => void;

  // escolha final do usuário entre as opções de ticket geradas
  finalTickets: string[];
  setFinalTickets: (tickets: string[]) => void;

  reset: () => void;
}

export const useCardStore = create<CardGeneratorStore>((set) => ({
  rawInput: '',
  setRawInput: (text) => set({ rawInput: text }),
  ticketSets: [],
  setTicketSets: (sets) => set({ ticketSets: sets }),
  finalTickets: [],
  setFinalTickets: (tickets) => set({ finalTickets: tickets }),
  reset: () => set({ rawInput: '', ticketSets: [], finalTickets: [] }),
}));
