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
  return (typeof import.meta !== 'undefined' && import.meta.env?.VITE_API_URL) || DEFAULT_API_BASE_URL;
};

export const API_BASE_URL = getApiBaseUrl();

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    throw new Error(`Erro na API: ${response.status} ${response.statusText}`);
  }
  return response.json();
}

export const processCard = async (text: string): Promise<ProcessCardResponse> => {
  const requestBody: ProcessCardRequest = { rawContent: text };
  const response = await fetch(`${getApiBaseUrl()}/cards/process`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(requestBody),
  });
  return handleResponse<ProcessCardResponse>(response);
};

export const getContextCards = async (): Promise<ContextCard[]> => {
  const response = await fetch(`${getApiBaseUrl()}/cards/context-cards`);
  return handleResponse<ContextCard[]>(response);
};

export const generateTicketOptions = async (
  evaluations: ContextCardEvaluation[]
): Promise<GenerateTicketOptionsResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/cards/generate-ticket-options`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ evaluations }),
  });
  return handleResponse<GenerateTicketOptionsResponse>(response);
};

export const confirmFinalTicket = async (selectedTickets: string[]): Promise<void> => {
  const body: ConfirmFinalTicketRequest = { selectedTickets };
  const response = await fetch(`${getApiBaseUrl()}/cards/confirm-final-ticket`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  await handleResponse<unknown>(response);
};

export const connectTrello = async (payload: ConnectTrelloRequest): Promise<ConnectTrelloResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/integrations/trello/connect`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<ConnectTrelloResponse>(response);
};

export const getProjectScopes = async (): Promise<import('../types/api').ProjectScopeDto[]> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/scopes`);
  return handleResponse<import('../types/api').ProjectScopeDto[]>(response);
};

export const getProjects = async (): Promise<import('../types/api').ProjectDto[]> => {
  const response = await fetch(`${getApiBaseUrl()}/projects`);
  return handleResponse<import('../types/api').ProjectDto[]>(response);
};

export const createProject = async (
  payload: import('../types/api').CreateProjectRequest
): Promise<import('../types/api').CreateProjectResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/projects`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<import('../types/api').CreateProjectResponse>(response);
};

export const updateProject = async (
  id: string,
  payload: import('../types/api').UpdateProjectRequest
): Promise<import('../types/api').UpdateProjectResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });
  return handleResponse<import('../types/api').UpdateProjectResponse>(response);
};

export const deleteProject = async (id: string): Promise<void> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/${id}`, {
    method: 'DELETE',
  });
  if (!response.ok) {
    throw new Error(`Erro na API: ${response.status} ${response.statusText}`);
  }
};

export const getProjectOnboarding = async (
  projectId: string
): Promise<import('../types/api').OnboardingSessionDto> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/${projectId}/onboarding`);
  return handleResponse<import('../types/api').OnboardingSessionDto>(response);
};

export const completeProjectOnboarding = async (
  projectId: string,
  answers: { questionId: string; answerText: string }[]
): Promise<import('../types/api').OnboardingSessionDto> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/${projectId}/onboarding/complete`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ answers }),
  });
  return handleResponse<import('../types/api').OnboardingSessionDto>(response);
};

export const updateQuestionAnswer = async (
  questionId: string,
  answerText: string
): Promise<import('../types/api').OnboardingQuestionDto> => {
  const response = await fetch(`${getApiBaseUrl()}/onboarding-questions/${questionId}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ answerText }),
  });
  return handleResponse<import('../types/api').OnboardingQuestionDto>(response);
};

export const createChat = async (
  projectId: string,
  userInput: string
): Promise<import('../types/api').CreateChatResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/projects/${projectId}/chats`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ userInput }),
  });
  return handleResponse<import('../types/api').CreateChatResponse>(response);
};

export const getChatTickets = async (
  chatId: string
): Promise<import('../types/api').ChatTicketsResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/chats/${chatId}/tickets`);
  return handleResponse<import('../types/api').ChatTicketsResponse>(response);
};

export const chooseTicketDrafts = async (
  chatId: string,
  chosenDraftIds: string[]
): Promise<import('../types/api').ChatTicketsResponse> => {
  const response = await fetch(`${getApiBaseUrl()}/chats/${chatId}/ticket-drafts/choose`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ chosenDraftIds }),
  });
  return handleResponse<import('../types/api').ChatTicketsResponse>(response);
};




