// Mini-DOM setup for testing hooks in Vitest node environment
(globalThis as unknown as { IS_REACT_ACT_ENVIRONMENT?: boolean }).IS_REACT_ACT_ENVIRONMENT = true;

export interface MockNode {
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

export function makeEl(tag: string): MockNode {
  const children: MockNode[] = [];
  const el: MockNode = {
    nodeType: 1,
    tagName: tag.toUpperCase(),
    nodeName: tag.toUpperCase(),
    ownerDocument: (globalThis as unknown as { document?: unknown }).document,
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

export const ensureMockDom = (): void => {
  const g = globalThis as unknown as {
    window?: unknown;
    HTMLIFrameElement?: unknown;
    document?: unknown;
  };

  if (!g.document) {
    g.window = globalThis;
    (globalThis as any).addEventListener = (globalThis as any).addEventListener || (() => {});
    (globalThis as any).removeEventListener = (globalThis as any).removeEventListener || (() => {});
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
      querySelector: () => null,
      querySelectorAll: () => [],
      addEventListener: () => {},
      removeEventListener: () => {},
    };
  }
};
