import { describe, it, expect, beforeEach } from 'vitest';
import { ensureLocalStorage } from '../test/mockLocalStorage';
import {
  getAccessToken,
  getRefreshToken,
  setTokens,
  clearTokens,
  isAuthenticated,
  getUserEmail,
  ACCESS_TOKEN_KEY,
  REFRESH_TOKEN_KEY,
} from './auth';

ensureLocalStorage();

describe('auth service', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  describe('token storage', () => {
    it('returns null when tokens are not in localStorage', () => {
      expect(getAccessToken()).toBeNull();
      expect(getRefreshToken()).toBeNull();
      expect(isAuthenticated()).toBe(false);
    });

    it('stores tokens in localStorage and reports authenticated', () => {
      setTokens('access-123', 'refresh-456');

      expect(localStorage.getItem(ACCESS_TOKEN_KEY)).toBe('access-123');
      expect(localStorage.getItem(REFRESH_TOKEN_KEY)).toBe('refresh-456');
      expect(getAccessToken()).toBe('access-123');
      expect(getRefreshToken()).toBe('refresh-456');
      expect(isAuthenticated()).toBe(true);
    });

    it('clears stored tokens and resets authentication status', () => {
      setTokens('access-123', 'refresh-456');
      expect(isAuthenticated()).toBe(true);

      clearTokens();

      expect(getAccessToken()).toBeNull();
      expect(getRefreshToken()).toBeNull();
      expect(isAuthenticated()).toBe(false);
    });
  });

  describe('getUserEmail', () => {
    it('returns null when no access token exists', () => {
      expect(getUserEmail()).toBeNull();
    });

    it('returns null when access token is not a valid 3-part JWT', () => {
      setTokens('invalid-token', 'refresh-123');
      expect(getUserEmail()).toBeNull();
    });

    it('returns null when payload cannot be parsed as JSON', () => {
      setTokens('header.notbase64json.signature', 'refresh-123');
      expect(getUserEmail()).toBeNull();
    });

    it('extracts email claim from a valid JWT access token', () => {
      const payload = {
        sub: 'user-guid-123',
        email: 'avaliador@tcc.edu.br',
        exp: 1893456000,
      };
      const base64Payload = btoa(JSON.stringify(payload));
      const jwt = `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.${base64Payload}.signature`;

      setTokens(jwt, 'refresh-123');
      expect(getUserEmail()).toBe('avaliador@tcc.edu.br');
    });

    it('returns null when email claim is not present in token', () => {
      const payload = {
        sub: 'user-guid-123',
        exp: 1893456000,
      };
      const base64Payload = btoa(JSON.stringify(payload));
      const jwt = `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.${base64Payload}.signature`;

      setTokens(jwt, 'refresh-123');
      expect(getUserEmail()).toBeNull();
    });
  });
});
