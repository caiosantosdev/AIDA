import { getAccessToken, getRefreshToken, setTokens, clearTokens } from './auth';
import type {
  ProcessCardRequest,
  ProcessCardResponse,
  ProcessResponse,
  ChatGrillMeDto,
  ConcludeGrillMeAnswerInput,
  ConcludeGrillMeResponse,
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

export interface ApiErrorData {
  error?: string;
  errors?: string[];
}

export class ApiError extends Error {
  status: number;
  errors?: string[];

  constructor(message: string, status: number, errors?: string[]) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.errors = errors;
  }
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let errorData: ApiErrorData | null = null;
    try {
      errorData = await response.json();
    } catch {
      // not JSON
    }
    const message = errorData?.error || `Erro na API: ${response.status} ${response.statusText}`;
    throw new ApiError(message, response.status, errorData?.errors);
  }
  if (response.status === 204) {
    return undefined as unknown as T;
  }
  return response.json();
}

export interface RequestOptions {
  method?: string;
  headers?: Record<string, string>;
  body?: unknown;
  _isRetry?: boolean;
}

export const redirectToLoginExpired = (): void => {
  if (typeof window !== 'undefined' && window.location) {
    window.location.href = '/login?expired=true';
  }
};

let activeRefreshPromise: Promise<boolean> | null = null;

function handleRefreshFailure(): false {
  clearTokens();
  redirectToLoginExpired();
  return false;
}

async function executeRefresh(): Promise<boolean> {
  const refreshToken = getRefreshToken();
  if (!refreshToken) {
    return false;
  }

  try {
    const url = `${getApiBaseUrl()}/auth/refresh`;
    const response = await fetch(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ refreshToken }),
    });

    if (!response.ok) {
      return handleRefreshFailure();
    }

    const data: LoginResponse = await response.json();
    setTokens(data.accessToken, data.refreshToken);
    return true;
  } catch {
    return handleRefreshFailure();
  }
}

async function getOrStartRefresh(): Promise<boolean> {
  if (!activeRefreshPromise) {
    activeRefreshPromise = executeRefresh().finally(() => {
      activeRefreshPromise = null;
    });
  }
  return activeRefreshPromise;
}

