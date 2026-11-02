import React, { useEffect, useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  MenuItem,
  Button,
  CircularProgress,
  Box,
  Alert,
} from '@mui/material';
import { updateProject, getProjectScopes } from '../services/api';
import type { ProjectDto, ProjectScopeDto } from '../types/api';

interface EditProjectModalProps {
  open: boolean;
  project: ProjectDto | null;
  onClose: () => void;
  onSuccess: (updated: { id: string; name: string; scope: number; description?: string | null }) => void;
}

const EditProjectModalContent: React.FC<{
  open: boolean;
  project: ProjectDto;
  onClose: () => void;
  onSuccess: (updated: { id: string; name: string; scope: number; description?: string | null }) => void;
}> = ({ open, project, onClose, onSuccess }) => {
  const [name, setName] = useState(project.name);
  const [description, setDescription] = useState(project.description || '');
  const [scope, setScope] = useState<number>(project.scope);
  const [scopes, setScopes] = useState<ProjectScopeDto[]>([]);
  const [loadingScopes, setLoadingScopes] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;
    getProjectScopes()
      .then((data) => {
        if (!isMounted) return;
        setScopes(data);
      })
      .catch(() => {
        if (!isMounted) return;
        setError('Não foi possível carregar os escopos de projeto.');
      })
      .finally(() => {
        if (isMounted) {
          setLoadingScopes(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, []);

  const hasChanges =
    name.trim() !== project.name ||
    scope !== project.scope ||
    description.trim() !== (project.description || '');

  const isSubmitDisabled =
    submitting || loadingScopes || !name.trim() || !hasChanges;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim() || !hasChanges) return;

    setSubmitting(true);
    setError(null);
    try {
      const updated = await updateProject(project.id, {
        name: name.trim(),
        scope,
        description: description.trim() || undefined,
      });
      onSuccess({
        id: updated.id,
        name: updated.name,
        scope: updated.scope,
        description: updated.description,
      });
      onClose();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Erro ao atualizar projeto.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onClose={submitting ? undefined : onClose} maxWidth="sm" fullWidth disablePortal>
      <form onSubmit={handleSubmit} data-testid="edit-project-form">
        <DialogTitle sx={{ fontWeight: 600 }}>Editar Projeto</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, mt: 1 }}>
            {error && <Alert severity="error">{error}</Alert>}

            <TextField
              label="Nome do Projeto"
              value={name}
              onChange={(e) => setName(e.target.value)}
              fullWidth
              required
              disabled={submitting}
              autoFocus
              slotProps={{ htmlInput: { 'data-testid': 'edit-project-name-input' } }}
            />

            <TextField
              label="Descrição do Projeto"
              placeholder="Descreva o objetivo do projeto, contexto de negócio ou visão geral do produto..."
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              fullWidth
              multiline
              rows={4}
              disabled={submitting}
              slotProps={{ htmlInput: { 'data-testid': 'edit-project-description-input' } }}
            />

            <TextField
              select
              label="Escopo Técnico"
              value={loadingScopes ? '' : scope}
              onChange={(e) => setScope(Number(e.target.value))}
              fullWidth
              disabled={submitting || loadingScopes}
              slotProps={{ htmlInput: { 'data-testid': 'edit-project-scope-select' } }}
            >
              {loadingScopes ? (
                <MenuItem disabled value="">
                  Carregando escopos...
                </MenuItem>
              ) : (
                scopes.map((s) => (
                  <MenuItem key={s.value} value={s.value}>
                    {s.label}
                  </MenuItem>
                ))
              )}
            </TextField>
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2.5 }}>
          <Button onClick={onClose} disabled={submitting} color="inherit">
            Cancelar
          </Button>
          <Button
            type="submit"
            variant="contained"
            disabled={isSubmitDisabled}
            startIcon={submitting ? <CircularProgress size={18} color="inherit" /> : null}
            data-testid="submit-edit-project-btn"
            sx={{
              bgcolor: '#2e7d32',
              '&:hover': { bgcolor: '#1b5e20' },
              color: '#fff',
              '&.Mui-disabled': {
                bgcolor: 'action.disabledBackground',
                color: 'action.disabled',
              },
            }}
          >
            {submitting ? 'Salvando...' : 'Salvar Alterações'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

const EditProjectModal: React.FC<EditProjectModalProps> = (props) => {
  if (!props.open || !props.project) return null;
  return (
    <EditProjectModalContent
      key={`${props.project.id}-${props.project.name}-${props.project.scope}-${props.project.description || ''}`}
      {...props}
      project={props.project}
    />
  );
};

export default EditProjectModal;
