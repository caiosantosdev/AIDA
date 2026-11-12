import {
  Dialog,
  DialogContent,
  Divider,
  IconButton,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import {
  ModalHeader,
  ReadOnlyPreviewPane,
  ModalTitle,
  MarkdownContent,
} from './TicketPreviewModal.styles';

export interface TicketPreviewModalProps {
  open: boolean;
  ticketNumber: number;
  markdown: string;
  onClose: () => void;
}

const TicketPreviewModal = ({
  open,
  ticketNumber,
  markdown,
  onClose,
}: TicketPreviewModalProps) => {
  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth="lg"
      fullWidth
      disablePortal
      aria-labelledby="ticket-preview-modal-title"
      data-testid={`ticket-preview-modal-${ticketNumber}`}
    >
      <ModalHeader id="ticket-preview-modal-title" component="div">
        <ModalTitle component="span" variant="h6">
          {`Preview — Ticket ${ticketNumber} (ticket-${ticketNumber}.md)`}
        </ModalTitle>
        <IconButton
          aria-label="Fechar"
          onClick={onClose}
          edge="end"
          size="small"
        >
          <CloseIcon />
        </IconButton>
      </ModalHeader>

      <Divider />

      <DialogContent sx={{ p: 0, overflow: 'hidden' }}>
        <ReadOnlyPreviewPane>
          <MarkdownContent>
            <ReactMarkdown remarkPlugins={[remarkGfm]}>
              {markdown}
            </ReactMarkdown>
          </MarkdownContent>
        </ReadOnlyPreviewPane>
      </DialogContent>
    </Dialog>
  );
};

export default TicketPreviewModal;
