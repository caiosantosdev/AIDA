import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../../theme';
import TicketOptions from './TicketOptions';
import { useCardStore } from '../../store/cardStore';
import * as grillMeFlowHook from '../../hooks/useGrillMeFlow';
import type { UseGrillMeFlowResult } from '../../hooks/useGrillMeFlow';

describe('TicketOptions Page Component', () => {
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
    vi.restoreAllMocks();
  });

  it('renders loading state when loading is true', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      loading: true,
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('MuiCircularProgress-root');
  });

  it('returns empty when no chatId and no ticketSets in store', () => {
    useCardStore.setState({ ticketSets: [] });
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      loading: false,
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toBe('');
  });

  it('renders 502 error and retry button on page when auto-conclude fails without modal', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      grillMeData: {
        chatId: 'chat-123',
        demanda: 'demanda',
        isPending: true,
        questions: [],
      },
      error: 'Falha na comunicação com o serviço de IA.',
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Falha na comunicação com o serviço de IA.');
    expect(html).toContain('data-testid="retry-auto-conclude-btn"');
    expect(html).toContain('Tentar novamente');
  });

  it('renders 409 conflict error and retry button on page when auto-conclude encounters conflict', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      grillMeData: {
        chatId: 'chat-123',
        demanda: 'demanda',
        isPending: true,
        questions: [],
      },
      error: 'Este chat já teve os tickets gerados.',
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Este chat já teve os tickets gerados.');
    expect(html).toContain('data-testid="retry-auto-conclude-btn"');
    expect(html).toContain('Tentar novamente');
  });

  it('renders loading indicator while concluding automatically', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      grillMeData: {
        chatId: 'chat-123',
        demanda: 'demanda',
        isPending: true,
        questions: [],
      },
      concluding: true,
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('data-testid="auto-conclude-loading"');
  });

  it('renders options side by side when chatData is available after conclusion', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      chatData: {
        chatId: 'chat-123',
        projectId: 'proj-1',
        userInput: 'demanda',
        isAllChosen: false,
        drafts: [
          {
            id: 'd1',
            ticketNumber: 1,
            title: 'Título 1',
            content: 'Conteúdo 1',
            isChosen: false,
          },
          {
            id: 'd2',
            ticketNumber: 1,
            title: 'Título 2',
            content: 'Conteúdo 2',
            isChosen: false,
          },
        ],
        chosenTickets: [],
      },
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Escolha a Melhor Versão');
    expect(html).toContain('Conteúdo 1');
    expect(html).toContain('Conteúdo 2');
    expect(html).toContain('Escolher Opção A');
    expect(html).toContain('Escolher Opção B');
  });

  it('renders GrillMeModal when pending chat has questions', () => {
    vi.spyOn(grillMeFlowHook, 'useGrillMeFlow').mockReturnValue({
      ...defaultHookResult,
      grillMeData: {
        chatId: 'chat-123',
        demanda: 'demanda',
        isPending: true,
        questions: [
          {
            id: 'q1',
            order: 1,
            text: 'Qual a prioridade?',
            reason: 'Planejamento',
            suggestedAnswer: null,
            answer: null,
          },
        ],
      },
      modalOpen: true,
    });

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options?chatId=chat-123']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Refinamento da Demanda (Grill Me)');
    expect(html).toContain('Qual a prioridade?');
  });
});
