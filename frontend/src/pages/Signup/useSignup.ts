import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { signup, ApiError } from '../../services/api';
import { setTokens } from '../../services/auth';
import { isValidEmailFormat, isValidPasswordFormat } from '../../utils/validation';

export const SIGNUP_GENERIC_ERROR = 'Não foi possível concluir o cadastro. Tente novamente.';

export function useSignup() {
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const passwordsMismatch = confirmPassword.length > 0 && password !== confirmPassword;
  const isFormValid =
    isValidEmailFormat(email) &&
    isValidPasswordFormat(password) &&
    password === confirmPassword;
  const isButtonDisabled = !isFormValid || isSubmitting;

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
      setError(err instanceof ApiError ? err.message : SIGNUP_GENERIC_ERROR);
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
    passwordsMismatch,
    isButtonDisabled,
    handleSubmit,
  };
}
