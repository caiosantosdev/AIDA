import { useState } from 'react';
import { useNavigate, useLocation, type Location } from 'react-router-dom';
import { login } from '../../services/api';
import { setTokens } from '../../services/auth';
import { isValidEmailFormat } from '../../utils/validation';

export function useLogin() {
  const navigate = useNavigate();
  const location = useLocation();

  const searchParams = new URLSearchParams(location.search);
  const isSessionExpired = searchParams.get('expired') === 'true';

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(
    isSessionExpired ? 'Sua sessão expirou' : null
  );

  const [isSubmitting, setIsSubmitting] = useState(false);

  const isEmailValid = isValidEmailFormat(email);
  const isButtonDisabled = !isEmailValid || isSubmitting;

  const handleSubmit = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (isButtonDisabled) return;

    setIsSubmitting(true);
    setError(null);
    try {
      const response = await login(email.trim(), password);
      setTokens(response.accessToken, response.refreshToken);
      const from = (location.state as { from?: Location | string })?.from || '/';
      navigate(from as any, { replace: true });
    } catch {
      setError('e-mail ou senha incorretos');
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    email,
    setEmail,
    password,
    setPassword,
    error,
    isEmailValid,
    isButtonDisabled,
    isSubmitting,
    handleSubmit,
  };
}
