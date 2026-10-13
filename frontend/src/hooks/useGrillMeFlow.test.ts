import { describe, it, expect, vi, beforeEach } from 'vitest';
import * as React from 'react';
import { createRoot } from 'react-dom/client';
import { useGrillMeFlow } from './useGrillMeFlow';
import * as api from '../services/api';
import type { ChatTicketsResponse, ChatGrillMeDto } from '../types/api';

// Mini-DOM setup for testing hooks in Vitest node environment
(globalThis as unknown as { IS_REACT_ACT_ENVIRONMENT?: boolean }).IS_REACT_ACT_ENVIRONMENT = true;

interface MockNode {
  nodeType: number;
  tagName?: string;
  nodeName?: string;
  ownerDocument?: unknown;
  style?: Record<string, unknown>;
  childNodes?: MockNode[];
  children?: MockNode[];
  textContent?: string;
  setAttribute?: (name: string, value: string) => void;
  removeAttribute?: (name: string) => void;
  getAttribute?: (name: string) => string | null;
  appendChild?: (child: MockNode) => MockNode;
  removeChild?: (child: MockNode) => MockNode;
  insertBefore?: (child: MockNode, before: MockNode) => MockNode;
  addEventListener?: () => void;
  removeEventListener?: () => void;
}

function makeEl(tag: string): MockNode {
  const children: MockNode[] = [];
  const el: MockNode = {
    nodeType: 1,
    tagName: tag.toUpperCase(),
    nodeName: tag.toUpperCase(),
    ownerDocument: globalThis.document,
    style: {},
    childNodes: children,
    children: children,
    textContent: '',
    setAttribute: () => {},
    removeAttribute: () => {},
    getAttribute: () => null,
    appendChild: (c: MockNode) => {
      children.push(c);
      return c;
    },
    removeChild: (c: MockNode) => {
      const idx = children.indexOf(c);
      if (idx > -1) children.splice(idx, 1);
      return c;
    },
    insertBefore: (c: MockNode) => {
      children.push(c);
      return c;
    },
    addEventListener: () => {},
    removeEventListener: () => {},
  };
  return el;
}

interface GlobalWindow {
  window?: unknown;
  HTMLIFrameElement?: unknown;
  document?: unknown;
}

const g = globalThis as unknown as GlobalWindow;
if (!g.document) {
  g.window = globalThis;
  g.HTMLIFrameElement = class {};
  g.document = {
    nodeType: 9,
    createElement: makeEl,
    createElementNS: (_ns: string, tag: string) => makeEl(tag),
    createTextNode: (t: string) => ({ nodeType: 3, textContent: t, style: {} }),
    createComment: () => ({ nodeType: 8 }),
    documentElement: makeEl('html'),
    head: makeEl('head'),
    body: makeEl('body'),
    addEventListener: () => {},
    removeEventListener: () => {},
  };
}

function renderHook<T>(hookFn: () => T) {
  const result = { current: undefined as unknown as T };

  function TestComponent() {
    result.current = hookFn();
    return null;
  }

  const rootEl = makeEl('div');
  const root = createRoot(rootEl as unknown as Element);

  return {
    result,
    mount: async () => {
      await React.act(async () => {
        root.render(React.createElement(TestComponent));
      });
    },
    rerender: async () => {
      await React.act(async () => {
        root.render(React.createElement(TestComponent));
      });
    },
    unmount: async () => {
      await React.act(async () => {
        root.unmount();
      });
    },
  };
}

