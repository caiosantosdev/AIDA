import React from 'react';
import { CircularProgress } from '@mui/material';
import { OverlayRoot, OverlayMessage } from './WaitingOverlay.styles';

export interface WaitingOverlayProps {
  /** Exibe ou oculta o overlay. */
  open: boolean;
  /** Mensagem opcional abaixo do spinner. */
  message?: string;
  /** Cobre a tela toda (padrão) ou apenas o container pai com `position: relative`. */
  fullScreen?: boolean;
}

export const WaitingOverlay: React.FC<WaitingOverlayProps> = ({
  open,
  message,
  fullScreen = true,
}) => (
  <OverlayRoot
    open={open}
    $fullScreen={fullScreen}
    role="status"
    aria-live="polite"
    aria-busy={open}
    data-testid="waiting-overlay"
  >
    <CircularProgress color="inherit" />
    {message && <OverlayMessage variant="body2">{message}</OverlayMessage>}
  </OverlayRoot>
);

export default WaitingOverlay;
