import { describe, it, expect, vi, beforeEach } from 'vitest';
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../../theme';
import TicketOptions from './TicketOptions';
import * as grillMeFlowHook from '../../hooks/useGrillMeFlow';
import * as api from '../../services/api';
import { ensureMockDom, makeEl } from '../../test/mockDom';
import type { UseGrillMeFlowResult } from '../../hooks/useGrillMeFlow';

ensureMockDom();

let lastComparisonProps: {
  tickets: string[];
  onChoose: (markdown: string, index: number) => void;
  loading?: boolean;
} | null = null;

vi.mock('../../components/TicketOptionsComparison', () => ({
  default: (props: any) => {
    lastComparisonProps = props;
    return React.createElement('div', { 'data-testid': 'mock-comparison' });
  },
}));

describe('TicketOptions Choose Flow', () => {
  const defaultHookResult: UseGrillMeFlowResult = {
    chatData: null,
    grillMeData: null,
    loading: false,
    concluding: false,
    modalOpen: false,
    error: null,
    modalError: null,
    modalValidationErrors: [],
    handleConclude: vi.fn(),
    handleRetryAutoConclude: vi.fn(),
    closeModal: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    lastComparisonProps = null;
  });

  it('sends edited title and content to chooseTicketDrafts on the final step', async () => {
    const chooseSpy = vi.spyOn(api, 'chooseTicketDrafts').mockResolvedValue({
      chatId: 'chat-1',
      projectId: 'proj-1',
      userInput: 'Demanda',
      isAllChosen: true,
      drafts: [],
      chosenTickets: [],
    });

    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      chatData: {
        chatId: 'chat-1',
        projectId: 'proj-1',
        userInput: 'Demanda',
        isAllChosen: false,
        drafts: [
          {
            id: 'd1',
            ticketNumber: 1,
            title: 'Título Original A',
            content: 'Conteúdo Original A',
            isChosen: false,
          },
          {
            id: 'd2',
            ticketNumber: 1,
            title: 'Título Original B',
            content: 'Conteúdo Original B',
            isChosen: false,
          },
        ],
        chosenTickets: [],
      },
    });

    const rootEl = makeEl('div');
    const root = createRoot(rootEl as unknown as Element);

    await React.act(async () => {
      root.render(
        <MemoryRouter initialEntries={['/ticket-options?chatId=chat-1']}>
          <ThemeProvider theme={theme}>
            <TicketOptions />
          </ThemeProvider>
        </MemoryRouter>
      );
    });

    expect(lastComparisonProps).not.toBeNull();

    const editedMarkdown = `# [FEAT] Novo Título A

Descrição detalhada com regras e critérios de aceite.`;

    await React.act(async () => {
      lastComparisonProps!.onChoose(editedMarkdown, 0);
    });

    expect(chooseSpy).toHaveBeenCalledTimes(1);
    expect(chooseSpy).toHaveBeenCalledWith('chat-1', [
      {
        draftId: 'd1',
        title: '[FEAT] Novo Título A',
        content: 'Descrição detalhada com regras e critérios de aceite.',
      },
    ]);
  });

  it('accumulates choices and edits across multiple steps before calling chooseTicketDrafts', async () => {
    const chooseSpy = vi.spyOn(api, 'chooseTicketDrafts').mockResolvedValue({
      chatId: 'chat-multi',
      projectId: 'proj-1',
      userInput: 'Demanda múltipla',
      isAllChosen: true,
      drafts: [],
      chosenTickets: [],
    });

    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      chatData: {
        chatId: 'chat-multi',
        projectId: 'proj-1',
        userInput: 'Demanda múltipla',
        isAllChosen: false,
        drafts: [
          {
            id: 'd1-a',
            ticketNumber: 1,
            title: 'T1 A',
            content: 'C1 A',
            isChosen: false,
          },
          {
            id: 'd1-b',
            ticketNumber: 1,
            title: 'T1 B',
            content: 'C1 B',
            isChosen: false,
          },
          {
            id: 'd2-a',
            ticketNumber: 2,
            title: 'T2 A',
            content: 'C2 A',
            isChosen: false,
          },
          {
            id: 'd2-b',
            ticketNumber: 2,
            title: 'T2 B',
            content: 'C2 B',
            isChosen: false,
          },
        ],
        chosenTickets: [],
      },
    });

    const rootEl = makeEl('div');
    const root = createRoot(rootEl as unknown as Element);

    await React.act(async () => {
      root.render(
        <MemoryRouter initialEntries={['/ticket-options?chatId=chat-multi']}>
          <ThemeProvider theme={theme}>
            <TicketOptions />
          </ThemeProvider>
        </MemoryRouter>
      );
    });

    // Step 1: Choose option 0 (d1-a) with edits
    await React.act(async () => {
      lastComparisonProps!.onChoose('T1 A Editado\n\nConteúdo T1 A', 0);
    });

    // Should NOT call API yet, since it's step 1 of 2
    expect(chooseSpy).not.toHaveBeenCalled();

    // Step 2: Choose option 1 (d2-b) with edits
    await React.act(async () => {
      lastComparisonProps!.onChoose('T2 B Editado\n\nConteúdo T2 B', 1);
    });

    // Now on last step, it should send both accumulated drafts
    expect(chooseSpy).toHaveBeenCalledTimes(1);
    expect(chooseSpy).toHaveBeenCalledWith('chat-multi', [
      {
        draftId: 'd1-a',
        title: 'T1 A Editado',
        content: 'Conteúdo T1 A',
      },
      {
        draftId: 'd2-b',
        title: 'T2 B Editado',
        content: 'Conteúdo T2 B',
      },
    ]);
  });
});