export async function request<T>(path: string, options?: RequestOptions): Promise<T> {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`;
  const url = `${getApiBaseUrl()}${normalizedPath}`;

  const customHeaders = options?.headers ?? {};
  const headers: Record<string, string> = { ...customHeaders };
  let serializedBody: string | undefined = undefined;

  if (options?.body !== undefined) {
    headers['Content-Type'] = 'application/json';
    serializedBody = JSON.stringify(options.body);
  }

  const isAuthRoute = normalizedPath.startsWith('/auth/');
  const token = getAccessToken();
  if (!isAuthRoute && token && !headers['Authorization']) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  const candidateInit: RequestInit = {};
  if (options?.method) {
    candidateInit.method = options.method;
  }
  if (Object.keys(headers).length > 0) {
    candidateInit.headers = headers;
  }
  if (serializedBody !== undefined) {
    candidateInit.body = serializedBody;
  }

  const init: RequestInit | undefined = Object.keys(candidateInit).length > 0 ? candidateInit : undefined;

  const response = init !== undefined ? await fetch(url, init) : await fetch(url);

  if (response.status === 401 && !isAuthRoute && !options?._isRetry) {
    const refreshed = await getOrStartRefresh();
    if (refreshed) {
      const retryHeaders = { ...customHeaders };
      const newToken = getAccessToken();
      if (newToken) {
        retryHeaders['Authorization'] = `Bearer ${newToken}`;
      }
      return request<T>(path, {
        ...options,
        headers: retryHeaders,
        _isRetry: true,
      });
    }
  }

  return handleResponse<T>(response);
}

export const process = async (
  projectId: string,
  userInput: string
): Promise<ProcessResponse> => {
  return request<ProcessResponse>('/cards/process', {
    method: 'POST',
    body: { projectId, userInput },
  });
};

export const processCard = async (text: string): Promise<ProcessCardResponse> => {
  const requestBody: ProcessCardRequest = { rawContent: text };
  return request<ProcessCardResponse>('/cards/process', {
    method: 'POST',
    body: requestBody,
  });
};

export const getContextCards = async (): Promise<ContextCard[]> => {
  return request<ContextCard[]>('/cards/context-cards');
};

export const generateTicketOptions = async (
  evaluations: ContextCardEvaluation[]
): Promise<GenerateTicketOptionsResponse> => {
  return request<GenerateTicketOptionsResponse>('/cards/generate-ticket-options', {
    method: 'POST',
    body: { evaluations },
  });
};

export const confirmFinalTicket = async (selectedTickets: string[]): Promise<void> => {
  const body: ConfirmFinalTicketRequest = { selectedTickets };
  await request<unknown>('/cards/confirm-final-ticket', {
    method: 'POST',
    body,
  });
};

export const connectTrello = async (payload: ConnectTrelloRequest): Promise<ConnectTrelloResponse> => {
  return request<ConnectTrelloResponse>('/integrations/trello/connect', {
    method: 'POST',
    body: payload,
  });
};

export const getProjectScopes = async (): Promise<import('../types/api').ProjectScopeDto[]> => {
  return request<import('../types/api').ProjectScopeDto[]>('/projects/scopes');
};

export const getProjects = async (): Promise<import('../types/api').ProjectDto[]> => {
  return request<import('../types/api').ProjectDto[]>('/projects');
};

export const createProject = async (
  payload: import('../types/api').CreateProjectRequest
): Promise<import('../types/api').CreateProjectResponse> => {
  return request<import('../types/api').CreateProjectResponse>('/projects', {
    method: 'POST',
    body: payload,
  });
};

export const updateProject = async (
  id: string,
  payload: import('../types/api').UpdateProjectRequest
): Promise<import('../types/api').UpdateProjectResponse> => {
  return request<import('../types/api').UpdateProjectResponse>(`/projects/${id}`, {
    method: 'PUT',
    body: payload,
  });
};

export const deleteProject = async (id: string): Promise<void> => {
  await request<void>(`/projects/${id}`, {
    method: 'DELETE',
  });
};

export const getProjectOnboarding = async (
  projectId: string
): Promise<import('../types/api').OnboardingSessionDto> => {
  return request<import('../types/api').OnboardingSessionDto>(`/projects/${projectId}/onboarding`);
};

export const completeProjectOnboarding = async (
  projectId: string,
  answers: { questionId: string; answerText: string }[]
): Promise<import('../types/api').OnboardingSessionDto> => {
  return request<import('../types/api').OnboardingSessionDto>(`/projects/${projectId}/onboarding/complete`, {
    method: 'POST',
    body: { answers },
  });
};

export const updateQuestionAnswer = async (
  questionId: string,
  answerText: string
): Promise<import('../types/api').OnboardingQuestionDto> => {
  return request<import('../types/api').OnboardingQuestionDto>(`/onboarding-questions/${questionId}`, {
    method: 'PUT',
    body: { answerText },
  });
};

export const getChatTickets = async (
  chatId: string
): Promise<import('../types/api').ChatTicketsResponse> => {
  return request<import('../types/api').ChatTicketsResponse>(`/chats/${chatId}/tickets`);
};

export const chooseTicketDrafts = async (
  chatId: string,
  chosenDrafts: string[] | import('../types/api').ChosenTicketDraftInput[]
): Promise<import('../types/api').ChatTicketsResponse> => {
  const isIdArray = chosenDrafts.length > 0 && typeof chosenDrafts[0] === 'string';
  const body = isIdArray
    ? { chosenDraftIds: chosenDrafts as string[] }
    : { chosenDrafts: chosenDrafts as import('../types/api').ChosenTicketDraftInput[] };

  return request<import('../types/api').ChatTicketsResponse>(`/chats/${chatId}/ticket-drafts/choose`, {
    method: 'PUT',
    body,
  });
};

export const getChatGrillMe = async (
  chatId: string
): Promise<ChatGrillMeDto> => {
  return request<ChatGrillMeDto>(`/chats/${chatId}/grill-me`);
};

export const concludeGrillMe = async (
  chatId: string,
  answers: ConcludeGrillMeAnswerInput[]
): Promise<ConcludeGrillMeResponse> => {
  return request<ConcludeGrillMeResponse>(`/chats/${chatId}/grill-me-concluded`, {
    method: 'POST',
    body: { answers },
  });
};

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
}

export const login = async (
  email: string,
  password: string
): Promise<LoginResponse> => {
  return request<LoginResponse>('/auth/login', {
    method: 'POST',
    body: { email, password },
  });
};

export const signup = async (
  email: string,
  password: string
): Promise<LoginResponse> => {
  return request<LoginResponse>('/auth/signup', {
    method: 'POST',
    body: { email, password },
  });
};

export interface ConfigResponse {
  publicRegistrationEnabled: boolean;
}

export const getConfig = async (): Promise<ConfigResponse> => {
  return request<ConfigResponse>('/config');
};

export const logout = async (): Promise<void> => {
  const refreshToken = getRefreshToken();
  try {
    if (refreshToken) {
      await request('/auth/logout', {
        method: 'POST',
        body: { refreshToken },
      });
    }
  } catch {
    // If logout request fails, local session is still cleared
  } finally {
    clearTokens();
  }
};
