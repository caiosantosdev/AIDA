import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Typography,
  CardContent,
  CircularProgress,
  Grid,
  Chip,
  Alert,
} from '@mui/material';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import RadioButtonUncheckedIcon from '@mui/icons-material/RadioButtonUnchecked';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import Sidebar from '../../components/Sidebar';
import { getContextCards, generateTicketOptions } from '../../services/api';
import { useCardStore } from '../../store/cardStore';
import {
  PageContainer,
  PageMain,
  ContentContainer,
  PageTitle,
  PageSubtitle,
} from '../../styles/common.styles';
import {
  ContextCardItem,
  CardHeaderBox,
  CardIdChip,
  CardTitle,
  CardDescription,
  CardActionFooter,
  RelationButton,
  ActionBar,
  GenerateButton,
  LoadingContainer,
} from './ContextCards.styles';
import type { ContextCard, RelationMap } from '../../types/api';

const ContextCards = () => {
  const navigate = useNavigate();
  const setTicketSets = useCardStore((s) => s.setTicketSets);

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
      setTicketSets(result.ticketSets);
      navigate('/ticket-options');
    } catch {
      setError('Erro ao gerar as opções de ticket. Tente novamente.');
    } finally {
      setGenerating(false);
    }
  };

  return (
    <PageContainer>
      <Sidebar />

      <PageMain>
        <ContentContainer>
          <PageTitle variant="h5">
            Contexto do Projeto
          </PageTitle>
          <PageSubtitle variant="body2">
            Selecione os cards de contexto relevantes para a criação do seu ticket. Os cards
            relacionados serão usados pela IA para gerar opções mais precisas.
          </PageSubtitle>

          {error && (
            <Alert severity="error" sx={{ mb: 3 }}>
              {error}
            </Alert>
          )}

          {loading ? (
            <LoadingContainer>
              <CircularProgress />
            </LoadingContainer>
          ) : (
            <>
              <Grid container spacing={2} sx={{ mb: 4 }}>
                {cards.map((card) => {
                  const isRelated = relations[card.id] ?? false;

                  return (
                    <Grid size={{ xs: 12, sm: 6 }} key={card.id}>
                      <ContextCardItem $isRelated={isRelated}>
                        <CardContent sx={{ flexGrow: 1 }}>
                          <CardHeaderBox>
                            <CardIdChip
                              label={card.id}
                              size="small"
                              variant="outlined"
                            />
                            {isRelated && (
                              <Chip
                                label="Relacionado"
                                size="small"
                                color="success"
                                variant="outlined"
                              />
                            )}
                          </CardHeaderBox>
                          <CardTitle variant="subtitle1">
                            {card.title}
                          </CardTitle>
                          <CardDescription variant="body2">
                            {card.description}
                          </CardDescription>
                        </CardContent>

                        <CardActionFooter>
                          <RelationButton
                            variant={isRelated ? 'contained' : 'outlined'}
                            color={isRelated ? 'success' : 'primary'}
                            size="small"
                            fullWidth
                            startIcon={
                              isRelated ? <CheckCircleIcon /> : <RadioButtonUncheckedIcon />
                            }
                            onClick={() => handleToggleRelation(card.id)}
                          >
                            {isRelated ? 'Relacionado' : 'Relacionar'}
                          </RelationButton>
                        </CardActionFooter>
                      </ContextCardItem>
                    </Grid>
                  );
                })}
              </Grid>

              <ActionBar>
                <Typography variant="body2" color="textSecondary">
                  {relatedCount} de {cards.length}{' '}
                  {relatedCount === 1 ? 'contexto relacionado' : 'contextos relacionados'}
                </Typography>
                <GenerateButton
                  variant="contained"
                  color="primary"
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
                >
                  {generating ? 'Gerando...' : 'Gerar Opções de Ticket'}
                </GenerateButton>
              </ActionBar>
            </>
          )}
        </ContentContainer>
      </PageMain>
    </PageContainer>
  );
};

export default ContextCards;
