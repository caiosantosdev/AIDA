import { create } from 'zustand';
import type { ProjectDto } from '../types/api';

interface ProjectStore {
  projects: ProjectDto[];
  selectedProjectId: string | null;
  setSelectedProjectId: (id: string | null) => void;
  setProjects: (projects: ProjectDto[]) => void;
  addProject: (project: ProjectDto) => void;
  updateProject: (id: string, name: string, scope: number, description?: string | null) => void;
  removeProject: (id: string) => void;
  getSelectedProject: () => ProjectDto | undefined;
}

export const useProjectStore = create<ProjectStore>((set, get) => ({
  projects: [],
  selectedProjectId: null,

  setSelectedProjectId: (id) => set({ selectedProjectId: id }),

  setProjects: (projects) => set({ projects }),

  addProject: (project) =>
    set((state) => ({ projects: [project, ...state.projects] })),

  updateProject: (id, name, scope, description) =>
    set((state) => ({
      projects: state.projects.map((p) =>
        p.id === id ? { ...p, name, scope, ...(description !== undefined ? { description } : {}) } : p
      ),
    })),

  removeProject: (id) =>
    set((state) => ({
      projects: state.projects.filter((p) => p.id !== id),
      selectedProjectId: state.selectedProjectId === id ? null : state.selectedProjectId,
    })),

  getSelectedProject: () => {
    const { projects, selectedProjectId } = get();
    return projects.find((p) => p.id === selectedProjectId);
  },
}));
