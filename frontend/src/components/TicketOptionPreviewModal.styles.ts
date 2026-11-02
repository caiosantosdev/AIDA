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

/**
 * Container que estiliza os elementos HTML gerados pelo ReactMarkdown
 * em conformidade estrita com o Tema Visual e a Paleta Oficial.
 */
export const MarkdownContent = styled(Box)(({ theme }) => ({
  color: theme.palette.text.primary,
  fontSize: '0.95rem',
  lineHeight: 1.7,
  wordBreak: 'break-word',

  '& h1': {
    fontSize: '1.5rem',
    fontWeight: 700,
    color: theme.palette.text.primary,
    borderBottom: `1px solid ${theme.palette.divider}`,
    paddingBottom: theme.spacing(1),
    marginBottom: theme.spacing(2),
    marginTop: 0,
  },
  '& h2': {
    fontSize: '1.25rem',
    fontWeight: 600,
    color: theme.palette.text.primary,
    borderBottom: `1px solid ${theme.palette.divider}`,
    paddingBottom: theme.spacing(0.5),
    marginBottom: theme.spacing(1.5),
    marginTop: theme.spacing(2),
  },
  '& h3': {
    fontSize: '1.1rem',
    fontWeight: 600,
    color: theme.palette.text.primary,
    marginBottom: theme.spacing(1),
    marginTop: theme.spacing(1.5),
  },
  '& h4, & h5, & h6': {
    fontSize: '1rem',
    fontWeight: 600,
    color: theme.palette.text.primary,
    marginBottom: theme.spacing(1),
    marginTop: theme.spacing(1),
  },
  '& p': {
    marginBottom: theme.spacing(1.5),
    lineHeight: 1.7,
  },
  '& ul, & ol': {
    paddingLeft: theme.spacing(3),
    marginBottom: theme.spacing(1.5),
  },
  '& li': {
    marginBottom: theme.spacing(0.5),
    lineHeight: 1.6,
  },
  '& code': {
    fontFamily: 'monospace',
    backgroundColor: theme.palette.action.hover,
    padding: '2px 6px',
    borderRadius: (Number(theme.shape.borderRadius) || 4),
    fontSize: '0.875rem',
    color: theme.palette.text.primary,
  },
  '& pre': {
    backgroundColor: theme.palette.background.paper,
    border: `1px solid ${theme.palette.divider}`,
    padding: theme.spacing(2),
    borderRadius: (Number(theme.shape.borderRadius) || 4),
    overflowX: 'auto',
    marginBottom: theme.spacing(2),
    '& code': {
      backgroundColor: 'transparent',
      padding: 0,
      fontSize: '0.875rem',
    },
  },
  '& blockquote': {
    borderLeft: `4px solid ${theme.palette.primary.main}`,
    margin: 0,
    padding: theme.spacing(1, 2),
    backgroundColor: theme.palette.action.hover,
    borderRadius: (Number(theme.shape.borderRadius) || 4),
    marginBottom: theme.spacing(2),
    color: theme.palette.text.secondary,
  },
  '& table': {
    width: '100%',
    borderCollapse: 'collapse',
    marginBottom: theme.spacing(2),
    '& th, & td': {
      border: `1px solid ${theme.palette.divider}`,
      padding: theme.spacing(1, 1.5),
      textAlign: 'left',
    },
    '& th': {
      backgroundColor: theme.palette.action.hover,
      fontWeight: 600,
    },
  },
  '& hr': {
    border: 'none',
    borderTop: `1px solid ${theme.palette.divider}`,
    marginTop: theme.spacing(2),
    marginBottom: theme.spacing(2),
  },
}));
