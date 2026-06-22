import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Box,
  Typography,
  Card,
  CardContent,
  CardActions,
  Button,
  CircularProgress,
  Grid,
  Chip,
  Alert,
} from '@mui/material';
import CheckIcon from '@mui/icons-material/Check';
import CloseIcon from '@mui/icons-material/Close';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import Sidebar from '../components/Sidebar';
import { getContextCards, generateTicketOptions } from '../services/api';
import { useCardStore } from '../store/cardStore';
import type { ContextCard } from '../types/api';

type EvaluationMap = Record<string, boolean | null>;

const ContextCards = () => {
  const navigate = useNavigate();
  const setTicketOptions = useCardStore((s) => s.setTicketOptions);

  const [cards, setCards] = useState<ContextCard[]>([]);
  const [evaluations, setEvaluations] = useState<EvaluationMap>({});
  const [loading, setLoading] = useState(true);
  const [generating, setGenerating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchCards = async () => {
      try {
        const data = await getContextCards();
        setCards(data);
        const initial: EvaluationMap = {};
        data.forEach((c) => (initial[c.id] = null));
        setEvaluations(initial);
      } catch {
        setError('Não foi possível carregar os cards de contexto.');
      } finally {
        setLoading(false);
      }
    };
    fetchCards();
  }, []);

  const handleEvaluate = (id: string, approved: boolean) => {
    setEvaluations((prev) => ({ ...prev, [id]: approved }));
  };

  const allEvaluated = cards.length > 0 && cards.every((c) => evaluations[c.id] !== null);
  const approvedCount = Object.values(evaluations).filter((v) => v === true).length;

  const handleGenerate = async () => {
    if (!allEvaluated) return;
    setGenerating(true);
    try {
      const evalList = cards.map((c) => ({
        name: c.title,
        cardNumber: c.id,
        description: c.description,
        isApproved: evaluations[c.id] as boolean,
      }));
      const result = await generateTicketOptions(evalList);
      setTicketOptions(result.ticketOptions);
      navigate('/ticket-options');
    } catch {
      setError('Erro ao gerar as opções de ticket. Tente novamente.');
    } finally {
      setGenerating(false);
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
        <Box sx={{ maxWidth: 900, mx: 'auto', width: '100%' }}>
          <Typography variant="h5" sx={{ color: 'white', fontWeight: 600, mb: 1 }}>
            Contexto do Projeto
          </Typography>
          <Typography variant="body2" sx={{ color: '#aaa', mb: 4 }}>
            Avalie quais contextos abaixo são relevantes para a criação do seu ticket. Aprove ou
            rejeite cada card para que a IA possa gerar opções mais precisas.
          </Typography>

          {error && (
            <Alert severity="error" sx={{ mb: 3 }}>
              {error}
            </Alert>
          )}

          {loading ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', mt: 8 }}>
              <CircularProgress />
            </Box>
          ) : (
            <>
              <Grid container spacing={2} sx={{ mb: 4 }}>
                {cards.map((card) => {
                  const evaluation = evaluations[card.id];
                  const isApproved = evaluation === true;
                  const isRejected = evaluation === false;

                  return (
                    <Grid size={{ xs: 12, sm: 6 }} key={card.id}>
                      <Card
                        sx={{
                          bgcolor: '#1a1a1a',
                          border: '1px solid',
                          borderColor: isApproved
                            ? 'success.main'
                            : isRejected
                              ? 'error.main'
                              : '#333',
                          height: '100%',
                          display: 'flex',
                          flexDirection: 'column',
                          transition: 'border-color 0.2s',
                        }}
                      >
                        <CardContent sx={{ flexGrow: 1 }}>
                          <Box
                            sx={{ display: 'flex', justifyContent: 'space-between', mb: 1 }}
                          >
                            <Chip
                              label={card.id}
                              size="small"
                              sx={{ bgcolor: '#2a2a2a', color: '#aaa', fontFamily: 'monospace' }}
                            />
                            {evaluation !== null && (
                              <Chip
                                label={isApproved ? 'Aprovado' : 'Rejeitado'}
                                size="small"
                                color={isApproved ? 'success' : 'error'}
                                variant="outlined"
                              />
                            )}
                          </Box>
                          <Typography
                            variant="subtitle1"
                            sx={{ color: 'white', fontWeight: 600, mt: 1 }}
                          >
                            {card.title}
                          </Typography>
                          <Typography variant="body2" sx={{ color: '#bbb', mt: 1 }}>
                            {card.description}
                          </Typography>
                        </CardContent>

                        <CardActions sx={{ px: 2, pb: 2, gap: 1 }}>
                          <Button
                            variant={isApproved ? 'contained' : 'outlined'}
                            color="success"
                            size="small"
                            startIcon={<CheckIcon />}
                            onClick={() => handleEvaluate(card.id, true)}
                            sx={{ flex: 1 }}
                          >
                            Sim
                          </Button>
                          <Button
                            variant={isRejected ? 'contained' : 'outlined'}
                            color="error"
                            size="small"
                            startIcon={<CloseIcon />}
                            onClick={() => handleEvaluate(card.id, false)}
                            sx={{ flex: 1 }}
                          >
                            Não
                          </Button>
                        </CardActions>
                      </Card>
                    </Grid>
                  );
                })}
              </Grid>

              <Box sx={{ display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: 2 }}>
                {allEvaluated && (
                  <Typography variant="body2" sx={{ color: '#aaa' }}>
                    {approvedCount} de {cards.length} contextos aprovados
                  </Typography>
                )}
                <Button
                  variant="contained"
                  size="large"
                  disabled={!allEvaluated || generating}
                  onClick={handleGenerate}
                  startIcon={
                    generating ? <CircularProgress size={18} color="inherit" /> : <AutoAwesomeIcon />
                  }
                  sx={{
                    bgcolor: '#7c3aed',
                    '&:hover': { bgcolor: '#6d28d9' },
                    '&:disabled': { bgcolor: '#333', color: '#666' },
                    px: 4,
                    py: 1.5,
                  }}
                >
                  {generating ? 'Gerando...' : 'Gerar Opções de Ticket'}
                </Button>
              </Box>
            </>
          )}
        </Box>
      </Box>
    </Box>
  );
};

export default ContextCards;
