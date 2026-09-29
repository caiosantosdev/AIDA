import { describe, it, expect, beforeEach } from 'vitest';
import { renderToString } from 'react-dom/server';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter } from 'react-router-dom';
import { SnackbarProvider } from 'notistack';
import { theme } from '../../theme';
import Home from './Home';
import { useProjectStore } from '../../store/projectStore';

describe('Home Page Component', () => {
  beforeEach(() => {
    useProjectStore.setState({
      projects: [],
      selectedProjectId: null,
    });
  });

  it('renders "Selecione um projeto ou um Chat" when no project is selected', () => {
    const html = renderToString(
      <MemoryRouter>
        <ThemeProvider theme={theme}>
          <SnackbarProvider>
            <Home />
          </SnackbarProvider>
        </ThemeProvider>
      </MemoryRouter>
    );

    expect(html).toContain('Selecione um projeto ou um Chat');
    expect(html).toContain('Selecione um projeto na barra lateral para iniciar um chat...');
  });
});
