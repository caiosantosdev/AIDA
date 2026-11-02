import { useEffect, useState, useRef, useCallback } from 'react';
import {
  getChatGrillMe,
  concludeGrillMe,
  getChatTickets,
  ApiError,
} from '../services/api';
import type {
  ChatTicketsResponse,
  ChatGrillMeDto,
  ConcludeGrillMeAnswerInput,
  ConcludeGrillMeResponse,
} from '../types/api';

export interface UseGrillMeFlowOptions {
  chatId?: string | null;
  onNavigate?: (path: string, options?: { replace?: boolean }) => void;
}

export interface UseGrillMeFlowResult {
  chatData: ChatTicketsResponse | null;
  grillMeData: ChatGrillMeDto | null;
  loading: boolean;
  concluding: boolean;
  modalOpen: boolean;
  error: string | null;
  modalError: string | null;
  modalValidationErrors: string[];
  handleConclude: (answers: ConcludeGrillMeAnswerInput[]) => Promise<void>;
  handleRetryAutoConclude: () => Promise<void>;
  closeModal: () => void;
}

function getErrorMessage(err: unknown, defaultMessage = 'Erro ao concluir Grill Me.'): string {
  if (err instanceof ApiError) return err.message;
  if (err instanceof Error) return err.message;
  return defaultMessage;
}

export function useGrillMeFlow({
  chatId,
  onNavigate,
}: UseGrillMeFlowOptions): UseGrillMeFlowResult {
  const [chatData, setChatData] = useState<ChatTicketsResponse | null>(null);
  const [grillMeData, setGrillMeData] = useState<ChatGrillMeDto | null>(null);
  const [loading, setLoading] = useState<boolean>(Boolean(chatId));
  const [concluding, setConcluding] = useState<boolean>(false);
  const [modalOpen, setModalOpen] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const [modalValidationErrors, setModalValidationErrors] = useState<string[]>([]);

  // Guard against React StrictMode double effects or rapid re-renders
  const autoConcludeRef = useRef<{
    chatId: string;
    promise: Promise<ConcludeGrillMeResponse>;
  } | null>(null);

  const handleSuccess = useCallback(
    (ticketsData: ChatTicketsResponse) => {
      if (ticketsData.isAllChosen) {
        onNavigate?.(`/ticket-result?chatId=${chatId}`, { replace: true });
        return;
      }
      setChatData(ticketsData);
      setGrillMeData((prev) => (prev ? { ...prev, isPending: false } : prev));
      setError(null);
    },
    [chatId, onNavigate]
  );

  useEffect(() => {
    if (!chatId) {
      return;
    }

    let isMounted = true;

    getChatGrillMe(chatId)
      .then(async (grillMe) => {
        if (!isMounted) return;
        setGrillMeData(grillMe);

        if (grillMe.isPending) {
          if (grillMe.questions && grillMe.questions.length > 0) {
            setModalOpen(true);
            setLoading(false);
          } else {
            // Zero questions: auto-conclude with empty answer list
            setConcluding(true);
            setLoading(false);

            let concludePromise: Promise<ConcludeGrillMeResponse>;
            if (autoConcludeRef.current?.chatId === chatId) {
              concludePromise = autoConcludeRef.current.promise;
            } else {
              concludePromise = concludeGrillMe(chatId, []);
              autoConcludeRef.current = { chatId, promise: concludePromise };
            }

            try {
              const concludeResponse = await concludePromise;
              if (!isMounted) return;
              if (concludeResponse.tickets) {
                handleSuccess(concludeResponse.tickets);
              }
            } catch (err: unknown) {
              if (!isMounted) return;
              autoConcludeRef.current = null;
              setError(getErrorMessage(err));
            } finally {
              if (isMounted) {
                setConcluding(false);
              }
            }
          }
        } else {
          // Chat already has Ticket Drafts: load tickets
          const ticketsData = await getChatTickets(chatId);
          if (!isMounted) return;
          if (ticketsData.isAllChosen) {
            onNavigate?.(`/ticket-result?chatId=${chatId}`, { replace: true });
            return;
          }
          setChatData(ticketsData);
          setLoading(false);
        }
      })
      .catch((err) => {
        if (!isMounted) return;
        setError(getErrorMessage(err, 'Erro ao carregar dados do chat.'));
        setLoading(false);
      });

    return () => {
      isMounted = false;
    };
  }, [chatId, handleSuccess, onNavigate]);

  const handleConclude = useCallback(
    async (answers: ConcludeGrillMeAnswerInput[]) => {
      if (!chatId) return;
      setConcluding(true);
      setModalError(null);
      setModalValidationErrors([]);

      try {
        const response = await concludeGrillMe(chatId, answers);
        if (response.status === 'NextRound' && response.questions) {
          setGrillMeData((prev) =>
            prev
              ? {
                  ...prev,
                  currentRound: response.currentRound,
                  maxRounds: response.maxRounds,
                  questions: response.questions ?? [],
                }
              : null
          );
          setModalOpen(true);
        } else if (response.tickets) {
          setModalOpen(false);
          handleSuccess(response.tickets);
        }
      } catch (err: unknown) {
        if (err instanceof ApiError) {
          setModalError(err.message);
          setModalValidationErrors(err.errors || []);
        } else {
          setModalError(getErrorMessage(err));
        }
      } finally {
        setConcluding(false);
      }
    },
    [chatId, handleSuccess]
  );

  const handleRetryAutoConclude = useCallback(async () => {
    if (!chatId) return;
    setError(null);
    setConcluding(true);
    const retryPromise = concludeGrillMe(chatId, []);
    autoConcludeRef.current = { chatId, promise: retryPromise };

    try {
      const response = await retryPromise;
      if (response.tickets) {
        handleSuccess(response.tickets);
      }
    } catch (err: unknown) {
      autoConcludeRef.current = null;
      setError(getErrorMessage(err));
    } finally {
      setConcluding(false);
    }
  }, [chatId, handleSuccess]);

  const closeModal = useCallback(() => {
    onNavigate?.('/');
  }, [onNavigate]);

  return {
    chatData,
    grillMeData,
    loading,
    concluding,
    modalOpen,
    error,
    modalError,
    modalValidationErrors,
    handleConclude,
    handleRetryAutoConclude,
    closeModal,
  };
}
