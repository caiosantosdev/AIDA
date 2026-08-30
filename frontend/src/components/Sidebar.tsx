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
        bgcolor: '#000',
        display: 'flex',
        flexDirection: 'column',
        p: 2,
        borderRight: '1px solid #333',
        flexShrink: 0,
      }}
    >
      {/* ── Brand ── */}
      <Typography
        variant="h6"
        sx={{ mb: 2, fontWeight: 'bold', cursor: 'pointer' }}
        onClick={() => navigate('/')}
      >
        Card Generator
      </Typography>

      {/* ── Nav ── */}
      <Button
        variant={isActive('/integrations') ? 'contained' : 'outlined'}
        fullWidth
        startIcon={<HubIcon />}
        onClick={() => navigate('/integrations')}
        sx={{
          justifyContent: 'flex-start',
          color: 'white',
          borderColor: isActive('/integrations') ? 'transparent' : '#333',
          bgcolor: isActive('/integrations') ? '#1e1e1e' : 'transparent',
          textTransform: 'none',
          py: 1.5,
          '&:hover': {
            borderColor: '#555',
            bgcolor: 'rgba(255, 255, 255, 0.05)',
          },
        }}
      >
        Recuperação de Contexto
      </Button>

      <Divider sx={{ my: 2, borderColor: '#333' }} />

      {/* ── History section ── */}
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.75, mb: 1, px: 0.5 }}>
        <HistoryIcon sx={{ fontSize: 16, color: '#666' }} />
        <Typography variant="caption" sx={{ color: '#666', fontWeight: 600, textTransform: 'uppercase', letterSpacing: 0.5 }}>
          Histórico
        </Typography>
      </Box>

      {sessions.length === 0 ? (
        <Typography variant="caption" sx={{ color: '#444', px: 0.5, lineHeight: 1.6 }}>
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
                '&.Mui-selected': { bgcolor: '#1e1e1e' },
                '&:hover': { bgcolor: 'rgba(255,255,255,0.05)' },
              }}
            >
              <ListItemText
                primary={session.title}
                slotProps={{
                  primary: {
                    sx: {
                      fontSize: '0.8rem',
                      color: '#ccc',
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
        <Divider sx={{ my: 2, borderColor: '#333' }} />
        <Typography variant="caption" sx={{ color: '#666', textAlign: 'center', display: 'block' }}>
          TCC Project © 2026
        </Typography>
      </Box>
    </Box>
  );
};

export default Sidebar;

