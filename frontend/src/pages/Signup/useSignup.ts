import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { signup, ApiError } from '../../services/api';
import { setTokens } from '../../services/auth';
import {
  evaluatePasswordRules,
  getEmailError,
  isValidEmailFormat,
  isValidPasswordFormat,
} from '../../utils/validation';

export const SIGNUP_GENERIC_ERROR = 'Não foi possível concluir o cadastro. Tente novamente.';

export const PASSWORDS_MISMATCH_MESSAGE = 'As senhas não coincidem';

const normalizeEmail = (email: string) => email.trim().toLowerCase();

export function useSignup() {
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [emailTouched, setEmailTouched] = useState(false);
  const [passwordTouched, setPasswordTouched] = useState(false);
  const [confirmPasswordTouched, setConfirmPasswordTouched] = useState(false);

  const [rejectedEmail, setRejectedEmail] = useState<{ email: string; message: string } | null>(null);

  const emailIsRejected = rejectedEmail !== null && normalizeEmail(email) === rejectedEmail.email;
  const emailError = emailIsRejected
    ? rejectedEmail.message
    : emailTouched
      ? getEmailError(email)
      : null;
  const passwordInvalid = passwordTouched && !isValidPasswordFormat(password);
  const passwordRules = evaluatePasswordRules(password);
  const confirmPasswordError =
    confirmPasswordTouched && password !== confirmPassword ? PASSWORDS_MISMATCH_MESSAGE : null;

  const isFormValid =
    isValidEmailFormat(email) &&
    isValidPasswordFormat(password) &&
    password === confirmPassword;
  const isButtonDisabled = !isFormValid || emailIsRejected || isSubmitting;

  const handleSubmit = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (isButtonDisabled) return;

    setIsSubmitting(true);
    setError(null);
    try {
      const response = await signup(email.trim(), password);
      setTokens(response.accessToken, response.refreshToken);
      navigate('/', { replace: true });
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) {
        setRejectedEmail({ email: normalizeEmail(email), message: err.message });
      } else {
        setError(err instanceof ApiError ? err.message : SIGNUP_GENERIC_ERROR);
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    email,
    setEmail,
    password,
    setPassword,
    confirmPassword,
    setConfirmPassword,
    error,
    emailError,
    onEmailBlur: () => setEmailTouched(true),
    passwordInvalid,
    onPasswordBlur: () => setPasswordTouched(true),
    passwordRules,
    confirmPasswordError,
    onConfirmPasswordBlur: () => setConfirmPasswordTouched(true),
    isButtonDisabled,
    isSubmitting,
    handleSubmit,
  };
}
