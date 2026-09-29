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

// --- Projects & Onboarding ---

export interface ProjectScopeDto {
  value: number;
  name: string;
  label: string;
}

export interface CreateProjectRequest {
  name: string;
  scope: number;
}

export interface CreateProjectResponse {
  id: string;
  name: string;
  scope: number;
  onboardingSessionId: string;
  createdAt: string;
}

export interface ProjectChatDto {
  id: string;
  name: string;
  updatedAt: string;
}

export interface ProjectDto {
  id: string;
  name: string;
  scope: number;
  chats: ProjectChatDto[];
  createdAt?: string;
  updatedAt?: string;
}

export interface UpdateProjectRequest {
  name: string;
  scope: number;
}

export interface UpdateProjectResponse {
  id: string;
  name: string;
  scope: number;
  updatedAt: string;
}

export interface OnboardingQuestionDto {
  id: string;
  questionText: string;
  answerText: string | null;
  projectPart: string;
  order: number;
}

export interface OnboardingSessionDto {
  id: string;
  projectId: string;
  isCompleted: boolean;
  completedAt: string | null;
  questions: OnboardingQuestionDto[];
}

export interface CompleteOnboardingRequest {
  answers: {
    questionId: string;
    answerText: string;
  }[];
}

export interface UpdateQuestionAnswerRequest {
  answerText: string;
}

export interface TicketDraftDto {
  id: string;
  ticketNumber: number;
  title: string;
  content: string;
  isChosen: boolean;
}

export interface ChatTicketsResponse {
  chatId: string;
  projectId: string;
  userInput: string;
  isAllChosen: boolean;
  drafts: TicketDraftDto[];
  chosenTickets: TicketDraftDto[];
}

export interface CreateChatRequest {
  userInput: string;
}

export interface CreateChatResponse {
  id: string;
  projectId: string;
  userInput: string;
  drafts: TicketDraftDto[];
  createdAt: string;
}

export interface ChooseTicketDraftsRequest {
  chosenDraftIds: string[];
}




