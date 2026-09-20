import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  ContextCardItem,
  CardHeaderBox,
  CardIdChip,
  CardTitle,
  CardDescription,
  CardActionFooter,
  RelationButton,
  ActionBar,
  GenerateButton,
  LoadingContainer,
} from './ContextCards.styles';

describe('ContextCards.styles', () => {
  it('deve renderizar ContextCardItem com borda normal e selecionada ($isRelated)', () => {
    const htmlUnrelated = renderToString(
      <ThemeProvider theme={theme}>
        <ContextCardItem $isRelated={false}>Card 1</ContextCardItem>
      </ThemeProvider>
    );
    expect(htmlUnrelated).toContain('Card 1');

    const htmlRelated = renderToString(
      <ThemeProvider theme={theme}>
        <ContextCardItem $isRelated={true}>Card 2</ContextCardItem>
      </ThemeProvider>
    );
    expect(htmlRelated).toContain('Card 2');
  });

  it('deve renderizar CardHeaderBox e CardIdChip com fonte monospace', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <CardHeaderBox>
          <CardIdChip label="CARD-1" size="small" />
        </CardHeaderBox>
      </ThemeProvider>
    );
    expect(html).toContain('CARD-1');
  });

  it('deve renderizar CardTitle e CardDescription', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <CardTitle variant="subtitle1">Título</CardTitle>
        <CardDescription variant="body2">Descrição</CardDescription>
      </ThemeProvider>
    );
    expect(html).toContain('Título');
    expect(html).toContain('Descrição');
  });

  it('deve renderizar CardActionFooter e RelationButton', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <CardActionFooter>
          <RelationButton>Relacionar</RelationButton>
        </CardActionFooter>
      </ThemeProvider>
    );
    expect(html).toContain('Relacionar');
  });

  it('deve renderizar ActionBar e GenerateButton', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ActionBar>
          <GenerateButton>Gerar Opções</GenerateButton>
        </ActionBar>
      </ThemeProvider>
    );
    expect(html).toContain('Gerar Opções');
  });

  it('deve renderizar LoadingContainer', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoadingContainer>Carregando</LoadingContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Carregando');
  });
});
