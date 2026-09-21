import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { getApiBaseUrl, DEFAULT_API_BASE_URL, processCard } from './api';

describe('api service configuration', () => {
  beforeEach(() => {
    vi.unstubAllEnvs();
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

  it('normalizes trailing slashes and trims whitespace from configured URL', () => {
    vi.stubEnv('VITE_API_URL', '  http://custom-host:8080/api///  ');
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
      })
    );
  });
});
