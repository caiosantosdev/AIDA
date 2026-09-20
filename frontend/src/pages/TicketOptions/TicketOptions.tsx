import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, CircularProgress, Typography } from '@mui/material';
import Sidebar from '../../components/Sidebar';
import TicketCarousel from '../../components/TicketCarousel';
import { confirmFinalTicket } from '../../services/api';
import { useCardStore } from '../../store/cardStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';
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
  const ticketSets = useCardStore((s) => s.ticketSets);
  const setFinalTickets = useCardStore((s) => s.setFinalTickets);
  const rawInput = useCardStore((s) => s.rawInput);
  const saveSession = useTicketHistoryStore((s) => s.saveSession);

  // Index do set que o usuário está atualmente decidindo.
  const [currentStep, setCurrentStep] = useState(0);
  // Acumula as escolhas do usuário para cada etapa antes do envio final.
  const [selections, setSelections] = useState<string[]>([]);
  const [confirming, setConfirming] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Redirecionar para a página inicial se o usuário chegar aqui sem dados.
  useEffect(() => {
    if (ticketSets.length === 0) navigate('/');
  }, [ticketSets.length, navigate]);

  if (ticketSets.length === 0) return null;

  const totalSteps = ticketSets.length;
  const isLastStep = currentStep === totalSteps - 1;
  const currentOptions = ticketSets[currentStep]?.options ?? [];

  const handleChoose = async (markdown: string) => {
    const newSelections = [...selections, markdown];

    if (!isLastStep) {
      // Não é o último passo: salvar a seleção e avançar o carrossel.
      setSelections(newSelections);
      setCurrentStep((prev) => prev + 1);
      return;
    }

    // Enviar todas as seleções para o backend e depois navegar.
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
  };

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
              />
            </CounterBox>
          </HeaderRow>

          <Typography variant="body2" color="textSecondary" sx={{ mb: 3 }}>
            Compare as duas opções, edite se necessário e clique em{' '}
            <ChooseHighlight>Escolher</ChooseHighlight>{' '}
            {isLastStep
              ? 'para finalizar e enviar todos os tickets.'
              : `para avançar para o ticket ${currentStep + 2}.`}
          </Typography>

          {/* Progress bar */}
          <ProgressBarContainer>
            {ticketSets.map((_, i) => (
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
            // key={currentStep} forces TicketCarousel to remount on each step,
            // resetting its internal carousel index and edited-text state.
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
