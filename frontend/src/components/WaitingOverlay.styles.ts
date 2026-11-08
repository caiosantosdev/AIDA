import { styled } from '@mui/material/styles';
import { Backdrop, Typography } from '@mui/material';

/**
 * Fundo escuro semi-transparente que bloqueia a interação enquanto uma ação está em andamento.
 * Cobre a tela inteira (fixed) ou apenas o container pai posicionado (absolute).
 */
export const OverlayRoot = styled(Backdrop, {
  shouldForwardProp: (prop) => prop !== '$fullScreen',
})<{ $fullScreen: boolean }>(({ theme, $fullScreen }) => ({
  position: $fullScreen ? 'fixed' : 'absolute',
  zIndex: theme.zIndex.modal + 1,
  backgroundColor: 'rgba(0, 0, 0, 0.6)',
  color: '#fff',
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(2),
}));

/**
 * Mensagem opcional exibida abaixo do spinner.
 */
export const OverlayMessage = styled(Typography)({
  color: 'inherit',
});
