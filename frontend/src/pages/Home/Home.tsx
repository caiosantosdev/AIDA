import { useSnackbar } from 'notistack';
import { useNavigate } from 'react-router-dom';
import Sidebar from '../../components/Sidebar';
import ChatInput from '../../components/ChatInput';
import { createChat, getProjects } from '../../services/api';
import { useProjectStore } from '../../store/projectStore';
import { PageContainer } from '../../styles/common.styles';
import { HomeMain, HeroCenter, HeroTitle, InputArea } from './Home.styles';

const Home = () => {
  const { enqueueSnackbar } = useSnackbar();
  const navigate = useNavigate();
  const selectedProjectId = useProjectStore((s) => s.selectedProjectId);
  const projects = useProjectStore((s) => s.projects);
  const setProjects = useProjectStore((s) => s.setProjects);

  const selectedProject = projects.find((p) => p.id === selectedProjectId);

  const handleSendDescription = async (text: string) => {
    if (!selectedProjectId) {
      enqueueSnackbar('Selecione um projeto na barra lateral para iniciar um chat.', { variant: 'warning' });
      return;
    }

    try {
      const createdChat = await createChat(selectedProjectId, text);
      getProjects().then(setProjects).catch(() => {});
      navigate(`/ticket-options?chatId=${createdChat.id}`);
    } catch (err: unknown) {
      enqueueSnackbar(err instanceof Error ? err.message : 'Erro ao criar chat.', { variant: 'error' });
    }
  };

  const hasProjectSelected = Boolean(selectedProjectId);

  return (
    <PageContainer>
      <Sidebar />
      <HomeMain>
        <HeroCenter>
          <HeroTitle variant="h4" data-testid="home-hero-title">
            {hasProjectSelected
              ? `Insira a descrição do Ticket/Card para ${selectedProject?.name || 'o projeto'}`
              : 'Selecione um projeto ou um Chat'}
          </HeroTitle>
        </HeroCenter>

        <InputArea>
          <ChatInput
            onSend={handleSendDescription}
            disabled={!hasProjectSelected}
            placeholder={
              hasProjectSelected
                ? 'Insira a descrição do Ticket/Card...'
                : 'Selecione um projeto na barra lateral para iniciar um chat...'
            }
          />
        </InputArea>
      </HomeMain>
    </PageContainer>
  );
};

export default Home;
