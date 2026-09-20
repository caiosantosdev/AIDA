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
