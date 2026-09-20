import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../theme';
import {
  PageContainer,
  AppContainer,
  PageMain,
  ContentContainer,
  PageTitle,
  PageSubtitle,
} from './common.styles';

describe('Estilos Comuns Compartilhados (common.styles)', () => {
  it('deve renderizar AppContainer sob o ThemeProvider', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <AppContainer data-testid="app-container">Aplicação</AppContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Aplicação');
    expect(html).toContain('data-testid="app-container"');
  });

  it('deve renderizar PageContainer sob o ThemeProvider', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <PageContainer data-testid="page-container">Conteúdo</PageContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Conteúdo');
    expect(html).toContain('data-testid="page-container"');
  });

  it('deve renderizar PageMain como tag semântica <main>', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <PageMain>Área Principal</PageMain>
      </ThemeProvider>
    );
    expect(html).toContain('<main');
    expect(html).toContain('Área Principal');
  });

  it('deve renderizar ContentContainer delimitando a largura', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ContentContainer>Miolo Central</ContentContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Miolo Central');
  });

  it('deve renderizar PageTitle como tipografia de cabeçalho', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <PageTitle>Título da Página</PageTitle>
      </ThemeProvider>
    );
    expect(html).toContain('Título da Página');
  });

  it('deve renderizar PageSubtitle como tipografia de apoio', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <PageSubtitle>Subtítulo descritivo</PageSubtitle>
      </ThemeProvider>
    );
    expect(html).toContain('Subtítulo descritivo');
  });
});
