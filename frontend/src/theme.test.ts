import { describe, it, expect } from 'vitest';
import { theme } from './theme';

describe('Tema Visual (MUI Theme)', () => {
  it('deve estar configurado no modo light', () => {
    expect(theme.palette.mode).toBe('light');
  });

  it('deve configurar a cor primária como blue[600] (#1E88E5)', () => {
    expect(theme.palette.primary.main).toBe('#1E88E5');
  });

  it('deve configurar o fundo padrão como branco (#FFFFFF)', () => {
    expect(theme.palette.background.default).toBe('#FFFFFF');
  });

  it('deve configurar o fundo de superfícies como off-white (#F8F9FA)', () => {
    expect(theme.palette.background.paper).toBe('#F8F9FA');
  });

  it('deve ter texto de contraste acessível para a cor primária azul', () => {
    expect(theme.palette.primary.contrastText).toBe('#fff');
  });
});

