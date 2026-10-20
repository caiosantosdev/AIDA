import { describe, it, expect, beforeEach } from 'vitest';
import { ensureLocalStorage } from '../test/mockLocalStorage';
import {
  getAccessToken,
  getRefreshToken,
  setTokens,
  isAuthenticated,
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
  });
});
