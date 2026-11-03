import { describe, it, expect, beforeEach, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { theme } from '../theme';
import Sidebar from './Sidebar';
import { useProjectStore } from '../store/projectStore';
import { ensureLocalStorage } from '../test/mockLocalStorage';
import * as api from '../services/api';

ensureLocalStorage();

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

  it('renders empty projects message by default and does not render history section', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Sidebar />
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Nenhum projeto cadastrado.');
    expect(html).not.toContain('Histórico');
    expect(html).not.toContain('Seus tickets gerados aparecerão aqui.');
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

  function renderSidebarElement() {
    let capturedElement: any = null;
    function Wrapper() {
      capturedElement = Sidebar();
      return null;
    }
    renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <Wrapper />
        </ThemeProvider>
      </MemoryRouter>
    );
    return capturedElement;
  }

  function findByTestId(node: any, testId: string): any {
    if (!node || typeof node !== 'object') return null;
    if (node.props?.['data-testid'] === testId) return node;
    const children = (Array.isArray(node.props?.children) ? node.props.children : [node.props?.children]).filter(Boolean);
    for (const child of children) {
      const found = findByTestId(child, testId);
      if (found) return found;
    }
    return null;
  }

  describe('User session and logout', () => {
    it('renders logged-in e-mail from token and "Sair" button when user is authenticated', () => {
      const payload = { sub: 'u1', email: 'avaliador@tcc.edu.br' };
      const base64Payload = btoa(JSON.stringify(payload));
      const jwt = `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.${base64Payload}.sig`;
      localStorage.setItem('accessToken', jwt);

      const html = renderToString(
        <MemoryRouter>
          <ThemeProvider theme={theme}>
            <Sidebar />
          </ThemeProvider>
        </MemoryRouter>
      );

      expect(html).toContain('avaliador@tcc.edu.br');
      expect(html).toContain('data-testid="sidebar-user-email"');
      expect(html).toContain('data-testid="logout-btn"');
      expect(html).toContain('Sair');
    });

    it('does not render user email and "Sair" button when user is not authenticated', () => {
      localStorage.clear();

      const html = renderToString(
        <MemoryRouter>
          <ThemeProvider theme={theme}>
            <Sidebar />
          </ThemeProvider>
        </MemoryRouter>
      );

      expect(html).not.toContain('data-testid="sidebar-user-email"');
      expect(html).not.toContain('data-testid="logout-btn"');
    });

    it('calls logout when the logout button is clicked', async () => {
      const warnSpy = vi.spyOn(console, 'warn').mockImplementation(() => {});
      const payload = { sub: 'u1', email: 'avaliador@tcc.edu.br' };
      const base64Payload = btoa(JSON.stringify(payload));
      const jwt = `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.${base64Payload}.sig`;
      localStorage.setItem('accessToken', jwt);

      const logoutSpy = vi.spyOn(api, 'logout').mockResolvedValue();

      const element = renderSidebarElement();
      const logoutBtn = findByTestId(element, 'logout-btn');
      expect(logoutBtn).not.toBeNull();
      await logoutBtn.props.onClick();

      expect(logoutSpy).toHaveBeenCalledTimes(1);
      warnSpy.mockRestore();
    });
  });
});
