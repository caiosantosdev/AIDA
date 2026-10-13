import { useEffect, useState } from 'react';
import { useNavigate, useLocation, useSearchParams } from 'react-router-dom';
import { Alert, CircularProgress, Typography } from '@mui/material';
import Sidebar from '../../components/Sidebar';
import TicketCarousel from '../../components/TicketCarousel';
import GrillMeModal from '../../components/GrillMeModal';
import {
  confirmFinalTicket,
  getChatTickets,
  chooseTicketDrafts,
  getChatGrillMe,
  concludeGrillMe,
  ApiError,
} from '../../services/api';
import { useCardStore } from '../../store/cardStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';
import type {
  TicketDraftDto,
  ChatTicketsResponse,
  ChatGrillMeDto,
  ConcludeGrillMeAnswerInput,
} from '../../types/api';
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

  // Chat-based ticket drafts state
  const [chatData, setChatData] = useState<ChatTicketsResponse | null>(null);
  const [loadingChat, setLoadingChat] = useState<boolean>(Boolean(chatId));
  const [chosenDraftIds, setChosenDraftIds] = useState<string[]>([]);

  // Grill Me state
  const [grillMeData, setGrillMeData] = useState<ChatGrillMeDto | null>(null);
  const [grillMeModalOpen, setGrillMeModalOpen] = useState(false);
  const [concluding, setConcluding] = useState(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const [modalValidationErrors, setModalValidationErrors] = useState<string[]>([]);

  // Step counter
  const [currentStep, setCurrentStep] = useState(0);
  const [legacySelections, setLegacySelections] = useState<string[]>([]);
  const [confirming, setConfirming] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!chatId) {
      if (ticketSets.length === 0) {
        navigate('/');
      }
      return;
    }

    let isMounted = true;

    getChatGrillMe(chatId)
      .then(async (grillMe) => {
        if (!isMounted) return;
        setGrillMeData(grillMe);

        if (grillMe.isPending) {
          if (grillMe.questions && grillMe.questions.length > 0) {
            setGrillMeModalOpen(true);
          }
        } else {
          // Chat already has Ticket Drafts: show the carousel exactly as today
          const ticketsData = await getChatTickets(chatId);
          if (!isMounted) return;
          if (ticketsData.isAllChosen) {
            navigate(`/ticket-result?chatId=${chatId}`, { replace: true });
            return;
          }
          setChatData(ticketsData);
        }
      })
      .catch((err) => {
        if (!isMounted) return;
        setError(err instanceof Error ? err.message : 'Erro ao carregar dados do chat.');
      })
      .finally(() => {
        if (isMounted) {
          setLoadingChat(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [chatId, ticketSets.length, navigate, location.key]);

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
      const newChosenIds = selectedDraft ? [...chosenDraftIds, selectedDraft.id] : chosenDraftIds;

      if (!isLastStep) {
        setChosenDraftIds(newChosenIds);
        setCurrentStep((prev) => prev + 1);
        return;
      }

      setConfirming(true);
      setError(null);
      try {
        await chooseTicketDrafts(chatData.chatId, newChosenIds);
        navigate(`/ticket-result?chatId=${chatData.chatId}`);
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Erro ao confirmar escolhas de ticket.');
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
      setError(null);
      try {
        await confirmFinalTicket(newSelections);
        setFinalTickets(newSelections);
        saveSession(rawInput, newSelections);
        navigate('/ticket-result', { state: { tickets: newSelections } });
      } catch {
        setError('Erro ao confirmar os tickets. Tente novamente.');
        setConfirming(false);
      }
    }
  };

  const handleConcludeGrillMe = async (answers: ConcludeGrillMeAnswerInput[]) => {
    if (!chatId) return;
    setConcluding(true);
    setModalError(null);
    setModalValidationErrors([]);

    try {
      const ticketsResponse = await concludeGrillMe(chatId, answers);
      setGrillMeModalOpen(false);
      if (ticketsResponse.isAllChosen) {
        navigate(`/ticket-result?chatId=${chatId}`, { replace: true });
        return;
      }
      setChatData(ticketsResponse);
      if (grillMeData) {
        setGrillMeData({ ...grillMeData, isPending: false });
      }
    } catch (err: unknown) {
      if (err instanceof ApiError) {
        setModalError(err.message);
        setModalValidationErrors(err.errors || []);
      } else {
        setModalError(err instanceof Error ? err.message : 'Erro ao concluir Grill Me.');
      }
    } finally {
      setConcluding(false);
    }
  };

  const handleCloseGrillMeModal = () => {
    navigate('/');
  };

  if (!chatData && grillMeData?.isPending) {
    return (
      <PageContainer>
        <Sidebar />
        <PageMain>
          <ContentContainer>
            {error && (
              <Alert severity="error" sx={{ mb: 3 }}>
                {error}
              </Alert>
            )}

            {grillMeData.questions && grillMeData.questions.length > 0 && (
              <GrillMeModal
                open={grillMeModalOpen}
                questions={grillMeData.questions}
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

  if (totalSteps === 0) return null;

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
            <TicketCarousel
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
