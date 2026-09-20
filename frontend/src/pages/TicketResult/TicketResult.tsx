import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import {
  Alert,
  Box,
  Button,
  Divider,
  Snackbar,
  Typography,
} from '@mui/material';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import CheckIcon from '@mui/icons-material/Check';
import AddIcon from '@mui/icons-material/Add';
import Sidebar from '../../components/Sidebar';
import { useCardStore } from '../../store/cardStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';
import {
  PageContainer,
  PageMain,
  ContentContainer,
  PageTitle,
} from '../../styles/common.styles';
import {
  ResultHeader,
  HeaderActions,
  TicketListContainer,
  TicketPaper,
  FileBar,
  FileBarLeft,
  FileNameTypography,
  MarkdownPre,
  TicketActionFooter,
  WindowDot,
} from './TicketResult.styles';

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
    <PageContainer>
      <Sidebar />

      <PageMain>
        <ContentContainer>
          {/* ── Header ── */}
          <ResultHeader>
            <Box>
              <PageTitle variant="h5">
                {isHistoryView
                  ? historySession!.title
                  : tickets.length === 1 ? 'Ticket Gerado!' : `${tickets.length} Tickets Gerados!`}
              </PageTitle>
              <Typography variant="body2" color="textSecondary" sx={{ mt: 0.5 }}>
                {isHistoryView
                  ? 'Visualizando sessão do histórico.'
                  : 'Revise e copie os tickets em Markdown prontos para uso.'}
              </Typography>
            </Box>

            <HeaderActions>
              <Button
                variant="outlined"
                startIcon={copiedIndex === 'all' ? <CheckIcon /> : <ContentCopyIcon />}
                onClick={() => handleCopy(allText, 'all')}
                color={copiedIndex === 'all' ? 'success' : 'primary'}
              >
                {copiedIndex === 'all' ? 'Copiado!' : 'Copiar Todos'}
              </Button>

              <Button
                variant="contained"
                color="primary"
                startIcon={<AddIcon />}
                onClick={() => navigate('/')}
              >
                Novo Ticket
              </Button>
            </HeaderActions>
          </ResultHeader>

          {/* ── Ticket blocks ── */}
          <TicketListContainer>
            {tickets.map((ticket, index) => (
              <TicketPaper key={index} elevation={0}>
                {/* File bar */}
                <FileBar>
                  <FileBarLeft>
                    <WindowDot variant="close" />
                    <WindowDot variant="minimize" />
                    <WindowDot variant="maximize" />
                    <FileNameTypography variant="caption">
                      ticket-{index + 1}.md
                    </FileNameTypography>
                  </FileBarLeft>
                  <Typography variant="caption" color="textSecondary">
                    Ticket {index + 1} de {tickets.length}
                  </Typography>
                </FileBar>

                {/* Markdown content */}
                <MarkdownPre>
                  {ticket}
                </MarkdownPre>

                <Divider />

                {/* Per-ticket copy */}
                <TicketActionFooter>
                  <Button
                    variant="outlined"
                    size="small"
                    startIcon={copiedIndex === index ? <CheckIcon /> : <ContentCopyIcon />}
                    onClick={() => handleCopy(ticket, index)}
                    color={copiedIndex === index ? 'success' : 'primary'}
                  >
                    {copiedIndex === index ? 'Copiado!' : 'Copiar'}
                  </Button>
                </TicketActionFooter>
              </TicketPaper>
            ))}
          </TicketListContainer>
        </ContentContainer>
      </PageMain>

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
    </PageContainer>
  );
};

export default TicketResult;
