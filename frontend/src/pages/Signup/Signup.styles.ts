import { styled } from '@mui/material/styles';
import { Button, Typography } from '@mui/material';
import {
  LoginMain,
  LoginCard,
  LoginTitle,
  LoginSubtitle,
  LoginForm,
  SubmitButton,
  LoginError,
} from '../Login/Login.styles';

/**
 * Container principal que centraliza a tela de cadastro (mesmo padrão visual do login).
 */
export const SignupMain = styled(LoginMain)({});

/**
 * Cartão centralizado que encapsula os campos e ações de cadastro.
 */
export const SignupCard = styled(LoginCard)({});

/**
 * Título principal da tela de cadastro (AIDA).
 */
export const SignupTitle = styled(LoginTitle)({});

/**
 * Subtítulo explicativo com orientação para o usuário.
 */
export const SignupSubtitle = styled(LoginSubtitle)({});

/**
 * Formulário com disposição vertical dos campos e botão.
 */
export const SignupForm = styled(LoginForm)({});

/**
 * Botão principal de envio do cadastro.
 */
export const SignupSubmitButton = styled(SubmitButton)({});

/**
 * Mensagem de erro exibida quando o cadastro é recusado pelo backend.
 */
export const SignupError = styled(LoginError)({});

/**
 * Aviso exibido quando o cadastro público está encerrado.
 */
export const SignupNotice = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  textAlign: 'center',
  marginBottom: theme.spacing(2),
}));

/**
 * Texto clicável que leva o usuário de volta para a tela de login.
 */
export const SignupLoginLink = styled(Button)(({ theme }) => ({
  alignSelf: 'center',
  marginTop: theme.spacing(2),
  textTransform: 'none',
  fontSize: '0.875rem',
}));

/**
 * Lista de requisitos da senha, atualizada em tempo real conforme o usuário digita.
 */
export const SignupPasswordRules = styled('ul')(({ theme }) => ({
  listStyle: 'none',
  margin: 0,
  padding: 0,
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(0.25),
}));

/**
 * Item da lista de requisitos; a cor reflete se o requisito já foi atendido.
 */
export const SignupPasswordRule = styled('li', {
  shouldForwardProp: (prop) => prop !== 'met',
})<{ met: boolean }>(({ theme, met }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(0.5),
  color: met ? theme.palette.success.main : theme.palette.text.secondary,
}));

/**
 * Texto acessível apenas para leitores de tela (estado do requisito sem depender da cor).
 */
export const VisuallyHidden = styled('span')({
  position: 'absolute',
  width: 1,
  height: 1,
  margin: -1,
  padding: 0,
  overflow: 'hidden',
  clip: 'rect(0, 0, 0, 0)',
  whiteSpace: 'nowrap',
  border: 0,
});
