import { describe, it, expect, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../theme';
import Sidebar from './Sidebar';
import { useProjectStore } from '../store/projectStore';

describe('Sidebar Component', () => {
  beforeEach(() => {
    useProjectStore.getState().setProjects([]);
    useProjectStore.getState().setSelectedProjectId(null);
  });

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
    expect(html).toContain('Histórico');
  });

  it('renders system title AIDA with increased font size (h4) and does not render Recuperação de Contexto', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('AIDA');
    expect(html).toContain('MuiTypography-h4');
    expect(html).not.toContain('Recuperação de Contexto');
  });

  it('renders footer with "Made By @caiosantosdev" and not "TCC Project"', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Made By @caiosantosdev');
    expect(html).not.toContain('TCC Project');
  });

  it('renders chat date in Brazilian format (dd/mm/aaaa) for expanded projects', () => {
    const mockProj = [
      {
        id: 'proj-1',
        name: 'Projeto Teste',
        scope: 1,
        chats: [
          {
            id: 'chat-1',
            name: 'Chat Arquitetura',
            updatedAt: '2026-05-09T14:30:00.000Z',
          },
        ],
      },
    ];

    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar projects={mockProj} initialExpandedProjects={{ 'proj-1': true }} />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Chat Arquitetura');
    expect(html).toContain('09/05/2026');
  });
});
