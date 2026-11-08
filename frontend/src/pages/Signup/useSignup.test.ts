import { describe, it, expect, vi, beforeEach } from 'vitest';
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter, Routes, Route, useLocation } from 'react-router-dom';
import { useSignup } from './useSignup';
import * as api from '../../services/api';
import { getAccessToken, getRefreshToken } from '../../services/auth';
import { ensureLocalStorage } from '../../test/mockLocalStorage';
import { ensureMockDom, makeEl } from '../../test/mockDom';

ensureLocalStorage();
ensureMockDom();

describe('useSignup hook', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.restoreAllMocks();
  });

  async function mountHook() {
    const result = { current: undefined as unknown as ReturnType<typeof useSignup> };
    let capturedLocation: { pathname: string } | null = null;

    function TestComponent() {
      result.current = useSignup();
      return null;
    }
    function LocationTracker() {
      capturedLocation = useLocation();
      return null;
    }

    const root = createRoot(makeEl('div') as unknown as Element);
    await React.act(async () => {
      root.render(
        React.createElement(
          MemoryRouter,
          { initialEntries: ['/signup'] },
          React.createElement(
            Routes,
            null,
            React.createElement(Route, { path: '/signup', element: React.createElement(TestComponent) }),
            React.createElement(Route, { path: '*', element: React.createElement(LocationTracker) })
          )
        )
      );
    });
    return { result, getLocation: () => capturedLocation };
  }

  async function fill(
    result: { current: ReturnType<typeof useSignup> },
    email: string,
    password: string,
    confirmPassword: string
  ) {
    await React.act(async () => {
      result.current.setEmail(email);
      result.current.setPassword(password);
      result.current.setConfirmPassword(confirmPassword);
    });
  }

  it('starts with empty fields and submission disabled', async () => {
    const { result } = await mountHook();

    expect(result.current.email).toBe('');
    expect(result.current.error).toBeNull();
    expect(result.current.isButtonDisabled).toBe(true);
  });

  it('enables submission only for valid e-mail, strong password and matching confirmation', async () => {
    const { result } = await mountHook();

    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'senha1234');
    expect(result.current.isButtonDisabled).toBe(false);

    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'diferente123');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'novo@tcc.edu.br', 'curta1', 'curta1');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'novo@tcc.edu.br', 'somenteletras', 'somenteletras');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'novo@tcc.edu.br', '12345678', '12345678');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'invalido', 'senha1234', 'senha1234');
    expect(result.current.isButtonDisabled).toBe(true);
  });

  it('shows no field error before the first blur, even for invalid values', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.setEmail('invalido');
    });

    expect(result.current.emailError).toBeNull();
    expect(result.current.passwordInvalid).toBe(false);
  });

  it('shows the required message after blurring an empty e-mail', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.onEmailBlur();
    });

    expect(result.current.emailError).toBe('O e-mail é obrigatório.');
  });

  it('after the e-mail blur, the error follows typing in real time', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.setEmail('novo');
      result.current.onEmailBlur();
    });
    expect(result.current.emailError).toBe('O formato do e-mail é inválido.');

    await React.act(async () => {
      result.current.setEmail('novo@tcc.edu.br');
    });
    expect(result.current.emailError).toBeNull();
  });

  it('flags the password as invalid only after its blur, and clears it when fixed', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.setPassword('curta');
      result.current.onPasswordBlur();
    });
    expect(result.current.passwordInvalid).toBe(true);

    await React.act(async () => {
      result.current.setPassword('senha1234');
    });
    expect(result.current.passwordInvalid).toBe(false);
  });

  it('exposes the password rules with their live state, even before blur', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.setPassword('abc');
    });

    expect(result.current.passwordRules.map((r) => [r.id, r.met])).toEqual([
      ['length', false],
      ['letter', true],
      ['digit', false],
    ]);
  });

  it('shows no mismatch error before the confirmation blur', async () => {
    const { result } = await mountHook();
    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'diferente123');

    expect(result.current.confirmPasswordError).toBeNull();
  });

  it('after the confirmation blur, the mismatch reacts to editing either password field', async () => {
    const { result } = await mountHook();
    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'diferente123');
    await React.act(async () => {
      result.current.onConfirmPasswordBlur();
    });
    expect(result.current.confirmPasswordError).toBe('As senhas não coincidem');

    await React.act(async () => {
      result.current.setPassword('diferente123');
    });
    expect(result.current.confirmPasswordError).toBeNull();

    await React.act(async () => {
      result.current.setConfirmPassword('outra12345');
    });
    expect(result.current.confirmPasswordError).toBe('As senhas não coincidem');
  });

  it('flags an empty confirmation after blur when a password was typed', async () => {
    const { result } = await mountHook();
    await React.act(async () => {
      result.current.setPassword('senha1234');
      result.current.onConfirmPasswordBlur();
    });

    expect(result.current.confirmPasswordError).toBe('As senhas não coincidem');
  });

  it('stores tokens and navigates to "/" after a successful signup (auto-login)', async () => {
    vi.spyOn(api, 'signup').mockResolvedValue({ accessToken: 'acc-1', refreshToken: 'ref-1' });
    const { result, getLocation } = await mountHook();
    await fill(result, ' novo@tcc.edu.br ', 'senha1234', 'senha1234');

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(api.signup).toHaveBeenCalledWith('novo@tcc.edu.br', 'senha1234');
    expect(getAccessToken()).toBe('acc-1');
    expect(getRefreshToken()).toBe('ref-1');
    expect(getLocation()?.pathname).toBe('/');
  });

  describe('when the server rejects the e-mail as already registered (409)', () => {
    const DUPLICATE = 'Já existe um usuário cadastrado com este e-mail.';

    async function submitDuplicate() {
      vi.spyOn(api, 'signup').mockRejectedValue(new api.ApiError(DUPLICATE, 409));
      const mounted = await mountHook();
      await fill(mounted.result, 'novo@tcc.edu.br', 'senha1234', 'senha1234');
      await React.act(async () => {
        await mounted.result.current.handleSubmit();
      });
      return mounted;
    }

    it('shows the message on the e-mail field, not in the top alert', async () => {
      const { result, getLocation } = await submitDuplicate();

      expect(result.current.emailError).toBe(DUPLICATE);
      expect(result.current.error).toBeNull();
      expect(getAccessToken()).toBeNull();
      expect(getLocation()).toBeNull();
    });

    it('keeps the button disabled while the e-mail is the rejected one', async () => {
      const { result } = await submitDuplicate();

      expect(result.current.isButtonDisabled).toBe(true);
    });

    it('clears the error and re-enables the button once the e-mail is edited', async () => {
      const { result } = await submitDuplicate();
      await React.act(async () => {
        result.current.setEmail('outro@tcc.edu.br');
      });

      expect(result.current.emailError).toBeNull();
      expect(result.current.isButtonDisabled).toBe(false);
    });

    it('treats the rejected e-mail case- and whitespace-insensitively', async () => {
      const { result } = await submitDuplicate();
      await React.act(async () => {
        result.current.setEmail(' NOVO@tcc.edu.br ');
      });

      expect(result.current.emailError).toBe(DUPLICATE);
      expect(result.current.isButtonDisabled).toBe(true);
    });
  });

  it('shows the server message when registration is closed (403)', async () => {
    vi.spyOn(api, 'signup').mockRejectedValue(new api.ApiError('O cadastro está encerrado no momento.', 403));
    const { result } = await mountHook();
    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'senha1234');

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(result.current.error).toBe('O cadastro está encerrado no momento.');
  });

  it('shows a generic message for unexpected failures', async () => {
    vi.spyOn(api, 'signup').mockRejectedValue(new Error('network down'));
    const { result } = await mountHook();
    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'senha1234');

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(result.current.error).toBe('Não foi possível concluir o cadastro. Tente novamente.');
  });
});
