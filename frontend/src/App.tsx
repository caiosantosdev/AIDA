import { ThemeProvider, CssBaseline } from '@mui/material';
import { SnackbarProvider } from 'notistack';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { theme } from './theme';
import { AppContainer } from './styles/common.styles';
import Home from './pages/Home';
import ContextCards from './pages/ContextCards';
import TicketOptions from './pages/TicketOptions';
import TicketResult from './pages/TicketResult';
import ContextRecovery from './pages/ContextRecovery';
import Onboarding from './pages/Onboarding/Onboarding';
import Login from './pages/Login';
import Signup from './pages/Signup';
import AuthGuard from './components/AuthGuard';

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
          <AppContainer>
            <Routes>
              <Route path="/login" element={<Login />} />
              <Route path="/signup" element={<Signup />} />
              <Route element={<AuthGuard />}>
                <Route path="/" element={<Home />} />
                <Route path="/context-cards" element={<ContextCards />} />
                <Route path="/ticket-options" element={<TicketOptions />} />
                <Route path="/ticket-result" element={<TicketResult />} />
                <Route path="/integrations" element={<ContextRecovery />} />
                <Route path="/projects/:projectId/onboarding" element={<Onboarding />} />
              </Route>
            </Routes>
          </AppContainer>
        </SnackbarProvider>
      </ThemeProvider>
    </BrowserRouter>
  );
}

export default App;
