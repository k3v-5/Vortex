import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
// Unmock AuthContext to test REAL AuthProvider and LoginView rendering!
vi.unmock('../contexts/AuthContext');

import { App } from '../App';

describe('Real App Mount Test (Without Mocks)', () => {
  it('renders LoginView when user is unauthenticated', async () => {
    render(<App />);

    // Wait for the login screen or inspect what was rendered
    const title = await screen.findByText(/Vortex Logistics ERP/i);
    expect(title).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /sign in|iniciar sesión/i })).toBeInTheDocument();
  });
});
