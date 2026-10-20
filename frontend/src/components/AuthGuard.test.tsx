import { describe, it, expect, beforeEach } from 'vitest';
import * as React from 'react';
import { renderToString } from 'react-dom/server';
import { MemoryRouter, Routes, Route, Navigate } from 'react-router-dom';
import AuthGuard from './AuthGuard';
import { setTokens } from '../services/auth';
import { ensureLocalStorage } from '../test/mockLocalStorage';

ensureLocalStorage();

const ProtectedPage = () => <div data-testid="protected-page">Conteúdo Protegido</div>;

describe('AuthGuard Component', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  function renderGuard(initialEntry = '/context-cards') {
    let capturedElement: React.ReactElement | null = null;
    function Wrapper() {
      capturedElement = AuthGuard({}) as React.ReactElement;
      return null;
    }
    renderToString(
      <MemoryRouter initialEntries={[initialEntry]}>
        <Wrapper />
      </MemoryRouter>
    );
    return capturedElement as React.ReactElement<{
      to: string;
      replace: boolean;
      state: { from: { pathname: string; search: string; hash: string } };
    }> | null;
  }

  it('redirects unauthenticated visitors to /login and preserves intended location with search and hash', () => {
    const targetPath = '/context-cards?filter=active#section';
    const element = renderGuard(targetPath);

    expect(element).not.toBeNull();
    expect(element?.type).toBe(Navigate);
    expect(element?.props.to).toBe('/login');
    expect(element?.props.replace).toBe(true);
    expect(element?.props.state.from.pathname).toBe('/context-cards');
    expect(element?.props.state.from.search).toBe('?filter=active');
    expect(element?.props.state.from.hash).toBe('#section');

    // Asserts that protected content is not rendered
    const html = renderToString(
      <MemoryRouter initialEntries={[targetPath]}>
        <Routes>
          <Route element={<AuthGuard />}>
            <Route path="/context-cards" element={<ProtectedPage />} />
          </Route>
        </Routes>
      </MemoryRouter>
    );
    expect(html).not.toContain('Conteúdo Protegido');
  });

  it('renders protected route when user is authenticated', () => {
    setTokens('valid-token', 'valid-refresh');

    const html = renderToString(
      <MemoryRouter initialEntries={['/context-cards']}>
        <Routes>
          <Route element={<AuthGuard />}>
            <Route path="/context-cards" element={<ProtectedPage />} />
          </Route>
        </Routes>
      </MemoryRouter>
    );

    expect(html).toContain('Conteúdo Protegido');
  });
});
