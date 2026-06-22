import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import {
  Box,
  Typography,
  Paper,
  Button,
  Snackbar,
  Alert,
  Divider,
} from '@mui/material';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import CheckIcon from '@mui/icons-material/Check';
import AddIcon from '@mui/icons-material/Add';
import Sidebar from '../components/Sidebar';
import { useCardStore } from '../store/cardStore';

interface LocationState {
  markdown?: string;
}

const TicketResult = () => {
  const location = useLocation();
  const navigate = useNavigate();
  const routeState = location.state as LocationState | null;

  // Dual-source: route state (primary, set by navigate()) and store (fallback).
  // The store is the safety net for cases where route state is lost (e.g., a
  // hard refresh), or when timing of state updates caused the race condition.
  const storeMarkdown = useCardStore((s) => s.finalTicket);
  const reset = useCardStore((s) => s.reset);

  const markdown = routeState?.markdown || storeMarkdown;

  const [copied, setCopied] = useState(false);
  const [snackOpen, setSnackOpen] = useState(false);

  useEffect(() => {
    if (!markdown) {
      navigate('/');
    }
  }, [markdown, navigate]);

  // Clean up the store when the user leaves this page (e.g., navigates to "Novo Ticket").
  // This is safe here because the markdown has already been read and rendered.
  useEffect(() => {
    return () => {
      reset();
    };
  }, [reset]);

  const handleCopy = async () => {
    try {
      await navigator.clipboard.writeText(markdown);
      setCopied(true);
      setSnackOpen(true);
      setTimeout(() => setCopied(false), 2500);
    } catch {
      setSnackOpen(true);
    }
  };

  if (!markdown) return null;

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
          {/* Header */}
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
                Ticket Gerado com Sucesso!
              </Typography>
              <Typography variant="body2" sx={{ color: '#aaa', mt: 0.5 }}>
                Seu ticket em Markdown está pronto. Copie o conteúdo abaixo.
              </Typography>
            </Box>

            <Box sx={{ display: 'flex', gap: 1.5 }}>
              <Button
                variant="outlined"
                startIcon={copied ? <CheckIcon /> : <ContentCopyIcon />}
                onClick={handleCopy}
                color={copied ? 'success' : 'inherit'}
                sx={{
                  color: copied ? undefined : 'white',
                  borderColor: copied ? undefined : '#555',
                  '&:hover': { borderColor: '#888' },
                }}
              >
                {copied ? 'Copiado!' : 'Copiar para a Área de Transferência'}
              </Button>

              <Button
                variant="contained"
                startIcon={<AddIcon />}
                onClick={() => navigate('/')}
                sx={{
                  bgcolor: '#7c3aed',
                  '&:hover': { bgcolor: '#6d28d9' },
                }}
              >
                Novo Ticket
              </Button>
            </Box>
          </Box>

          {/* Markdown display */}
          <Paper
            elevation={0}
            sx={{
              bgcolor: '#1a1a1a',
              border: '1px solid #2a2a2a',
              borderRadius: 2,
              overflow: 'hidden',
            }}
          >
            {/* File bar */}
            <Box
              sx={{
                px: 2,
                py: 1.5,
                bgcolor: '#111',
                borderBottom: '1px solid #2a2a2a',
                display: 'flex',
                alignItems: 'center',
                gap: 1,
              }}
            >
              <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#ff5f57' }} />
              <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#febc2e' }} />
              <Box sx={{ width: 12, height: 12, borderRadius: '50%', bgcolor: '#28c840' }} />
              <Typography
                variant="caption"
                sx={{ color: '#888', fontFamily: 'monospace', ml: 1 }}
              >
                ticket-final.md
              </Typography>
            </Box>

            {/* Content */}
            <Box
              component="pre"
              sx={{
                m: 0,
                p: 3,
                fontFamily: 'monospace',
                fontSize: '0.875rem',
                lineHeight: 1.75,
                color: '#e0e0e0',
                whiteSpace: 'pre-wrap',
                wordBreak: 'break-word',
                overflowX: 'auto',
              }}
            >
              {markdown}
            </Box>

            <Divider sx={{ borderColor: '#2a2a2a' }} />

            {/* Footer copy button */}
            <Box sx={{ p: 2, display: 'flex', justifyContent: 'flex-end' }}>
              <Button
                variant="outlined"
                size="small"
                startIcon={copied ? <CheckIcon /> : <ContentCopyIcon />}
                onClick={handleCopy}
                color={copied ? 'success' : 'inherit'}
                sx={{
                  color: copied ? undefined : '#aaa',
                  borderColor: copied ? undefined : '#444',
                }}
              >
                {copied ? 'Copiado!' : 'Copiar'}
              </Button>
            </Box>
          </Paper>
        </Box>
      </Box>

      <Snackbar
        open={snackOpen}
        autoHideDuration={3000}
        onClose={() => setSnackOpen(false)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
      >
        <Alert severity="success" onClose={() => setSnackOpen(false)}>
          Markdown copiado para a área de transferência!
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default TicketResult;
