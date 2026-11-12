import { styled } from '@mui/material/styles';
import { Box, DialogTitle, Typography } from '@mui/material';
export { MarkdownContent } from '../styles/common.styles';

/**
 * Cabeçalho do modal com layout flex e alinhamento padronizado (ADR 0002).
 */
export const ModalHeader = styled(DialogTitle)<{ component?: React.ElementType }>(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
  paddingRight: theme.spacing(2),
}));

/**
 * Título do cabeçalho do modal.
 */
export const ModalTitle = styled(Typography)<{ component?: React.ElementType }>(({ theme }) => ({
  fontWeight: 600,
  color: theme.palette.text.primary,
}));

/**
 * Painel único rolável de visualização do Markdown em modo somente leitura.
 */
export const ReadOnlyPreviewPane = styled(Box)(({ theme }) => ({
  height: '70vh',
  width: '100%',
  overflowY: 'auto',
  backgroundColor: theme.palette.background.default,
  padding: theme.spacing(3),
}));
