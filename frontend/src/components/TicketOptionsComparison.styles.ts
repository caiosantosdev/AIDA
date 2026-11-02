import { styled } from '@mui/material/styles';
import { Box, Paper, TextField, Typography } from '@mui/material';

/**
 * Nome do arquivo da opção em fonte monoespaçada.
 */
export const OptionFileName = styled(Typography)(({ theme }) => ({
  fontFamily: 'monospace',
  color: theme.palette.text.secondary,
}));

/**
 * Editor de texto multilinha do conteúdo da opção, sem borda interna.
 */
export const OptionEditor = styled(TextField)(({ theme }) => ({
  '& .MuiOutlinedInput-root': {
    fontFamily: 'monospace',
    fontSize: '0.85rem',
    color: theme.palette.text.primary,
    backgroundColor: theme.palette.background.paper,
    borderRadius: 0,
    '& fieldset': { border: 'none' },
  },
}));

/**
 * Contêiner vertical que agrupa a grade de opções e o rodapé do componente.
 */
export const ComparisonContainer = styled(Box)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  gap: theme.spacing(3),
  width: '100%',
}));

/**
 * Grade de opções lado a lado (2 colunas). Opções além da segunda quebram
 * para a linha debaixo; em telas estreitas as colunas são empilhadas.
 */
export const OptionsGrid = styled(Box)(({ theme }) => ({
  display: 'grid',
  gridTemplateColumns: 'repeat(2, minmax(0, 1fr))',
  gap: theme.spacing(3),
  alignItems: 'start',
  [theme.breakpoints.down('md')]: {
    gridTemplateColumns: 'minmax(0, 1fr)',
  },
}));

/**
 * Cartão de uma opção individual de ticket.
 */
export const OptionCard = styled(Paper)(({ theme }) => ({
  display: 'flex',
  flexDirection: 'column',
  backgroundColor: theme.palette.background.paper,
  border: `1px solid ${theme.palette.divider}`,
  borderRadius: Number(theme.shape.borderRadius) * 2,
  overflow: 'hidden',
}));

/**
 * Cabeçalho do cartão com o nome do arquivo e a letra da opção.
 */
export const OptionHeader = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
  gap: theme.spacing(1),
  padding: theme.spacing(1.5, 2),
  backgroundColor: theme.palette.action.hover,
  borderBottom: `1px solid ${theme.palette.divider}`,
}));

/**
 * Rodapé do cartão que abriga o botão de escolha da opção.
 */
export const OptionFooter = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'center',
  alignItems: 'center',
  gap: theme.spacing(2),
  padding: theme.spacing(2),
  borderTop: `1px solid ${theme.palette.divider}`,
}));
