import { describe, it, expect, vi, beforeEach } from 'vitest';
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter, Routes, Route, useLocation } from 'react-router-dom';
import { useLogin } from './useLogin';
import * as api from '../../services/api';
import { getAccessToken, getRefreshToken } from '../../services/auth';
import { ensureLocalStorage } from '../../test/mockLocalStorage';
import { ensureMockDom, makeEl } from '../../test/mockDom';

ensureLocalStorage();
ensureMockDom();

describe('useLogin hook', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.restoreAllMocks();
  });

  function renderLoginHook(initialEntries: any[] = ['/login']) {
    const result = { current: undefined as unknown as ReturnType<typeof useLogin> };
    let capturedLocation: any = null;

    function TestComponent() {
      result.current = useLogin();
      return null;
    }

    function LocationTracker() {
      capturedLocation = useLocation();
      return null;
    }

    const rootEl = makeEl('div');
    const root = createRoot(rootEl as unknown as Element);

    return {
      result,
      getCapturedLocation: () => capturedLocation,
      mount: async () => {
        await React.act(async () => {
          root.render(
            React.createElement(
              MemoryRouter,
              { initialEntries },
              React.createElement(
                Routes,
                null,
                React.createElement(Route, { path: '/login', element: React.createElement(TestComponent) }),
                React.createElement(Route, { path: '*', element: React.createElement(LocationTracker) })
              )
            )
          );
        });
      },
    };
  }

  it('initializes with empty fields and disabled submission', async () => {
    const { result, mount } = renderLoginHook();
    await mount();

    expect(result.current.email).toBe('');
    expect(result.current.password).toBe('');
    expect(result.current.isEmailValid).toBe(false);
    expect(result.current.isButtonDisabled).toBe(true);
    expect(result.current.error).toBeNull();
  });

  it('initializes with "Sua sessão expirou" error message when landing with ?expired=true', async () => {
    const { result, mount } = renderLoginHook(['/login?expired=true']);
    await mount();

    expect(result.current.error).toBe('Sua sessão expirou');
  });

  it('keeps submission disabled for invalid e-mail formats', async () => {
    const { result, mount } = renderLoginHook();
    await mount();

    await React.act(async () => {
      result.current.setEmail('invalid-email');
    });
    expect(result.current.isEmailValid).toBe(false);
    expect(result.current.isButtonDisabled).toBe(true);

    await React.act(async () => {
      result.current.setEmail('@domain.com');
    });
    expect(result.current.isEmailValid).toBe(false);
    expect(result.current.isButtonDisabled).toBe(true);
  });

  it('enables button when e-mail format is valid', async () => {
    const { result, mount } = renderLoginHook();
    await mount();

    await React.act(async () => {
      result.current.setEmail('avaliador@tcc.edu.br');
    });
    expect(result.current.isEmailValid).toBe(true);
    expect(result.current.isButtonDisabled).toBe(false);
  });

  it('sets generic error "e-mail ou senha incorretos" on failed login', async () => {
    vi.spyOn(api, 'login').mockRejectedValue(new Error('401 Unauthorized'));

    const { result, mount, getCapturedLocation } = renderLoginHook();
    await mount();

    await React.act(async () => {
      result.current.setEmail('avaliador@tcc.edu.br');
      result.current.setPassword('senhaErrada');
    });

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(api.login).toHaveBeenCalledWith('avaliador@tcc.edu.br', 'senhaErrada');
    expect(result.current.error).toBe('e-mail ou senha incorretos');
    expect(getCapturedLocation()).toBeNull();
    expect(getAccessToken()).toBeNull();
    expect(getRefreshToken()).toBeNull();
  });

  it('stores tokens in localStorage and redirects to original route preserving search and hash on success', async () => {
    const mockAuthResponse = {
      accessToken: 'access-jwt-123',
      refreshToken: 'refresh-jwt-456',
    };
    vi.spyOn(api, 'login').mockResolvedValue(mockAuthResponse);

    const fromLocation = {
      pathname: '/context-cards',
      search: '?filter=priority',
      hash: '#section-2',
    };

    const { result, mount, getCapturedLocation } = renderLoginHook([
      {
        pathname: '/login',
        state: { from: fromLocation },
      },
    ]);
    await mount();

    await React.act(async () => {
      result.current.setEmail('avaliador@tcc.edu.br');
      result.current.setPassword('senhaCorreta');
    });

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(api.login).toHaveBeenCalledWith('avaliador@tcc.edu.br', 'senhaCorreta');
    expect(getAccessToken()).toBe('access-jwt-123');
    expect(getRefreshToken()).toBe('refresh-jwt-456');
    expect(result.current.error).toBeNull();

    const dest = getCapturedLocation();
    expect(dest).not.toBeNull();
    expect(dest.pathname).toBe('/context-cards');
    expect(dest.search).toBe('?filter=priority');
    expect(dest.hash).toBe('#section-2');
  });

  it('falls back to "/" redirect on success when no from state is provided', async () => {
    const mockAuthResponse = {
      accessToken: 'access-fallback-123',
      refreshToken: 'refresh-fallback-456',
    };
    vi.spyOn(api, 'login').mockResolvedValue(mockAuthResponse);

    const { result, mount, getCapturedLocation } = renderLoginHook(['/login']);
    await mount();

    await React.act(async () => {
      result.current.setEmail('avaliador@tcc.edu.br');
      result.current.setPassword('senhaCorreta');
    });

    await React.act(async () => {
      await result.current.handleSubmit();
    });

    expect(getAccessToken()).toBe('access-fallback-123');
    expect(getRefreshToken()).toBe('refresh-fallback-456');

    const dest = getCapturedLocation();
    expect(dest).not.toBeNull();
    expect(dest.pathname).toBe('/');
  });
});
