import React from 'react';
import { VortexSelect, useVortexTheme } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface CommercialPricingAgreementsBrowsersTabProps {
  browserSelection: string;
  setBrowserSelection: (val: string) => void;
}

export const CommercialPricingAgreementsBrowsersTab: React.FC<
  CommercialPricingAgreementsBrowsersTabProps
> = ({ browserSelection, setBrowserSelection }) => {
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-3">
        <span className="text-sm font-semibold" style={{ color: tokens.textSecondary }}>
          Reporte Activo:
        </span>
        <div className="w-96">
          <VortexSelect
            size="sm"
            value={browserSelection}
            onChange={(val) => setBrowserSelection(val)}
            options={[
              {
                value: 'brw-pricing-parameters-system',
                label: 'Parámetros de Costeo Operativo del Sistema',
              },
              {
                value: 'brw-pricing-series-catalog',
                label: 'Catálogo de Series y Folios de Cotización',
              },
              {
                value: 'brw-pricing-type-catalog',
                label: 'Tipos y Modalidades de Pricing',
              },
              {
                value: 'brw-pricing-permission-ro',
                label: 'Auditoría de Permisos de Pricing',
              },
              {
                value: 'brw-pricing-notes',
                label: 'Bitácora de Observaciones Comerciales',
              },
              {
                value: 'brw-pricing-mail',
                label: 'Historial de Notificaciones y Envíos de Cotización',
              },
            ]}
          />
        </div>
      </div>

      <div
        className="rounded-lg border p-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <DynamicBrowserGrid browserKey={browserSelection} />
      </div>
    </div>
  );
};
