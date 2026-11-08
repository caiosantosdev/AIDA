import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  SignupMain,
  SignupCard,
  SignupTitle,
  SignupSubtitle,
  SignupForm,
  SignupSubmitButton,
  SignupError,
  SignupNotice,
  SignupLoginLink,
} from './Signup.styles';

const render = (node: React.ReactNode) => renderToString(<ThemeProvider theme={theme}>{node}</ThemeProvider>);

describe('Signup.styles', () => {
  it('renders SignupMain as semantic <main> element', () => {
    const html = render(<SignupMain>Main Content</SignupMain>);
    expect(html).toContain('<main');
    expect(html).toContain('Main Content');
  });

  it('renders the card, title, subtitle and form containers', () => {
    expect(render(<SignupCard>Card</SignupCard>)).toContain('Card');
    expect(render(<SignupTitle variant="h5">AIDA</SignupTitle>)).toContain('AIDA');
    expect(render(<SignupSubtitle variant="body2">Sub</SignupSubtitle>)).toContain('Sub');
    expect(render(<SignupForm>Form</SignupForm>)).toContain('<form');
  });

  it('renders submit button, error, notice and login link', () => {
    expect(render(<SignupSubmitButton>Cadastrar</SignupSubmitButton>)).toContain('Cadastrar');
    expect(render(<SignupError>Erro</SignupError>)).toContain('Erro');
    expect(render(<SignupNotice>Aviso</SignupNotice>)).toContain('Aviso');
    expect(render(<SignupLoginLink>Fazer Login</SignupLoginLink>)).toContain('Fazer Login');
  });
});
