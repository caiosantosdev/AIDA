import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { MemoryRouter } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import Signup from './Signup';
import * as useSignupModule from './useSignup';
import * as registrationModule from '../../hooks/usePublicRegistrationEnabled';
import { ensureLocalStorage } from '../../test/mockLocalStorage';

ensureLocalStorage();

const baseHookState = {
  email: '',
  setEmail: vi.fn(),
  password: '',
  setPassword: vi.fn(),
  confirmPassword: '',
  setConfirmPassword: vi.fn(),
  error: null as string | null,
  passwordsMismatch: false,
  isButtonDisabled: true,
  handleSubmit: vi.fn(),
};

describe('Signup Component UI', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({ ...baseHookState });
  });

  const renderComponent = () =>
    renderToString(
      <MemoryRouter initialEntries={['/signup']}>
        <ThemeProvider theme={theme}>
          <Signup />
        </ThemeProvider>
      </MemoryRouter>
    );

  it('renders the form with e-mail, password, confirmation, "Cadastrar" and "Fazer Login" when registration is open', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);

    const html = renderComponent();

    expect(html).toContain('AIDA');
    expect(html).toContain('data-testid="signup-email-input"');
    expect(html).toContain('data-testid="signup-password-input"');
    expect(html).toContain('data-testid="signup-confirm-password-input"');
    expect(html).not.toContain('name="name"');
    expect(html).toContain('Cadastrar');
    expect(html).toContain('Fazer Login');
    expect(html).toContain('data-testid="signup-login-link"');
  });

  it('disables the submit button while the form is invalid and enables it when valid', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    const getButton = (html: string) => html.match(/<button[^>]*data-testid="signup-submit-btn"[^>]*>/)?.[0] ?? '';

    expect(getButton(renderComponent())).toContain('disabled');

    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({ ...baseHookState, isButtonDisabled: false });
    expect(getButton(renderComponent())).not.toContain('disabled');
  });

  it('renders the server error when present', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({ ...baseHookState, error: 'Já existe um usuário cadastrado com este e-mail.' });

    const html = renderComponent();

    expect(html).toContain('data-testid="signup-error"');
    expect(html).toContain('Já existe um usuário cadastrado com este e-mail.');
  });

  it('renders the mismatch hint when the confirmation differs', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({ ...baseHookState, passwordsMismatch: true });

    expect(renderComponent()).toContain('As senhas não coincidem');
  });

  it('renders "Cadastro encerrado" with the login link and no form when registration is closed', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(false);

    const html = renderComponent();

    expect(html).toContain('Cadastro encerrado');
    expect(html).toContain('Fazer Login');
    expect(html).not.toContain('data-testid="signup-form"');
    expect(html).not.toContain('data-testid="signup-submit-btn"');
  });

  it('renders neither the form nor the closed notice while the config is loading', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(null);

    const html = renderComponent();

    expect(html).not.toContain('Cadastro encerrado');
    expect(html).not.toContain('data-testid="signup-form"');
  });
});
