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
    expect(result.current.passwordsMismatch).toBe(true);

    await fill(result, 'novo@tcc.edu.br', 'curta1', 'curta1');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'novo@tcc.edu.br', 'somenteletras', 'somenteletras');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'novo@tcc.edu.br', '12345678', '12345678');
    expect(result.current.isButtonDisabled).toBe(true);

    await fill(result, 'invalido', 'senha1234', 'senha1234');
    expect(result.current.isButtonDisabled).toBe(true);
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

  it('shows the server message when the e-mail already exists (409)', async () => {
    vi.spyOn(api, 'signup').mockRejectedValue(
      new api.ApiError('Já existe um usuário cadastrado com este e-mail.', 409)
    );
    const { result, getLocation } = await mountHook();
    await fill(result, 'novo@tcc.edu.br', 'senha1234', 'senha1234');

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(result.current.error).toBe('Já existe um usuário cadastrado com este e-mail.');
    expect(getAccessToken()).toBeNull();
    expect(getLocation()).toBeNull();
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
