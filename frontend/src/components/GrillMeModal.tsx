import React, { useState, useEffect } from 'react';
import {
  Dialog,
  DialogTitle,
  TextField,
  Button,
  CircularProgress,
  Box,
  Alert,
  Chip,
} from '@mui/material';
import type { ChatGrillMeQuestionDto, ConcludeGrillMeAnswerInput } from '../types/api';
import {
  ModalContentContainer,
  QuestionItemBox,
  QuestionTitle,
  QuestionSuggestion,
  SuggestionBox,
  ModalFooter,
  DiscardCaption,
  ActionButtonGroup,
} from './GrillMeModal.styles';

export interface GrillMeModalProps {
  open: boolean;
  questions: ChatGrillMeQuestionDto[];
  onClose: () => void;
  onConclude: (answers: ConcludeGrillMeAnswerInput[]) => Promise<void>;
  currentRound?: number;
  maxRounds?: number;
  loading?: boolean;
  error?: string | null;
  errors?: string[];
  onRetry?: () => void;
}

const GrillMeModal: React.FC<GrillMeModalProps> = ({
  open,
  questions,
  onClose,
  onConclude,
  currentRound = 1,
  maxRounds = 2,
  loading = false,
  error = null,
  errors = [],
  onRetry,
}) => {
  const [answers, setAnswers] = useState<Record<string, string>>({});

  useEffect(() => {
    setAnswers({});
  }, [questions]);

  const sortedQuestions = [...questions].sort((a, b) => a.order - b.order);

  const handleAnswerChange = (questionId: string, val: string) => {
    setAnswers((prev) => ({
      ...prev,
      [questionId]: val,
    }));
  };

  const handleUseSuggestion = (questionId: string, suggestedAnswer: string) => {
    setAnswers((prev) => ({
      ...prev,
      [questionId]: suggestedAnswer,
    }));
  };

  const unansweredCount = sortedQuestions.filter(
    (q) => !answers[q.id]?.trim()
  ).length;

  const captionText =
    unansweredCount === 1
      ? '1 pergunta não respondida será descartada'
      : `${unansweredCount} perguntas não respondidas serão descartadas`;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (loading) return;

    const nonBlankAnswers: ConcludeGrillMeAnswerInput[] = sortedQuestions
      .filter((q) => Boolean(answers[q.id]?.trim()))
      .map((q) => ({
        questionId: q.id,
        answer: answers[q.id].trim(),
      }));

    await onConclude(nonBlankAnswers);
  };

  const handleRetry = () => {
    if (loading) return;
    if (onRetry) {
      onRetry();
      return;
    }
    const nonBlankAnswers: ConcludeGrillMeAnswerInput[] = sortedQuestions
      .filter((q) => Boolean(answers[q.id]?.trim()))
      .map((q) => ({
        questionId: q.id,
        answer: answers[q.id].trim(),
      }));

    onConclude(nonBlankAnswers);
  };

  return (
    <Dialog
      open={open}
      onClose={loading ? undefined : onClose}
      maxWidth="md"
      fullWidth
      disablePortal
      data-testid="grill-me-modal"
    >
      <form onSubmit={handleSubmit} data-testid="grill-me-form">
        <DialogTitle sx={{ fontWeight: 600, pb: 1, display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
          <span>Refinamento da Demanda (Grill Me)</span>
          <Chip
            label={`Rodada ${currentRound} de ${maxRounds}`}
            size="small"
            color="primary"
            variant="outlined"
            data-testid="grill-me-round-chip"
          />
        </DialogTitle>

        <DiscardCaption variant="caption" data-testid="unanswered-caption" sx={{ marginLeft: 3}}>
          {captionText}
        </DiscardCaption>

        <ModalContentContainer dividers>
          {(error || (errors && errors.length > 0)) && (
            <Alert
              severity="error"
              sx={{ mb: 2 }}
              action={
                error && (!errors || errors.length === 0) ? (
                  <Button
                    color="inherit"
                    size="small"
                    onClick={handleRetry}
                    disabled={loading}
                    data-testid="modal-retry-btn"
                  >
                    Tentar novamente
                  </Button>
                ) : undefined
              }
            >
              {error && (
                <Box
                  sx={{
                    fontWeight: errors && errors.length > 0 ? 600 : 'normal',
                    mb: errors && errors.length > 0 ? 0.5 : 0,
                  }}
                >
                  {error}
                </Box>
              )}

              {errors && errors.length > 0 && (
                <Box component="ul" sx={{ pl: 2, m: 0 }}>
                  {errors.map((msg, idx) => (
                    <li key={idx}>{msg}</li>
                  ))}
                </Box>
              )}
            </Alert>
          )}

          {sortedQuestions.map((q) => {
            const hasSuggestion = Boolean(q.suggestedAnswer && q.suggestedAnswer.trim().length > 0);
            const currentAnswer = answers[q.id] || '';

            return (
              <QuestionItemBox key={q.id} data-testid={`question-item-${q.id}`}>
                <QuestionTitle variant="subtitle2">
                  {`${q.order}. ${q.text}`}
                </QuestionTitle>

                {hasSuggestion && (
                  <QuestionSuggestion variant="caption" data-testid={`question-suggestion-${q.id}`}>
                    {`Sugestão: ${q.suggestedAnswer}`}
                  </QuestionSuggestion>
                )}

                <TextField
                  multiline
                  minRows={2}
                  maxRows={6}
                  placeholder="Sua resposta (opcional)..."
                  value={currentAnswer}
                  onChange={(e) => handleAnswerChange(q.id, e.target.value)}
                  disabled={loading}
                  fullWidth
                  slotProps={{
                    htmlInput: {
                      'data-testid': `question-answer-${q.id}`,
                    },
                  }}
                />

                {hasSuggestion && (
                  <SuggestionBox>
                    <Button
                      size="small"
                      variant="outlined"
                      color="primary"
                      onClick={() => handleUseSuggestion(q.id, q.suggestedAnswer!)}
                      disabled={loading}
                      data-testid={`use-suggestion-${q.id}`}
                      sx={{ textTransform: 'none', fontSize: '0.75rem' }}
                    >
                      Usar sugestão
                    </Button>
                  </SuggestionBox>
                )}
              </QuestionItemBox>
            );
          })}
        </ModalContentContainer>

        <ModalFooter>
          <ActionButtonGroup sx={{ marginLeft: 'auto'}}>
            <Button
              onClick={onClose}
              disabled={loading}
              color="inherit"
              data-testid="cancel-grill-me-btn"
            >
              Cancelar
            </Button>
            <Button
              type="submit"
              variant="contained"
              color="primary"
              disabled={loading}
              startIcon={loading ? <CircularProgress size={18} color="inherit" /> : null}
              data-testid="conclude-grill-me-btn"
            >
              {loading
                ? (currentRound === 1 ? 'Avançando...' : 'Concluindo...')
                : (currentRound === 1 ? 'Continuar' : 'Concluir')}
            </Button>
          </ActionButtonGroup>
        </ModalFooter>
      </form>
    </Dialog>
  );
};

export default GrillMeModal;
