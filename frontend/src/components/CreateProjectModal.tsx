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
import { createProject, getProjectScopes } from '../services/api';
import type { CreateProjectResponse, ProjectScopeDto } from '../types/api';

interface CreateProjectModalProps {
  open: boolean;
  onClose: () => void;
  onSuccess: (project: CreateProjectResponse) => void;
}

const CreateProjectModal: React.FC<CreateProjectModalProps> = ({
  open,
  onClose,
  onSuccess,
}) => {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [scope, setScope] = useState<number>(1); // Default to Frontend (1)
  const [scopes, setScopes] = useState<ProjectScopeDto[]>([]);
  const [loadingScopes, setLoadingScopes] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) {
      setName('');
      setDescription('');
      setError(null);
      return;
    }
    let isMounted = true;
    getProjectScopes()
      .then((data) => {
        if (!isMounted) return;
        setScopes(data);
        if (data.length > 0) {
          setScope((prev) => (prev ? prev : data[0].value));
        }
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
  }, [open]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!name.trim()) {
      setError('O nome do projeto é obrigatório.');
      return;
    }

    setSubmitting(true);
    setError(null);
    try {
      const created = await createProject({
        name: name.trim(),
        scope,
        description: description.trim() || undefined,
      });
      onSuccess(created);
      onClose();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Erro ao criar projeto.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onClose={submitting ? undefined : onClose} maxWidth="sm" fullWidth disablePortal>
      <form onSubmit={handleSubmit} data-testid="create-project-form">
        <DialogTitle sx={{ fontWeight: 600 }}>Criar Novo Projeto</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, mt: 1 }}>
            {error && <Alert severity="error">{error}</Alert>}

            <TextField
              label="Nome do Projeto"
              placeholder="Ex.: Sistema AIDA"
              value={name}
              onChange={(e) => setName(e.target.value)}
              fullWidth
              required
              disabled={submitting}
              autoFocus
              slotProps={{ htmlInput: { 'data-testid': 'project-name-input' } }}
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
              slotProps={{ htmlInput: { 'data-testid': 'project-description-input' } }}
            />

            <TextField
              select
              label="Escopo Técnico"
              value={loadingScopes ? '' : scope}
              onChange={(e) => setScope(Number(e.target.value))}
              fullWidth
              disabled={submitting || loadingScopes}
              slotProps={{ htmlInput: { 'data-testid': 'project-scope-select' } }}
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
            color="primary"
            disabled={submitting || loadingScopes || !name.trim()}
            startIcon={submitting ? <CircularProgress size={18} color="inherit" /> : null}
            data-testid="submit-create-project-btn"
          >
            {submitting ? 'Criando...' : 'Criar Projeto'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

export default CreateProjectModal;
