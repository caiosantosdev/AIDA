import { useEffect, useState, useCallback } from 'react';
import { useNavigate, useLocation, useSearchParams } from 'react-router-dom';
import { Alert, CircularProgress, Typography, Button } from '@mui/material';
import Sidebar from '../../components/Sidebar';
import TicketOptionsComparison from '../../components/TicketOptionsComparison';
import GrillMeModal from '../../components/GrillMeModal';
import {
  confirmFinalTicket,
  chooseTicketDrafts,
} from '../../services/api';
import { useCardStore } from '../../store/cardStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';
import { useGrillMeFlow } from '../../hooks/useGrillMeFlow';
import { parseTicketMarkdown } from '../../utils/ticketMarkdown';
import type { TicketDraftDto, ChosenTicketDraftInput } from '../../types/api';
import {
  PageContainer,
  PageMain,
  ContentContainer,
  PageTitle,
} from '../../styles/common.styles';
import {
  HeaderRow,
  CounterBox,
  CounterChip,
  ChooseHighlight,
  ProgressBarContainer,
  ProgressSegment,
  LoadingContainer,
} from './TicketOptions.styles';

const TicketOptions = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const [searchParams] = useSearchParams();

  const chatId = searchParams.get('chatId') || (location.state as { chatId?: string } | null)?.chatId;

  // Store legacy state fallback
  const ticketSets = useCardStore((s) => s.ticketSets);
  const setFinalTickets = useCardStore((s) => s.setFinalTickets);
  const rawInput = useCardStore((s) => s.rawInput);
  const saveSession = useTicketHistoryStore((s) => s.saveSession);

  const onNavigate = useCallback((path: string, opts?: { replace?: boolean }) => {
    navigate(path, opts);
  }, [navigate]);

  const {
    chatData,
    grillMeData,
    loading: loadingChat,
    concluding,
    modalOpen: grillMeModalOpen,
    error: grillMeError,
    modalError,
    modalValidationErrors,
    handleConclude: handleConcludeGrillMe,
    handleRetryAutoConclude,
    closeModal: handleCloseGrillMeModal,
  } = useGrillMeFlow({ chatId, onNavigate });

  const [chosenDrafts, setChosenDrafts] = useState<ChosenTicketDraftInput[]>([]);

  // Step counter
  const [currentStep, setCurrentStep] = useState(0);
  const [legacySelections, setLegacySelections] = useState<string[]>([]);
  const [confirming, setConfirming] = useState(false);
  const [confirmError, setConfirmError] = useState<string | null>(null);

  useEffect(() => {
    if (!chatId && ticketSets.length === 0) {
      navigate('/');
    }
  }, [chatId, ticketSets.length, navigate]);

  const error = grillMeError || confirmError;

  if (loadingChat) {
    return (
      <PageContainer>
        <Sidebar />
        <PageMain>
          <ContentContainer>
            <LoadingContainer>
              <CircularProgress />
            </LoadingContainer>
          </ContentContainer>
        </PageMain>
      </PageContainer>
    );
  }

  // Calculate grouped steps if chatData exists
  let totalSteps: number;
  let currentOptions: string[] = [];
  let currentDraftGroup: TicketDraftDto[] = [];

  if (chatData) {
    // Group drafts by ticketNumber
    const groupedMap = new Map<number, TicketDraftDto[]>();
    chatData.drafts.forEach((d) => {
      const list = groupedMap.get(d.ticketNumber) || [];
      list.push(d);
      groupedMap.set(d.ticketNumber, list);
    });

    const sortedTicketNumbers = Array.from(groupedMap.keys()).sort((a, b) => a - b);
    totalSteps = sortedTicketNumbers.length;

    if (totalSteps > 0 && currentStep < totalSteps) {
      const ticketNum = sortedTicketNumbers[currentStep];
      currentDraftGroup = groupedMap.get(ticketNum) || [];
      currentOptions = currentDraftGroup.map((d) => `${d.title}\n\n${d.content}`);
    }
  } else {
    // Legacy fallback
    totalSteps = ticketSets.length;
    currentOptions = ticketSets[currentStep]?.options ?? [];
  }

  const isLastStep = currentStep === totalSteps - 1;

  const handleChoose = async (markdown: string, selectedIndex: number) => {
    if (chatData) {
      const selectedDraft = currentDraftGroup[selectedIndex];
      if (!selectedDraft) return;

      const { title, content } = parseTicketMarkdown(markdown);
      const chosenItem: ChosenTicketDraftInput = {
        draftId: selectedDraft.id,
        title,
        content,
      };
      const newChosenDrafts = [...chosenDrafts, chosenItem];

      if (!isLastStep) {
        setChosenDrafts(newChosenDrafts);
        setCurrentStep((prev) => prev + 1);
        return;
      }

      setConfirming(true);
      setConfirmError(null);
      try {
        await chooseTicketDrafts(chatData.chatId, newChosenDrafts);
        navigate(`/ticket-result?chatId=${chatData.chatId}`);
      } catch (err: unknown) {
        setConfirmError(err instanceof Error ? err.message : 'Erro ao confirmar escolhas de ticket.');
        setConfirming(false);
      }
    } else {
      // Legacy flow
      const newSelections = [...legacySelections, markdown];

      if (!isLastStep) {
        setLegacySelections(newSelections);
        setCurrentStep((prev) => prev + 1);
        return;
      }

      setConfirming(true);
      setConfirmError(null);
      try {
        await confirmFinalTicket(newSelections);
        setFinalTickets(newSelections);
        saveSession(rawInput, newSelections);
        navigate('/ticket-result', { state: { tickets: newSelections } });
      } catch {
        setConfirmError('Erro ao confirmar os tickets. Tente novamente.');
        setConfirming(false);
      }
    }
  };

  if (!chatData && grillMeData?.isPending) {
    return (
      <PageContainer>
        <Sidebar />
        <PageMain>
          <ContentContainer>
            {error && (
              <Alert
                severity="error"
                sx={{ mb: 3 }}
                action={
                  <Button
                    color="inherit"
                    size="small"
                    onClick={handleRetryAutoConclude}
                    data-testid="retry-auto-conclude-btn"
                  >
                    Tentar novamente
                  </Button>
                }
              >
                {error}
              </Alert>
            )}

            {concluding && (
              <LoadingContainer data-testid="auto-conclude-loading">
                <CircularProgress />
              </LoadingContainer>
            )}

            {grillMeData.questions && grillMeData.questions.length > 0 && (
              <GrillMeModal
                open={grillMeModalOpen}
                questions={grillMeData.questions}
                currentRound={grillMeData.currentRound ?? 1}
                maxRounds={grillMeData.maxRounds ?? 2}
                onClose={handleCloseGrillMeModal}
                onConclude={handleConcludeGrillMe}
                loading={concluding}
                error={modalError}
                errors={modalValidationErrors}
              />
            )}
          </ContentContainer>
        </PageMain>
      </PageContainer>
    );
  }

  if (totalSteps === 0) {
    if (error) {
      return (
        <PageContainer>
          <Sidebar />
          <PageMain>
            <ContentContainer>
              <Alert severity="error" sx={{ mb: 3 }}>
                {error}
              </Alert>
            </ContentContainer>
          </PageMain>
        </PageContainer>
      );
    }
    return null;
  }

  return (
    <PageContainer>
      <Sidebar />

      <PageMain>
        <ContentContainer>
          {/* ── Header ── */}
          <HeaderRow>
            <PageTitle variant="h5">
              Escolha a Melhor Versão
            </PageTitle>

            {/* Step counter chip */}
            <CounterBox>
              <Typography variant="body2" color="textSecondary">
                Ticket
              </Typography>
              <CounterChip
                label={`${currentStep + 1} / ${totalSteps}`}
                color="primary"
                data-testid="ticket-step-chip"
              />
            </CounterBox>
          </HeaderRow>

          <Typography variant="body2" color="textSecondary" sx={{ mb: 3 }}>
            Compare as opções geradas, edite se necessário e clique em{' '}
            <ChooseHighlight>Escolher</ChooseHighlight>{' '}
            {isLastStep
              ? 'para finalizar e salvar a versão definitiva dos tickets.'
              : `para avançar para o ticket ${currentStep + 2}.`}
          </Typography>

          {/* Progress bar */}
          <ProgressBarContainer>
            {Array.from({ length: totalSteps }).map((_, i) => (
              <ProgressSegment
                key={i}
                $active={i <= currentStep}
              />
            ))}
          </ProgressBarContainer>

          {error && (
            <Alert severity="error" sx={{ mb: 3 }}>
              {error}
            </Alert>
          )}

          {confirming ? (
            <LoadingContainer>
              <CircularProgress />
            </LoadingContainer>
          ) : (
            <TicketOptionsComparison
              key={currentStep}
              tickets={currentOptions}
              onChoose={handleChoose}
              loading={confirming}
            />
          )}
        </ContentContainer>
      </PageMain>
    </PageContainer>
  );
};

export default TicketOptions;
