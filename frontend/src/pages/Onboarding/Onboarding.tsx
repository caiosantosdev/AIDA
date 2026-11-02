import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Typography,
  Box,
  Button,
  TextField,
  Chip,
  CircularProgress,
  Alert,
  Fade,
  Snackbar,
} from '@mui/material';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import CheckCircleOutlineOutlinedIcon from '@mui/icons-material/CheckCircleOutlineOutlined';
import EditIcon from '@mui/icons-material/EditOutlined';
import SaveIcon from '@mui/icons-material/SaveOutlined';
import Sidebar from '../../components/Sidebar';
import { PageContainer, PageMain, ContentContainer, PageTitle } from '../../styles/common.styles';
import {
  OnboardingHeader,
  DescriptionCard,
  QuestionCard,
  QuestionTitle,
  AnswerDisplay,
} from './Onboarding.styles';
import {
  getProjectOnboarding,
  completeProjectOnboarding,
  updateQuestionAnswer,
  updateProject,
} from '../../services/api';
import { useProjectStore } from '../../store/projectStore';
import type { OnboardingSessionDto } from '../../types/api';

const Onboarding: React.FC = () => {
  const { projectId } = useParams<{ projectId: string }>();
  const navigate = useNavigate();
  const projects = useProjectStore((s) => s.projects);
  const setSelectedProjectId = useProjectStore((s) => s.setSelectedProjectId);
  const updateProjectInStore = useProjectStore((s) => s.updateProject);

  const project = projects.find((p) => p.id === projectId);

  const [session, setSession] = useState<OnboardingSessionDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // Description state
  const [projectDescription, setProjectDescription] = useState<string>('');
  const [isEditingDescription, setIsEditingDescription] = useState(false);
  const [savingDescription, setSavingDescription] = useState(false);
  const [descriptionSuccessSnackbar, setDescriptionSuccessSnackbar] = useState(false);

  useEffect(() => {
    if (project?.description !== undefined) {
      setProjectDescription(project.description || '');
    } else if (session?.projectDescription !== undefined) {
      setProjectDescription(session.projectDescription || '');
    }
  }, [project?.description, session?.projectDescription]);

  const handleSaveDescription = async () => {
    if (!projectId || !project) return;
    setSavingDescription(true);
    try {
      const updated = await updateProject(projectId, {
        name: project.name,
        scope: project.scope,
        description: projectDescription.trim() || undefined,
      });
      updateProjectInStore(updated.id, updated.name, updated.scope, updated.description);
      setProjectDescription(updated.description || '');
      setIsEditingDescription(false);
      setDescriptionSuccessSnackbar(true);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Erro ao salvar descrição do projeto.');
    } finally {
      setSavingDescription(false);
    }
  };

  // Wizard state (for uncompleted sessions)
  const [answers, setAnswers] = useState<Record<string, string>>({});
  const [submitting, setSubmitting] = useState(false);

  // Inline editing state (for completed sessions)
  const [editingQuestionId, setEditingQuestionId] = useState<string | null>(null);
  const [editingAnswerText, setEditingAnswerText] = useState('');
  const [savingQuestionId, setSavingQuestionId] = useState<string | null>(null);
  const [savedFeedbackId, setSavedFeedbackId] = useState<string | null>(null);

  useEffect(() => {
    if (!projectId) return;

    let isMounted = true;
    getProjectOnboarding(projectId)
      .then((data) => {
        if (!isMounted) return;
        setSession(data);
        const initialAnswers: Record<string, string> = {};
        data.questions.forEach((q) => {
          if (q.answerText) {
            initialAnswers[q.id] = q.answerText;
          }
        });
        setAnswers(initialAnswers);
      })
      .catch((err: unknown) => {
        if (!isMounted) return;
        setError(err instanceof Error ? err.message : 'Erro ao carregar sessão de onboarding.');
      })
      .finally(() => {
        if (isMounted) {
          setLoading(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [projectId]);

  // Handle wizard submission
  const handleCompleteWizard = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!projectId || !session) return;

    setSubmitting(true);
    setError(null);
    try {
      const payload = session.questions
        .filter((q) => Boolean(answers[q.id]?.trim()))
        .map((q) => ({
          questionId: q.id,
          answerText: answers[q.id].trim(),
        }));

      await completeProjectOnboarding(projectId, payload);
      setSelectedProjectId(projectId);
      navigate('/');
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Erro ao concluir onboarding.');
    } finally {
      setSubmitting(false);
    }
  };

  // Inline edit handlers
  const handleStartInlineEdit = (questionId: string, currentText: string) => {
    setEditingQuestionId(questionId);
    setEditingAnswerText(currentText);
  };

  const handleSaveInlineEdit = async (questionId: string) => {
    if (!session) return;
    const currentQ = session.questions.find((q) => q.id === questionId);
    const newText = editingAnswerText.trim();

    // If unchanged, simply exit edit mode
    if (currentQ && currentQ.answerText === newText) {
      setEditingQuestionId(null);
      return;
    }

    if (!newText) {
      // Don't save empty answer inline
      setEditingQuestionId(null);
      return;
    }

    setSavingQuestionId(questionId);
    try {
      const updated = await updateQuestionAnswer(questionId, newText);
      setSession((prev) => {
        if (!prev) return null;
        return {
          ...prev,
          questions: prev.questions.map((q) => (q.id === questionId ? updated : q)),
        };
      });

      setSavedFeedbackId(questionId);
      setTimeout(() => {
        setSavedFeedbackId((curr) => (curr === questionId ? null : curr));
      }, 2000);
    } catch (err: unknown) {
      console.error('Failed to update question answer inline', err);
    } finally {
      setSavingQuestionId(null);
      setEditingQuestionId(null);
    }
  };

  const handleKeyDownInline = (e: React.KeyboardEvent, questionId: string) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSaveInlineEdit(questionId);
    } else if (e.key === 'Escape') {
      setEditingQuestionId(null);
    }
  };

  return (
    <PageContainer>
      <Sidebar />
      <PageMain>
        <ContentContainer sx={{ maxWidth: 840 }}>
          <OnboardingHeader>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
              <Button
                variant="outlined"
                size="small"
                startIcon={<ArrowBackIcon />}
                onClick={() => navigate('/')}
                sx={{ textTransform: 'none' }}
              >
                Voltar
              </Button>
              <Box>
                <PageTitle variant="h5">
                  Onboarding: {project?.name || 'Projeto'}
                </PageTitle>
                <Typography variant="caption" color="text.secondary">
                  Configure o contexto técnico para direcionar a geração inteligente de tickets.
                </Typography>
              </Box>
            </Box>

            {session && (
              <Chip
                label={session.isCompleted ? 'Concluído' : 'Em Andamento'}
                color={session.isCompleted ? 'success' : 'primary'}
                variant={session.isCompleted ? 'filled' : 'outlined'}
                size="small"
                icon={session.isCompleted ? <CheckCircleOutlineOutlinedIcon /> : undefined}
                data-testid="onboarding-status-chip"
              />
            )}
          </OnboardingHeader>

          {loading ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', py: 8 }}>
              <CircularProgress />
            </Box>
          ) : error && !session ? (
            <Alert severity="error" sx={{ mt: 2 }}>
              {error}
            </Alert>
          ) : session ? (
            <>
              {error && (
                <Alert severity="error" sx={{ mb: 2 }}>
                  {error}
                </Alert>
              )}

              {/* ── Project Description Section ── */}
              <DescriptionCard data-testid="project-description-card">
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 1.5 }}>
                  <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
                    Descrição do Projeto
                  </Typography>
                  {!isEditingDescription ? (
                    <Button
                      size="small"
                      variant="outlined"
                      startIcon={<EditIcon />}
                      onClick={() => setIsEditingDescription(true)}
                      data-testid="edit-description-btn"
                      sx={{ textTransform: 'none' }}
                    >
                      {projectDescription ? 'Editar Descrição' : 'Adicionar Descrição'}
                    </Button>
                  ) : (
                    <Box sx={{ display: 'flex', gap: 1 }}>
                      <Button
                        size="small"
                        color="inherit"
                        disabled={savingDescription}
                        onClick={() => {
                          setProjectDescription(project?.description || session?.projectDescription || '');
                          setIsEditingDescription(false);
                        }}
                        sx={{ textTransform: 'none' }}
                      >
                        Cancelar
                      </Button>
                      <Button
                        size="small"
                        variant="contained"
                        color="primary"
                        disabled={savingDescription}
                        onClick={handleSaveDescription}
                        startIcon={savingDescription ? <CircularProgress size={16} color="inherit" /> : <SaveIcon />}
                        data-testid="save-description-btn"
                        sx={{ textTransform: 'none' }}
                      >
                        {savingDescription ? 'Salvando...' : 'Salvar'}
                      </Button>
                    </Box>
                  )}
                </Box>

                {isEditingDescription ? (
                  <TextField
                    fullWidth
                    multiline
                    rows={4}
                    value={projectDescription}
                    onChange={(e) => setProjectDescription(e.target.value)}
                    placeholder="Descreva o propósito do projeto, visão geral de produto e negócio..."
                    disabled={savingDescription}
                    autoFocus
                    slotProps={{ htmlInput: { 'data-testid': 'onboarding-description-input' } }}
                  />
                ) : projectDescription ? (
                  <Typography
                    variant="body2"
                    color="text.primary"
                    sx={{ whiteSpace: 'pre-wrap', lineHeight: 1.6 }}
                    data-testid="onboarding-description-text"
                  >
                    {projectDescription}
                  </Typography>
                ) : (
                  <Typography
                    variant="body2"
                    color="text.secondary"
                    sx={{ fontStyle: 'italic' }}
                    data-testid="onboarding-description-empty"
                  >
                    Nenhuma descrição informada para este projeto. Clique em &quot;Adicionar Descrição&quot; para orientar a IA com mais precisão sobre o contexto de negócio.
                  </Typography>
                )}
              </DescriptionCard>

              {session.isCompleted ? (
                /* ── Mode 2: Review & Inline Edit ── */
                <Box data-testid="review-mode-container">
                  <Alert severity="info" sx={{ mb: 3 }}>
                    Este projeto já concluiu o onboarding. Dê um <strong>duplo clique</strong> sobre qualquer resposta para editá-la diretamente.
                  </Alert>

                  {session.questions
                    .sort((a, b) => a.order - b.order)
                    .map((q, idx) => {
                      const isEditing = editingQuestionId === q.id;
                      const isSaving = savingQuestionId === q.id;
                      const isSaved = savedFeedbackId === q.id;

                      return (
                        <QuestionCard key={q.id} data-testid={`review-question-card-${q.id}`}>
                          <QuestionTitle>
                            <Chip
                              label={`#${idx + 1} ${q.projectPart}`}
                              size="small"
                              variant="outlined"
                              sx={{ fontSize: '0.75rem', fontWeight: 600 }}
                            />
                            <span>{q.questionText}</span>
                          </QuestionTitle>

                          {isEditing ? (
                            <TextField
                              fullWidth
                              multiline
                              autoFocus
                              value={editingAnswerText}
                              onChange={(e) => setEditingAnswerText(e.target.value)}
                              onBlur={() => handleSaveInlineEdit(q.id)}
                              onKeyDown={(e) => handleKeyDownInline(e, q.id)}
                              data-testid={`inline-input-${q.id}`}
                              slotProps={{
                                htmlInput: {
                                  'data-testid': `inline-html-input-${q.id}`,
                                },
                              }}
                              placeholder="Digite a resposta e pressione Enter ou clique fora para salvar..."
                              helperText="Pressione Enter para salvar, Esc para cancelar"
                              sx={{ mt: 1 }}
                            />
                          ) : (
                            <AnswerDisplay
                              onDoubleClick={() => handleStartInlineEdit(q.id, q.answerText || '')}
                              data-testid={`answer-text-${q.id}`}
                              title="Duplo clique para editar"
                            >
                              <Typography
                                variant="body2"
                                sx={{
                                  color: q.answerText ? 'text.primary' : 'text.secondary',
                                  fontStyle: q.answerText ? 'normal' : 'italic',
                                  flex: 1,
                                }}
                              >
                                {q.answerText || 'Sem resposta (duplo clique para responder)'}
                              </Typography>

                              <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, ml: 1 }}>
                                {isSaving && <CircularProgress size={16} />}
                                {isSaved && (
                                  <Fade in={isSaved}>
                                    <Chip
                                      label="Salvo ✓"
                                      size="small"
                                      color="success"
                                      data-testid="save-feedback"
                                      sx={{ height: 20, fontSize: '0.7rem' }}
                                    />
                                  </Fade>
                                )}
                                {!isSaving && !isSaved && (
                                  <EditIcon
                                    sx={{
                                      fontSize: 16,
                                      color: 'text.disabled',
                                      opacity: 0.6,
                                    }}
                                  />
                                )}
                              </Box>
                            </AnswerDisplay>
                          )}
                        </QuestionCard>
                      );
                    })}
                </Box>
              ) : (
                /* ── Mode 1: Initial Wizard Form ── */
                <form onSubmit={handleCompleteWizard} data-testid="wizard-form">
                  <Alert severity="info" sx={{ mb: 3 }}>
                    Responda às perguntas abaixo para finalizar o onboarding do seu projeto.
                  </Alert>

                  {session.questions
                    .sort((a, b) => a.order - b.order)
                    .map((q, idx) => (
                      <QuestionCard key={q.id}>
                        <QuestionTitle>
                          <Chip
                            label={`#${idx + 1} ${q.projectPart}`}
                            size="small"
                            color="primary"
                            variant="outlined"
                            sx={{ fontSize: '0.75rem', fontWeight: 600 }}
                          />
                          <span>{q.questionText}</span>
                        </QuestionTitle>

                        <TextField
                          fullWidth
                          multiline
                          rows={2}
                          value={answers[q.id] || ''}
                          onChange={(e) =>
                            setAnswers((prev) => ({
                              ...prev,
                              [q.id]: e.target.value,
                            }))
                          }
                          placeholder="Digite aqui os detalhes e padrões técnicos..."
                          disabled={submitting}
                          data-testid={`question-input-${q.id}`}
                          slotProps={{
                            htmlInput: {
                              'data-testid': `question-html-input-${q.id}`,
                            },
                          }}
                        />
                      </QuestionCard>
                    ))}

                  <Box sx={{ display: 'flex', justifyContent: 'flex-end', mt: 3, mb: 4 }}>
                    <Button
                      type="submit"
                      variant="contained"
                      color="primary"
                      size="large"
                      disabled={submitting}
                      data-testid="submit-onboarding-btn"
                      startIcon={submitting ? <CircularProgress size={20} color="inherit" /> : null}
                    >
                      {submitting ? 'Concluindo...' : 'Concluir Onboarding'}
                    </Button>
                  </Box>
                </form>
              )}
            </>
          ) : null}

          <Snackbar
            open={descriptionSuccessSnackbar}
            autoHideDuration={4000}
            onClose={() => setDescriptionSuccessSnackbar(false)}
            anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
          >
            <Alert onClose={() => setDescriptionSuccessSnackbar(false)} severity="success" sx={{ width: '100%' }}>
              Descrição do projeto atualizada com sucesso!
            </Alert>
          </Snackbar>
        </ContentContainer>
      </PageMain>
    </PageContainer>
  );
};

export default Onboarding;
