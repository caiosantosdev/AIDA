import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Box, Typography, CircularProgress, Alert } from '@mui/material';
import Sidebar from '../components/Sidebar';
import TicketCarousel from '../components/TicketCarousel';
import { confirmFinalTicket } from '../services/api';
import { useCardStore } from '../store/cardStore';

const TicketOptions = () => {
  const navigate = useNavigate();
  const ticketOptions = useCardStore((s) => s.ticketOptions);
  const reset = useCardStore((s) => s.reset);

  const [confirming, setConfirming] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (ticketOptions.length === 0) {
      navigate('/');
    }
  }, [ticketOptions, navigate]);

  const handleChoose = async (markdown: string) => {
    setConfirming(true);
    setError(null);
    try {
      await confirmFinalTicket(markdown);
      reset();
      navigate('/ticket-result', { state: { markdown } });
    } catch {
      setError('Erro ao confirmar o ticket. Tente novamente.');
      setConfirming(false);
    }
  };

  if (ticketOptions.length === 0) {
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
