import { Box, Button, Typography, Divider, List, ListItemButton, ListItemText } from '@mui/material';
import { useNavigate, useLocation } from 'react-router-dom';
import HubIcon from '@mui/icons-material/Hub';
import HistoryIcon from '@mui/icons-material/History';
import { useTicketHistoryStore } from '../store/ticketHistoryStore';

const Sidebar = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const sessions = useTicketHistoryStore((s) => s.sessions);

  const isActive = (path: string) => location.pathname === path;

  return (
    <Box
      sx={{
        width: 260,
        height: '100%',
        bgcolor: 'background.paper',
        display: 'flex',
        flexDirection: 'column',
        p: 2,
        borderRight: 1,
        borderColor: 'divider',
        flexShrink: 0,
      }}
    >
      {/* ── Brand ── */}
      <Typography
        variant="h6"
        color="primary"
        sx={{ mb: 2, fontWeight: 'bold', cursor: 'pointer' }}
        onClick={() => navigate('/')}
      >
        Card Generator
      </Typography>

      {/* ── Nav ── */}
      <Button
        variant={isActive('/integrations') ? 'contained' : 'outlined'}
        color="primary"
        fullWidth
        startIcon={<HubIcon />}
        onClick={() => navigate('/integrations')}
        sx={{
          justifyContent: 'flex-start',
          textTransform: 'none',
          py: 1.5,
        }}
      >
        Recuperação de Contexto
      </Button>

      <Divider sx={{ my: 2 }} />

      {/* ── History section ── */}
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.75, mb: 1, px: 0.5 }}>
        <HistoryIcon sx={{ fontSize: 16, color: 'text.secondary' }} />
        <Typography variant="caption" sx={{ color: 'text.secondary', fontWeight: 600, textTransform: 'uppercase', letterSpacing: 0.5 }}>
          Histórico
        </Typography>
      </Box>

      {sessions.length === 0 ? (
        <Typography variant="caption" sx={{ color: 'text.secondary', px: 0.5, lineHeight: 1.6 }}>
          Seus tickets gerados aparecerão aqui.
        </Typography>
      ) : (
        <List
          disablePadding
          sx={{ flexGrow: 1, overflowY: 'auto', mx: -0.5 }}
        >
          {sessions.map((session) => (
            <ListItemButton
              key={session.id}
              onClick={() => navigate('/ticket-result', { state: { sessionId: session.id } })}
              selected={
                location.pathname === '/ticket-result' &&
                (location.state as { sessionId?: string } | null)?.sessionId === session.id
              }
              sx={{
                borderRadius: 1,
                py: 0.75,
                px: 1,
              }}
            >
              <ListItemText
                primary={session.title}
                slotProps={{
                  primary: {
                    sx: {
                      fontSize: '0.8rem',
                      whiteSpace: 'nowrap',
                      overflow: 'hidden',
                      textOverflow: 'ellipsis',
                    },
                  },
                }}
              />
            </ListItemButton>
          ))}
        </List>
      )}

      {/* ── Footer ── */}
      <Box sx={{ flexShrink: 0 }}>
        <Divider sx={{ my: 2 }} />
        <Typography variant="caption" sx={{ color: 'text.secondary', textAlign: 'center', display: 'block' }}>
          TCC Project © 2026
        </Typography>
      </Box>
    </Box>
  );
};

export default Sidebar;
