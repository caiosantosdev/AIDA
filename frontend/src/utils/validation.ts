export const isValidEmailFormat = (email: string): boolean => {
  if (!email || typeof email !== 'string') return false;
  const trimmed = email.trim();
  const regex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
  return regex.test(trimmed) && !trimmed.startsWith('@') && !trimmed.includes('@.');
};


export const isValidPasswordFormat = (password: string): boolean => {
  if (!password || typeof password !== 'string') return false;
  return password.length >= 8 && /\p{L}/u.test(password) && /\d/.test(password);
};
