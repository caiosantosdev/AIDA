import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  OnboardingHeader,
  DescriptionCard,
  QuestionCard,
  QuestionTitle,
  AnswerDisplay,
} from './Onboarding.styles';

describe('Onboarding.styles', () => {
  it('renders OnboardingHeader container', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <OnboardingHeader>Header Content</OnboardingHeader>
      </ThemeProvider>
    );
    expect(html).toContain('Header Content');
  });

  it('renders QuestionCard paper container', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <QuestionCard>Card Content</QuestionCard>
      </ThemeProvider>
    );
    expect(html).toContain('Card Content');
  });

  it('renders QuestionTitle with semantic typography', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <QuestionTitle>Qual a arquitetura?</QuestionTitle>
      </ThemeProvider>
    );
    expect(html).toContain('Qual a arquitetura?');
  });

  it('renders AnswerDisplay box with click hint', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <AnswerDisplay>PostgreSQL com EF Core</AnswerDisplay>
      </ThemeProvider>
    );
    expect(html).toContain('PostgreSQL com EF Core');
  });

  it('renders DescriptionCard container', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <DescriptionCard>Descrição do Projeto</DescriptionCard>
      </ThemeProvider>
    );
    expect(html).toContain('Descrição do Projeto');
  });
});
