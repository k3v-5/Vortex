import React from 'react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface CommercialCrmBrowsersTabProps {
  activeBrowserKey: string | null;
  setActiveBrowserKey: (key: string) => void;
}

const crmBrowsers = [
  { key: 'brw-cotizador-crm', label: 'Cotizador CRM' },
  { key: 'brw-pricing-autoriza-cotizacion', label: 'Autorización Pricing' },
  { key: 'brw-autorizar-convenio-venta', label: 'Autorizar Convenios' },
  { key: 'brw-reporte-seguimiento-crm', label: 'Seguimiento CRM' },
  { key: 'brw-contactos-crm', label: 'Directorio Contactos' },
  { key: 'brw-empresas-crm', label: 'Cuentas Comerciales' },
];

export const CommercialCrmBrowsersTab: React.FC<CommercialCrmBrowsersTabProps> = ({
  activeBrowserKey,
  setActiveBrowserKey,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex gap-2 flex-wrap">
        {crmBrowsers.map((b) => (
          <VortexButton
            key={b.key}
            variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
            size="sm"
            onClick={() => setActiveBrowserKey(b.key)}
          >
            {b.label}
          </VortexButton>
        ))}
      </div>

      {activeBrowserKey ? (
        <DynamicBrowserGrid browserKey={activeBrowserKey} />
      ) : (
        <div className="text-center py-12 text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-xl border border-dashed border-[var(--vtx-borderDefault)]">
          Seleccione una consulta o browser de CRM arriba para cargar la grilla interactiva.
        </div>
      )}
    </div>
  );
};
