import { styled } from '@mui/material/styles';
import { Box, Typography, Button } from '@mui/material';

export const SidebarUserSection = styled(Box)(({ theme }) => ({
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
  paddingLeft: theme.spacing(0.5),
  paddingRight: theme.spacing(0.5),
  marginBottom: theme.spacing(1.5),
  gap: theme.spacing(1),
}));

export const SidebarUserEmail = styled(Typography)(({ theme }) => ({
  color: theme.palette.text.secondary,
  overflow: 'hidden',
  textOverflow: 'ellipsis',
  whiteSpace: 'nowrap',
  fontWeight: 500,
  fontSize: '0.75rem',
}));

export const SidebarLogoutButton = styled(Button)(({ theme }) => ({
  textTransform: 'none',
  minWidth: 'auto',
  paddingLeft: theme.spacing(1),
  paddingRight: theme.spacing(1),
  paddingTop: theme.spacing(0.2),
  paddingBottom: theme.spacing(0.2),
  fontSize: '0.75rem',
  borderColor: theme.palette.divider,
}));
