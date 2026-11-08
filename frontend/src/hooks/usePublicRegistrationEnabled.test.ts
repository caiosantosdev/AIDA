import { describe, it, expect, vi, beforeEach } from 'vitest';
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { usePublicRegistrationEnabled } from './usePublicRegistrationEnabled';
import * as api from '../services/api';
import { ensureMockDom, makeEl } from '../test/mockDom';

ensureMockDom();

describe('usePublicRegistrationEnabled', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  async function renderHook() {
    const result = { current: undefined as unknown as boolean | null };
    function TestComponent() {
      result.current = usePublicRegistrationEnabled();
      return null;
    }
    const root = createRoot(makeEl('div') as unknown as Element);
    await React.act(async () => {
      root.render(React.createElement(TestComponent));
    });
    return result;
  }

  it('returns true when the backend reports registration open', async () => {
    vi.spyOn(api, 'getConfig').mockResolvedValue({ publicRegistrationEnabled: true });
    const result = await renderHook();
    expect(result.current).toBe(true);
  });

  it('returns false when the backend reports registration closed', async () => {
    vi.spyOn(api, 'getConfig').mockResolvedValue({ publicRegistrationEnabled: false });
    const result = await renderHook();
    expect(result.current).toBe(false);
  });

  it('returns false when the config request fails', async () => {
    vi.spyOn(api, 'getConfig').mockRejectedValue(new Error('network'));
    const result = await renderHook();
    expect(result.current).toBe(false);
  });

  it('is null while the config is still loading', async () => {
    vi.spyOn(api, 'getConfig').mockReturnValue(new Promise(() => {}));
    const result = await renderHook();
    expect(result.current).toBeNull();
  });
});
