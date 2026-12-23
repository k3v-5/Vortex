import React from 'react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface TollBoothAndIaveBrowsersTabProps {
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
}

export const TollBoothAndIaveBrowsersTab: React.FC<TollBoothAndIaveBrowsersTabProps> = ({
  activeBrowserKey,
  setActiveBrowserKey,
}) => {
  const browserButtons = [
    { key: 'brw-casetas', label: 'Catálogo Maestro de Casetas' },
    { key: 'brw-conciliacion-casetas-iave', label: 'Conciliación IAVE / Pase Electrónico' },
    { key: 'brw-conciliar-casetas-factura', label: 'Conciliación con Facturas CFDI' },
    { key: 'brw-autoriza-casetas', label: 'Autorización de Cruces y Desvíos' },
    { key: 'brw-casetas-cfdi', label: 'Bóveda Fiscal de Comprobantes' },
  ];

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap gap-2 bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
        {browserButtons.map((b) => (
          <VortexButton
            key={b.key}
            size="sm"
            variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
            onClick={() => setActiveBrowserKey(b.key)}
          >
            {b.label}
          </VortexButton>
        ))}
      </div>

      <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
        <DynamicBrowserGrid browserKey={activeBrowserKey} />
      </div>
    </div>
  );
};
