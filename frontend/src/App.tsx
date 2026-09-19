import { ThemeProvider, CssBaseline, Box } from '@mui/material';
import { SnackbarProvider } from 'notistack';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { theme } from './theme';
import Home from './pages/Home';
import ContextCards from './pages/ContextCards';
import TicketOptions from './pages/TicketOptions';
import TicketResult from './pages/TicketResult';
import ContextRecovery from './pages/ContextRecovery';

function App() {
  return (
    <BrowserRouter>
      <ThemeProvider theme={theme}>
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
