import { styled } from '@mui/material/styles';
import { Box, Typography, Button } from '@mui/material';
import { PageTitle, PageSubtitle } from '../../styles/common.styles';

/**
 * Container principal que centraliza o formulário de login na tela inteira.
 * Renderiza semanticamente como elemento <main>.
 */
export const LoginMain = styled('main')(({ theme }) => ({
  flexGrow: 1,
  height: '100%',
  width: '100%',
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'center',
  backgroundColor: theme.palette.background.default,
  padding: theme.spacing(2),
}));

/**
 * Cartão centralizado que encapsula os campos e ações de autenticação.
 */
export const LoginCard = styled(Box)(({ theme }) => ({
  width: '100%',
  maxWidth: 420,
  padding: theme.spacing(4),
  backgroundColor: theme.palette.background.paper,
  borderRadius: 8,
  boxShadow: theme.shadows[1],
  display: 'flex',
  flexDirection: 'column',
}));

/**
 * Título principal da tela de login (AIDA).
 */
export const LoginTitle = styled(PageTitle)({
  textAlign: 'center',
});

/**
 * Subtítulo explicativo com orientação para o usuário.
 */
export const LoginSubtitle = styled(PageSubtitle)(({ theme }) => ({
  textAlign: 'center',
  marginBottom: theme.spacing(3),
}));

/**
 * Formulário com disposição vertical dos campos e botão.
 */
export const LoginForm = styled('form')(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(2.5),
  width: '100%',
}));

/**
 * Botão principal de envio com estilo do tema oficial.
 */
export const SubmitButton = styled(Button)(({ theme }) => ({
  marginTop: theme.spacing(1),
  paddingTop: theme.spacing(1.2),
  paddingBottom: theme.spacing(1.2),
  fontWeight: 600,
}));

/**
 * Mensagem de erro genérica exibida em caso de falha de autenticação.
 */
export const LoginError = styled(Typography)(({ theme }) => ({
  color: theme.palette.error.main,
  fontSize: '0.875rem',
  textAlign: 'center',
  marginBottom: theme.spacing(1),
}));

/**
 * Texto clicável que leva o usuário para a tela de cadastro (visível só com o cadastro aberto).
 */
export const SignupLink = styled(Button)(({ theme }) => ({
  alignSelf: 'center',
  marginTop: theme.spacing(2),
  textTransform: 'none',
  fontSize: '0.875rem',
}));
