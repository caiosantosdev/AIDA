export interface ProcessCardRequest {
  rawContent: string;
}

export interface ProcessCardResponse {
  success: boolean;
  markdownOutput: string;
}

// --- Etapa 2: Context Cards ---

export interface ContextCard {
  id: string;
  title: string;
  description: string;
}

export type RelationMap = Record<string, boolean>;

// --- Etapa 3: Ticket Options ---

export interface ContextCardEvaluation {
  name: string;
  cardNumber: string;
  description: string;
  isApproved: boolean;
}

export interface GenerateTicketOptionsRequest {
  evaluations: ContextCardEvaluation[];
}

// Um conjunto de opções de ticket geradas a partir das avaliações dos cards de contexto
export interface TicketOptionSet {
  setIndex: number;
  options: string[];
}

export interface GenerateTicketOptionsResponse {
  ticketSets: TicketOptionSet[];
}

// --- Etapa 5: Confirm Final Ticket ---

export interface ConfirmFinalTicketRequest {
  selectedTickets: string[];
}

// --- Integrations ---

export type IntegrationPlatform = 'trello';

export type IntegrationStatus = 'Em Andamento' | 'Erro' | 'Concluída';

export interface Integration {
  id: string;
  platform: IntegrationPlatform;
  projectUrl: string;
  apiKey: string;
  accessToken: string;
  status: IntegrationStatus;
  progress: number;
}

export interface AddIntegrationPayload {
  platform: IntegrationPlatform;
  projectUrl: string;
  apiKey: string;
  accessToken: string;
}

export interface ConnectTrelloRequest {
  apiKey: string;
  accessToken: string;
  boardUrl: string;
}

export interface ConnectTrelloResponse {
  message: string;
}

// --- Ticket History ---

export interface TicketHistorySession {
  id: string;
  title: string;
  tickets: string[];
  createdAt: string; // ISO 8601
}
