import { useState } from 'react';
import {
  Box,
  TextField,
  Button,
  IconButton,
  Typography,
  Paper,
  Tooltip,
} from '@mui/material';
import ArrowBackIosNewIcon from '@mui/icons-material/ArrowBackIosNew';
import ArrowForwardIosIcon from '@mui/icons-material/ArrowForwardIos';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';

interface TicketCarouselProps {
  tickets: string[];
  onChoose: (markdown: string, index: number) => void;
  loading?: boolean;
}

const TicketCarousel = ({ tickets, onChoose, loading = false }: TicketCarouselProps) => {
  const [currentIndex, setCurrentIndex] = useState(0);
  const [editedTickets, setEditedTickets] = useState<string[]>([...tickets]);

  const handlePrev = () => setCurrentIndex((prev) => Math.max(0, prev - 1));
  const handleNext = () => setCurrentIndex((prev) => Math.min(tickets.length - 1, prev + 1));

  const handleEdit = (value: string) => {
    setEditedTickets((prev) => {
      const next = [...prev];
      next[currentIndex] = value;
      return next;
    });
  };

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 3, width: '100%' }}>
      {/* Slide indicator */}
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
        {tickets.map((_, i) => (
          <Box
            key={i}
            onClick={() => setCurrentIndex(i)}
            sx={{
              width: i === currentIndex ? 24 : 8,
              height: 8,
              borderRadius: 4,
              bgcolor: i === currentIndex ? '#7c3aed' : '#444',
              cursor: 'pointer',
              transition: 'all 0.2s',
            }}
          />
        ))}
      </Box>

      {/* Navigation + Editor */}
      <Box sx={{ display: 'flex', alignItems: 'flex-start', gap: 1, width: '100%' }}>
        <Tooltip title="Opção anterior">
          <span>
            <IconButton
              onClick={handlePrev}
              disabled={currentIndex === 0}
              sx={{ mt: 1, color: '#aaa', '&:hover': { color: 'white' } }}
            >
              <ArrowBackIosNewIcon />
            </IconButton>
          </span>
        </Tooltip>

        <Paper
          elevation={0}
          sx={{
            flexGrow: 1,
            bgcolor: '#1a1a1a',
            border: '1px solid #333',
            borderRadius: 2,
            overflow: 'hidden',
          }}
        >
          {/* Card header */}
          <Box
            sx={{
              px: 2,
              py: 1.5,
              bgcolor: '#111',
              borderBottom: '1px solid #2a2a2a',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'space-between',
            }}
          >
            <Typography variant="caption" sx={{ color: '#888', fontFamily: 'monospace' }}>
              ticket-opcao-{currentIndex + 1}.md
            </Typography>
            <Typography variant="caption" sx={{ color: '#666' }}>
              Opção {currentIndex + 1} de {tickets.length} — edite livremente antes de escolher
            </Typography>
          </Box>

          <TextField
            fullWidth
            multiline
            minRows={22}
            maxRows={30}
            value={editedTickets[currentIndex]}
            onChange={(e) => handleEdit(e.target.value)}
            sx={{
              '& .MuiOutlinedInput-root': {
                fontFamily: 'monospace',
                fontSize: '0.85rem',
                color: '#e0e0e0',
                bgcolor: '#1a1a1a',
                borderRadius: 0,
                '& fieldset': { border: 'none' },
              },
            }}
          />
        </Paper>

        <Tooltip title="Próxima opção">
          <span>
            <IconButton
              onClick={handleNext}
              disabled={currentIndex === tickets.length - 1}
              sx={{ mt: 1, color: '#aaa', '&:hover': { color: 'white' } }}
            >
              <ArrowForwardIosIcon />
            </IconButton>
          </span>
        </Tooltip>
      </Box>

      {/* Choose button */}
      <Button
        variant="contained"
        color="success"
        size="large"
        disabled={loading}
        startIcon={<CheckCircleIcon />}
        onClick={() => onChoose(editedTickets[currentIndex], currentIndex)}
        sx={{ px: 6, py: 1.5, fontSize: '1rem', fontWeight: 600 }}
      >
        Escolher esta Opção
      </Button>
    </Box>
  );
};

export default TicketCarousel;
