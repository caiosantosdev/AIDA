import { useState, useEffect } from 'react';
import {
  Box,
  Typography,
  Divider,
  List,
  ListItemButton,
  ListItemText,
  IconButton,
  Collapse,
  Menu,
  MenuItem,
  ListItemIcon,
} from '@mui/material';
import { useNavigate, useLocation } from 'react-router-dom';
import HistoryIcon from '@mui/icons-material/History';
import AddIcon from '@mui/icons-material/Add';
import FolderOutlinedIcon from '@mui/icons-material/FolderOutlined';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import ChatBubbleOutlineIcon from '@mui/icons-material/ChatBubbleOutlineOutlined';
import MoreVertIcon from '@mui/icons-material/MoreVertOutlined';
import EditIcon from '@mui/icons-material/EditOutlined';
import HelpOutlineIcon from '@mui/icons-material/HelpOutlineOutlined';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlineOutlined';
import { useTicketHistoryStore } from '../store/ticketHistoryStore';
import { useProjectStore } from '../store/projectStore';
import { getProjects, deleteProject, getChatTickets, logout } from '../services/api';
import { getUserEmail } from '../services/auth';
import type { ProjectDto } from '../types/api';
import CreateProjectModal from './CreateProjectModal';
import EditProjectModal from './EditProjectModal';
import DeleteProjectDialog from './DeleteProjectDialog';
import {
  SidebarUserSection,
  SidebarUserEmail,
  SidebarLogoutButton,
} from './Sidebar.styles';

export interface SidebarProps {
  initialExpandedProjects?: Record<string, boolean>;
  projects?: ProjectDto[];
}

