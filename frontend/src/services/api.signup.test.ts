import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { signup, getConfig, ApiError } from './api';
import { ensureLocalStorage } from '../test/mockLocalStorage';

ensureLocalStorage();

describe('signup and getConfig API', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('signup posts email and password to /auth/signup without Authorization header', async () => {
    localStorage.setItem('accessToken', 'old-token');
    const tokens = { accessToken: 'new-access', refreshToken: 'new-refresh' };
    const fetchMock = vi.fn().mockResolvedValue({ ok: true, json: vi.fn().mockResolvedValue(tokens) });
    vi.stubGlobal('fetch', fetchMock);

    const result = await signup('novo@tcc.edu.br', 'senha1234');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/auth/signup',
      expect.objectContaining({
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: 'novo@tcc.edu.br', password: 'senha1234' }),
      })
    );
    expect(result).toEqual(tokens);
  });

  it('signup rejects with ApiError carrying status and server message on 403', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: false,
      status: 403,
      statusText: 'Forbidden',
      json: vi.fn().mockResolvedValue({ error: 'O cadastro está encerrado no momento.' }),
    });
    vi.stubGlobal('fetch', fetchMock);

    await expect(signup('a@b.com', 'senha1234')).rejects.toMatchObject({
      name: 'ApiError',
      status: 403,
      message: 'O cadastro está encerrado no momento.',
    });
    await expect(signup('a@b.com', 'senha1234')).rejects.toBeInstanceOf(ApiError);
  });

  it('getConfig reads /config', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue({ publicRegistrationEnabled: true }),
    });
    vi.stubGlobal('fetch', fetchMock);

    const result = await getConfig();

    expect(fetchMock.mock.calls[0][0]).toBe('http://localhost:5299/api/config');
    expect(result).toEqual({ publicRegistrationEnabled: true });
  });
});
