import { describe, it, expect } from 'vitest';
import { evaluatePasswordRules, getEmailError, isValidEmailFormat, isValidPasswordFormat } from './validation';

describe('isValidEmailFormat', () => {
  it('rejects empty or whitespace strings', () => {
    expect(isValidEmailFormat('')).toBe(false);
    expect(isValidEmailFormat('   ')).toBe(false);
  });

  it('rejects non-string inputs', () => {
    expect(isValidEmailFormat(null as unknown as string)).toBe(false);
    expect(isValidEmailFormat(undefined as unknown as string)).toBe(false);
  });

  it('rejects malformed email strings', () => {
    expect(isValidEmailFormat('plainaddress')).toBe(false);
    expect(isValidEmailFormat('user@')).toBe(false);
    expect(isValidEmailFormat('user@domain')).toBe(false);
    expect(isValidEmailFormat('@domain.com')).toBe(false);
    expect(isValidEmailFormat('user@.com')).toBe(false);
    expect(isValidEmailFormat('user @domain.com')).toBe(false);
  });

  it('accepts valid email formats', () => {
    expect(isValidEmailFormat('evaluator@domain.com')).toBe(true);
    expect(isValidEmailFormat('TESTE@TCC.EDU.BR')).toBe(true);
    expect(isValidEmailFormat('  user.name+tag@sub.domain.org  ')).toBe(true);
  });
});


describe('isValidPasswordFormat', () => {
  it('accepts a password with 8+ characters, a letter and a number', () => {
    expect(isValidPasswordFormat('senha1234')).toBe(true);
  });

  it('accepts a Unicode decimal digit as the number, like the backend does', () => {
    expect(isValidPasswordFormat('senhaabc٣')).toBe(true);
  });

  it('rejects passwords that are short, letterless or numberless', () => {
    expect(isValidPasswordFormat('curta1')).toBe(false);
    expect(isValidPasswordFormat('12345678')).toBe(false);
    expect(isValidPasswordFormat('somenteletras')).toBe(false);
  });
});

describe('getEmailError', () => {
  it('returns the required message for an empty or blank e-mail', () => {
    expect(getEmailError('')).toBe('O e-mail é obrigatório.');
    expect(getEmailError('   ')).toBe('O e-mail é obrigatório.');
  });

  it('returns the format message for a malformed e-mail', () => {
    expect(getEmailError('invalido')).toBe('O formato do e-mail é inválido.');
    expect(getEmailError('user@.com')).toBe('O formato do e-mail é inválido.');
  });

  it('returns null for a valid e-mail', () => {
    expect(getEmailError(' novo@tcc.edu.br ')).toBeNull();
  });
});

describe('evaluatePasswordRules', () => {
  const summary = (password: string) =>
    evaluatePasswordRules(password).map((r) => [r.id, r.label, r.met]);

  it('lists the three rules as pending for an empty password', () => {
    expect(summary('')).toEqual([
      ['length', 'Mínimo de 8 caracteres', false],
      ['letter', 'Ao menos uma letra', false],
      ['digit', 'Ao menos um número', false],
    ]);
  });

  it('marks each rule as met independently', () => {
    expect(summary('abc')).toEqual([
      ['length', 'Mínimo de 8 caracteres', false],
      ['letter', 'Ao menos uma letra', true],
      ['digit', 'Ao menos um número', false],
    ]);
    expect(summary('12345678')).toEqual([
      ['length', 'Mínimo de 8 caracteres', true],
      ['letter', 'Ao menos uma letra', false],
      ['digit', 'Ao menos um número', true],
    ]);
  });

  it('marks every rule as met for a valid password', () => {
    expect(evaluatePasswordRules('senha1234').every((r) => r.met)).toBe(true);
  });
});
