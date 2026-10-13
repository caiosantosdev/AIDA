import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  ModalContentContainer,
  QuestionItemBox,
  QuestionTitle,
  QuestionReason,
  SuggestionBox,
  ModalFooter,
  DiscardCaption,
  ActionButtonGroup,
} from './GrillMeModal.styles';

describe('GrillMeModal.styles', () => {
  it('renders QuestionItemBox, QuestionTitle and QuestionReason', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <QuestionItemBox>
          <QuestionTitle variant="subtitle2">1. Pergunta teste</QuestionTitle>
          <QuestionReason variant="caption">Motivo: Teste</QuestionReason>
        </QuestionItemBox>
      </ThemeProvider>
    );

    expect(html).toContain('1. Pergunta teste');
    expect(html).toContain('Motivo: Teste');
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
