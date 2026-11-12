import { styled } from '@mui/material/styles';
import { Box, Typography } from '@mui/material';

/**
 * Container flexível em tela cheia que envolve a barra lateral e a área de conteúdo da página.
 */
export const PageContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  width: '100%',
  height: '100%',
  backgroundColor: theme.palette.background.default,
}));

/**
 * Container raiz da aplicação que ocupa a janela inteira (viewport).
 */
export const AppContainer = styled(Box)(() => ({
  display: 'flex',
  height: '100vh',
  width: '100vw',
  overflow: 'hidden',
}));

/**
 * Área principal da página com suporte a rolagem vertical e preenchimento padrão.
 * Renderiza semanticamente como elemento <main>.
 */
export const PageMain = styled('main')(({ theme }) => ({
  flexGrow: 1,
  height: '100%',
  display: 'flex',
  flexDirection: 'column',
  overflowY: 'auto',
  padding: theme.spacing(4),
}));

/**
 * Limite de largura centralizado para o conteúdo da página.
 */
export const ContentContainer = styled(Box)(() => ({
  maxWidth: 1000,
  width: '100%',
  margin: '0 auto',
}));

/**
 * Tipografia de título de página semântica com peso 600 e cor primária de texto do tema.
 */
export const PageTitle = styled(Typography)(({ theme }) => ({
  fontWeight: 600,
  marginBottom: theme.spacing(1),
  color: theme.palette.text.primary,
}));

/**
 * Tipografia de apoio/descrição com cor secundária de texto e margem inferior padrão.
 */
export const PageSubtitle = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  marginBottom: theme.spacing(4),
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
