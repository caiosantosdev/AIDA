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
  emailError: null as string | null,
  onEmailBlur: vi.fn(),
  passwordInvalid: false,
  onPasswordBlur: vi.fn(),
  passwordRules: [
    { id: 'length' as const, label: 'Mínimo de 8 caracteres', met: false },
    { id: 'letter' as const, label: 'Ao menos uma letra', met: false },
    { id: 'digit' as const, label: 'Ao menos um número', met: false },
  ],
  confirmPasswordError: null as string | null,
  onConfirmPasswordBlur: vi.fn(),
  isButtonDisabled: true,
  isSubmitting: false,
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

  it('renders the mismatch error on the confirmation field', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({
      ...baseHookState,
      confirmPasswordError: 'As senhas não coincidem',
    });

    expect(renderComponent()).toContain('As senhas não coincidem');
  });

  it('renders the e-mail error on the e-mail field, outside the top alert', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({
      ...baseHookState,
      emailError: 'Já existe um usuário cadastrado com este e-mail.',
    });

    const html = renderComponent();

    expect(html).toContain('Já existe um usuário cadastrado com este e-mail.');
    expect(html).not.toContain('data-testid="signup-error"');
  });

  it('renders the password checklist as a polite live region with each rule', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);

    const html = renderComponent();

    expect(html).toMatch(/<ul[^>]*data-testid="signup-password-rules"[^>]*aria-live="polite"|<ul[^>]*aria-live="polite"[^>]*data-testid="signup-password-rules"/);
    expect(html).toContain('Mínimo de 8 caracteres');
    expect(html).toContain('Ao menos uma letra');
    expect(html).toContain('Ao menos um número');
  });

  it('announces each rule state as text, not only by color', () => {
    vi.spyOn(registrationModule, 'usePublicRegistrationEnabled').mockReturnValue(true);
    vi.spyOn(useSignupModule, 'useSignup').mockReturnValue({
      ...baseHookState,
      passwordRules: [
        { id: 'length', label: 'Mínimo de 8 caracteres', met: true },
        { id: 'letter', label: 'Ao menos uma letra', met: false },
        { id: 'digit', label: 'Ao menos um número', met: false },
      ],
    });

    const html = renderComponent();

    expect(html.match(/\(atendido\)/g)).toHaveLength(1);
    expect(html.match(/\(pendente\)/g)).toHaveLength(2);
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
