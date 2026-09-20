import { styled } from '@mui/material/styles';
import {
  Box,
  Typography,
  List,
  ListItemButton,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
} from '@mui/material';
import ExtensionOffIcon from '@mui/icons-material/ExtensionOff';

/**
 * Cabeçalho da página de recuperação de contexto.
 */
export const RecoveryHeader = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'flex-start',
  justifyContent: 'space-between',
  flexWrap: 'wrap',
  gap: theme.spacing(2),
  marginBottom: theme.spacing(4),
}));

/**
 * Lista vertical de integrações cadastradas.
 */
export const IntegrationList = styled(List)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(1),
  padding: 0,
}));

/**
 * Item clicável de integração com superfícies e bordas padrão do tema claro.
 */
export const IntegrationListItem = styled(ListItemButton)(({ theme }) => ({
  backgroundColor: theme.palette.background.paper,
  border: `1px solid ${theme.palette.divider}`,
  borderRadius: (Number(theme.shape.borderRadius) || 4) * 2,
  paddingLeft: theme.spacing(2.5),
  paddingRight: theme.spacing(2.5),
  paddingTop: theme.spacing(1.5),
  paddingBottom: theme.spacing(1.5),
  '&:hover': {
    borderColor: theme.palette.primary.main,
    backgroundColor: theme.palette.action.hover,
  },
}));

/**
 * Contêiner de estado vazio quando não há integrações cadastradas.
 */
export const EmptyStateContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  alignItems: 'center',
  justifyContent: 'center',
  gap: theme.spacing(2),
  paddingTop: theme.spacing(6),
  color: theme.palette.text.secondary,
}));

/**
 * Ícone ilustrativo do estado vazio.
 */
export const EmptyStateIcon = styled(ExtensionOffIcon)(({ theme }) => ({
  fontSize: 72,
  color: theme.palette.text.disabled,
}));

/**
 * Texto descritivo do estado vazio.
 */
export const EmptyStateDescription = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  textAlign: 'center',
  maxWidth: 440,
  lineHeight: 1.7,
}));

/**
 * Cabeçalho do modal de nova integração — saneado para usar a cor oficial de texto e divisores do tema claro.
 */
export const DialogHeader = styled(DialogTitle)(({ theme }) => ({
  color: theme.palette.text.primary,
  borderBottom: `1px solid ${theme.palette.divider}`,
  paddingBottom: theme.spacing(2),
}));

/**
 * Corpo do modal de nova integração com espaçamento vertical estruturado.
 */
export const DialogBody = styled(DialogContent)(({ theme }) => ({
  paddingTop: `${theme.spacing(3)} !important`,
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(3),
}));

/**
 * Rodapé de botões do diálogo com borda divisória oficial.
 */
export const DialogFooter = styled(DialogActions)(({ theme }) => ({
  paddingLeft: theme.spacing(3),
  paddingRight: theme.spacing(3),
  paddingBottom: theme.spacing(3),
  paddingTop: theme.spacing(2),
  borderTop: `1px solid ${theme.palette.divider}`,
}));

/**
 * Botão cancelar do diálogo utilizando cor secundária de texto.
 */
export const CancelButton = styled(Button)(({ theme }) => ({
  color: theme.palette.text.secondary,
}));
