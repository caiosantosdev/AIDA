import { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Box, Typography, CircularProgress, Alert } from '@mui/material';
import Sidebar from '../components/Sidebar';
import TicketCarousel from '../components/TicketCarousel';
import { confirmFinalTicket } from '../services/api';
import { useCardStore } from '../store/cardStore';

const TicketOptions = () => {
  const navigate = useNavigate();
  const ticketOptions = useCardStore((s) => s.ticketOptions);
  const setFinalTicket = useCardStore((s) => s.setFinalTicket);

  const [confirming, setConfirming] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // Capture whether the store was empty on the very first render.
  // Using a ref avoids re-triggering this guard when ticketOptions
  // is later cleared by reset() during normal "choose" flow.
  const wasEmptyOnMount = useRef(ticketOptions.length === 0);

  useEffect(() => {
    if (wasEmptyOnMount.current) {
      navigate('/');
    }
  }, [navigate]);

  const handleChoose = async (markdown: string) => {
    setConfirming(true);
    setError(null);
    try {
      await confirmFinalTicket(markdown);
      // 1. Persist the chosen markdown in the store BEFORE navigating.
      //    This ensures TicketResult has the value even if route state is lost.
      setFinalTicket(markdown);
      // 2. Navigate, passing the markdown via route state as well (belt-and-suspenders).
      //    reset() is intentionally NOT called here — calling it would zero out
      //    ticketOptions and race with this navigation via the useEffect guard above.
      navigate('/ticket-result', { state: { markdown } });
    } catch {
      setError('Erro ao confirmar o ticket. Tente novamente.');
      setConfirming(false);
    }
  };

  if (wasEmptyOnMount.current) {
    return null;
  }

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
          <Typography variant="h5" sx={{ color: 'white', fontWeight: 600, mb: 1 }}>
            Opções de Ticket Geradas
          </Typography>
          <Typography variant="body2" sx={{ color: '#aaa', mb: 4 }}>
            Revise e edite as opções geradas. Quando estiver satisfeito, clique em{' '}
            <strong style={{ color: '#4caf50' }}>Escolher esta Opção</strong> para finalizar.
          </Typography>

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
            <TicketCarousel tickets={ticketOptions} onChoose={handleChoose} loading={confirming} />
          )}
        </Box>
      </Box>
    </Box>
  );
};

export default TicketOptions;
