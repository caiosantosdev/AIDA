import { styled } from '@mui/material/styles';
import {
  Box,
  Typography,
  Card,
  CardActions,
  Button,
  Chip,
} from '@mui/material';

/**
 * Contêiner centralizado para indicador de carregamento.
 */
export const LoadingContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'center',
  marginTop: theme.spacing(8),
}));

/**
 * Card de contexto com borda dinâmica indicando seleção ($isRelated).
 */
export const ContextCardItem = styled(Card, {
  shouldForwardProp: (prop) => prop !== '$isRelated',
})<{ $isRelated?: boolean }>(({ theme, $isRelated }) => ({
  backgroundColor: theme.palette.background.paper,
  border: `1px solid ${$isRelated ? theme.palette.success.main : theme.palette.divider}`,
  height: '100%',
  display: 'flex',
  flexDirection: 'column',
  transition: 'border-color 0.2s',
}));

/**
 * Cabeçalho do card de contexto com alinhamento entre o ID e a tag de status.
 */
export const CardHeaderBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'space-between',
  marginBottom: theme.spacing(1),
}));

/**
 * Chip exibindo o identificador do card com tipografia monospace.
 */
export const CardIdChip = styled(Chip)(() => ({
  fontFamily: 'monospace',
}));

/**
 * Título do card de contexto.
 */
export const CardTitle = styled(Typography)(({ theme }) => ({
  fontWeight: 600,
  marginTop: theme.spacing(1),
}));

/**
 * Descrição do card de contexto com cor secundária de texto.
 */
export const CardDescription = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  marginTop: theme.spacing(1),
}));

/**
 * Rodapé de ações do card contendo o botão de relacionamento.
 */
export const CardActionFooter = styled(CardActions)(({ theme }) => ({
  paddingLeft: theme.spacing(2),
  paddingRight: theme.spacing(2),
  paddingBottom: theme.spacing(2),
}));

/**
 * Botão interativo para alternar estado de relacionamento do card.
 */
export const RelationButton = styled(Button)(() => ({
  textTransform: 'none',
  fontWeight: 500,
  transition: 'all 0.15s',
}));

/**
 * Barra de ação inferior para contagem e geração de opções de ticket.
 */
export const ActionBar = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'flex-end',
  alignItems: 'center',
  gap: theme.spacing(2),
}));

/**
 * Botão de destaque para disparar a geração de opções pela IA.
 */
export const GenerateButton = styled(Button)(({ theme }) => ({
  paddingLeft: theme.spacing(4),
  paddingRight: theme.spacing(4),
  paddingTop: theme.spacing(1.5),
  paddingBottom: theme.spacing(1.5),
}));
