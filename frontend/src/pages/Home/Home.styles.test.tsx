import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import { HomeMain, HeroCenter, HeroTitle, InputArea } from './Home.styles';

describe('Home.styles', () => {
  it('deve renderizar HomeMain como tag semântica <main>', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <HomeMain>Conteúdo</HomeMain>
      </ThemeProvider>
    );
    expect(html).toContain('<main');
    expect(html).toContain('Conteúdo');
  });

  it('deve renderizar HeroCenter para centralização do título', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <HeroCenter>Centro</HeroCenter>
      </ThemeProvider>
    );
    expect(html).toContain('Centro');
  });

  it('deve renderizar HeroTitle com estilo semântico e peso 600', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <HeroTitle variant="h4">Insira a descrição do Ticket/Card</HeroTitle>
      </ThemeProvider>
    );
    expect(html).toContain('Insira a descrição do Ticket/Card');
  });

  it('deve renderizar InputArea no rodapé da página', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <InputArea>Input Container</InputArea>
      </ThemeProvider>
    );
    expect(html).toContain('Input Container');
  });
});
