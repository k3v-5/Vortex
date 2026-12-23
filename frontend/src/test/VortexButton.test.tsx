import { describe, it, expect, vi } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { VortexButton } from '../components/vortex/VortexButton';

// Mock usePermissions to allow isolated button testing
vi.mock('../hooks/usePermissions', () => ({
  usePermissions: () => ({
    canView: true,
    canCreate: true,
    canUpdate: true,
    canDelete: true,
    canExport: true,
    canExecute: true,
  }),
}));

describe('VortexButton Component', () => {
  it('renders children correctly and responds to clicks', () => {
    const handleClick = vi.fn();
    render(<VortexButton onClick={handleClick}>Guardar Registro</VortexButton>);

    const button = screen.getByRole('button', { name: /guardar registro/i });
    expect(button).toBeInTheDocument();

    fireEvent.click(button);
    expect(handleClick).toHaveBeenCalledTimes(1);
  });

  it('does not trigger onClick when disabled', () => {
    const handleClick = vi.fn();
    render(
      <VortexButton disabled onClick={handleClick}>
        Acción Deshabilitada
      </VortexButton>
    );

    const button = screen.getByRole('button', { name: /acción deshabilitada/i });
    expect(button).toBeDisabled();

    fireEvent.click(button);
    expect(handleClick).not.toHaveBeenCalled();
  });

  it('renders loading indicator when loading is true', () => {
    render(<VortexButton loading>Procesando</VortexButton>);
    const button = screen.getByRole('button', { name: /procesando/i });
    expect(button).toBeDisabled();
    expect(button.querySelector('svg.animate-spin')).toBeInTheDocument();
  });

  it('renders keyboard shortcut badge when kbd prop is provided', () => {
    render(<VortexButton kbd="Ctrl+S">Guardar</VortexButton>);
    expect(screen.getByText('Ctrl+S')).toBeInTheDocument();
  });

  it('automatically shows spinner while an async onClick Promise is pending', async () => {
    let resolveFn: () => void = () => {};
    const handleAsync = vi.fn(() => new Promise<void>((res) => { resolveFn = res; }));

    render(<VortexButton onClick={handleAsync}>Sincronizar</VortexButton>);
    const button = screen.getByRole('button', { name: /sincronizar/i });

    fireEvent.click(button);
    expect(handleAsync).toHaveBeenCalledTimes(1);
    expect(button).toBeDisabled();
    expect(button.querySelector('svg.animate-spin')).toBeInTheDocument();

    resolveFn();
    await waitFor(() => {
      expect(button).not.toBeDisabled();
      expect(button.querySelector('svg.animate-spin')).not.toBeInTheDocument();
    });
  });
});
