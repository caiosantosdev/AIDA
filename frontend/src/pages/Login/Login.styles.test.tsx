import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  LoginMain,
  LoginCard,
  LoginTitle,
  LoginSubtitle,
  LoginForm,
  SubmitButton,
  LoginError,
} from './Login.styles';

describe('Login.styles', () => {
  it('renders LoginMain as semantic <main> element', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginMain>Main Content</LoginMain>
      </ThemeProvider>
    );
    expect(html).toContain('<main');
    expect(html).toContain('Main Content');
  });

  it('renders LoginCard for card encapsulation', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginCard>Card Content</LoginCard>
      </ThemeProvider>
    );
    expect(html).toContain('Card Content');
  });

  it('renders LoginTitle with semantic title style', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginTitle variant="h5">AIDA</LoginTitle>
      </ThemeProvider>
    );
    expect(html).toContain('AIDA');
  });

  it('renders LoginSubtitle with description style', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginSubtitle variant="body2">Subtítulo</LoginSubtitle>
      </ThemeProvider>
    );
    expect(html).toContain('Subtítulo');
  });

  it('renders LoginForm as semantic <form> element', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginForm>
          <input type="text" />
        </LoginForm>
      </ThemeProvider>
    );
    expect(html).toContain('<form');
  });

  it('renders SubmitButton with primary color', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <SubmitButton variant="contained" color="primary">
          Entrar
        </SubmitButton>
      </ThemeProvider>
    );
    expect(html).toContain('Entrar');
    expect(html).toContain('MuiButton-colorPrimary');
    expect(html).toContain('MuiButton-contained');
  });

  it('renders LoginError with error styling', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoginError>e-mail ou senha incorretos</LoginError>
      </ThemeProvider>
    );
    expect(html).toContain('e-mail ou senha incorretos');
  });
});
