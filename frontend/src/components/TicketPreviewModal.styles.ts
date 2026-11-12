import { styled } from '@mui/material/styles';
import { Box } from '@mui/material';
export { ModalTitle, MarkdownContent } from './TicketOptionPreviewModal.styles';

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
