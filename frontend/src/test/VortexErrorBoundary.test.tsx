import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { VortexErrorBoundary } from '../components/vortex/VortexErrorBoundary';
import { AuthProvider } from '../contexts/AuthContext';
import { VortexThemeProvider } from '../components/vortex';

// Mock telemetryClient
vi.mock('../../services/telemetry/telemetryClient', () => ({
  telemetryClient: {
    recordError: vi.fn(),
  },
}));

function BuggyComponent({ shouldThrow }: { shouldThrow: boolean }) {
  if (shouldThrow) {
    throw new Error('Simulated crash in view component');
  }
  return <div>Component loaded normally</div>;
}

describe('VortexErrorBoundary', () => {
  // Suppress console.error in tests for intentional thrown errors
  beforeEach(() => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
  });

  it('renders children when no error occurs', () => {
    render(
      <AuthProvider>
        <VortexThemeProvider>
          <VortexErrorBoundary>
            <BuggyComponent shouldThrow={false} />
          </VortexErrorBoundary>
        </VortexThemeProvider>
      </AuthProvider>
    );

    expect(screen.getByText('Component loaded normally')).toBeInTheDocument();
  });

  it('catches render error and displays error fallback with incident code', () => {
    render(
      <AuthProvider>
        <VortexThemeProvider>
          <VortexErrorBoundary screenKey="test-screen">
            <BuggyComponent shouldThrow={true} />
          </VortexErrorBoundary>
        </VortexThemeProvider>
      </AuthProvider>
    );

    // It should display error recovery UI
    expect(screen.getByText(/Incidente de Aplicación Detectado|Application Incident Detected/i)).toBeInTheDocument();
    expect(screen.getByText(/vtx-inc-/i)).toBeInTheDocument();
  });
});
