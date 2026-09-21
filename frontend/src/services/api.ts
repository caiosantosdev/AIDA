import type {
  ProcessCardRequest,
  ProcessCardResponse,
  ContextCard,
  ContextCardEvaluation,
  GenerateTicketOptionsResponse,
  ConfirmFinalTicketRequest,
  ConnectTrelloRequest,
  ConnectTrelloResponse,
} from '../types/api';

export const DEFAULT_API_BASE_URL = 'http://localhost:5299/api';

export const getApiBaseUrl = (): string => {
  const envUrl = typeof import.meta !== 'undefined' ? import.meta.env?.VITE_API_URL : undefined;
  if (!envUrl || !envUrl.trim()) {
    return DEFAULT_API_BASE_URL;
  }
  return envUrl.trim().replace(/\/+$/, '');
};

const getEndpointUrl = (path: string): string => {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`;
  return `${getApiBaseUrl()}${normalizedPath}`;
};

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    throw new Error(`Erro na API: ${response.status} ${response.statusText}`);
  }
  return response.json();
}

export const processCard = async (text: string): Promise<ProcessCardResponse> => {
  const requestBody: ProcessCardRequest = { rawContent: text };
  const response = await fetch(getEndpointUrl('/cards/process'), {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(requestBody),
  });
  return handleResponse<ProcessCardResponse>(response);
};

export const getContextCards = async (): Promise<ContextCard[]> => {
  const response = await fetch(getEndpointUrl('/cards/context-cards'));
  return handleResponse<ContextCard[]>(response);
};

export const generateTicketOptions = async (
  evaluations: ContextCardEvaluation[]
): Promise<GenerateTicketOptionsResponse> => {
  const response = await fetch(getEndpointUrl('/cards/generate-ticket-options'), {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ evaluations }),
  });
  return handleResponse<GenerateTicketOptionsResponse>(response);
};

export const confirmFinalTicket = async (selectedTickets: string[]): Promise<void> => {
  const body: ConfirmFinalTicketRequest = { selectedTickets };
  const response = await fetch(getEndpointUrl('/cards/confirm-final-ticket'), {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  await handleResponse<unknown>(response);
};

export const connectTrello = async (payload: ConnectTrelloRequest): Promise<ConnectTrelloResponse> => {
  const response = await fetch(getEndpointUrl('/integrations/trello/connect'), {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<ConnectTrelloResponse>(response);
};
