import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../../theme';
import TicketResult from './TicketResult';
import { useCardStore } from '../../store/cardStore';
import { useProjectStore } from '../../store/projectStore';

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
});
