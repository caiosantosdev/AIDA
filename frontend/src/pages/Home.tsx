import { Box, Typography } from '@mui/material';
import { useSnackbar } from 'notistack';
import { useNavigate } from 'react-router-dom';
import Sidebar from '../components/Sidebar';
import ChatInput from '../components/ChatInput';
import { processCard } from '../services/api';
import { useCardStore } from '../store/cardStore';

const Home = () => {
  const { enqueueSnackbar } = useSnackbar();
  const navigate = useNavigate();
  const setRawInput = useCardStore((s) => s.setRawInput);

  const handleSendDescription = async (text: string) => {
    try {
      const response = await processCard(text);

      if (response.success) {
        setRawInput(text);
        navigate('/context-cards');
      } else {
        enqueueSnackbar('O backend retornou um erro ao processar o card.', { variant: 'error' });
      }
    } catch {
      enqueueSnackbar('Erro ao conectar com o servidor. Verifique sua conexão.', { variant: 'error' });
    }
  };

  return (
    <Box sx={{ display: 'flex', width: '100%', height: '100%' }}>
      {/* Sidebar na lateral esquerda */}
      <Sidebar />

      {/* Área Principal */}
      <Box
        component="main"
        sx={{
          flexGrow: 1,
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          bgcolor: '#0f0f0f',
          position: 'relative',
        }}
      >
        {/* Centro da área principal */}
        <Box
          sx={{
            flexGrow: 1,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            flexDirection: 'column',
          }}
        >
          <Typography
            variant="h4"
            sx={{
              color: 'white',
              fontWeight: 600,
              textAlign: 'center',
              px: 4,
            }}
          >
            Insira a descrição do Ticket/Card que será criado
          </Typography>
        </Box>

        {/* Parte inferior da área principal (Input) */}
        <Box
          sx={{
            pb: 4,
            px: 2,
            width: '100%',
            display: 'flex',
            justifyContent: 'center',
          }}
        >
          <ChatInput onSend={handleSendDescription} />
        </Box>
      </Box>
    </Box>
  );
};

export default Home;
