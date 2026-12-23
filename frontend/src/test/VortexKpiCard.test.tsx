import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { VortexKpiCard } from '../components/vortex/VortexCoreComponents';

describe('VortexKpiCard Component', () => {
  it('renders title, value, unit and formatted code properly', () => {
    render(
      <VortexKpiCard
        code="KPI-01"
        title="Unidades en Tránsito"
        value={42}
        unit="tractocamiones"
      />
    );

    expect(screen.getByText('Unidades en Tránsito')).toBeInTheDocument();
    expect(screen.getByText('42')).toBeInTheDocument();
    expect(screen.getByText('tractocamiones')).toBeInTheDocument();
    // KPI-01 is displayed as 01 by design
    expect(screen.getByText('01')).toBeInTheDocument();
  });

  it('renders delta change when provided', () => {
    render(
      <VortexKpiCard
        code="KPI-02"
        title="Margen Operativo"
        value="28.4%"
        delta="+3.2%"
        deltaStatus="ok"
      />
    );

    expect(screen.getByText('Margen Operativo')).toBeInTheDocument();
    expect(screen.getByText('28.4%')).toBeInTheDocument();
    expect(screen.getByText('+3.2%')).toBeInTheDocument();
  });

  it('renders skeleton loader with aria-busy when skeleton prop is true', () => {
    const { container } = render(
      <VortexKpiCard
        code="KPI-03"
        title="Consumo de Combustible"
        value={15200}
        skeleton={true}
      />
    );

    expect(screen.queryByText('Consumo de Combustible')).not.toBeInTheDocument();
    expect(container.querySelector('[aria-busy="true"]')).toBeInTheDocument();
  });
});
