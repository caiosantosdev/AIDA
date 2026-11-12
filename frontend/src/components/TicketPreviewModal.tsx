import {
  Dialog,
  DialogTitle,
  DialogContent,
  Divider,
  IconButton,
} from '@mui/material';
import CloseIcon from '@mui/icons-material/Close';
import ReactMarkdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import {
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
      <DialogTitle
        id="ticket-preview-modal-title"
        component="div"
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          pr: 2,
        }}
      >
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
      </DialogTitle>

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
