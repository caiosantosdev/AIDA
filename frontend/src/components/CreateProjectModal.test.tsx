import { describe, it, expect, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import CreateProjectModal from './CreateProjectModal';

describe('CreateProjectModal Component', () => {
  it('renders modal with title and fields when open is true', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <CreateProjectModal
          open={true}
          onClose={vi.fn()}
          onSuccess={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Criar Novo Projeto');
    expect(html).toContain('Nome do Projeto');
    expect(html).toContain('Descrição do Projeto');
    expect(html).toContain('Escopo Técnico');
    expect(html).toContain('Cancelar');
    expect(html).toContain('Criar Projeto');
  });

  it('does not render modal contents when open is false', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <CreateProjectModal
          open={false}
          onClose={vi.fn()}
          onSuccess={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('Criar Novo Projeto');
  });
});

