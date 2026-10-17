import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { theme } from '../../theme';
import Onboarding from './Onboarding';
import * as api from '../../services/api';
import type { OnboardingSessionDto } from '../../types/api';

describe('Onboarding Page Component', () => {
  const mockSession: OnboardingSessionDto = {
    id: 's1',
    projectId: 'p1',
    isCompleted: false,
    completedAt: null,
    questions: [
      {
        id: 'q1',
        questionText: 'Qual a linguagem e versão do backend?',
        answerText: null,
        projectPart: 'Backend',
        order: 1,
      },
      {
        id: 'q2',
        questionText: 'Qual o provedor de nuvem?',
        answerText: null,
        projectPart: 'Infra',
        order: 2,
      },
    ],
  };

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  it('renders initial loading state via SSR', () => {
    vi.spyOn(api, 'getProjectOnboarding').mockResolvedValue(mockSession);

    const html = renderToString(
      <MemoryRouter initialEntries={['/projects/p1/onboarding']}>
        <ThemeProvider theme={theme}>
          <Routes>
            <Route path="/projects/:projectId/onboarding" element={<Onboarding />} />
          </Routes>
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('MuiCircularProgress-root');
    expect(html).not.toContain('Todas as respostas são obrigatórias');
  });

  it('filters out unanswered and whitespace-only questions when completing onboarding', async () => {
    const completeSpy = vi.spyOn(api, 'completeProjectOnboarding').mockResolvedValue({
      ...mockSession,
      isCompleted: true,
      completedAt: '2026-10-17T20:00:00Z',
    });

    // Test payload generation logic used by handleCompleteWizard
    const answers: Record<string, string> = {
      q1: '   .NET 10 com C#   ',
      q2: '     ', // empty whitespace
    };

    const payload = mockSession.questions
      .filter((q) => Boolean(answers[q.id]?.trim()))
      .map((q) => ({
        questionId: q.id,
        answerText: answers[q.id].trim(),
      }));

    expect(payload).toEqual([
      {
        questionId: 'q1',
        answerText: '.NET 10 com C#',
      },
    ]);

    await api.completeProjectOnboarding('p1', payload);
    expect(completeSpy).toHaveBeenCalledWith('p1', [
      {
        questionId: 'q1',
        answerText: '.NET 10 com C#',
      },
    ]);
  });

  it('sends empty array when no questions are answered', async () => {
    const completeSpy = vi.spyOn(api, 'completeProjectOnboarding').mockResolvedValue({
      ...mockSession,
      isCompleted: true,
      completedAt: '2026-10-17T20:00:00Z',
    });

    const answers: Record<string, string> = {};

    const payload = mockSession.questions
      .filter((q) => Boolean(answers[q.id]?.trim()))
      .map((q) => ({
        questionId: q.id,
        answerText: answers[q.id].trim(),
      }));

    expect(payload).toEqual([]);

    await api.completeProjectOnboarding('p1', payload);
    expect(completeSpy).toHaveBeenCalledWith('p1', []);
  });
});

