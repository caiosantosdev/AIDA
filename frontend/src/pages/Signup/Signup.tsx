import React from 'react';
import { TextField } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useSignup } from './useSignup';
import { usePublicRegistrationEnabled } from '../../hooks/usePublicRegistrationEnabled';
import {
  SignupMain,
  SignupCard,
  SignupTitle,
  SignupSubtitle,
  SignupForm,
  SignupSubmitButton,
  SignupError,
  SignupNotice,
  SignupLoginLink,
} from './Signup.styles';

export const Signup: React.FC = () => {
  const navigate = useNavigate();
  const registrationEnabled = usePublicRegistrationEnabled();
  const {
    email,
    setEmail,
    password,
    setPassword,
    confirmPassword,
    setConfirmPassword,
    error,
    passwordsMismatch,
    isButtonDisabled,
    handleSubmit,
  } = useSignup();

  const loginLink = (
    <SignupLoginLink
      type="button"
      variant="text"
      onClick={() => navigate('/login')}
      data-testid="signup-login-link"
    >
      Fazer Login
    </SignupLoginLink>
  );

  return (
    <SignupMain>
      <SignupCard>
        <SignupTitle variant="h5">AIDA</SignupTitle>

        {registrationEnabled === false && (
          <>
            <SignupNotice role="status" data-testid="signup-closed-notice">
              Cadastro encerrado
            </SignupNotice>
            {loginLink}
          </>
        )}

        {registrationEnabled === true && (
          <>
            <SignupSubtitle variant="body2">
              Crie sua conta para acessar seus projetos
            </SignupSubtitle>

            {error && (
              <SignupError role="alert" data-testid="signup-error">
                {error}
              </SignupError>
            )}

            <SignupForm onSubmit={handleSubmit} data-testid="signup-form">
              <TextField
                label="E-mail"
                type="email"
                id="email"
                name="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                fullWidth
                autoFocus
                slotProps={{ htmlInput: { 'data-testid': 'signup-email-input' } }}
              />

              <TextField
                label="Senha"
                type="password"
                id="password"
                name="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                helperText="Mínimo de 8 caracteres, com letra e número"
                fullWidth
                slotProps={{ htmlInput: { 'data-testid': 'signup-password-input' } }}
              />

              <TextField
                label="Confirmar senha"
                type="password"
                id="confirmPassword"
                name="confirmPassword"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                error={passwordsMismatch}
                helperText={passwordsMismatch ? 'As senhas não coincidem' : undefined}
                fullWidth
                slotProps={{ htmlInput: { 'data-testid': 'signup-confirm-password-input' } }}
              />

              <SignupSubmitButton
                type="submit"
                variant="contained"
                color="primary"
                fullWidth
                disabled={isButtonDisabled}
                data-testid="signup-submit-btn"
              >
                Cadastrar
              </SignupSubmitButton>
            </SignupForm>

            {loginLink}
          </>
        )}
      </SignupCard>
    </SignupMain>
  );
};

export default Signup;
