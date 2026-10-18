import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  ModalContentContainer,
  QuestionItemBox,
  QuestionTitle,
  QuestionSuggestion,
  SuggestionBox,
  ModalFooter,
  DiscardCaption,
  ActionButtonGroup,
} from './GrillMeModal.styles';

describe('GrillMeModal.styles', () => {
  it('renders QuestionItemBox, QuestionTitle and QuestionSuggestion', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <QuestionItemBox>
          <QuestionTitle variant="subtitle2">1. Pergunta teste</QuestionTitle>
          <QuestionSuggestion variant="caption">Sugestão: Teste</QuestionSuggestion>
        </QuestionItemBox>
      </ThemeProvider>
    );

    expect(html).toContain('1. Pergunta teste');
    expect(html).toContain('Sugestão: Teste');
  });

  it('renders SuggestionBox, ModalContentContainer, ModalFooter, DiscardCaption, and ActionButtonGroup', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ModalContentContainer>
          <SuggestionBox>Sugestão</SuggestionBox>
        </ModalContentContainer>
        <ModalFooter>
          <DiscardCaption variant="caption">1 pergunta descartada</DiscardCaption>
          <ActionButtonGroup>Ações</ActionButtonGroup>
        </ModalFooter>
      </ThemeProvider>
    );

    expect(html).toContain('Sugestão');
    expect(html).toContain('1 pergunta descartada');
    expect(html).toContain('Ações');
  });
});
