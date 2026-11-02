import { describe, it, expect, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import EditProjectModal from './EditProjectModal';
import DeleteProjectDialog from './DeleteProjectDialog';
import type { ProjectDto } from '../types/api';

const mockProject: ProjectDto = {
  id: 'proj-123',
  name: 'Projeto Teste',
  description: 'Minha descrição de teste',
  scope: 2,
  chats: [],
  createdAt: '2026-09-29T10:00:00Z',
  updatedAt: '2026-09-29T10:00:00Z',
};

describe('EditProjectModal Component', () => {
  it('renders modal with title and pre-filled fields when open', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <EditProjectModal
          open={true}
          project={mockProject}
          onClose={vi.fn()}
          onSuccess={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Editar Projeto');
    expect(html).toContain('Nome do Projeto');
    expect(html).toContain('Descrição do Projeto');
    expect(html).toContain('Minha descrição de teste');
    expect(html).toContain('Escopo Técnico');
    expect(html).toContain('Projeto Teste');
    expect(html).toContain('Salvar Alterações');
    expect(html).toContain('data-testid="submit-edit-project-btn"');
  });

  it('does not render content when open is false', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <EditProjectModal
          open={false}
          project={mockProject}
          onClose={vi.fn()}
          onSuccess={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('Editar Projeto');
  });

  it('does not render content when project is null', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <EditProjectModal
          open={true}
          project={null}
          onClose={vi.fn()}
          onSuccess={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toBe('');
  });
});

describe('DeleteProjectDialog Component', () => {
  it('renders confirmation text with project name when open', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <DeleteProjectDialog
          open={true}
          project={mockProject}
          onClose={vi.fn()}
          onConfirm={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Excluir Projeto');
    expect(html).toContain('Projeto Teste');
    expect(html).toContain('Esta ação é irreversível');
    expect(html).toContain('data-testid="confirm-delete-project-btn"');
  });

  it('does not render when project is null', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <DeleteProjectDialog
          open={true}
          project={null}
          onClose={vi.fn()}
          onConfirm={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toBe('');
  });
});
