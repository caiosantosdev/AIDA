import { describe, it, expect, beforeEach } from 'vitest';
import { useProjectStore } from './projectStore';
import type { ProjectDto } from '../types/api';

describe('projectStore', () => {
  beforeEach(() => {
    useProjectStore.setState({
      projects: [],
      selectedProjectId: null,
    });
  });

  it('initializes with empty projects and null selectedProjectId', () => {
    const state = useProjectStore.getState();
    expect(state.projects).toEqual([]);
    expect(state.selectedProjectId).toBeNull();
    expect(state.getSelectedProject()).toBeUndefined();
  });

  it('sets projects and retrieves selected project correctly', () => {
    const mockProjects: ProjectDto[] = [
      {
        id: 'proj-1',
        name: 'Projeto Alfa',
        scope: 2,
        chats: [
          {
            id: 'chat-1',
            name: 'Chat 1', 
            updatedAt: '2026-09-29T10:00:00Z',

          },
        ],
      },
      {
        id: 'proj-2',
        name: 'Projeto Beta',
        scope: 1,
        chats: [],
      },
    ];

    useProjectStore.getState().setProjects(mockProjects);
    expect(useProjectStore.getState().projects).toHaveLength(2);

    useProjectStore.getState().setSelectedProjectId('proj-1');
    expect(useProjectStore.getState().selectedProjectId).toBe('proj-1');

    const selected = useProjectStore.getState().getSelectedProject();
    expect(selected?.name).toBe('Projeto Alfa');
    expect(selected?.scope).toBe(2);
  });

  it('prepends a new project via addProject', () => {
    const p1: ProjectDto = { id: '1', name: 'Primeiro', scope: 4, chats: [] };
    const p2: ProjectDto = { id: '2', name: 'Segundo', scope: 2, chats: [] };

    useProjectStore.getState().setProjects([p1]);
    useProjectStore.getState().addProject(p2);

    const projects = useProjectStore.getState().projects;
    expect(projects).toHaveLength(2);
    expect(projects[0].id).toBe('2');
    expect(projects[1].id).toBe('1');
  });

  it('updates project fields via updateProject', () => {
    const p1: ProjectDto = { id: '1', name: 'Original', scope: 1, chats: [] };
    useProjectStore.getState().setProjects([p1]);

    useProjectStore.getState().updateProject('1', 'Modificado', 2);

    const updated = useProjectStore.getState().projects[0];
    expect(updated.name).toBe('Modificado');
    expect(updated.scope).toBe(2);
  });

  it('updates project description via updateProject', () => {
    const p1: ProjectDto = { id: '1', name: 'Original', scope: 1, description: 'Inicial', chats: [] };
    useProjectStore.getState().setProjects([p1]);

    useProjectStore.getState().updateProject('1', 'Original', 1, 'Nova Descrição');

    const updated = useProjectStore.getState().projects[0];
    expect(updated.description).toBe('Nova Descrição');
  });

  it('removes project and resets selectedProjectId if active via removeProject', () => {
    const p1: ProjectDto = { id: '1', name: 'Projeto 1', scope: 1, chats: [] };
    const p2: ProjectDto = { id: '2', name: 'Projeto 2', scope: 2, chats: [] };
    useProjectStore.getState().setProjects([p1, p2]);
    useProjectStore.getState().setSelectedProjectId('1');

    useProjectStore.getState().removeProject('1');

    expect(useProjectStore.getState().projects).toHaveLength(1);
    expect(useProjectStore.getState().projects[0].id).toBe('2');
    expect(useProjectStore.getState().selectedProjectId).toBeNull();
  });
});

