/**
 * Converte o índice da opção na letra exibida na interface (0 → A, 1 → B, ...).
 */
export const optionLetter = (index: number): string => String.fromCharCode(65 + index);

