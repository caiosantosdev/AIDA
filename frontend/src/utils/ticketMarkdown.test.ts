import { describe, it, expect } from 'vitest';
import { parseTicketMarkdown } from './ticketMarkdown';

describe('parseTicketMarkdown', () => {
  it('should extract first line as title and remaining lines as content', () => {
    const raw = `[FEAT] Integrar Stripe

# [Feature] Integrar Stripe

**Tipo:** Feature
## Critérios de Aceite
- Sucesso`;

    const result = parseTicketMarkdown(raw);
    expect(result.title).toBe('[FEAT] Integrar Stripe');
    expect(result.content).toBe(`# [Feature] Integrar Stripe

**Tipo:** Feature
## Critérios de Aceite
- Sucesso`);
  });

  it('should strip markdown heading markers from title', () => {
    const raw = `### [BUG] Corrigir layout quebrado

Descrição detalhada do bug`;

    const result = parseTicketMarkdown(raw);
    expect(result.title).toBe('[BUG] Corrigir layout quebrado');
    expect(result.content).toBe('Descrição detalhada do bug');
  });

  it('should truncate title to 250 characters if it exceeds 250 chars', () => {
    const longTitle = 'A'.repeat(300);
    const raw = `${longTitle}\n\nConteúdo do ticket`;

    const result = parseTicketMarkdown(raw);
    expect(result.title.length).toBe(250);
    expect(result.title).toBe('A'.repeat(250));
    expect(result.content).toBe('Conteúdo do ticket');
  });

  it('should handle single-line input by using that line for both title and content', () => {
    const raw = 'Criar componente de alerta simples';

    const result = parseTicketMarkdown(raw);
    expect(result.title).toBe('Criar componente de alerta simples');
    expect(result.content).toBe('Criar componente de alerta simples');
  });

  it('should ignore leading empty lines when finding title', () => {
    const raw = `

   
# [FEAT] Login com Google

Corpo do ticket aqui`;

    const result = parseTicketMarkdown(raw);
    expect(result.title).toBe('[FEAT] Login com Google');
    expect(result.content).toBe('Corpo do ticket aqui');
  });

  it('should return empty strings for empty input', () => {
    expect(parseTicketMarkdown('')).toEqual({ title: '', content: '' });
    expect(parseTicketMarkdown('   \n  \n ')).toEqual({ title: '', content: '' });
  });
});

