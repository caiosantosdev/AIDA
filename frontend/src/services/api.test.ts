import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { getApiBaseUrl, DEFAULT_API_BASE_URL, processCard, login } from './api';
import { ensureLocalStorage } from '../test/mockLocalStorage';

ensureLocalStorage();

describe('api service configuration', () => {
  beforeEach(() => {
    vi.unstubAllEnvs();
    localStorage.clear();
    localStorage.setItem('accessToken', 'mock-access-token');
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('falls back to default localhost URL when VITE_API_URL is not set', () => {
    vi.stubEnv('VITE_API_URL', '');
    expect(getApiBaseUrl()).toBe(DEFAULT_API_BASE_URL);
    expect(DEFAULT_API_BASE_URL).toBe('http://localhost:5299/api');
  });

  it('resolves dynamic backend URL when VITE_API_URL is configured', () => {
    vi.stubEnv('VITE_API_URL', 'http://custom-host:8080/api');
    expect(getApiBaseUrl()).toBe('http://custom-host:8080/api');
  });

  it('uses configured backend URL when executing API requests', async () => {
    vi.stubEnv('VITE_API_URL', 'http://custom-host:8080/api');
    const mockResponse = { ticket: '123' };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockResponse),
    });
    vi.stubGlobal('fetch', fetchMock);

    await processCard('test prompt');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://custom-host:8080/api/cards/process',
      expect.objectContaining({
        method: 'POST',
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
  });

  it('calls getProjectScopes and returns scope list', async () => {
    const mockScopes = [
      { value: 1, name: 'Frontend', label: 'Frontend' },
      { value: 5, name: 'Infra', label: 'Infraestrutura' },
    ];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockScopes),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getProjectScopes } = await import('./api');
    const result = await getProjectScopes();

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects/scopes',
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
    expect(result).toEqual(mockScopes);
  });

  it('calls createProject with payload and returns created project', async () => {
    const mockCreated = { id: 'p1', name: 'Proj 1', scope: 3, onboardingSessionId: 's1', createdAt: '2026-09-29' };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockCreated),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { createProject } = await import('./api');
    const result = await createProject({ name: 'Proj 1', scope: 3 });

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects',
      expect.objectContaining({
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ name: 'Proj 1', scope: 3 }),
      })
    );
    expect(result).toEqual(mockCreated);
  });

  it('calls getProjects and returns project list with chats attaching Authorization header', async () => {
    const mockProjects = [
      {
        id: 'p1',
        name: 'Sistema AIDA',
        scope: 3,
        chats: [{ id: 'c1', name: 'Chat 1', updatedAt: '2026-09-29T10:00:00Z' }],
        createdAt: '2026-09-29T10:00:00Z',
        updatedAt: '2026-09-29T10:00:00Z',
      },
    ];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockProjects),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getProjects } = await import('./api');
    const result = await getProjects();

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects',
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
    expect(result).toEqual(mockProjects);
  });

  it('calls updateProject with id and payload', async () => {
    const mockUpdated = { id: 'p1', name: 'Atualizado', scope: 2, updatedAt: '2026-09-29T12:00:00Z' };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockUpdated),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { updateProject } = await import('./api');
    const result = await updateProject('p1', { name: 'Atualizado', scope: 2 });

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects/p1',
      expect.objectContaining({
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ name: 'Atualizado', scope: 2 }),
      })
    );
    expect(result).toEqual(mockUpdated);
  });

  it('calls deleteProject with id', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      status: 204,
    });
    vi.stubGlobal('fetch', fetchMock);

    const { deleteProject } = await import('./api');
    await deleteProject('p1');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects/p1',
      expect.objectContaining({
        method: 'DELETE',
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
  });

  it('calls getProjectOnboarding with projectId', async () => {
    const mockSession = { id: 's1', projectId: 'p1', isCompleted: false, questions: [] };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockSession),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getProjectOnboarding } = await import('./api');
    const result = await getProjectOnboarding('p1');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects/p1/onboarding',
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
    expect(result).toEqual(mockSession);
  });

  it('calls completeProjectOnboarding with answers payload', async () => {
    const mockCompleted = { id: 's1', projectId: 'p1', isCompleted: true, questions: [] };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockCompleted),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { completeProjectOnboarding } = await import('./api');
    const answers = [{ questionId: 'q1', answerText: 'Ans 1' }];
    const result = await completeProjectOnboarding('p1', answers);

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/projects/p1/onboarding/complete',
      expect.objectContaining({
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ answers }),
      })
    );
    expect(result).toEqual(mockCompleted);
  });

  it('calls updateQuestionAnswer with questionId and answerText', async () => {
    const mockQuestion = { id: 'q1', questionText: 'Q1', answerText: 'Updated Ans', projectPart: 'Architecture', order: 1 };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockQuestion),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { updateQuestionAnswer } = await import('./api');
    const result = await updateQuestionAnswer('q1', 'Updated Ans');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/onboarding-questions/q1',
      expect.objectContaining({
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ answerText: 'Updated Ans' }),
      })
    );
    expect(result).toEqual(mockQuestion);
  });

  it('calls getChatTickets with chatId', async () => {
    const mockTickets = { chatId: 'c1', projectId: 'p1', userInput: 'Input', isAllChosen: true, drafts: [], chosenTickets: [] };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockTickets),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getChatTickets } = await import('./api');
    const result = await getChatTickets('c1');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/chats/c1/tickets',
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
    expect(result).toEqual(mockTickets);
  });

  it('calls chooseTicketDrafts with chatId and chosenDraftIds', async () => {
    const mockResponse = { chatId: 'c1', projectId: 'p1', userInput: 'Input', isAllChosen: true, drafts: [], chosenTickets: [] };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockResponse),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { chooseTicketDrafts } = await import('./api');
    const chosenDraftIds = ['d1', 'd2'];
    const result = await chooseTicketDrafts('c1', chosenDraftIds);

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/chats/c1/ticket-drafts/choose',
      expect.objectContaining({
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ chosenDraftIds }),
      })
    );
    expect(result).toEqual(mockResponse);
  });

  it('calls process with projectId and userInput', async () => {
    const mockResponse = { chatId: 'c1', questions: [{ id: 'q1', text: 'Q1', order: 1 }] };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockResponse),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { process } = await import('./api');
    const result = await process('p1', 'Minha demanda');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/cards/process',
      expect.objectContaining({
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ projectId: 'p1', userInput: 'Minha demanda' }),
      })
    );
    expect(result).toEqual(mockResponse);
  });

  it('calls getChatGrillMe with chatId', async () => {
    const mockGrillMe = {
      chatId: 'c1',
      demanda: 'Minha demanda',
      isPending: true,
      questions: [{ id: 'q1', order: 1, text: 'Q1', reason: 'R1', suggestedAnswer: 'S1' }],
    };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockGrillMe),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getChatGrillMe } = await import('./api');
    const result = await getChatGrillMe('c1');

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/chats/c1/grill-me',
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: 'Bearer mock-access-token',
        }),
      })
    );
    expect(result).toEqual(mockGrillMe);
  });

  it('calls concludeGrillMe with chatId and answers', async () => {
    const mockResponse = {
      status: 'Completed',
      currentRound: 1,
      maxRounds: 2,
      tickets: { chatId: 'c1', projectId: 'p1', userInput: 'Input', isAllChosen: false, drafts: [], chosenTickets: [] },
    };
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: vi.fn().mockResolvedValue(mockResponse),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { concludeGrillMe } = await import('./api');
    const answers = [{ questionId: 'q1', answer: 'Resposta 1' }];
    const result = await concludeGrillMe('c1', answers);

    expect(fetchMock).toHaveBeenCalledWith(
      'http://localhost:5299/api/chats/c1/grill-me-concluded',
      expect.objectContaining({
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer mock-access-token',
        },
        body: JSON.stringify({ answers }),
      })
    );
    expect(result).toEqual(mockResponse);
  });

  it('throws ApiError with status and errors on API failure', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: false,
      status: 400,
      statusText: 'Bad Request',
      json: vi.fn().mockResolvedValue({ error: 'Erro de validação', errors: ['Campo inválido'] }),
    });
    vi.stubGlobal('fetch', fetchMock);

    const { getChatGrillMe, ApiError } = await import('./api');
    await expect(getChatGrillMe('c1')).rejects.toThrow('Erro de validação');

    try {
      await getChatGrillMe('c1');
    } catch (err) {
      expect(err).toBeInstanceOf(ApiError);
      const apiErr = err as InstanceType<typeof ApiError>;
      expect(apiErr.status).toBe(400);
      expect(apiErr.errors).toEqual(['Campo inválido']);
    }
  });

  describe('request helper', () => {
    it('normalizes path without leading slash and builds full URL', async () => {
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue({ test: 'ok' }),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      const result = await request('custom/endpoint');

      expect(fetchMock).toHaveBeenCalledWith(
        'http://localhost:5299/api/custom/endpoint',
        expect.anything()
      );
      expect(result).toEqual({ test: 'ok' });
    });

    it('rejects when response contains invalid JSON on a 200 OK response', async () => {
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        status: 200,
        json: vi.fn().mockRejectedValue(new SyntaxError('Unexpected token in JSON')),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      await expect(request('/data')).rejects.toThrow('Unexpected token in JSON');
    });

    it('serializes object body and includes Content-Type alongside custom headers', async () => {
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue({ success: true }),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      await request('/test', {
        method: 'POST',
        headers: { 'X-Custom-Header': 'custom-val' },
        body: { foo: 'bar' },
      });

      expect(fetchMock).toHaveBeenCalledWith(
        'http://localhost:5299/api/test',
        expect.objectContaining({
          method: 'POST',
          headers: expect.objectContaining({
            'X-Custom-Header': 'custom-val',
            'Content-Type': 'application/json',
          }),
          body: JSON.stringify({ foo: 'bar' }),
        })
      );
    });

    it('handles 204 No Content returning undefined without calling json()', async () => {
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        status: 204,
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      const result = await request('/no-content', { method: 'DELETE' });

      expect(result).toBeUndefined();
    });

    it('attaches Bearer Authorization header when access token exists in localStorage', async () => {
      localStorage.setItem('accessToken', 'mock-jwt-token-xyz');
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue({ data: 123 }),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      await request('/protected-resource');

      expect(fetchMock).toHaveBeenCalledWith(
        'http://localhost:5299/api/protected-resource',
        expect.objectContaining({
          headers: expect.objectContaining({
            Authorization: 'Bearer mock-jwt-token-xyz',
          }),
        })
      );
    });

    it('does not attach Authorization header when access token is not in localStorage', async () => {
      localStorage.clear();
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue({ data: 123 }),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      await request('/public-or-unauthenticated-resource');

      expect(fetchMock).toHaveBeenCalledWith('http://localhost:5299/api/public-or-unauthenticated-resource');
    });

    it('does not attach Authorization header to auth routes even when access token exists', async () => {
      localStorage.setItem('accessToken', 'mock-jwt-token-xyz');
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue({ accessToken: 'new-acc', refreshToken: 'new-ref' }),
      });
      vi.stubGlobal('fetch', fetchMock);

      const { request } = await import('./api');
      await request('/auth/refresh', {
        method: 'POST',
        body: { refreshToken: 'ref-token' },
      });

      expect(fetchMock).toHaveBeenCalledWith(
        'http://localhost:5299/api/auth/refresh',
        expect.objectContaining({
          headers: expect.not.objectContaining({
            Authorization: expect.anything(),
          }),
        })
      );
    });

    it('calls login with email and password without Authorization header', async () => {
      localStorage.setItem('accessToken', 'old-token');
      const mockLoginResponse = { accessToken: 'new-token', refreshToken: 'new-refresh' };
      const fetchMock = vi.fn().mockResolvedValue({
        ok: true,
        json: vi.fn().mockResolvedValue(mockLoginResponse),
      });
      vi.stubGlobal('fetch', fetchMock);

      const result = await login('evaluator@domain.com', 'mypassword');

      expect(fetchMock).toHaveBeenCalledWith(
        'http://localhost:5299/api/auth/login',
        expect.objectContaining({
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({ email: 'evaluator@domain.com', password: 'mypassword' }),
        })
      );
      expect(result).toEqual(mockLoginResponse);
    });

    describe('401 automatic refresh and retry', () => {
      it('performs one refresh and one retry when a request answers 401', async () => {
        const { request } = await import('./api');
        localStorage.setItem('accessToken', 'expired-token');
        localStorage.setItem('refreshToken', 'valid-refresh');

        let callCount = 0;
        const fetchMock = vi.fn().mockImplementation((url: string) => {
          if (url.includes('/api/projects')) {
            callCount++;
            if (callCount === 1) {
              return Promise.resolve({
                ok: false,
                status: 401,
                statusText: 'Unauthorized',
                json: () => Promise.resolve({ error: 'Token expired' }),
              });
            }
            return Promise.resolve({
              ok: true,
              status: 200,
              json: () => Promise.resolve([{ id: 'p1', name: 'Project 1' }]),
            });
          }
          if (url.includes('/api/auth/refresh')) {
            return Promise.resolve({
              ok: true,
              status: 200,
              json: () => Promise.resolve({ accessToken: 'renewed-access', refreshToken: 'renewed-refresh' }),
            });
          }
          throw new Error(`Unexpected URL: ${url}`);
        });
        vi.stubGlobal('fetch', fetchMock);

        const result = await request('/projects');

        expect(result).toEqual([{ id: 'p1', name: 'Project 1' }]);
        expect(localStorage.getItem('accessToken')).toBe('renewed-access');
        expect(localStorage.getItem('refreshToken')).toBe('renewed-refresh');

        // Verify refresh call
        expect(fetchMock).toHaveBeenCalledWith(
          'http://localhost:5299/api/auth/refresh',
          expect.objectContaining({
            method: 'POST',
            body: JSON.stringify({ refreshToken: 'valid-refresh' }),
          })
        );

        // Verify retry had renewed token
        expect(fetchMock).toHaveBeenLastCalledWith(
          'http://localhost:5299/api/projects',
          expect.objectContaining({
            headers: expect.objectContaining({
              Authorization: 'Bearer renewed-access',
            }),
          })
        );
      });

      it('shares a single in-flight refresh call among concurrent 401 requests', async () => {
        const { request } = await import('./api');
        localStorage.setItem('accessToken', 'expired-token');
        localStorage.setItem('refreshToken', 'valid-refresh');

        let refreshCallCount = 0;
        const fetchMock = vi.fn().mockImplementation((url: string, init?: RequestInit) => {
          if (url.includes('/api/auth/refresh')) {
            refreshCallCount++;
            return new Promise((resolve) => {
              setTimeout(() => {
                resolve({
                  ok: true,
                  status: 200,
                  json: () => Promise.resolve({ accessToken: 'renewed-access', refreshToken: 'renewed-refresh' }),
                });
              }, 10);
            });
          }
          // Original requests fail with 401 first, then succeed with renewed token
          const authHeader = (init?.headers as Record<string, string> | undefined)?.Authorization;
          if (authHeader === 'Bearer renewed-access') {
            return Promise.resolve({
              ok: true,
              status: 200,
              json: () => Promise.resolve({ success: true, url }),
            });
          }
          return Promise.resolve({
            ok: false,
            status: 401,
            statusText: 'Unauthorized',
            json: () => Promise.resolve({ error: 'Expired' }),
          });
        });
        vi.stubGlobal('fetch', fetchMock);

        const [res1, res2] = await Promise.all([
          request('/projects'),
          request('/cards/process'),
        ]);

        expect(res1).toEqual({ success: true, url: 'http://localhost:5299/api/projects' });
        expect(res2).toEqual({ success: true, url: 'http://localhost:5299/api/cards/process' });
        expect(refreshCallCount).toBe(1);
      });

      it('does not produce infinite retry loop when retried request still answers 401', async () => {
        const { request } = await import('./api');
        localStorage.setItem('accessToken', 'expired-token');
        localStorage.setItem('refreshToken', 'valid-refresh');

        let projectCallCount = 0;
        const fetchMock = vi.fn().mockImplementation((url: string) => {
          if (url.includes('/api/projects')) {
            projectCallCount++;
            return Promise.resolve({
              ok: false,
              status: 401,
              statusText: 'Unauthorized',
              json: () => Promise.resolve({ error: 'Still unauthorized' }),
            });
          }
          if (url.includes('/api/auth/refresh')) {
            return Promise.resolve({
              ok: true,
              status: 200,
              json: () => Promise.resolve({ accessToken: 'new-acc', refreshToken: 'new-ref' }),
            });
          }
          throw new Error(`Unexpected URL: ${url}`);
        });
        vi.stubGlobal('fetch', fetchMock);

        await expect(request('/projects')).rejects.toThrow('Still unauthorized');
        expect(projectCallCount).toBe(2); // Initial + exactly 1 retry
      });

      it('clears stored tokens and redirects to /login?expired=true when refresh fails', async () => {
        const { request } = await import('./api');
        localStorage.setItem('accessToken', 'expired-token');
        localStorage.setItem('refreshToken', 'revoked-refresh');

        let redirectedUrl: string | null = null;
        vi.stubGlobal('window', {
          location: {
            set href(val: string) {
              redirectedUrl = val;
            },
            get href() {
              return redirectedUrl || '';
            },
          },
        });

        const fetchMock = vi.fn().mockImplementation((url: string) => {
          if (url.includes('/api/projects')) {
            return Promise.resolve({
              ok: false,
              status: 401,
              statusText: 'Unauthorized',
              json: () => Promise.resolve({ error: 'Unauthorized' }),
            });
          }
          if (url.includes('/api/auth/refresh')) {
            return Promise.resolve({
              ok: false,
              status: 401,
              statusText: 'Unauthorized',
              json: () => Promise.resolve({ error: 'Invalid refresh token' }),
            });
          }
          throw new Error(`Unexpected URL: ${url}`);
        });
        vi.stubGlobal('fetch', fetchMock);

        await expect(request('/projects')).rejects.toThrow();

        expect(localStorage.getItem('accessToken')).toBeNull();
        expect(localStorage.getItem('refreshToken')).toBeNull();
        expect(redirectedUrl).toBe('/login?expired=true');
      });
    });

    describe('logout', () => {
      it('calls logout route with refresh token and clears tokens', async () => {
        const { logout } = await import('./api');
        localStorage.setItem('accessToken', 'current-access');
        localStorage.setItem('refreshToken', 'current-refresh');

        const fetchMock = vi.fn().mockResolvedValue({
          ok: true,
          status: 204,
        });
        vi.stubGlobal('fetch', fetchMock);

        await logout();

        expect(fetchMock).toHaveBeenCalledWith(
          'http://localhost:5299/api/auth/logout',
          expect.objectContaining({
            method: 'POST',
            body: JSON.stringify({ refreshToken: 'current-refresh' }),
          })
        );
        expect(localStorage.getItem('accessToken')).toBeNull();
        expect(localStorage.getItem('refreshToken')).toBeNull();
      });

      it('clears local session even if the logout request fails', async () => {
        const { logout } = await import('./api');
        localStorage.setItem('accessToken', 'current-access');
        localStorage.setItem('refreshToken', 'current-refresh');

        const fetchMock = vi.fn().mockRejectedValue(new Error('Network error on logout'));
        vi.stubGlobal('fetch', fetchMock);

        await logout();

        expect(localStorage.getItem('accessToken')).toBeNull();
        expect(localStorage.getItem('refreshToken')).toBeNull();
      });
    });
  });
});




