import { styled } from '@mui/material/styles';
import { Box, Typography, Paper } from '@mui/material';

/**
 * Cabeçalho principal da página de resultados.
 */
export const ResultHeader = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'flex-start',
  justifyContent: 'space-between',
  flexWrap: 'wrap',
  gap: theme.spacing(2),
  marginBottom: theme.spacing(4),
}));

/**
 * Área de botões de ação do cabeçalho.
 */
export const HeaderActions = styled(Box)(({ theme }) => ({
  display: 'flex',
  gap: theme.spacing(1.5),
}));

/**
 * Lista vertical de cartões de ticket gerados.
 */
export const TicketListContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(4),
}));

/**
 * Painel que encapsula a visualização do ticket com borda e fundo oficiais.
 */
export const TicketPaper = styled(Paper)(({ theme }) => ({
  backgroundColor: theme.palette.background.paper,
  border: `1px solid ${theme.palette.divider}`,
  borderRadius: (Number(theme.shape.borderRadius) || 4) * 2,
  overflow: 'hidden',
}));

/**
 * Barra superior estilo janela/arquivo.
 */
export const FileBar = styled(Box)(({ theme }) => ({
  paddingLeft: theme.spacing(2),
  paddingRight: theme.spacing(2),
  paddingTop: theme.spacing(1.5),
  paddingBottom: theme.spacing(1.5),
  backgroundColor: theme.palette.action.hover,
  borderBottom: `1px solid ${theme.palette.divider}`,
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
}));

/**
 * Lado esquerdo da barra de arquivo acomodando as bolinhas de janela e o nome do arquivo.
 */
export const FileBarLeft = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(1),
}));

/**
 * Ações no canto superior direito da barra de arquivo (Preview, Copiar).
 */
export const FileBarActions = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(1),
}));

/**
 * Nome do arquivo em tipografia monospace.
 */
export const FileNameTypography = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  fontFamily: 'monospace',
  marginLeft: theme.spacing(1),
}));

/**
 * Área de exibição de código/markdown pré-formatada.
 */
export const MarkdownPre = styled('pre')(({ theme }) => ({
  margin: 0,
  padding: theme.spacing(3),
  fontFamily: 'monospace',
  fontSize: '0.875rem',
  lineHeight: 1.75,
  color: theme.palette.text.primary,
  whiteSpace: 'pre-wrap',
  wordBreak: 'break-word',
  overflowX: 'auto',
}));

/**
 * Rodapé de ações do ticket para botão de cópia individual.
 */
export const TicketActionFooter = styled(Box)(({ theme }) => ({
  padding: theme.spacing(2),
  display: 'flex',
  justifyContent: 'flex-end',
}));

/**
 * Bolinha decorativa simulando os controles de janela do macOS (close, minimize, maximize).
 */
export const WindowDot = styled(Box, {
  shouldForwardProp: (prop) => prop !== 'variant',
})<{ variant?: 'close' | 'minimize' | 'maximize' }>(({ variant }) => {
  const bgMap = {
    close: '#ff5f57',
    minimize: '#febc2e',
    maximize: '#28c840',
  };

  return {
    width: 12,
    height: 12,
    borderRadius: '50%',
    backgroundColor: variant ? bgMap[variant] : '#ff5f57',
  };
});
