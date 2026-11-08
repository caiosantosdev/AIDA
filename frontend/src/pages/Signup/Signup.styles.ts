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
