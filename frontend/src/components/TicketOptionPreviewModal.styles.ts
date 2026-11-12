import { styled } from '@mui/material/styles';
import { Box, TextField, Typography } from '@mui/material';

/**
 * Contêiner principal da divisão lado a lado (split view) dentro do modal.
 */
export const SplitViewContainer = styled(Box)(() => ({
  display: 'flex',
  height: '70vh',
  width: '100%',
  overflow: 'hidden',
}));

/**
 * Painel da coluna esquerda (editor de markdown).
 */
export const EditorPane = styled(Box)(({ theme }) => ({
  flex: 1,
  height: '100%',
  overflowY: 'auto',
  backgroundColor: theme.palette.background.paper,
  padding: theme.spacing(2),
}));

/**
 * Painel da coluna direita (visualização formatada do markdown).
 */
export const PreviewPane = styled(Box)(({ theme }) => ({
  flex: 1,
  height: '100%',
  overflowY: 'auto',
  backgroundColor: theme.palette.background.default,
  padding: theme.spacing(3),
}));

/**
 * Campo de texto multilinhas do editor dentro do modal, sem bordas externas e em fonte monoespaçada.
 */
export const ModalEditorInput = styled(TextField)(({ theme }) => ({
  width: '100%',
  height: '100%',
  '& .MuiInputBase-root': {
    fontFamily: 'monospace',
    fontSize: '0.9rem',
    lineHeight: 1.6,
    color: theme.palette.text.primary,
    backgroundColor: 'transparent',
    height: '100%',
    alignItems: 'flex-start',
    padding: 0,
    '& fieldset': {
      border: 'none',
    },
  },
  '& .MuiInputBase-input': {
    height: '100% !important',
    overflowY: 'visible',
    fontFamily: 'monospace',
    lineHeight: 1.6,
  },
}));

/**
 * Título do cabeçalho do modal.
 */
export const ModalTitle = styled(Typography)<{ component?: React.ElementType }>(({ theme }) => ({
  fontWeight: 600,
  color: theme.palette.text.primary,
}));

export { MarkdownContent } from '../styles/common.styles';
