import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  ResultHeader,
  HeaderActions,
  TicketListContainer,
  TicketPaper,
  FileBar,
  FileBarLeft,
  FileBarActions,
  FileNameTypography,
  MarkdownPre,
  TicketActionFooter,
  WindowDot,
} from './TicketResult.styles';

describe('TicketResult.styles', () => {
  it('deve renderizar WindowDot com variantes close, minimize e maximize', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <WindowDot variant="close" data-testid="dot-close" />
        <WindowDot variant="minimize" data-testid="dot-min" />
        <WindowDot variant="maximize" data-testid="dot-max" />
      </ThemeProvider>
    );
    expect(html).toContain('data-testid="dot-close"');
    expect(html).toContain('data-testid="dot-min"');
    expect(html).toContain('data-testid="dot-max"');
  });

  it('deve renderizar ResultHeader e HeaderActions', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ResultHeader>
          <HeaderActions>Botões</HeaderActions>
        </ResultHeader>
      </ThemeProvider>
    );
    expect(html).toContain('Botões');
  });

  it('deve renderizar FileBar, FileBarLeft, FileBarActions e FileNameTypography', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <FileBar>
          <FileBarLeft>
            <FileNameTypography>ticket-1.md</FileNameTypography>
          </FileBarLeft>
          <FileBarActions>
            <button>Preview</button>
          </FileBarActions>
        </FileBar>
      </ThemeProvider>
    );
    expect(html).toContain('ticket-1.md');
    expect(html).toContain('Preview');
  });

  it('deve renderizar MarkdownPre como tag semântica <pre>', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <MarkdownPre># Ticket Title</MarkdownPre>
      </ThemeProvider>
    );
    expect(html).toContain('<pre');
    expect(html).toContain('# Ticket Title');
  });

  it('deve renderizar TicketPaper, TicketListContainer e TicketActionFooter', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <TicketListContainer>
          <TicketPaper>
            <TicketActionFooter>Ações</TicketActionFooter>
          </TicketPaper>
        </TicketListContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Ações');
  });
});
