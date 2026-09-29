import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../theme';
import Sidebar from './Sidebar';

describe('Sidebar Component', () => {
  it('renders Projetos section header and rounded + button', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Projetos');
    expect(html).toContain('data-testid="add-project-btn"');
    expect(html).toContain('title="Criar Novo Projeto"');
  });

  it('renders empty projects message by default', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Nenhum projeto cadastrado.');
    expect(html).toContain('Recuperação de Contexto');
    expect(html).toContain('Histórico');
  });
});
