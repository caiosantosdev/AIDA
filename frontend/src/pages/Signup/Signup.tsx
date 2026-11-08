import React from 'react';
import { TextField } from '@mui/material';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import RadioButtonUncheckedIcon from '@mui/icons-material/RadioButtonUnchecked';
import { useNavigate } from 'react-router-dom';
import { useSignup } from './useSignup';
import { WaitingOverlay } from '../../components/WaitingOverlay';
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
  SignupPasswordRules,
  SignupPasswordRule,
  VisuallyHidden,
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
    emailError,
    onEmailBlur,
    passwordInvalid,
    onPasswordBlur,
    passwordRules,
    confirmPasswordError,
    onConfirmPasswordBlur,
    isSubmitting,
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
      <WaitingOverlay open={isSubmitting} message="Criando conta..." />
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
                onBlur={onEmailBlur}
                error={emailError !== null}
                helperText={emailError ?? undefined}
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
                onBlur={onPasswordBlur}
                error={passwordInvalid}
                helperText={
                  <SignupPasswordRules aria-live="polite" data-testid="signup-password-rules">
                    {passwordRules.map((rule) => (
                      <SignupPasswordRule key={rule.id} met={rule.met}>
                        {rule.met ? (
                          <CheckCircleIcon fontSize="inherit" aria-hidden="true" />
                        ) : (
                          <RadioButtonUncheckedIcon fontSize="inherit" aria-hidden="true" />
                        )}
                        <span>{rule.label}</span>
                        <VisuallyHidden>{rule.met ? '(atendido)' : '(pendente)'}</VisuallyHidden>
                      </SignupPasswordRule>
                    ))}
                  </SignupPasswordRules>
                }
                slotProps={{
                  htmlInput: { 'data-testid': 'signup-password-input' },
                  formHelperText: { component: 'div' },
                }}
                fullWidth
              />

              <TextField
                label="Confirmar senha"
                type="password"
                id="confirmPassword"
                name="confirmPassword"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                onBlur={onConfirmPasswordBlur}
                error={confirmPasswordError !== null}
                helperText={confirmPasswordError ?? undefined}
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
