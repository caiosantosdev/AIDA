import { describe, it, expect } from 'vitest';
import { isValidEmailFormat } from './validation';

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