describe('useGrillMeFlow Hook', () => {
  const mockChatId = 'chat-123';

  const mockZeroQuestionsGrillMe: ChatGrillMeDto = {
    chatId: mockChatId,
    demanda: 'Preciso de um sistema de login',
    isPending: true,
    questions: [],
  };

  const mockQuestionsGrillMe: ChatGrillMeDto = {
    chatId: mockChatId,
    demanda: 'Preciso de um sistema de login',
    isPending: true,
    questions: [
      {
        id: 'q1',
        order: 1,
        text: 'Qual o provedor de autenticação?',
        reason: 'Definir OAuth ou local',
        suggestedAnswer: 'Google',
        answer: null,
      },
    ],
  };

  const mockSuccessTickets: ChatTicketsResponse = {
    chatId: mockChatId,
    projectId: 'proj-1',
    userInput: 'Preciso de um sistema de login',
    isAllChosen: false,
    drafts: [
      {
        id: 'd1',
        ticketNumber: 1,
        title: 'Draft 1',
        content: 'Content 1',
        isChosen: false,
      },
    ],
    chosenTickets: [],
  };

  beforeEach(() => {
    vi.restoreAllMocks();
  });

  it('zero questions triggers one conclude call automatically with empty answers', async () => {
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockZeroQuestionsGrillMe);
    const concludeSpy = vi
      .spyOn(api, 'concludeGrillMe')
      .mockResolvedValue(mockSuccessTickets);

    const { result, mount } = renderHook(() =>
      useGrillMeFlow({ chatId: mockChatId })
    );

    await mount();

    expect(concludeSpy).toHaveBeenCalledTimes(1);
    expect(concludeSpy).toHaveBeenCalledWith(mockChatId, []);
    expect(result.current.chatData).toEqual(mockSuccessTickets);
    expect(result.current.modalOpen).toBe(false);
    expect(result.current.loading).toBe(false);
    expect(result.current.concluding).toBe(false);
  });

  it('the guard prevents a second conclude call under re-renders and double effects', async () => {
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockZeroQuestionsGrillMe);
    const concludeSpy = vi
      .spyOn(api, 'concludeGrillMe')
      .mockResolvedValue(mockSuccessTickets);

    const { result, mount, rerender } = renderHook(() =>
      useGrillMeFlow({ chatId: mockChatId })
    );

    await mount();
    // Re-render multiple times
    await rerender();
    await rerender();

    expect(concludeSpy).toHaveBeenCalledTimes(1);
    expect(result.current.chatData).toEqual(mockSuccessTickets);
  });

  it('validation errors from a 400 response are stored and chat remains pending', async () => {
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockQuestionsGrillMe);
    vi.spyOn(api, 'concludeGrillMe').mockRejectedValue(
      new api.ApiError('Dados inválidos.', 400, [
        'A resposta não pode exceder 4000 caracteres',
        'Pergunta inválida',
      ])
    );

    const { result, mount } = renderHook(() =>
      useGrillMeFlow({ chatId: mockChatId })
    );

    await mount();

    expect(result.current.modalOpen).toBe(true);

    await React.act(async () => {
      await result.current.handleConclude([{ questionId: 'q1', answer: 'x'.repeat(4001) }]);
    });

    expect(result.current.modalError).toBe('Dados inválidos.');
    expect(result.current.modalValidationErrors).toEqual([
      'A resposta não pode exceder 4000 caracteres',
      'Pergunta inválida',
    ]);
    expect(result.current.modalOpen).toBe(true);
    expect(result.current.grillMeData?.isPending).toBe(true);
  });

  it('502 (AI failure) and 409 responses record their error message', async () => {
    // 502 on auto-conclude
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockZeroQuestionsGrillMe);
    vi.spyOn(api, 'concludeGrillMe').mockRejectedValue(
      new api.ApiError('Falha na comunicação com o serviço de IA.', 502)
    );

    const { result, mount } = renderHook(() =>
      useGrillMeFlow({ chatId: mockChatId })
    );

    await mount();

    expect(result.current.error).toBe('Falha na comunicação com o serviço de IA.');
    expect(result.current.grillMeData?.isPending).toBe(true);
    expect(result.current.modalOpen).toBe(false);

    // 409 on conclude in modal
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockQuestionsGrillMe);
    vi.spyOn(api, 'concludeGrillMe').mockRejectedValue(
      new api.ApiError('Este chat já teve os tickets gerados.', 409)
    );

    const modalHook = renderHook(() => useGrillMeFlow({ chatId: 'chat-409' }));
    await modalHook.mount();

    await React.act(async () => {
      await modalHook.result.current.handleConclude([]);
    });

    expect(modalHook.result.current.modalError).toBe('Este chat já teve os tickets gerados.');
    expect(modalHook.result.current.modalOpen).toBe(true);
  });

  it('retry after failure works and recovers successfully', async () => {
    vi.spyOn(api, 'getChatGrillMe').mockResolvedValue(mockZeroQuestionsGrillMe);
    const concludeSpy = vi
      .spyOn(api, 'concludeGrillMe')
      .mockRejectedValueOnce(new api.ApiError('Falha de IA temporária.', 502))
      .mockResolvedValueOnce(mockSuccessTickets);

    const { result, mount } = renderHook(() =>
      useGrillMeFlow({ chatId: mockChatId })
    );

    await mount();

    expect(concludeSpy).toHaveBeenCalledTimes(1);
    expect(result.current.error).toBe('Falha de IA temporária.');
    expect(result.current.chatData).toBeNull();

    // Trigger retry
    await React.act(async () => {
      await result.current.handleRetryAutoConclude();
    });

    expect(concludeSpy).toHaveBeenCalledTimes(2);
    expect(result.current.error).toBeNull();
    expect(result.current.chatData).toEqual(mockSuccessTickets);
    expect(result.current.grillMeData?.isPending).toBe(false);
  });
});
