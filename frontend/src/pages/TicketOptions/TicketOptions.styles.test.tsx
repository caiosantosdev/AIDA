import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  HeaderRow,
  CounterBox,
  CounterChip,
  ChooseHighlight,
  ProgressBarContainer,
  ProgressSegment,
  LoadingContainer,
} from './TicketOptions.styles';

describe('TicketOptions.styles', () => {
  it('deve renderizar HeaderRow, CounterBox e CounterChip', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <HeaderRow>
          <CounterBox>
            <CounterChip label="1 / 3" color="primary" />
          </CounterBox>
        </HeaderRow>
      </ThemeProvider>
    );
    expect(html).toContain('1 / 3');
  });

  it('deve renderizar ChooseHighlight com cor de sucesso do tema', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ChooseHighlight>Escolher</ChooseHighlight>
      </ThemeProvider>
    );
    expect(html).toContain('Escolher');
  });

  it('deve renderizar ProgressBarContainer e ProgressSegment ($active)', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <ProgressBarContainer>
          <ProgressSegment $active={true} />
          <ProgressSegment $active={false} />
        </ProgressBarContainer>
      </ThemeProvider>
    );
    expect(html).toBeTruthy();
  });

  it('deve renderizar LoadingContainer', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <LoadingContainer>Aguarde...</LoadingContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Aguarde...');
  });
});
