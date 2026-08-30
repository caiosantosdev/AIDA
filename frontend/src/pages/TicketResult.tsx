import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import {
  Alert,
  Box,
  Button,
  Divider,
  Paper,
  Snackbar,
  Typography,
} from '@mui/material';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import CheckIcon from '@mui/icons-material/Check';
import AddIcon from '@mui/icons-material/Add';
import Sidebar from '../components/Sidebar';
import { useCardStore } from '../store/cardStore';
import { useTicketHistoryStore } from '../store/ticketHistoryStore';

interface LocationState {
  tickets?: string[];
  sessionId?: string;
}

const TicketResult = () => {
  const location = useLocation();
  const navigate = useNavigate();
  const routeState = location.state as LocationState | null;

  const storeFinalTickets = useCardStore((s) => s.finalTickets);
  const reset = useCardStore((s) => s.reset);

  const historySession = useTicketHistoryStore((s) =>
    routeState?.sessionId ? s.getSession(routeState.sessionId) : undefined,
  );

  const tickets: string[] = historySession?.tickets.length
    ? historySession.tickets
    : (routeState?.tickets?.length ? routeState.tickets : storeFinalTickets);

  const isHistoryView = Boolean(historySession);

  // null = nothing copied, 'all' = all copied, number = individual ticket index
  const [copiedIndex, setCopiedIndex] = useState<number | 'all' | null>(null);
  const [snackMessage, setSnackMessage] = useState('');
  const [snackOpen, setSnackOpen] = useState(false);

  useEffect(() => {
    if (!tickets.length) navigate('/');
  }, [tickets, navigate]);

  // Limpar o estado da store quando o usuário sair desta página.
  // Não limpar se estiver apenas visualizando o histórico.
  useEffect(() => {
    if (isHistoryView) return;
    return () => {
      reset();
    };
  }, [reset, isHistoryView]);

  const handleCopy = async (text: string, index: number | 'all') => {
    try {
      await navigator.clipboard.writeText(text);
      setCopiedIndex(index);
      setSnackMessage(
        index === 'all'
          ? 'Todos os tickets copiados!'
          : `Ticket ${Number(index) + 1} copiado!`
      );
      setSnackOpen(true);
      setTimeout(() => setCopiedIndex(null), 2500);
    } catch {
      setSnackMessage('Não foi possível acessar a área de transferência.');
      setSnackOpen(true);
    }
  };

  if (!tickets.length) return null;

  const allText = tickets.join('\n\n---\n\n');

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
              mb: 4,
            }}
          >
            <Box>
              <Typography variant="h5" sx={{ color: 'white', fontWeight: 600 }}>
                {isHistoryView
                  ? historySession!.title
                  : tickets.length === 1 ? 'Ticket Gerado!' : `${tickets.length} Tickets Gerados!`}
              </Typography>
              <Typography variant="body2" sx={{ color: '#aaa', mt: 0.5 }}>
                {isHistoryView
                  ? 'Visualizando sessão do histórico.'
                  : 'Revise e copie os tickets em Markdown prontos para uso.'}
              </Typography>
            </Box>

            <Box sx={{ display: 'flex', gap: 1.5 }}>
              <Button
                variant="outlined"
                startIcon={copiedIndex === 'all' ? <CheckIcon /> : <ContentCopyIcon />}
                onClick={() => handleCopy(allText, 'all')}
                color={copiedIndex === 'all' ? 'success' : 'inherit'}
                sx={{
                  color: copiedIndex === 'all' ? undefined : 'white',
                  borderColor: copiedIndex === 'all' ? undefined : '#555',
                  '&:hover': { borderColor: '#888' },
                }}
              >
                {copiedIndex === 'all' ? 'Copiado!' : 'Copiar Todos'}
              </Button>

              <Button
                variant="contained"
                startIcon={<AddIcon />}
                onClick={() => navigate('/')}
                sx={{ bgcolor: '#7c3aed', '&:hover': { bgcolor: '#6d28d9' } }}
              >
                Novo Ticket
              </Button>
            </Box>
          </Box>

          {/* ── Ticket blocks ── */}
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
            {tickets.map((ticket, index) => (
              <Paper
                key={index}
                elevation={0}
                sx={{
                  bgcolor: '#1a1a1a',
                  border: '1px solid #2a2a2a',
                  borderRadius: 2,
                  overflow: 'hidden',
                }}
              >
                {/* File bar */}
                <Box
                  sx={{
                    px: 2,
                    py: 1.5,
                    bgcolor: '#111',
                    borderBottom: '1px solid #2a2a2a',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                  }}
                >
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#ff5f57' }} />
                    <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#febc2e' }} />
                    <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#28c840' }} />
                    <Typography
                      variant="caption"
                      sx={{ color: '#888', fontFamily: 'monospace', ml: 1 }}
                    >
                      ticket-{index + 1}.md
                    </Typography>
                  </Box>
                  <Typography variant="caption" sx={{ color: '#555' }}>
                    Ticket {index + 1} de {tickets.length}
                  </Typography>
                </Box>

                {/* Markdown content */}
                <Box
                  component="pre"
                  sx={{
                    m: 0,
                    p: 3,
                    fontFamily: 'monospace',
                    fontSize: '0.875rem',
                    lineHeight: 1.75,
                    color: '#e0e0e0',
                    whiteSpace: 'pre-wrap',
                    wordBreak: 'break-word',
                    overflowX: 'auto',
                  }}
                >
                  {ticket}
                </Box>

                <Divider sx={{ borderColor: '#2a2a2a' }} />

                {/* Per-ticket copy */}
                <Box sx={{ p: 2, display: 'flex', justifyContent: 'flex-end' }}>
                  <Button
                    variant="outlined"
                    size="small"
                    startIcon={copiedIndex === index ? <CheckIcon /> : <ContentCopyIcon />}
                    onClick={() => handleCopy(ticket, index)}
                    color={copiedIndex === index ? 'success' : 'inherit'}
                    sx={{
                      color: copiedIndex === index ? undefined : '#aaa',
                      borderColor: copiedIndex === index ? undefined : '#444',
                    }}
                  >
                    {copiedIndex === index ? 'Copiado!' : 'Copiar'}
                  </Button>
                </Box>
              </Paper>
            ))}
          </Box>
        </Box>
      </Box>

      <Snackbar
        open={snackOpen}
        autoHideDuration={3000}
        onClose={() => setSnackOpen(false)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
      >
        <Alert severity="success" onClose={() => setSnackOpen(false)}>
          {snackMessage}
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default TicketResult;