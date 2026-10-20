import { useState } from 'react';
import { useNavigate, useLocation, type Location } from 'react-router-dom';
import { login } from '../../services/api';
import { setTokens } from '../../services/auth';
import { isValidEmailFormat } from '../../utils/validation';

export function useLogin() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);

  const navigate = useNavigate();
  const location = useLocation();

  const isEmailValid = isValidEmailFormat(email);
  const isButtonDisabled = !isEmailValid;

  const handleSubmit = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (isButtonDisabled) return;

    try {
      const response = await login(email.trim(), password);
      setTokens(response.accessToken, response.refreshToken);
      const from = (location.state as { from?: Location | string })?.from || '/';
      navigate(from as any, { replace: true });
    } catch {
      setError('e-mail ou senha incorretos');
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
    handleSubmit,
  };
}
