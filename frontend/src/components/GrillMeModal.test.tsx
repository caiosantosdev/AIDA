import { describe, it, expect, vi } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import GrillMeModal from './GrillMeModal';
import type { ChatGrillMeQuestionDto } from '../types/api';

describe('GrillMeModal Component', () => {
  const mockQuestions: ChatGrillMeQuestionDto[] = [
    {
      id: 'q1',
      order: 1,
      text: 'Qual o perfil de usuário afetado?',
      reason: 'Definir permissões de acesso e autorização.',
      suggestedAnswer: 'Usuário administrador.',
      answer: null,
    },
    {
      id: 'q2',
      order: 2,
      text: 'Existe regra de expiração de dados?',
      reason: 'Evitar acúmulo desnecessário no banco.',
      suggestedAnswer: null,
      answer: null,
    },
  ];

  it('renders questions in order with text and reason', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Refinamento da Demanda (Grill Me)');
    expect(html).toContain('1. Qual o perfil de usuário afetado?');
    expect(html).toContain('Motivo: Definir permissões de acesso e autorização.');
    expect(html).toContain('2. Existe regra de expiração de dados?');
    expect(html).toContain('Motivo: Evitar acúmulo desnecessário no banco.');
  });

  it('renders "Usar sugestão" button only when suggestedAnswer is present', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('data-testid="use-suggestion-q1"');
    expect(html).not.toContain('data-testid="use-suggestion-q2"');
    expect(html).toContain('Usar sugestão');
  });

  it('shows how many unanswered questions will be discarded and keeps Concluir enabled', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).toContain('2 perguntas não respondidas serão descartadas');
    expect(html).toContain('Concluir');
    expect(html).toContain('Cancelar');
  });

  it('does not render modal content when open is false', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={false}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(html).not.toContain('Refinamento da Demanda (Grill Me)');
  });

  it('renders error message and validation error list when provided', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
          error="Erro ao concluir Grill Me"
          errors={['A resposta não pode exceder 4000 caracteres', 'Pergunta inválida']}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Erro ao concluir Grill Me');
    expect(html).toContain('A resposta não pode exceder 4000 caracteres');
    expect(html).toContain('Pergunta inválida');
  });

  it('renders loading state when loading is true', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
          loading={true}
        />
      </ThemeProvider>
    );

    expect(html).toContain('Concluindo...');
  });
});

