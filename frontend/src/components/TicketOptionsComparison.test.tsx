import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import TicketOptionsComparison from './TicketOptionsComparison';
import { optionLetter } from '../utils/optionLetter';

const render = (tickets: string[]) =>
  renderToString(
    <ThemeProvider theme={theme}>
      <TicketOptionsComparison tickets={tickets} onChoose={() => {}} />
    </ThemeProvider>
  );

describe('TicketOptionsComparison', () => {
  it('maps indexes to letters', () => {
    expect(optionLetter(0)).toBe('A');
    expect(optionLetter(1)).toBe('B');
    expect(optionLetter(3)).toBe('D');
  });

  it('renders two options side by side labelled A and B, not numbered', () => {
    const html = render(['Conteúdo um', 'Conteúdo dois']);

    expect(html).toContain('Conteúdo um');
    expect(html).toContain('Conteúdo dois');
    expect(html).toContain('Escolher Opção A');
    expect(html).toContain('Escolher Opção B');
    expect(html).toContain('ticket-opcao-a.md');
    expect(html).toContain('ticket-opcao-b.md');
    expect(html).not.toContain('Opção 1');
    expect(html).not.toContain('Opção 2');
    expect(html).not.toContain('Opção anterior');
  });

  it('keeps lettering sequential when more than two options exist', () => {
    const html = render(['a', 'b', 'c', 'd']);

    expect(html).toContain('Escolher Opção C');
    expect(html).toContain('Escolher Opção D');
  });

  it('disables choose button when option text is empty or only whitespace', () => {
    const html = render(['', '   ']);
    expect(html).toContain('disabled');
  });

  it('renders a preview button on the left of each choose button', () => {
    const html = render(['Opção A conteúdo', 'Opção B conteúdo']);

    expect(html).toContain('Preview');
    // Verify Preview button appears before Escolher Opção A in DOM string
    const previewIndexA = html.indexOf('Preview');
    const chooseIndexA = html.indexOf('Escolher Opção A');
    expect(previewIndexA).toBeGreaterThan(-1);
    expect(chooseIndexA).toBeGreaterThan(-1);
    expect(previewIndexA).toBeLessThan(chooseIndexA);
  });
});
