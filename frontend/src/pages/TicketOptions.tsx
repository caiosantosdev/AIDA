import { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, Box, Chip, CircularProgress, Typography } from '@mui/material';
import Sidebar from '../components/Sidebar';
import TicketCarousel from '../components/TicketCarousel';
import { confirmFinalTicket } from '../services/api';
import { useCardStore } from '../store/cardStore';
import { useTicketHistoryStore } from '../store/ticketHistoryStore';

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

  // redirecionar para a página inicial se o usuário chegar aqui sem dados.


  // Usando uma ref para que não seja reativado quando ticketSets mudar mais tarde.
  const wasEmptyOnMount = useRef(ticketSets.length === 0);

  useEffect(() => {
    if (wasEmptyOnMount.current) navigate('/');
  }, [navigate]);

  if (wasEmptyOnMount.current) return null;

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
    <Box sx={{ display: 'flex', width: '100%', height: '100%' }}>
      <Sidebar />

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          bgcolor: '#0f0f0f',
          overflowY: 'auto',
          p: 4,
        }}
      >
        <Box sx={{ maxWidth: 860, mx: 'auto', width: '100%' }}>
          {/* ── Header ── */}
          <Box
            sx={{
              display: 'flex',
              alignItems: 'flex-start',
              justifyContent: 'space-between',
              flexWrap: 'wrap',
              gap: 2,
              mb: 1,
            }}
          >
            <Typography variant="h5" sx={{ color: 'white', fontWeight: 600 }}>
              Escolha a Melhor Versão
            </Typography>

            {/* Step counter chip */}
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
              <Typography variant="body2" sx={{ color: '#666' }}>
                Ticket
              </Typography>
              <Chip
                label={`${currentStep + 1} / ${totalSteps}`}
                sx={{
                  bgcolor: '#7c3aed',
                  color: 'white',
                  fontWeight: 700,
                  fontSize: '0.9rem',
                  height: 32,
                  px: 0.5,
                }}
              />
            </Box>
          </Box>

          <Typography variant="body2" sx={{ color: '#aaa', mb: 3 }}>
            Compare as duas opções, edite se necessário e clique em{' '}
            <strong style={{ color: '#4caf50' }}>Escolher</strong>{' '}
            {isLastStep
              ? 'para finalizar e enviar todos os tickets.'
              : `para avançar para o ticket ${currentStep + 2}.`}
          </Typography>

          {/* Progress bar */}
          <Box sx={{ display: 'flex', gap: 1, mb: 4 }}>
            {ticketSets.map((_, i) => (
              <Box
                key={i}
                sx={{
                  height: 4,
                  flex: 1,
                  borderRadius: 2,
                  bgcolor: i <= currentStep ? '#7c3aed' : '#2a2a2a',
                  transition: 'background-color 0.3s',
                }}
              />
            ))}
          </Box>

          {error && (
            <Alert severity="error" sx={{ mb: 3 }}>
              {error}
            </Alert>
          )}

          {confirming ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', mt: 8 }}>
              <CircularProgress />
            </Box>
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
        </Box>
      </Box>
    </Box>
  );
};

export default TicketOptions;