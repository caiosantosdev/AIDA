import { Box, TextField, InputAdornment, IconButton, CircularProgress } from '@mui/material';
import { useState, type KeyboardEvent } from 'react';
import SendIcon from '@mui/icons-material/Send';

interface ChatInputProps {
  onSend: (text: string) => Promise<void>;
}

const ChatInput = ({ onSend }: ChatInputProps) => {
  const [message, setMessage] = useState('');
  const [loading, setLoading] = useState(false);

  const isInvalid = !message.trim();

  const handleSend = async () => {
    if (isInvalid || loading) return;

    try {
      setLoading(true);
      await onSend(message.trim());
      setMessage('');
    } finally {
      setLoading(false);
    }
  };

  const handleKeyDown = (e: KeyboardEvent<HTMLDivElement>) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  return (
    <Box
      sx={{
        width: '100%',
        maxWidth: 768,
        mx: 'auto',
        p: 2,
        position: 'relative',
      }}
    >
      <TextField
        fullWidth
        multiline
        minRows={1}
        maxRows={10}
        placeholder="Insira a descrição do Ticket/Card..."
        value={message}
        onChange={(e) => setMessage(e.target.value)}
        onKeyDown={handleKeyDown}
        disabled={loading}
        sx={{
          '& .MuiOutlinedInput-root': {
            bgcolor: '#212121',
            borderRadius: 3,
            color: 'white',
            pr: 1,
            '& fieldset': {
              borderColor: '#333',
            },
            '&:hover fieldset': {
              borderColor: '#444',
            },
            '&.Mui-focused fieldset': {
              borderColor: '#666',
            },
          },
        }}
        slotProps={{
          input: {
            endAdornment: (
              <InputAdornment position="end">
                <IconButton
                  onClick={handleSend}
                  disabled={isInvalid || loading}
                  sx={{
                    bgcolor: isInvalid ? 'transparent' : 'white',
                    color: isInvalid ? '#666' : 'black',
                    borderRadius: 1.5,
                    width: 32,
                    height: 32,
                    '&:hover': {
                      bgcolor: isInvalid ? 'transparent' : '#e0e0e0',
                    },
                    '&.Mui-disabled': {
                      bgcolor: 'transparent',
                      color: '#444',
                    },
                  }}
                >
                  {loading ? (
                    <CircularProgress size={18} color="inherit" />
                  ) : (
                    <SendIcon sx={{ fontSize: 18 }} />
                  )}
                </IconButton>
              </InputAdornment>
            ),
          },
        }}
      />
    </Box>
  );
};

export default ChatInput;
