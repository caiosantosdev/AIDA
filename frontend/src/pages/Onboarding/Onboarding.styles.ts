import { styled } from '@mui/material/styles';
import { Box, Paper, Typography } from '@mui/material';

export const OnboardingHeader = styled(Box)(({ theme }) => ({
  display: 'flex',
  justifyContent: 'space-between',
  alignItems: 'center',
  marginBottom: theme.spacing(3),
  gap: theme.spacing(2),
}));

export const DescriptionCard = styled(Paper)(({ theme }) => ({
  padding: theme.spacing(3),
  marginBottom: theme.spacing(3),
  borderRadius: 8,
  border: `1px solid ${theme.palette.divider}`,
  boxShadow: 'none',
  backgroundColor: '#FFFFFF',
}));

export const QuestionCard = styled(Paper)(({ theme }) => ({
  padding: theme.spacing(3),
  marginBottom: theme.spacing(2.5),
  borderRadius: 8,
  border: `1px solid ${theme.palette.divider}`,
  boxShadow: 'none',
  transition: 'border-color 0.2s, box-shadow 0.2s',
  '&:hover': {
    borderColor: theme.palette.primary.main,
  },
}));

export const QuestionTitle = styled(Typography)(({ theme }) => ({
  fontWeight: 600,
  fontSize: '1rem',
  color: theme.palette.text.primary,
  marginBottom: theme.spacing(1.5),
  display: 'flex',
  alignItems: 'center',
  gap: theme.spacing(1),
}));

export const AnswerDisplay = styled(Box)(({ theme }) => ({
  padding: theme.spacing(1.5, 2),
  borderRadius: 6,
  backgroundColor: theme.palette.action.hover,
  border: `1px solid transparent`,
  cursor: 'pointer',
  transition: 'all 0.2s ease-in-out',
  minHeight: 48,
  display: 'flex',
  alignItems: 'center',
  justifyContent: 'space-between',
  '&:hover': {
    backgroundColor: 'rgba(30, 136, 229, 0.08)',
    borderColor: theme.palette.primary.light,
  },
}));
