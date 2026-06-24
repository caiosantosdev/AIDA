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

export interface GenerateTicketOptionsResponse {
  ticketOptions: string[];
}

// --- Etapa 5: Confirm Final Ticket ---

export interface ConfirmFinalTicketRequest {
  markdownContent: string;
}

// --- Integrations ---

export type IntegrationPlatform = 'trello';

export interface ConnectTrelloRequest {
  apiKey: string;
  accessToken: string;
  boardUrl: string;
}

export interface ConnectTrelloResponse {
  message: string;
}
