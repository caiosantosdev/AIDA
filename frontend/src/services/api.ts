import type { ProcessCardRequest, ProcessCardResponse } from '../types/api';

const API_BASE_URL = 'http://localhost:5299/api';

export const processCard = async (text: string): Promise<ProcessCardResponse> => {
  const requestBody: ProcessCardRequest = { rawContent: text };

  try {
    const response = await fetch(`${API_BASE_URL}/cards/process`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(requestBody),
    });

    if (!response.ok) {
      throw new Error(`Erro na API: ${response.statusText}`);
    }

    return await response.json();
  } catch (error) {
    console.error('Erro ao processar card:', error);
    throw error;
  }
};
