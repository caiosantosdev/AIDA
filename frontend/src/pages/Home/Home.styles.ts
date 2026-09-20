import { styled } from '@mui/material/styles';
import { Box, Typography } from '@mui/material';

/**
 * Área principal da Home que ocupa o espaço restante ao lado da Sidebar.
 * Renderiza semanticamente como elemento <main>.
 */
export const HomeMain = styled('main')(() => ({
  flexGrow: 1,
  height: '100%',
  display: 'flex',
  flexDirection: 'column',
  position: 'relative',
}));

/**
 * Área centralizada vertical e horizontalmente para acomodar o título principal.
 */
export const HeroCenter = styled(Box)(() => ({
  flexGrow: 1,
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'center',
  flexDirection: 'column',
}));

/**
 * Título heroico da página inicial com peso 600 e alinhamento centralizado.
 */
export const HeroTitle = styled(Typography)(({ theme }) => ({
  fontWeight: 600,
  textAlign: 'center',
  paddingLeft: theme.spacing(4),
  paddingRight: theme.spacing(4),
  color: theme.palette.text.primary,
}));

/**
 * Container inferior da área de prompt que ancora o ChatInput.
 */
export const InputArea = styled(Box)(({ theme }) => ({
  paddingBottom: theme.spacing(4),
  paddingLeft: theme.spacing(2),
  paddingRight: theme.spacing(2),
  width: '100%',
  display: 'flex',
  justifyContent: 'center',
}));
