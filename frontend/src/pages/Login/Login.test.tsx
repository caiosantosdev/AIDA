import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { MemoryRouter } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import Login from './Login';
import * as useLoginModule from './useLogin';
import * as registrationModule from '../../hooks/usePublicRegistrationEnabled';
import { ensureLocalStorage } from '../../test/mockLocalStorage';

ensureLocalStorage();

describe('Login Component UI', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.restoreAllMocks();
  });

  const renderComponent = () => {
    return renderToString(
      <MemoryRouter initialEntries={['/login']}>
        <ThemeProvider theme={theme}>
          <Login />
        </ThemeProvider>
      </MemoryRouter>
    );
  };

  const getSubmitButtonHtml = (html: string) => {
    return html.match(/<button[^>]*data-testid="login-submit-btn"[^>]*>/)?.[0] || '';
  };

  it('renders default state with email field, disabled submit button, and no password field', () => {
    const html = renderComponent();
    const buttonHtml = getSubmitButtonHtml(html);

    expect(html).toContain('AIDA');
    expect(html).toContain('Entre com seu e-mail para acessar seus projetos');
    expect(html).toContain('data-testid="email-input"');
    expect(html).toContain('Entrar');
    expect(buttonHtml).toContain('disabled');
    expect(html).not.toContain('data-testid="password-input"');
    expect(html).not.toContain('data-testid="login-error"');
  });

  it('renders password field and enables submit button when e-mail format is valid', () => {
    vi.spyOn(useLoginModule, 'useLogin').mockReturnValue({
      email: 'avaliador@tcc.edu.br',
      setEmail: vi.fn(),
      password: '',
      setPassword: vi.fn(),
      error: null,
      isEmailValid: true,
      isButtonDisabled: false,
      isSubmitting: false,
      handleSubmit: vi.fn(),
    });

    const html = renderComponent();
    const buttonHtml = getSubmitButtonHtml(html);

    expect(html).toContain('data-testid="email-input"');
    expect(html).toContain('data-testid="password-input"');
    expect(buttonHtml).not.toContain('disabled');
  });

  it('renders generic error message when error state exists', () => {
    vi.spyOn(useLoginModule, 'useLogin').mockReturnValue({
      email: 'avaliador@tcc.edu.br',
      setEmail: vi.fn(),
      password: 'senhaIncorreta',
      setPassword: vi.fn(),
      error: 'e-mail ou senha incorretos',
      isEmailValid: true,
      isButtonDisabled: false,
      isSubmitting: false,
      handleSubmit: vi.fn(),
    });

    const html = renderComponent();

    expect(html).toContain('data-testid="login-error"');
    expect(html).toContain('e-mail ou senha incorretos');
  });

  it('renders "Sua sessão expirou" message when session has expired', () => {
    vi.spyOn(useLoginModule, 'useLogin').mockReturnValue({
      email: '',
      setEmail: vi.fn(),
      password: '',
      setPassword: vi.fn(),
      error: 'Sua sessão expirou',
      isEmailValid: false,
      isButtonDisabled: true,
      isSubmitting: false,
      handleSubmit: vi.fn(),
    });

    const html = renderComponent();

    expect(html).toContain('data-testid="login-error"');
    expect(html).toContain('Sua sessão expirou');
  });

  it('shows the "Criar conta" link only when public registration is open', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    const openHtml = renderComponent();
    expect(openHtml).toContain('Criar conta');
    expect(openHtml).toContain('data-testid="login-signup-link"');

    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(false);
    expect(renderComponent()).not.toContain('Criar conta');

    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(null);
    expect(renderComponent()).not.toContain('Criar conta');
  });
});
