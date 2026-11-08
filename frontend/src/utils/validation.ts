export const isValidEmailFormat = (email: string): boolean => {
  if (!email || typeof email !== 'string') return false;
  const trimmed = email.trim();
  const regex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
  return regex.test(trimmed) && !trimmed.startsWith('@') && !trimmed.includes('@.');
};


export interface PasswordRule {
  id: 'length' | 'letter' | 'digit';
  label: string;
  test: (password: string) => boolean;
}

export const PASSWORD_RULES: PasswordRule[] = [
  { id: 'length', label: 'Mínimo de 8 caracteres', test: (p) => p.length >= 8 },
  { id: 'letter', label: 'Ao menos uma letra', test: (p) => /\p{L}/u.test(p) },
  { id: 'digit', label: 'Ao menos um número', test: (p) => /\p{Nd}/u.test(p) },
];

export const evaluatePasswordRules = (password: string) =>
  PASSWORD_RULES.map(({ id, label, test }) => ({ id, label, met: test(password) }));

export const isValidPasswordFormat = (password: string): boolean => {
  if (!password || typeof password !== 'string') return false;
  return PASSWORD_RULES.every((rule) => rule.test(password));
};

export const EMAIL_REQUIRED_MESSAGE = 'O e-mail é obrigatório.';
export const EMAIL_FORMAT_MESSAGE = 'O formato do e-mail é inválido.';

export const getEmailError = (email: string): string | null => {
  if (!email || !email.trim()) return EMAIL_REQUIRED_MESSAGE;
  return isValidEmailFormat(email) ? null : EMAIL_FORMAT_MESSAGE;
};
