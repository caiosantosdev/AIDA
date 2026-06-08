import { Box, Button, Typography, Divider } from '@mui/material';

const Sidebar = () => {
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
      }}
    >
      <Typography variant="h6" sx={{ mb: 2, fontWeight: 'bold' }}>
        Card Generator
      </Typography>
      
      <Button
        variant="outlined"
        fullWidth
        sx={{
          justifyContent: 'flex-start',
          color: 'white',
          borderColor: '#333',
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
