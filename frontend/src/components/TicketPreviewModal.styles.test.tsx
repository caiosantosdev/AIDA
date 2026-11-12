import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  ModalHeader,
  ReadOnlyPreviewPane,
  ModalTitle,
  MarkdownContent,
} from './TicketPreviewModal.styles';

describe('TicketPreviewModal.styles', () => {
  it('renders ModalHeader correctly', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ModalHeader>Header Content</ModalHeader>
      </ThemeProvider>
    );

    expect(html).toContain('Header Content');
  });

  it('renders ReadOnlyPreviewPane correctly', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ReadOnlyPreviewPane>Preview Content</ReadOnlyPreviewPane>
      </ThemeProvider>
    );

    expect(html).toContain('Preview Content');
  });

  it('renders ModalTitle with typography theme styles', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ModalTitle>Preview — Ticket 1</ModalTitle>
      </ThemeProvider>
    );

    expect(html).toContain('Preview — Ticket 1');
  });

  it('renders MarkdownContent styling wrappers', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <MarkdownContent>
          <h1>Título Markdown</h1>
          <p>Parágrafo formatado</p>
        </MarkdownContent>
      </ThemeProvider>
    );

    expect(html).toContain('Título Markdown');
    expect(html).toContain('Parágrafo formatado');
  });
});
