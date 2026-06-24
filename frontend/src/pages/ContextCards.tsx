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
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import RadioButtonUncheckedIcon from '@mui/icons-material/RadioButtonUnchecked';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import Sidebar from '../components/Sidebar';
import { getContextCards, generateTicketOptions } from '../services/api';
import { useCardStore } from '../store/cardStore';
import type { ContextCard, RelationMap } from '../types/api';

const ContextCards = () => {
  const navigate = useNavigate();
  const setTicketOptions = useCardStore((s) => s.setTicketOptions);

  const [cards, setCards] = useState<ContextCard[]>([]);
  const [relations, setRelations] = useState<RelationMap>({});
  const [loading, setLoading] = useState(true);
  const [generating, setGenerating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchCards = async () => {
      try {
        const data = await getContextCards();
        setCards(data);
        // todos os cards começam como não relacionados (false)
        const initial: RelationMap = {};
        data.forEach((c) => (initial[c.id] = false));
        setRelations(initial);
      } catch {
        setError('Não foi possível carregar os cards de contexto.');
      } finally {
        setLoading(false);
      }
    };
    fetchCards();
  }, []);

  const handleToggleRelation = (id: string) => {
    setRelations((prev) => ({ ...prev, [id]: !prev[id] }));
  };

  const relatedCount = Object.values(relations).filter(Boolean).length;

  const handleGenerate = async () => {
    setGenerating(true);
    try {
      const evalList = cards.map((c) => ({
        name: c.title,
        cardNumber: c.id,
        description: c.description,
        isApproved: relations[c.id],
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
            Selecione os cards de contexto relevantes para a criação do seu ticket. Os cards
            relacionados serão usados pela IA para gerar opções mais precisas.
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
                  const isRelated = relations[card.id] ?? false;

                  return (
                    <Grid size={{ xs: 12, sm: 6 }} key={card.id}>
                      <Card
                        sx={{
                          bgcolor: '#1a1a1a',
                          border: '1px solid',
                          borderColor: isRelated ? 'success.main' : '#333',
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
                            {isRelated && (
                              <Chip
                                label="Relacionado"
                                size="small"
                                color="success"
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

                        <CardActions sx={{ px: 2, pb: 2 }}>
                          <Button
                            variant={isRelated ? 'contained' : 'outlined'}
                            color={isRelated ? 'success' : 'inherit'}
                            size="small"
                            fullWidth
                            startIcon={
                              isRelated ? <CheckCircleIcon /> : <RadioButtonUncheckedIcon />
                            }
                            onClick={() => handleToggleRelation(card.id)}
                            sx={{
                              textTransform: 'none',
                              fontWeight: 500,
                              transition: 'all 0.15s',
                              ...(!isRelated && {
                                color: '#888',
                                borderColor: '#444',
                                '&:hover': { borderColor: '#888', color: 'white' },
                              }),
                            }}
                          >
                            {isRelated ? 'Relacionado' : 'Relacionar'}
                          </Button>
                        </CardActions>
                      </Card>
                    </Grid>
                  );
                })}
              </Grid>

              <Box sx={{ display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: 2 }}>
                <Typography variant="body2" sx={{ color: '#666' }}>
                  {relatedCount} de {cards.length}{' '}
                  {relatedCount === 1 ? 'contexto relacionado' : 'contextos relacionados'}
                </Typography>
                <Button
                  variant="contained"
                  size="large"
                  disabled={cards.length === 0 || generating}
                  onClick={handleGenerate}
                  startIcon={
                    generating ? (
                      <CircularProgress size={18} color="inherit" />
                    ) : (
                      <AutoAwesomeIcon />
                    )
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
