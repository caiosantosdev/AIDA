import { styled } from '@mui/material/styles';
import { Box, DialogContent, DialogActions, Typography } from '@mui/material';

/**
 * Contêiner principal para a lista de perguntas do Grill Me dentro do Dialog.
 */
export const ModalContentContainer = styled(DialogContent)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(3),
  paddingTop: theme.spacing(2),
}));

/**
 * Cartão que envolve cada pergunta individual e seu campo de resposta.
 */
export const QuestionItemBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(1),
  padding: theme.spacing(2),
  borderRadius: Number(theme.shape.borderRadius) * 1.5,
  border: `1px solid ${theme.palette.divider}`,
  backgroundColor: theme.palette.background.paper,
}));

/**
 * Título e número da pergunta com destaque tipográfico.
 */
export const QuestionTitle = styled(Typography)(({ theme }) => ({
  fontWeight: 700,
  color: theme.palette.text.primary,
}));

/**
 * Motivo explicativo de por que a pergunta está sendo feita (legado).
 */
export const QuestionReason = styled(Typography)(({ theme }) => ({
  fontStyle: 'italic',
  color: theme.palette.text.secondary,
}));

/**
 * Sugestão de resposta da pergunta formulada pela IA.
 */
export const QuestionSuggestion = styled(Typography)(({ theme }) => ({
  fontStyle: 'italic',
  color: theme.palette.text.secondary,
  fontSize: '0.8rem',
}));

/**
 * Contêiner para o botão de usar sugestão da pergunta.
 */
export const SuggestionBox = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'flex-start',
  marginTop: theme.spacing(0.5),
}));

/**
 * Rodapé de ações do modal contendo o aviso de perguntas descartadas e botões.
 */
export const ModalFooter = styled(DialogActions)(({ theme }) => ({
  paddingLeft: theme.spacing(3),
  paddingRight: theme.spacing(3),
  paddingTop: theme.spacing(2),
  paddingBottom: theme.spacing(2),
  justifyContent: 'space-between',
  alignItems: 'center',
}));

/**
 * Legenda que informa quantas perguntas não respondidas serão descartadas.
 */
export const DiscardCaption = styled(Typography)(({ theme }) => ({
  fontStyle: 'italic',
  color: theme.palette.text.secondary,
}));

/**
 * Grupo de botões de ação (Cancelar e Concluir).
 */
export const ActionButtonGroup = styled(Box)(({ theme }) => ({
  display: 'flex',
  gap: theme.spacing(1),
}));

/**
 * Título/destaque de mensagem de erro no alerta do modal.
 */
export const ModalAlertHeadline = styled(Typography, {
  shouldForwardProp: (prop) => prop !== '$hasErrors',
})<{ $hasErrors?: boolean }>(({ theme, $hasErrors }) => ({
  fontWeight: $hasErrors ? 600 : 400,
  marginBottom: $hasErrors ? theme.spacing(0.5) : 0,
  fontSize: '0.875rem',
}));


