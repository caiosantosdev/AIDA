import React from 'react';
import { TextField } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useLogin } from './useLogin';
import { WaitingOverlay } from '../../components/WaitingOverlay';
import { usePublicRegistrationEnabled } from '../../hooks/usePublicRegistrationEnabled';
import {
  LoginMain,
  LoginCard,
  LoginTitle,
  LoginSubtitle,
  LoginForm,
  SubmitButton,
  LoginError,
  SignupLink,
} from './Login.styles';

export const Login: React.FC = () => {
  const navigate = useNavigate();
  const registrationEnabled = usePublicRegistrationEnabled();
  const {
    email,
    setEmail,
    password,
    setPassword,
    error,
    isEmailValid,
    isButtonDisabled,
    isSubmitting,
    handleSubmit,
  } = useLogin();

  return (
    <LoginMain>
      <WaitingOverlay open={isSubmitting} message="Entrando..." />
      <LoginCard>
        <LoginTitle variant="h5">AIDA</LoginTitle>
        <LoginSubtitle variant="body2">
          Entre com seu e-mail para acessar seus projetos
        </LoginSubtitle>

        {error && (
          <LoginError role="alert" data-testid="login-error">
            {error}
          </LoginError>
        )}

        <LoginForm onSubmit={handleSubmit} data-testid="login-form">
          <TextField
            label="E-mail"
            type="email"
            id="email"
            name="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            fullWidth
            autoFocus
            slotProps={{
              htmlInput: {
                'data-testid': 'email-input',
              },
            }}
          />

          {isEmailValid && (
            <TextField
              label="Senha"
              type="password"
              id="password"
              name="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              fullWidth
              autoFocus
              slotProps={{
                htmlInput: {
                  'data-testid': 'password-input',
                },
              }}
            />
          )}

          <SubmitButton
            type="submit"
            variant="contained"
            color="primary"
            fullWidth
            disabled={isButtonDisabled}
            data-testid="login-submit-btn"
          >
            Entrar
          </SubmitButton>
        </LoginForm>

        {registrationEnabled === true && (
          <SignupLink
            type="button"
            variant="text"
            onClick={() => navigate('/signup')}
            data-testid="login-signup-link"
          >
            Criar conta
          </SignupLink>
        )}
      </LoginCard>
    </LoginMain>
  );
};

export default Login;
