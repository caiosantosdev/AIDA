import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  SplitViewContainer,
  EditorPane,
  PreviewPane,
  ModalEditorInput,
  ModalTitle,
  MarkdownContent,
} from './TicketOptionPreviewModal.styles';

describe('TicketOptionPreviewModal.styles', () => {
  it('renders SplitViewContainer, EditorPane and PreviewPane correctly', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <SplitViewContainer>
          <EditorPane>Editor Content</EditorPane>
          <PreviewPane>Preview Content</PreviewPane>
        </SplitViewContainer>
      </ThemeProvider>
    );

    expect(html).toContain('Editor Content');
    expect(html).toContain('Preview Content');
  });

  it('renders ModalTitle with typography theme styles', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ModalTitle>Preview — Opção A</ModalTitle>
      </ThemeProvider>
    );

    expect(html).toContain('Preview — Opção A');
  });

  it('renders ModalEditorInput with value', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ModalEditorInput value="Texto no editor" multiline />
      </ThemeProvider>
    );

    expect(html).toContain('Texto no editor');
  });

  it('renders MarkdownContent styling wrappers', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <MarkdownContent>
          <h1>Título Markdown</h1>
          <p>Parágrafo formatado</p>
          <blockquote>Citação em destaque</blockquote>
          <pre><code>const a = 1;</code></pre>
          <table>
            <thead>
              <tr><th>Coluna</th></tr>
            </thead>
            <tbody>
              <tr><td>Dado</td></tr>
            </tbody>
          </table>
        </MarkdownContent>
      </ThemeProvider>
    );

    expect(html).toContain('Título Markdown');
    expect(html).toContain('Parágrafo formatado');
    expect(html).toContain('Citação em destaque');
    expect(html).toContain('const a = 1;');
    expect(html).toContain('Coluna');
    expect(html).toContain('Dado');
  });
});
