export const isValidEmailFormat = (email: string): boolean => {
  if (!email || typeof email !== 'string') return false;
  const trimmed = email.trim();
  const regex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
  return regex.test(trimmed) && !trimmed.startsWith('@') && !trimmed.includes('@.');
};

