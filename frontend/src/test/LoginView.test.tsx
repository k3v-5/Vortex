import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { LoginView } from '../components/auth/LoginView';
import { VortexThemeProvider } from '../components/vortex';
import { AuthProvider } from '../contexts/AuthContext';

describe('LoginView Render Test', () => {
  it('renders LoginView without crashing', () => {
    render(
      <AuthProvider>
        <VortexThemeProvider defaultColorMode="dark" defaultRoleId="DIRECTOR_ALL">
          <LoginView />
        </VortexThemeProvider>
      </AuthProvider>
    );

    expect(screen.getByText('Vortex Logistics ERP')).toBeInTheDocument();
    expect(screen.getByText(/Enterprise Authentication|Autenticación Empresarial/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /sign in|iniciar sesión/i })).toBeInTheDocument();
  });
});
