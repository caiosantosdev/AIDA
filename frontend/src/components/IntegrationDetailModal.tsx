import { useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  TextField,
  Box,
  Typography,
  Chip,
  LinearProgress,
  InputAdornment,
  IconButton,
  Divider,
} from '@mui/material';
import VisibilityIcon from '@mui/icons-material/Visibility';
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import { useIntegrationStore } from '../store/integrationStore';
import type { Integration } from '../types/api';

interface Props {
  integration: Integration;
  onClose: () => void;
}

const STATUS_COLOR: Record<Integration['status'], 'warning' | 'success' | 'error'> = {
  'Em Andamento': 'warning',
  Concluída: 'success',
  Erro: 'error',
};

const IntegrationDetailModal = ({ integration, onClose }: Props) => {
  const liveIntegration = useIntegrationStore((s) =>
    s.integrations.find((i) => i.id === integration.id),
  ) ?? integration;

  const [showApiKey, setShowApiKey] = useState(false);
  const [showToken, setShowToken] = useState(false);

  const isDone = liveIntegration.status === 'Concluída';

  return (
    <Dialog open onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle sx={{ borderBottom: '1px solid #2a2a2a', pb: 2 }}>
        <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 1 }}>
          <Typography variant="h6" component="span" sx={{ fontWeight: 600 }}>
            Detalhes da Integração
          </Typography>
          <Chip
            label={liveIntegration.status}
            color={STATUS_COLOR[liveIntegration.status]}
            size="small"
          />
        </Box>
      </DialogTitle>

      {/* Progress bar — shown while in-progress, replaced by success message when done */}
      {isDone ? (
        <Box
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 1,
            px: 3,
            py: 1.5,
            bgcolor: 'success.dark',
            opacity: 0.85,
          }}
        >
          <CheckCircleIcon fontSize="small" sx={{ color: 'success.contrastText' }} />
          <Typography variant="body2" sx={{ color: 'success.contrastText' }}>
            Contexto recuperado com sucesso
          </Typography>
        </Box>
      ) : (
        <Box sx={{ px: 0 }}>
          <LinearProgress
            variant="determinate"
            value={liveIntegration.progress}
            color={liveIntegration.status === 'Erro' ? 'error' : 'warning'}
            sx={{ height: 6 }}
          />
          <Typography variant="caption" sx={{ color: '#888', px: 3, display: 'block', mt: 0.5 }}>
            Recuperando contexto… {Math.round(liveIntegration.progress)}%
          </Typography>
        </Box>
      )}

      <DialogContent sx={{ pt: '20px !important', display: 'flex', flexDirection: 'column', gap: 3 }}>
        <TextField
          label="Plataforma"
          value={liveIntegration.platform.charAt(0).toUpperCase() + liveIntegration.platform.slice(1)}
          fullWidth
          slotProps={{ input: { readOnly: true } }}
        />

        <TextField
          label="URL do Projeto"
          value={liveIntegration.projectUrl}
          fullWidth
          slotProps={{ input: { readOnly: true } }}
        />

        <Divider sx={{ borderColor: '#2a2a2a' }} />

        <TextField
          label="Chave da API (API Key)"
          value={liveIntegration.apiKey}
          type={showApiKey ? 'text' : 'password'}
          fullWidth
          slotProps={{
            input: {
              readOnly: true,
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton
                    onClick={() => setShowApiKey((v) => !v)}
                    edge="end"
                    size="small"
                    aria-label={showApiKey ? 'Ocultar chave' : 'Mostrar chave'}
                  >
                    {showApiKey ? <VisibilityOffIcon /> : <VisibilityIcon />}
                  </IconButton>
                </InputAdornment>
              ),
            },
          }}
        />

        <TextField
          label="Token de Acesso (Access Token)"
          value={liveIntegration.accessToken}
          type={showToken ? 'text' : 'password'}
          fullWidth
          slotProps={{
            input: {
              readOnly: true,
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton
                    onClick={() => setShowToken((v) => !v)}
                    edge="end"
                    size="small"
                    aria-label={showToken ? 'Ocultar token' : 'Mostrar token'}
                  >
                    {showToken ? <VisibilityOffIcon /> : <VisibilityIcon />}
                  </IconButton>
                </InputAdornment>
              ),
            },
          }}
        />
      </DialogContent>

      <DialogActions sx={{ px: 3, pb: 3, pt: 2, borderTop: '1px solid #2a2a2a' }}>
        <Button onClick={onClose} sx={{ color: '#aaa' }}>
          Fechar
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default IntegrationDetailModal;
