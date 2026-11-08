import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import { WaitingOverlay } from './WaitingOverlay';

const render = (ui: React.ReactElement) =>
  renderToString(<ThemeProvider theme={theme}>{ui}</ThemeProvider>);

describe('WaitingOverlay', () => {
  it('renders spinner and message when open', () => {
    const html = render(<WaitingOverlay open message="Entrando..." />);
    expect(html).toContain('data-testid="waiting-overlay"');
    expect(html).toContain('role="progressbar"');
    expect(html).toContain('Entrando...');
    expect(html).toContain('aria-busy="true"');
  });

  it('does not render when closed', () => {
    const html = render(<WaitingOverlay open={false} message="Entrando..." />);
    expect(html).toContain('visibility:hidden');
    expect(html).toContain('aria-busy="false"');
  });

  it('supports container mode', () => {
    const html = render(<WaitingOverlay open fullScreen={false} />);
    expect(html).toContain('data-testid="waiting-overlay"');
  });
});
