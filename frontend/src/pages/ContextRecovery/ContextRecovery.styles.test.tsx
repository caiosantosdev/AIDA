import { describe, it, expect } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { theme } from '../../theme';
import {
  RecoveryHeader,
  IntegrationList,
  IntegrationListItem,
  EmptyStateContainer,
  EmptyStateIcon,
  EmptyStateDescription,
  DialogHeader,
  DialogBody,
  DialogFooter,
  CancelButton,
} from './ContextRecovery.styles';

describe('ContextRecovery.styles', () => {
  it('deve renderizar RecoveryHeader, IntegrationList e IntegrationListItem', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <RecoveryHeader>Cabeçalho</RecoveryHeader>
        <IntegrationList>
          <IntegrationListItem>Item 1</IntegrationListItem>
        </IntegrationList>
      </ThemeProvider>
    );
    expect(html).toContain('Cabeçalho');
    expect(html).toContain('Item 1');
  });

  it('deve renderizar EmptyStateContainer, EmptyStateIcon e EmptyStateDescription', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <EmptyStateContainer>
          <EmptyStateIcon />
          <EmptyStateDescription>Nenhuma integração encontrada</EmptyStateDescription>
        </EmptyStateContainer>
      </ThemeProvider>
    );
    expect(html).toContain('Nenhuma integração encontrada');
  });

  it('deve renderizar DialogHeader, DialogBody, DialogFooter e CancelButton com tema claro', () => {
    const html = renderToString(
      <ThemeProvider theme={theme}>
        <DialogHeader>Nova Integração</DialogHeader>
        <DialogBody>Formulário</DialogBody>
        <DialogFooter>
          <CancelButton>Cancelar</CancelButton>
        </DialogFooter>
      </ThemeProvider>
    );
    expect(html).toContain('Nova Integração');
    expect(html).toContain('Formulário');
    expect(html).toContain('Cancelar');
  });
});
