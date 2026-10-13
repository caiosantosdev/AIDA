import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../../theme';
import TicketOptions from './TicketOptions';
import { useCardStore } from '../../store/cardStore';

describe('TicketOptions Page Component', () => {
  it('renders loading state when chatId is present in URL', () => {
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

    const html = renderToString(
      <MemoryRouter initialEntries={['/ticket-options']}>
        <ThemeProvider theme={theme}>
          <TicketOptions />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toBe('');
  });
});
