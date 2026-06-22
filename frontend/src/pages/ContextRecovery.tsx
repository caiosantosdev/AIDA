import { useState } from 'react';
import {
  Box,
  Typography,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  TextField,
  CircularProgress,
  Divider,
  InputAdornment,
  IconButton,
} from '@mui/material';
import type { SelectChangeEvent } from '@mui/material';
import AddCircleIcon from '@mui/icons-material/AddCircle';
import ExtensionOffIcon from '@mui/icons-material/ExtensionOff';
import VisibilityIcon from '@mui/icons-material/Visibility';
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff';
import { useSnackbar } from 'notistack';
import Sidebar from '../components/Sidebar';
import { connectTrello } from '../services/api';
import type { IntegrationPlatform } from '../types/api';

interface TrelloFormState {
  apiKey: string;
  accessToken: string;
  boardUrl: string;
}

interface TrelloFormErrors {
  apiKey?: string;
  accessToken?: string;
  boardUrl?: string;
}

const EMPTY_FORM: TrelloFormState = { apiKey: '', accessToken: '', boardUrl: '' };

const ContextRecovery = () => {
  const { enqueueSnackbar } = useSnackbar();

  const [open, setOpen] = useState(false);
  const [platform, setPlatform] = useState<IntegrationPlatform | ''>('');
  const [form, setForm] = useState<TrelloFormState>(EMPTY_FORM);
  const [errors, setErrors] = useState<TrelloFormErrors>({});
  const [saving, setSaving] = useState(false);
  const [showToken, setShowToken] = useState(false);

  const handleOpen = () => setOpen(true);

  const handleClose = () => {
    if (saving) return;
    setOpen(false);
    setPlatform('');
    setForm(EMPTY_FORM);
    setErrors({});
    setShowToken(false);
  };

  const handlePlatformChange = (e: SelectChangeEvent) => {
    setPlatform(e.target.value as IntegrationPlatform | '');
    setForm(EMPTY_FORM);
    setErrors({});
  };

  const handleFieldChange =
    (field: keyof TrelloFormState) => (e: React.ChangeEvent<HTMLInputElement>) => {
      setForm((prev) => ({ ...prev, [field]: e.target.value }));
      if (errors[field]) setErrors((prev) => ({ ...prev, [field]: undefined }));
    };

  const validate = (): boolean => {
    const next: TrelloFormErrors = {};
    if (!form.apiKey.trim()) next.apiKey = 'A chave da API é obrigatória.';
    if (!form.accessToken.trim()) next.accessToken = 'O token de acesso é obrigatório.';
    if (!form.boardUrl.trim()) {
      next.boardUrl = 'A URL do quadro é obrigatória.';
    } else if (!form.boardUrl.startsWith('https://trello.com/b/')) {
      next.boardUrl = 'Insira uma URL válida do Trello (ex: https://trello.com/b/ID/nome).';
    }
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSave = async () => {
    if (platform !== 'trello' || !validate()) return;
    setSaving(true);
    try {
      const result = await connectTrello({
        apiKey: form.apiKey,
        accessToken: form.accessToken,
        boardUrl: form.boardUrl,
      });
      handleClose();
      enqueueSnackbar(result.message, { variant: 'success' });
    } catch {
      enqueueSnackbar(
        'Erro ao conectar com o Trello. Verifique os dados e tente novamente.',
        { variant: 'error' }
      );
    } finally {
      setSaving(false);
    }
  };

  return (
    <Box sx={{ display: 'flex', width: '100%', height: '100%' }}>
      <Sidebar />

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          bgcolor: '#0f0f0f',
          overflowY: 'auto',
          p: 4,
        }}
      >
        <Box sx={{ maxWidth: 860, mx: 'auto', width: '100%' }}>
          {/* Page header */}
          <Box
            sx={{
              display: 'flex',
              alignItems: 'flex-start',
              justifyContent: 'space-between',
              flexWrap: 'wrap',
              gap: 2,
              mb: 4,
            }}
          >
            <Box>
              <Typography variant="h5" sx={{ color: 'white', fontWeight: 600 }}>
                Recuperação de Contexto
              </Typography>
              <Typography variant="body2" sx={{ color: '#aaa', mt: 0.5 }}>
                Conecte plataformas ágeis para enriquecer a geração de tickets com histórico real
                do seu projeto.
              </Typography>
            </Box>
            <Button
              variant="contained"
              startIcon={<AddCircleIcon />}
              onClick={handleOpen}
              sx={{ bgcolor: '#7c3aed', '&:hover': { bgcolor: '#6d28d9' }, whiteSpace: 'nowrap' }}
            >
              Adicionar Integração
            </Button>
          </Box>

          <Divider sx={{ borderColor: '#2a2a2a', mb: 6 }} />

          {/* Empty state */}
          <Box
            sx={{
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              justifyContent: 'center',
              gap: 2,
              pt: 6,
              color: '#555',
            }}
          >
            <ExtensionOffIcon sx={{ fontSize: 72, color: '#333' }} />
            <Typography variant="h6" sx={{ color: '#555' }}>
              Nenhuma integração configurada
            </Typography>
            <Typography
              variant="body2"
              sx={{ color: '#444', textAlign: 'center', maxWidth: 440, lineHeight: 1.7 }}
            >
              Conecte o Trello para que o sistema possa recuperar o histórico de cards do seu
              projeto e gerar tickets com muito mais contexto.
            </Typography>
            <Button
              variant="outlined"
              startIcon={<AddCircleIcon />}
              onClick={handleOpen}
              sx={{
                mt: 1,
                color: '#777',
                borderColor: '#333',
                '&:hover': { borderColor: '#666', color: 'white' },
              }}
            >
              Adicionar Integração
            </Button>
          </Box>
        </Box>
      </Box>

      {/* ── Integration Dialog ── */}
      <Dialog
        open={open}
        onClose={handleClose}
        maxWidth="sm"
        fullWidth
        // PaperProps={{ sx: { bgcolor: '#1a1a1a', border: '1px solid #333', borderRadius: 2 } }}
      >
        <DialogTitle sx={{ color: 'white', borderBottom: '1px solid #2a2a2a', pb: 2 }}>
          Nova Integração
        </DialogTitle>

        <DialogContent sx={{ pt: '24px !important', display: 'flex', flexDirection: 'column', gap: 3 }}>
          {/* Platform selector */}
          <FormControl fullWidth>
            <InputLabel id="platform-label">Plataforma</InputLabel>
            <Select
              labelId="platform-label"
              value={platform}
              label="Plataforma"
              onChange={handlePlatformChange}
            >
              <MenuItem value="trello">Trello</MenuItem>
            </Select>
          </FormControl>

          {/* Trello-specific fields — rendered only when Trello is selected */}
          {platform === 'trello' && (
            <>
              <TextField
                label="Chave da API (API Key)"
                value={form.apiKey}
                onChange={handleFieldChange('apiKey')}
                error={!!errors.apiKey}
                helperText={errors.apiKey ?? 'Encontre sua chave em trello.com/app-key'}
                fullWidth
                autoComplete="off"
              />

              <TextField
                label="Token de Acesso (Access Token)"
                type={showToken ? 'text' : 'password'}
                value={form.accessToken}
                onChange={handleFieldChange('accessToken')}
                error={!!errors.accessToken}
                helperText={errors.accessToken}
                fullWidth
                autoComplete="off"
                slotProps={{
                  input: {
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

              <TextField
                label="URL do Quadro (Board URL)"
                placeholder="https://trello.com/b/xYzaBcD1/nome-do-projeto"
                value={form.boardUrl}
                onChange={handleFieldChange('boardUrl')}
                error={!!errors.boardUrl}
                helperText={
                  errors.boardUrl ?? 'Ex: https://trello.com/b/xYzaBcD1/nome-do-projeto'
                }
                fullWidth
                autoComplete="off"
              />
            </>
          )}
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 3, pt: 2, borderTop: '1px solid #2a2a2a' }}>
          <Button onClick={handleClose} disabled={saving} sx={{ color: '#aaa' }}>
            Cancelar
          </Button>
          <Button
            variant="contained"
            disabled={!platform || saving}
            onClick={handleSave}
            startIcon={saving ? <CircularProgress size={16} color="inherit" /> : undefined}
            sx={{ bgcolor: '#7c3aed', '&:hover': { bgcolor: '#6d28d9' } }}
          >
            {saving ? 'Salvando...' : 'Salvar'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default ContextRecovery;
