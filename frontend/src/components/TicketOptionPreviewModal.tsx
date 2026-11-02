import { useRef, useCallback } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Divider,
  IconButton,
  Button,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import {
  SplitViewContainer,
  EditorPane,
  PreviewPane,
  ModalEditorInput,
  ModalTitle,
  MarkdownContent,
} from './TicketOptionPreviewModal.styles';

export interface TicketOptionPreviewModalProps {
  open: boolean;
  letter: string;
  markdown: string;
  onChange: (value: string) => void;
  onClose: () => void;
  onChoose: (markdown: string) => void;
  loading?: boolean;
}

const TicketOptionPreviewModal = ({
  open,
  letter,
  markdown,
  onChange,
  onClose,
  onChoose,
  loading = false,
}: TicketOptionPreviewModalProps) => {
  const leftPaneRef = useRef<HTMLDivElement | null>(null);
  const rightPaneRef = useRef<HTMLDivElement | null>(null);
  const isScrollingRef = useRef<'left' | 'right' | null>(null);
  const scrollTimeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const handleLeftScroll = useCallback(() => {
    if (isScrollingRef.current === 'right') return;
    isScrollingRef.current = 'left';

    const left = leftPaneRef.current;
    const right = rightPaneRef.current;
    if (left && right) {
      const leftMax = left.scrollHeight - left.clientHeight;
      const rightMax = right.scrollHeight - right.clientHeight;
      if (leftMax > 0 && rightMax > 0) {
        const ratio = left.scrollTop / leftMax;
        right.scrollTop = ratio * rightMax;
      }
    }

    if (scrollTimeoutRef.current) {
      clearTimeout(scrollTimeoutRef.current);
    }
    scrollTimeoutRef.current = setTimeout(() => {
      isScrollingRef.current = null;
    }, 50);
  }, []);

  const handleRightScroll = useCallback(() => {
    if (isScrollingRef.current === 'left') return;
    isScrollingRef.current = 'right';

    const left = leftPaneRef.current;
    const right = rightPaneRef.current;
    if (left && right) {
      const leftMax = left.scrollHeight - left.clientHeight;
      const rightMax = right.scrollHeight - right.clientHeight;
      if (leftMax > 0 && rightMax > 0) {
        const ratio = right.scrollTop / rightMax;
        left.scrollTop = ratio * leftMax;
      }
    }

    if (scrollTimeoutRef.current) {
      clearTimeout(scrollTimeoutRef.current);
    }
    scrollTimeoutRef.current = setTimeout(() => {
      isScrollingRef.current = null;
    }, 50);
  }, []);

  const handleChoose = () => {
    onChoose(markdown);
    onClose();
  };

  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth="lg"
      fullWidth
      disablePortal
      aria-labelledby="preview-modal-title"
      data-testid={`preview-modal-${letter.toLowerCase()}`}
    >
      <DialogTitle
        id="preview-modal-title"
        component="div"
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          pr: 2,
        }}
      >
        <ModalTitle component="span" variant="h6">
          {`Preview — Opção ${letter} (ticket-opcao-${letter.toLowerCase()}.md)`}
        </ModalTitle>
        <IconButton
          aria-label="Fechar"
          onClick={onClose}
          edge="end"
          size="small"
        >
          <CloseIcon />
        </IconButton>
      </DialogTitle>

      <Divider />

      <DialogContent sx={{ p: 0, overflow: 'hidden' }}>
        <SplitViewContainer>
          <EditorPane ref={leftPaneRef} onScroll={handleLeftScroll}>
            <ModalEditorInput
              fullWidth
              multiline
              minRows={20}
              value={markdown}
              onChange={(e) => onChange(e.target.value)}
              slotProps={{
                htmlInput: {
                  'aria-label': `Editor da Opção ${letter}`,
                },
              }}
            />
          </EditorPane>

          <Divider orientation="vertical" flexItem />

          <PreviewPane ref={rightPaneRef} onScroll={handleRightScroll}>
            <MarkdownContent>
              <ReactMarkdown remarkPlugins={[remarkGfm]}>
                {markdown}
              </ReactMarkdown>
            </MarkdownContent>
          </PreviewPane>
        </SplitViewContainer>
      </DialogContent>

      <Divider />

      <DialogActions sx={{ p: 2, justifyContent: 'flex-end' }}>
        <Button
          variant="contained"
          color="success"
          size="large"
          disabled={loading || !markdown?.trim()}
          startIcon={<CheckCircleIcon />}
          onClick={handleChoose}
        >
          {`Escolher Opção ${letter}`}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default TicketOptionPreviewModal;
