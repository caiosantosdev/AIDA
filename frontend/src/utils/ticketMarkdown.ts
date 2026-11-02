export interface ParsedTicketMarkdown {
  title: string;
  content: string;
}

/**
 * Decomposes a full markdown string into title and content.
 * The first non-empty line becomes the title (sanitized of heading markers and max 250 chars).
 * The remainder becomes the content. If only 1 line exists, that line is used for both.
 */
export const parseTicketMarkdown = (markdown: string): ParsedTicketMarkdown => {
  if (!markdown || !markdown.trim()) {
    return { title: '', content: '' };
  }

  const lines = markdown.split(/\r?\n/);
  const firstNonEmptyIndex = lines.findIndex((l) => l.trim().length > 0);

  if (firstNonEmptyIndex === -1) {
    return { title: '', content: '' };
  }

  const rawTitle = lines[firstNonEmptyIndex].trim();
  const sanitizedTitle = rawTitle.replace(/^#+\s*/, '').trim().slice(0, 250);

  // Check if there are further lines with content
  const remainderLines = lines.slice(firstNonEmptyIndex + 1);
  const hasRemainingContent = remainderLines.some((l) => l.trim().length > 0);

  if (!hasRemainingContent) {
    return {
      title: sanitizedTitle,
      content: rawTitle,
    };
  }

  // Remove leading blank lines from remainder
  while (remainderLines.length > 0 && remainderLines[0].trim().length === 0) {
    remainderLines.shift();
  }

  const content = remainderLines.join('\n').trimEnd();

  return {
    title: sanitizedTitle,
    content,
  };
};

