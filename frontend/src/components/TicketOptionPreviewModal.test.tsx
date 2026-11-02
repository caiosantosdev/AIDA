import { describe, it, expect, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import TicketOptionPreviewModal from './TicketOptionPreviewModal';

describe('TicketOptionPreviewModal Component', () => {
  it('renders modal with correct title and option letter', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="A"
          markdown="# Título do Ticket\n\nDescrição detalhada da história."
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Preview — Opção A (ticket-opcao-a.md)');
    expect(html).toContain('Escolher Opção A');
    expect(html).toContain('Título do Ticket');
    expect(html).toContain('Descrição detalhada da história.');
  });

  it('renders close button in the header and choose button in footer', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="B"
          markdown="Conteúdo da opção B"
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('aria-label="Fechar"');
    expect(html).toContain('Escolher Opção B');
  });

  it('renders rich markdown formatting including lists, code blocks, tables and blockquotes', () => {
    const markdown = [
      '# Especificação',
      '',
      '> Contexto importante do card',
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
      '| Login | OK |',
    ].join('\n');

    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="A"
          markdown={markdown}
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Especificação');
    expect(html).toContain('Contexto importante do card');
    expect(html).toContain('Item 1');
    expect(html).toContain('Item 2');
    expect(html).toContain('const valid = true;');
    expect(html).toContain('Critério');
    expect(html).toContain('Status');
    expect(html).toContain('Login');
    expect(html).toContain('OK');
  });

  it('disables choose button when markdown is empty or whitespace', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="A"
          markdown="   "
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('disabled');
  });

  it('disables choose button when loading is true', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="A"
          markdown="Conteúdo válido"
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
          loading={true}
        />
      </ThemeProvider>
    );

    expect(html).toContain('disabled');
  });

  it('does not render content when open is false', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={false}
          letter="A"
          markdown="Conteúdo invisível"
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('Preview — Opção A');
    expect(html).not.toContain('Conteúdo invisível');
  });

  it('renders editor textarea with value and accessibility label', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketOptionPreviewModal
          open={true}
          letter="B"
          markdown="Texto customizado para teste"
          onChange={vi.fn()}
          onClose={vi.fn()}
          onChoose={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('aria-label="Editor da Opção B"');
    expect(html).toContain('Texto customizado para teste');
  });
});
