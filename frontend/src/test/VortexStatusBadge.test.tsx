import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { VortexStatusBadge } from '../components/vortex/VortexCoreComponents';

describe('VortexStatusBadge Component', () => {
  it('renders standard mapped status correctly', () => {
    render(<VortexStatusBadge status="ON_TIME" />);
    expect(screen.getByText('Nominal En Ruta')).toBeInTheDocument();
    expect(screen.getByText(/TRNS/)).toBeInTheDocument();
  });

  it('renders custom labelOverride and codeOverride when provided', () => {
    render(
      <VortexStatusBadge
        status="CUSTOM"
        labelOverride="Operación Normal"
        codeOverride="NORM"
      />
    );
    expect(screen.getByText('Operación Normal')).toBeInTheDocument();
    expect(screen.getByText(/NORM/)).toBeInTheDocument();
  });

  it('renders CRYO_LOCK status with cryo styling and label', () => {
    render(<VortexStatusBadge status="CRYO_LOCK" />);
    expect(screen.getByText('Cryo Lock -20°C')).toBeInTheDocument();
    expect(screen.getByText(/CRYO/)).toBeInTheDocument();
  });

  it('renders small size without crashing', () => {
    const { container } = render(<VortexStatusBadge status="SLA_WARN" size="sm" />);
    expect(container.firstChild).toBeInTheDocument();
    expect(screen.getByText('Desviación Térmica')).toBeInTheDocument();
  });
});
