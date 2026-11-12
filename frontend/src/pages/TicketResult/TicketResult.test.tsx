import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../../theme';
import TicketResult from './TicketResult';
import * as cardStoreModule from '../../store/cardStore';
import { useCardStore } from '../../store/cardStore';
import { useProjectStore } from '../../store/projectStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';

describe('TicketResult Page Component', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    useCardStore.setState({
      rawInput: '',
      ticketSets: [],
      finalTickets: [],
    });
    useProjectStore.setState({
      projects: [],
      selectedProjectId: null,
    });
    useTicketHistoryStore.setState({
      sessions: [],
    });
  });

  it('renders project alert when tickets are associated with a project in location state', () => {
    const html = renderToString(
      <MemoryRouter
        initialEntries={[
          {
            pathname: '/ticket-result',
            state: {
              tickets: ['# Ticket 1\n\nConteúdo'],
              projectName: 'Sistema de Cobrança',
            },
          },
        ]}
      >
        <ThemeProvider theme={theme}>
          <TicketResult />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Revise e copie os tickets em Markdown prontos para uso.');
    expect(html).toContain('data-testid="project-ticket-alert"');
    expect(html).toContain('Estes tickets pertencem ao projeto');
    expect(html).toContain('Sistema de Cobrança');
  });

  it('renders project alert when projectName prop is passed directly', () => {
    const html = renderToString(
      <MemoryRouter initialEntries={[{ pathname: '/ticket-result', state: { tickets: ['# Ticket 1\n\nConteúdo'] } }]}>
        <ThemeProvider theme={theme}>
          <TicketResult projectName="Sistema de Cobrança" />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Revise e copie os tickets em Markdown prontos para uso.');
    expect(html).toContain('data-testid="project-ticket-alert"');
    expect(html).toContain('Estes tickets pertencem ao projeto');
    expect(html).toContain('Sistema de Cobrança');
  });

  it('does not render project alert for legacy sessions without a project, even if selectedProjectId is set', () => {
    useProjectStore.setState({
      projects: [
        {
          id: 'proj-123',
          name: 'Sistema de Cobrança',
          scope: 1,
          chats: [],
        },
      ],
      selectedProjectId: 'proj-123',
    });

    const html = renderToString(
      <MemoryRouter initialEntries={[{ pathname: '/ticket-result', state: { tickets: ['# Ticket 1\n\nConteúdo'] } }]}>
        <ThemeProvider theme={theme}>
          <TicketResult />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Revise e copie os tickets em Markdown prontos para uso.');
    expect(html).not.toContain('data-testid="project-ticket-alert"');
  });

  it('renders a Preview button in the top bar before each Copy button and before MarkdownPre for each ticket', () => {
    const html = renderToString(
      <MemoryRouter
        initialEntries={[
          {
            pathname: '/ticket-result',
            state: {
              tickets: ['# Ticket 1\n\nConteúdo 1', '# Ticket 2\n\nConteúdo 2'],
            },
          },
        ]}
      >
        <ThemeProvider theme={theme}>
          <TicketResult />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('data-testid="preview-ticket-1"');
    expect(html).toContain('data-testid="preview-ticket-2"');
    expect(html).toContain('ticket-1.md');
    expect(html).toContain('Ticket 1 de 2');
    expect(html).toContain('ticket-2.md');
    expect(html).toContain('Ticket 2 de 2');

    const preview1Pos = html.indexOf('data-testid="preview-ticket-1"');
    const copy1Pos = html.indexOf('Copiar', preview1Pos);
    const pre1Pos = html.indexOf('Conteúdo 1', copy1Pos);

    expect(preview1Pos).toBeGreaterThan(-1);
    expect(copy1Pos).toBeGreaterThan(preview1Pos);
    expect(pre1Pos).toBeGreaterThan(copy1Pos);

    const preview2Pos = html.indexOf('data-testid="preview-ticket-2"');
    const copy2Pos = html.indexOf('Copiar', preview2Pos);
    const pre2Pos = html.indexOf('Conteúdo 2', copy2Pos);

    expect(pre1Pos).toBeLessThan(preview2Pos);
    expect(preview2Pos).toBeGreaterThan(-1);
    expect(copy2Pos).toBeGreaterThan(preview2Pos);
    expect(pre2Pos).toBeGreaterThan(copy2Pos);
  });

  it('renders Preview buttons when tickets come from history session', () => {
    useTicketHistoryStore.setState({
      sessions: [
        {
          id: 'sess-1',
          title: 'Histórico 1',
          createdAt: '2026-11-12T10:00:00.000Z',
          tickets: ['# Ticket Histórico\n\nDetalhe histórico'],
          userInput: 'Input',
        },
      ],
    });

    const html = renderToString(
      <MemoryRouter
        initialEntries={[
          {
            pathname: '/ticket-result',
            state: {
              sessionId: 'sess-1',
            },
          },
        ]}
      >
        <ThemeProvider theme={theme}>
          <TicketResult />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('data-testid="preview-ticket-1"');
    expect(html).toContain('ticket-1.md');
  });

  it('renders Preview buttons when tickets come from cardStore finalTickets', () => {
    const storeSpy = vi.spyOn(cardStoreModule, 'useCardStore').mockImplementation((selector: any) =>
      selector({ finalTickets: ['# Ticket Final Store\n\nDetalhe store'], reset: vi.fn() })
    );

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-result']}>
        <ThemeProvider theme={theme}>
          <TicketResult />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('data-testid="preview-ticket-1"');
    expect(html).toContain('ticket-1.md');
    storeSpy.mockRestore();
  });

  it('wires up onClick handler on preview button for the ticket', () => {
    let capturedElement: any = null;
    function Wrapper() {
      capturedElement = TicketResult();
      return null;
    }

    renderToString(
      <MemoryRouter
        initialEntries={[
          {
            pathname: '/ticket-result',
            state: {
              tickets: ['# Especificação do Ticket\n\nConteúdo'],
            },
          },
        ]}
      >
        <ThemeProvider theme={theme}>
          <Wrapper />
        </ThemeProvider>
      </MemoryRouter>
    );

    function findByTestId(node: any, testId: string): any {
      if (!node || typeof node !== 'object') return null;
      if (node.props?.['data-testid'] === testId) return node;
      const children = (
        Array.isArray(node.props?.children)
          ? node.props.children
          : [node.props?.children]
      ).filter(Boolean);
      for (const child of children) {
        const found = findByTestId(child, testId);
        if (found) return found;
      }
      return null;
    }

    const previewBtn = findByTestId(capturedElement, 'preview-ticket-1');
    expect(previewBtn).not.toBeNull();
    expect(typeof previewBtn.props.onClick).toBe('function');
  });
});
