import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  SidebarUserSection,
  SidebarUserEmail,
  SidebarLogoutButton,
} from './Sidebar.styles';

describe('Sidebar.styles', () => {
  it('renders SidebarUserSection with container styles', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <SidebarUserSection>
          <span>User Section Content</span>
        </SidebarUserSection>
      </ThemeProvider>
    );

    expect(html).toContain('User Section Content');
  });

  it('renders SidebarUserEmail with typography styles', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <SidebarUserEmail variant="caption">
          avaliador@tcc.edu.br
        </SidebarUserEmail>
      </ThemeProvider>
    );

    expect(html).toContain('avaliador@tcc.edu.br');
  });

  it('renders SidebarLogoutButton with button styles', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <SidebarLogoutButton size="small" variant="outlined">
          Sair
        </SidebarLogoutButton>
      </ThemeProvider>
    );

    expect(html).toContain('Sair');
    expect(html).toContain('MuiButton-outlined');
  });
});
