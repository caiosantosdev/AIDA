import { ThemeProvider, createTheme, CssBaseline, Box } from '@mui/material';
import { SnackbarProvider } from 'notistack';
import Home from './pages/Home';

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
    <ThemeProvider theme={darkTheme}>
      <CssBaseline />
      <SnackbarProvider 
        maxSnack={3} 
        anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
        autoHideDuration={4000}
      >
        <Box sx={{ display: 'flex', height: '100vh', width: '100vw', overflow: 'hidden' }}>
          <Home />
        </Box>
      </SnackbarProvider>
    </ThemeProvider>
  );
}

export default App;
