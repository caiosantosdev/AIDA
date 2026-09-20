import { styled } from '@mui/material/styles';
import { Box, Chip } from '@mui/material';

/**
 * Linha superior do cabeçalho com alinhamento entre o título e o contador.
 */
export const HeaderRow = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'flex-start',
  justifyContent: 'space-between',
  flexWrap: 'wrap',
  gap: theme.spacing(2),
  marginBottom: theme.spacing(1),
}));

/**
 * Contêiner flexível para o contador de etapas.
 */
export const CounterBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(1),
}));

/**
 * Chip customizado com destaque para a contagem de etapas.
 */
export const CounterChip = styled(Chip)(({ theme }) => ({
  fontWeight: 700,
  fontSize: '0.9rem',
  height: 32,
  paddingLeft: theme.spacing(0.5),
  paddingRight: theme.spacing(0.5),
}));

/**
 * Destaque de texto usando a cor de sucesso oficial do tema.
 */
export const ChooseHighlight = styled('strong')(({ theme }) => ({
  color: theme.palette.success.main,
}));

/**
 * Contêiner horizontal para a barra de progresso segmentada.
 */
export const ProgressBarContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  gap: theme.spacing(1),
  marginBottom: theme.spacing(4),
}));

/**
 * Segmento individual da barra de progresso com transição de cor suave.
 */
export const ProgressSegment = styled(Box, {
  shouldForwardProp: (prop) => prop !== '$active',
})<{ $active?: boolean }>(({ theme, $active }) => ({
  height: 4,
  flex: 1,
  borderRadius: theme.shape.borderRadius,
  backgroundColor: $active ? theme.palette.primary.main : theme.palette.divider,
  transition: 'background-color 0.3s',
}));

/**
 * Contêiner para indicador de carregamento durante a confirmação de tickets.
 */
export const LoadingContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'center',
  marginTop: theme.spacing(8),
}));
