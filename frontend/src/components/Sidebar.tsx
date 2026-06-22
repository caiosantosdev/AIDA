import { Box, Button, Typography, Divider } from '@mui/material';
import { useNavigate, useLocation } from 'react-router-dom';
import HubIcon from '@mui/icons-material/Hub';

const Sidebar = () => {
  const navigate = useNavigate();
  const location = useLocation();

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
      <Typography
        variant="h6"
        sx={{ mb: 2, fontWeight: 'bold', cursor: 'pointer' }}
        onClick={() => navigate('/')}
      >
        Card Generator
      </Typography>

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

      <Box sx={{ flexGrow: 1 }} />

      <Divider sx={{ my: 2, borderColor: '#333' }} />

      <Typography variant="caption" sx={{ color: '#666', textAlign: 'center' }}>
        TCC Project © 2026
      </Typography>
    </Box>
  );
};

export default Sidebar;
