import React, { useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  Button,
  CircularProgress,
  Alert,
} from '@mui/material';
import type { ProjectDto } from '../types/api';

interface DeleteProjectDialogProps {
  open: boolean;
  project: ProjectDto | null;
  onClose: () => void;
  onConfirm: () => Promise<void>;
}

const DeleteProjectDialog: React.FC<DeleteProjectDialogProps> = ({
  open,
  project,
  onClose,
  onConfirm,
}) => {
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  if (!project) return null;

  const handleConfirm = async () => {
    setSubmitting(true);
    setError(null);
    try {
      await onConfirm();
      onClose();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Erro ao excluir projeto.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onClose={submitting ? undefined : onClose} maxWidth="xs" fullWidth disablePortal>
      <DialogTitle sx={{ fontWeight: 600 }}>Excluir Projeto</DialogTitle>
      <DialogContent>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        <DialogContentText>
          Tem certeza que deseja excluir o projeto <strong>{project.name}</strong>? Esta ação é irreversível e excluirá permanentemente todos os chats e rascunhos de tickets associados.
        </DialogContentText>
      </DialogContent>
      <DialogActions sx={{ px: 3, pb: 2.5 }}>
        <Button onClick={onClose} disabled={submitting} color="inherit">
          Cancelar
        </Button>
        <Button
          onClick={handleConfirm}
          color="error"
          variant="contained"
          disabled={submitting}
          startIcon={submitting ? <CircularProgress size={18} color="inherit" /> : null}
          data-testid="confirm-delete-project-btn"
        >
          {submitting ? 'Excluindo...' : 'Excluir Projeto'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default DeleteProjectDialog;