const Sidebar = ({ initialExpandedProjects, projects: propProjects }: SidebarProps = {}) => {
  const navigate = useNavigate();
  const location = useLocation();
  const sessions = useTicketHistoryStore((s) => s.sessions);
  const storeProjects = useProjectStore((s) => s.projects);
  const projects = propProjects ?? storeProjects;
  const setProjects = useProjectStore((s) => s.setProjects);
  const selectedProjectId = useProjectStore((s) => s.selectedProjectId);
  const setSelectedProjectId = useProjectStore((s) => s.setSelectedProjectId);
  const addProject = useProjectStore((s) => s.addProject);
  const updateProjectInStore = useProjectStore((s) => s.updateProject);
  const removeProjectFromStore = useProjectStore((s) => s.removeProject);

  const [createModalOpen, setCreateModalOpen] = useState(false);
  const [expandedProjects, setExpandedProjects] = useState<Record<string, boolean>>(initialExpandedProjects || {});
  const [menuAnchorEl, setMenuAnchorEl] = useState<null | HTMLElement>(null);
  const [activeMenuProject, setActiveMenuProject] = useState<ProjectDto | null>(null);
  const [editModalProject, setEditModalProject] = useState<ProjectDto | null>(null);
  const [deleteModalProject, setDeleteModalProject] = useState<ProjectDto | null>(null);

  const userEmail = getUserEmail();

  const handleLogout = async () => {
    await logout();
    navigate('/login');
  };

  useEffect(() => {
    getProjects()
      .then((data) => setProjects(data))
      .catch(() => {});
  }, [setProjects]);

  const toggleProject = (projectId: string) => {
    setExpandedProjects((prev) => ({
      ...prev,
      [projectId]: !prev[projectId],
    }));
  };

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
        variant="h4"
        sx={{
          mb: 2,
          fontWeight: 800,
          letterSpacing: 1,
          cursor: 'pointer',
          color: 'primary.main',
        }}
        onClick={() => navigate('/')}
      >
        AIDA
      </Typography>

      <Divider sx={{ mb: 2 }} />

      {/* ── Projects section header ── */}
      <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', mb: 1, px: 0.5 }}>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.75 }}>
          <FolderOutlinedIcon sx={{ fontSize: 16, color: 'text.secondary' }} />
          <Typography variant="caption" sx={{ color: 'text.secondary', fontWeight: 600, textTransform: 'uppercase', letterSpacing: 0.5 }}>
            Projetos
          </Typography>
        </Box>
        <IconButton
          size="small"
          onClick={() => setCreateModalOpen(true)}
          data-testid="add-project-btn"
          title="Criar Novo Projeto"
          sx={{
            p: 0.25,
            bgcolor: 'action.hover',
            color: 'primary.main',
            borderRadius: '50%',
            width: 24,
            height: 24,
            border: 1,
            borderColor: 'divider',
            '&:hover': {
              bgcolor: 'primary.main',
              color: '#ffffff',
            },
          }}
        >
          <AddIcon sx={{ fontSize: 16 }} />
        </IconButton>
      </Box>

      {/* ── Projects list ── */}
      {projects.length === 0 ? (
        <Typography
          variant="caption"
          data-testid="no-projects-text"
          sx={{ color: 'text.secondary', px: 0.5, py: 0.5, lineHeight: 1.6, display: 'block' }}
        >
          Nenhum projeto cadastrado.
        </Typography>
      ) : (
        <List disablePadding sx={{ maxHeight: 220, overflowY: 'auto', mx: -0.5, mb: 1 }}>
          {projects.map((proj) => {
            const isExpanded = Boolean(expandedProjects[proj.id]);
            const isSelected = selectedProjectId === proj.id;

            return (
              <Box key={proj.id} sx={{ mb: 0.5 }}>
                <ListItemButton
                  onClick={() => {
                    setSelectedProjectId(proj.id);
                    toggleProject(proj.id);
                  }}
                  selected={isSelected}
                  data-testid={`project-item-${proj.id}`}
                  sx={{
                    borderRadius: 1,
                    py: 0.5,
                    px: 1,
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    '&:hover .project-action-btn': {
                      opacity: 1,
                      visibility: 'visible',
                    },
                  }}
                >
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5, minWidth: 0, flex: 1, mr: 0.5 }}>
                    {isExpanded ? (
                      <ExpandMoreIcon sx={{ fontSize: 16, color: 'text.secondary', flexShrink: 0 }} />
                    ) : (
                      <ChevronRightIcon sx={{ fontSize: 16, color: 'text.secondary', flexShrink: 0 }} />
                    )}
                    <Typography
                      variant="body2"
                      sx={{
                        fontWeight: isSelected ? 600 : 500,
                        whiteSpace: 'nowrap',
                        overflow: 'hidden',
                        textOverflow: 'ellipsis',
                        fontSize: '0.85rem',
                      }}
                      title={proj.name}
                    >
                      {proj.name}
                    </Typography>
                  </Box>

                  <IconButton
                    size="small"
                    className="project-action-btn"
                    data-testid={`project-menu-btn-${proj.id}`}
                    onClick={(e) => {
                      e.stopPropagation();
                      setMenuAnchorEl(e.currentTarget);
                      setActiveMenuProject(proj);
                    }}
                    sx={{
                      opacity: 0,
                      visibility: 'hidden',
                      p: 0.25,
                      color: 'text.secondary',
                      transition: 'opacity 0.2s',
                      '&:hover': {
                        bgcolor: 'action.hover',
                        color: 'text.primary',
                      },
                    }}
                  >
                    <MoreVertIcon sx={{ fontSize: 16 }} />
                  </IconButton>
                </ListItemButton>

                <Collapse in={isExpanded} timeout="auto" unmountOnExit>
                  {proj.chats.length === 0 ? (
                    <Typography
                      variant="caption"
                      data-testid={`empty-chats-${proj.id}`}
                      sx={{ color: 'text.secondary', pl: 3.5, py: 0.5, display: 'block', fontStyle: 'italic' }}
                    >
                      Nenhum chat neste projeto.
                    </Typography>
                  ) : (
                    <List disablePadding sx={{ pl: 2 }}>
                      {proj.chats.map((chat) => (
                        <ListItemButton
                          key={chat.id}
                          data-testid={`chat-item-${chat.id}`}
                          onClick={async () => {
                            setSelectedProjectId(proj.id);
                            try {
                              const data = await getChatTickets(chat.id);
                              if (data.isAllChosen) {
                                navigate(`/ticket-result?chatId=${chat.id}`);
                              } else {
                                navigate(`/ticket-options?chatId=${chat.id}`);
                              }
                            } catch {
                              navigate(`/ticket-result?chatId=${chat.id}`);
                            }
                          }}
                          sx={{
                            borderRadius: 1,
                            py: 0.25,
                            px: 1,
                            gap: 0.5,
                          }}
                        >
                          <ChatBubbleOutlineIcon sx={{ fontSize: 13, color: 'text.secondary', flexShrink: 0 }} />
                          <ListItemText
                            primary={chat.name}
                            secondary={new Date(chat.updatedAt).toLocaleDateString('pt-BR', {
                              day: '2-digit',
                              month: '2-digit',
                              year: 'numeric',
                            })}
                            slotProps={{
                              primary: {
                                sx: {
                                  fontSize: '0.75rem',
                                  whiteSpace: 'nowrap',
                                  overflow: 'hidden',
                                  textOverflow: 'ellipsis',
                                },
                              },
                              secondary: {
                                sx: { fontSize: '0.65rem' },
                              },
                            }}
                          />
                        </ListItemButton>
                      ))}
                    </List>
                  )}
                </Collapse>
              </Box>
            );
          })}
        </List>
      )}

      {/* ── History section ── */}
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.75, mb: 1, px: 0.5, mt: 1 }}>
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
        {userEmail && (
          <SidebarUserSection>
            <SidebarUserEmail
              variant="caption"
              data-testid="sidebar-user-email"
              title={userEmail}
            >
              {userEmail}
            </SidebarUserEmail>
            <SidebarLogoutButton
              size="small"
              variant="outlined"
              color="inherit"
              data-testid="logout-btn"
              onClick={handleLogout}
            >
              Sair
            </SidebarLogoutButton>
          </SidebarUserSection>
        )}
        <Typography variant="caption" sx={{ color: 'text.secondary', textAlign: 'center', display: 'block' }}>
          Made By @caiosantosdev
        </Typography>
      </Box>

      {/* ── Create Project Modal ── */}
      <CreateProjectModal
        open={createModalOpen}
        onClose={() => setCreateModalOpen(false)}
        onSuccess={(created) => {
          addProject({
            id: created.id,
            name: created.name,
            scope: created.scope,
            chats: [],
            createdAt: created.createdAt,
            updatedAt: created.createdAt,
          });
          setSelectedProjectId(created.id);
          navigate(`/projects/${created.id}/onboarding`);
        }}
      />

      {/* ── Project Actions Menu ── */}
      <Menu
        anchorEl={menuAnchorEl}
        open={Boolean(menuAnchorEl)}
        onClose={() => {
          setMenuAnchorEl(null);
          setActiveMenuProject(null);
        }}
        slotProps={{
          paper: {
            sx: { minWidth: 200, boxShadow: 3 },
          },
        }}
      >
        <MenuItem
          data-testid="project-menu-edit"
          onClick={() => {
            setEditModalProject(activeMenuProject);
            setMenuAnchorEl(null);
          }}
        >
          <ListItemIcon>
            <EditIcon fontSize="small" />
          </ListItemIcon>
          <ListItemText>Editar Projeto</ListItemText>
        </MenuItem>

        <MenuItem
          data-testid="project-menu-onboarding"
          onClick={() => {
            if (activeMenuProject) {
              navigate(`/projects/${activeMenuProject.id}/onboarding`);
            }
            setMenuAnchorEl(null);
          }}
        >
          <ListItemIcon>
            <HelpOutlineIcon fontSize="small" />
          </ListItemIcon>
          <ListItemText>Perguntas de Onboarding</ListItemText>
        </MenuItem>

        <MenuItem
          data-testid="project-menu-delete"
          onClick={() => {
            setDeleteModalProject(activeMenuProject);
            setMenuAnchorEl(null);
          }}
          sx={{
            color: 'error.main',
            '& .MuiListItemIcon-root': {
              color: 'error.main',
            },
            '&:hover': {
              bgcolor: 'error.main',
              color: 'common.white',
              '& .MuiListItemIcon-root': {
                color: 'common.white',
              },
            },
          }}
        >
          <ListItemIcon>
            <DeleteOutlineIcon fontSize="small" />
          </ListItemIcon>
          <ListItemText>Excluir Projeto</ListItemText>
        </MenuItem>
      </Menu>

      {/* ── Edit Project Modal ── */}
      <EditProjectModal
        open={Boolean(editModalProject)}
        project={editModalProject}
        onClose={() => setEditModalProject(null)}
        onSuccess={(updated) => {
          updateProjectInStore(updated.id, updated.name, updated.scope, updated.description);
        }}
      />

      {/* ── Delete Project Dialog ── */}
      <DeleteProjectDialog
        open={Boolean(deleteModalProject)}
        project={deleteModalProject}
        onClose={() => setDeleteModalProject(null)}
        onConfirm={async () => {
          if (deleteModalProject) {
            await deleteProject(deleteModalProject.id);
            removeProjectFromStore(deleteModalProject.id);
            if (selectedProjectId === deleteModalProject.id) {
              setSelectedProjectId(null);
              navigate('/');
            }
          }
        }}
      />
    </Box>
  );
};

export default Sidebar;
