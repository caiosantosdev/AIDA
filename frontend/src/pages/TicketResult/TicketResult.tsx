import { useEffect, useState } from 'react';
import { useLocation, useNavigate, useSearchParams } from 'react-router-dom';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Snackbar,
  Typography,
} from '@mui/material';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import CheckIcon from '@mui/icons-material/Check';
import AddIcon from '@mui/icons-material/Add';
import ChromeReaderModeIcon from '@mui/icons-material/ChromeReaderMode';
import Sidebar from '../../components/Sidebar';
import TicketPreviewModal from '../../components/TicketPreviewModal';
import { useCardStore } from '../../store/cardStore';
import { useTicketHistoryStore } from '../../store/ticketHistoryStore';
import { useProjectStore } from '../../store/projectStore';
import { getChatTickets, getProjects } from '../../services/api';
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
  FileBarActions,
  FileNameTypography,
  MarkdownPre,
  WindowDot,
} from './TicketResult.styles';

export interface LocationState {
  tickets?: string[];
  sessionId?: string;
  chatId?: string;
  projectId?: string;
  projectName?: string;
}

export interface TicketResultProps {
  projectId?: string;
  projectName?: string;
}

const TicketResult: React.FC<TicketResultProps> = ({
  projectId: propProjectId,
  projectName: propProjectName,
} = {}) => {
  const location = useLocation();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const routeState = location.state as LocationState | null;

  const chatId = searchParams.get('chatId') || routeState?.chatId;

  const storeTickets = useCardStore((s) => s.finalTickets);
  const storeFinalTickets = storeTickets.length > 0 ? storeTickets : useCardStore.getState().finalTickets;
  const reset = useCardStore((s) => s.reset);

  const historySession = useTicketHistoryStore((s) =>
    routeState?.sessionId ? s.getSession(routeState.sessionId) : undefined,
  );

  const [apiTickets, setApiTickets] = useState<string[]>([]);
  const [loading, setLoading] = useState<boolean>(Boolean(chatId));
  const [error, setError] = useState<string | null>(null);
  const [chatProjectId, setChatProjectId] = useState<string | null>(null);
  const [loadedProjectName, setLoadedProjectName] = useState<string | null>(null);

  const projects = useProjectStore((s) => s.projects);
  const selectedProjectId = useProjectStore((s) => s.selectedProjectId);

  useEffect(() => {
    if (!chatId) return;

    let isMounted = true;
    getChatTickets(chatId)
      .then((data) => {
        if (!isMounted) return;
        if (!data.isAllChosen) {
          navigate(`/ticket-options?chatId=${chatId}`, { replace: true });
          return;
        }
        if (data.projectId) {
          setChatProjectId(data.projectId);
        }
        const formatted = data.chosenTickets.map(
          (t) => `${t.title}\n\n${t.content}`
        );
        setApiTickets(formatted);
      })
      .catch((err) => {
        if (!isMounted) return;
        setError(err instanceof Error ? err.message : 'Erro ao carregar tickets do chat.');
      })
      .finally(() => {
        if (isMounted) {
          setLoading(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [chatId, navigate]);

  useEffect(() => {
    if (!chatProjectId) return;
    const found = projects.find((p) => p.id === chatProjectId);
    if (found) {
      setLoadedProjectName(found.name);
      return;
    }
    getProjects()
      .then((projs) => {
        const match = projs.find((p) => p.id === chatProjectId);
        if (match) setLoadedProjectName(match.name);
      })
      .catch(() => {});
  }, [chatProjectId, projects]);

  const targetProjectId =
    propProjectId ||
    chatProjectId ||
    routeState?.projectId ||
    (chatId ? selectedProjectId : null);
  const project = projects.find((p) => p.id === targetProjectId);
  const projectName =
    propProjectName ||
    routeState?.projectName ||
    project?.name ||
    loadedProjectName;

  const tickets: string[] = chatId
    ? apiTickets
    : historySession?.tickets.length
      ? historySession.tickets
      : routeState?.tickets?.length
        ? routeState.tickets
        : storeFinalTickets;

  const isHistoryView = Boolean(historySession);

  // null = nothing copied, 'all' = all copied, number = individual ticket index
  const [copiedIndex, setCopiedIndex] = useState<number | 'all' | null>(null);
  const [previewIndex, setPreviewIndex] = useState<number | null>(null);
  const [snackMessage, setSnackMessage] = useState('');
  const [snackOpen, setSnackOpen] = useState(false);

  useEffect(() => {
    if (!loading && !tickets.length && !error) {
      navigate('/');
    }
  }, [loading, tickets.length, error, navigate]);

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

  if (loading) {
    return (
      <PageContainer>
        <Sidebar />
        <PageMain>
          <ContentContainer>
            <Box sx={{ display: 'flex', justifyContent: 'center', py: 8 }}>
              <CircularProgress />
            </Box>
          </ContentContainer>
        </PageMain>
      </PageContainer>
    );
  }

  if (error) {
    return (
      <PageContainer>
        <Sidebar />
        <PageMain>
          <ContentContainer>
            <Alert severity="error">{error}</Alert>
          </ContentContainer>
        </PageMain>
      </PageContainer>
    );
  }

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
              {projectName && !isHistoryView && (
                <Alert
                  severity="info"
                  sx={{ mt: 1.5 }}
                  data-testid="project-ticket-alert"
                >
                  Estes tickets pertencem ao projeto <strong>{projectName}</strong>.
                </Alert>
              )}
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
                      {`ticket-${index + 1}.md`}
                    </FileNameTypography>
                    <Typography variant="caption" color="textSecondary" sx={{ ml: 1 }}>
                      {`Ticket ${index + 1} de ${tickets.length}`}
                    </Typography>
                  </FileBarLeft>

                  <FileBarActions>
                    <Button
                      variant="contained"
                      color="primary"
                      size="small"
                      startIcon={<ChromeReaderModeIcon />}
                      onClick={() => setPreviewIndex(index)}
                      data-testid={`preview-ticket-${index + 1}`}
                    >
                      Preview
                    </Button>
                    <Button
                      variant="outlined"
                      size="small"
                      startIcon={copiedIndex === index ? <CheckIcon /> : <ContentCopyIcon />}
                      onClick={() => handleCopy(ticket, index)}
                      color={copiedIndex === index ? 'success' : 'primary'}
                    >
                      {copiedIndex === index ? 'Copiado!' : 'Copiar'}
                    </Button>
                  </FileBarActions>
                </FileBar>

                {/* Markdown content */}
                <MarkdownPre>
                  {ticket}
                </MarkdownPre>
              </TicketPaper>
            ))}
          </TicketListContainer>
        </ContentContainer>
      </PageMain>

      {previewIndex !== null && tickets[previewIndex] && (
        <TicketPreviewModal
          open={previewIndex !== null}
          ticketNumber={previewIndex + 1}
          markdown={tickets[previewIndex]}
          onClose={() => setPreviewIndex(null)}
        />
      )}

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
