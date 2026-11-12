import { describe, it, expect, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import TicketPreviewModal from './TicketPreviewModal';

describe('TicketPreviewModal Component', () => {
  it('renders modal with correct title, ticket number and file name', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketPreviewModal
          open={true}
          ticketNumber={1}
          markdown="# Título do Ticket\n\nDescrição detalhada da história."
          onClose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Preview — Ticket 1 (ticket-1.md)');
    expect(html).toContain('Título do Ticket');
    expect(html).toContain('Descrição detalhada da história.');
    expect(html).toContain('aria-label="Fechar"');
  });

  it('does not render editor textarea or choose button', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketPreviewModal
          open={true}
          ticketNumber={2}
          markdown="Conteúdo do ticket 2"
          onClose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('<textarea');
    expect(html).not.toContain('Escolher');
  });

  it('renders rich markdown formatting including lists, code blocks, tables and blockquotes', () => {
    const markdown = [
      '# Especificação',
      '',
      '> Contexto importante do ticket',
      '',
      '- Item 1',
      '- Item 2',
      '',
      '```typescript',
      'const valid = true;',
      '```',
      '',
      '| Critério | Status |',
      '| --- | --- |',
      '| Teste | Passou |',
    ].join('\n');

    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketPreviewModal
          open={true}
          ticketNumber={1}
          markdown={markdown}
          onClose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('<h1');
    expect(html).toContain('Especificação');
    expect(html).toContain('<blockquote');
    expect(html).toContain('Contexto importante do ticket');
    expect(html).toContain('<ul');
    expect(html).toContain('<li');
    expect(html).toContain('Item 1');
    expect(html).toContain('<pre');
    expect(html).toContain('<code');
    expect(html).toContain('const valid = true;');
    expect(html).toContain('<table');
    expect(html).toContain('<th');
    expect(html).toContain('Critério');
    expect(html).toContain('<td');
    expect(html).toContain('Passou');
  });

  it('renders nothing inside dialog when open is false', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketPreviewModal
          open={false}
          ticketNumber={1}
          markdown="Não visível"
          onClose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('Preview — Ticket 1');
  });
});
