import { useSnackbar } from 'notistack';
import { useNavigate } from 'react-router-dom';
import Sidebar from '../../components/Sidebar';
import ChatInput from '../../components/ChatInput';
import { processCard } from '../../services/api';
import { useCardStore } from '../../store/cardStore';
import { PageContainer } from '../../styles/common.styles';
import { HomeMain, HeroCenter, HeroTitle, InputArea } from './Home.styles';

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
    <PageContainer>
      {/* Sidebar na lateral esquerda */}
      <Sidebar />

      {/* Área Principal */}
      <HomeMain>
        {/* Centro da área principal */}
        <HeroCenter>
          <HeroTitle variant="h4">
            Insira a descrição do Ticket/Card que será criado
          </HeroTitle>
        </HeroCenter>

        {/* Parte inferior da área principal (Input) */}
        <InputArea>
          <ChatInput onSend={handleSendDescription} />
        </InputArea>
      </HomeMain>
    </PageContainer>
  );
};

export default Home;
