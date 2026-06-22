import { ThemeProvider, createTheme, CssBaseline, Box } from '@mui/material';
import { SnackbarProvider } from 'notistack';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Home from './pages/Home';
import ContextCards from './pages/ContextCards';
import TicketOptions from './pages/TicketOptions';
import TicketResult from './pages/TicketResult';
import ContextRecovery from './pages/ContextRecovery';

const darkTheme = createTheme({
  palette: {
    mode: 'dark',
    background: {
      default: '#0f0f0f',
      paper: '#1e1e1e',
    },
  },
});

function App() {
  return (
    <BrowserRouter>
      <ThemeProvider theme={darkTheme}>
        <CssBaseline />
        <SnackbarProvider
          maxSnack={3}
          anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
          autoHideDuration={4000}
        >
          <Box sx={{ display: 'flex', height: '100vh', width: '100vw', overflow: 'hidden' }}>
            <Routes>
              <Route path="/" element={<Home />} />
              <Route path="/context-cards" element={<ContextCards />} />
              <Route path="/ticket-options" element={<TicketOptions />} />
              <Route path="/ticket-result" element={<TicketResult />} />
              <Route path="/integrations" element={<ContextRecovery />} />
            </Routes>
          </Box>
        </SnackbarProvider>
      </ThemeProvider>
    </BrowserRouter>
  );
}

export default App;
