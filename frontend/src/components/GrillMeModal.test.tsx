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

  it('renders questions in order with text and suggestion, without reason', () => {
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
    expect(html).toContain('Sugestão: Usuário administrador.');
    expect(html).not.toContain('Motivo:');
    expect(html).toContain('2. Existe regra de expiração de dados?');
  });

  it('renders "Usar sugestão" button with primary color only when suggestedAnswer is present', () => {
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
    expect(html).toContain('MuiButton-colorPrimary');
    expect(html).not.toContain('MuiButton-colorSecondary');
    expect(html).not.toContain('data-testid="use-suggestion-q2"');
    expect(html).toContain('Usar sugestão');
  });

  it('shows how many unanswered questions will be discarded and renders Continuar in round 1 and Concluir in round 2', () => {
    const htmlRound1 = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          currentRound={1}
          maxRounds={2}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(htmlRound1).toContain('2 perguntas não respondidas serão descartadas');
    expect(htmlRound1).toContain('Rodada 1 de 2');
    expect(htmlRound1).toContain('Continuar');
    expect(htmlRound1).toContain('Cancelar');

    const htmlRound2 = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          currentRound={2}
          maxRounds={2}
          onClose={vi.fn()}
          onConclude={vi.fn()}
        />
      </ThemeProvider>
    );

    expect(htmlRound2).toContain('Rodada 2 de 2');
    expect(htmlRound2).toContain('Concluir');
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

  it('renders 502 AI failure message with "Tentar novamente" button', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
          error="Falha na comunicação com o serviço de IA."
        />
      </ThemeProvider>
    );

    expect(html).toContain('Falha na comunicação com o serviço de IA.');
    expect(html).toContain('data-testid="modal-retry-btn"');
    expect(html).toContain('Tentar novamente');
  });

  it('renders 409 conflict message with "Tentar novamente" button', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <GrillMeModal
          open={true}
          questions={mockQuestions}
          onClose={vi.fn()}
          onConclude={vi.fn()}
          error="Este chat já teve os tickets gerados."
        />
      </ThemeProvider>
    );

    expect(html).toContain('Este chat já teve os tickets gerados.');
    expect(html).toContain('data-testid="modal-retry-btn"');
    expect(html).toContain('Tentar novamente');
  });
});

