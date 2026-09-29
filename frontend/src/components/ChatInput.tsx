import { Box, TextField, InputAdornment, IconButton, CircularProgress } from '@mui/material';
import { useState, type KeyboardEvent } from 'react';
import SendIcon from '@mui/icons-material/Send';

interface ChatInputProps {
  onSend: (text: string) => Promise<void>;
  disabled?: boolean;
  placeholder?: string;
}

const ChatInput = ({ onSend, disabled = false, placeholder }: ChatInputProps) => {
  const [message, setMessage] = useState('');
  const [loading, setLoading] = useState(false);

  const isInvalid = !message.trim() || disabled;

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
        placeholder={placeholder ?? "Insira a descrição do Ticket/Card..."}
        value={message}
        onChange={(e) => setMessage(e.target.value)}
        onKeyDown={handleKeyDown}
        disabled={loading || disabled}
        sx={{
          '& .MuiOutlinedInput-root': {
            bgcolor: '#F5F2EB',
            borderRadius: 3,
            color: '#000000',
            pr: 1,
            border: '2px solid #E2DDD5',
            background: 'linear-gradient(#F5F2EB, #F5F2EB) padding-box, linear-gradient(#E2DDD5, #E2DDD5) border-box',
            transition: 'box-shadow 0.25s ease, border-color 0.25s ease, background 0.25s ease',
            '& fieldset': {
              border: 'none',
            },
            '&:hover': {
              border: '2px solid #D5CFC5',
              background: 'linear-gradient(#F5F2EB, #F5F2EB) padding-box, linear-gradient(#D5CFC5, #D5CFC5) border-box',
            },
            '&.Mui-focused': {
              border: '2px solid transparent',
              background: 'linear-gradient(#F5F2EB, #F5F2EB) padding-box, linear-gradient(135deg, #1565C0 0%, #1E88E5 50%, #42A5F5 100%) border-box',
              boxShadow: '0 0 12px rgba(30, 136, 229, 0.25)',
            },
            '& input, & textarea': {
              color: '#000000',
              '&::placeholder': {
                color: '#666666',
                opacity: 1,
              },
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
                    bgcolor: isInvalid ? 'transparent' : 'primary.main',
                    color: isInvalid ? '#9E9E9E' : '#FFFFFF',
                    borderRadius: 1.5,
                    width: 32,
                    height: 32,
                    '&:hover': {
                      bgcolor: isInvalid ? 'transparent' : 'primary.dark',
                    },
                    '&.Mui-disabled': {
                      bgcolor: 'transparent',
                      color: '#BDBDBD',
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
