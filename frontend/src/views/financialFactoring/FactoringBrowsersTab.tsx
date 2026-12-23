import React from 'react';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { VortexButton } from '../../components/vortex';

interface FactoringBrowsersTabProps {
  activeBrowserKey: string;
  onBrowserKeyChange: (key: string) => void;
}

export const FactoringBrowsersTab: React.FC<FactoringBrowsersTabProps> = ({
  activeBrowserKey,
  onBrowserKeyChange,
}) => {
  return (
    <div className="mt-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4 space-y-4">
      <div className="flex flex-wrap gap-2 pb-4 border-b border-[var(--vtx-borderDefault)]">
        <VortexButton
          onClick={() => onBrowserKeyChange('brw-reporte-aplicacion-pagos')}
          variant={activeBrowserKey === 'brw-reporte-aplicacion-pagos' ? 'primary' : 'secondary'}
          size="xs"
        >
          Reporte Aplicación Pagos
        </VortexButton>
        <VortexButton
          onClick={() => onBrowserKeyChange('brw-aplicaciones-de-pago-a-facturas')}
          variant={activeBrowserKey === 'brw-aplicaciones-de-pago-a-facturas' ? 'primary' : 'secondary'}
          size="xs"
        >
          Pagos a Facturas CFDI
        </VortexButton>
        <VortexButton
          onClick={() => onBrowserKeyChange('brw-factoraje-financiero-cartera')}
          variant={activeBrowserKey === 'brw-factoraje-financiero-cartera' ? 'primary' : 'secondary'}
          size="xs"
        >
          Cartera de Factoraje
        </VortexButton>
        <VortexButton
          onClick={() => onBrowserKeyChange('brw-depositos-clientes-conciliacion')}
          variant={activeBrowserKey === 'brw-depositos-clientes-conciliacion' ? 'primary' : 'secondary'}
          size="xs"
        >
          Conciliación Bancaria Depósitos
        </VortexButton>
      </div>

      <div>
        <DynamicBrowserGrid browserKey={activeBrowserKey} />
      </div>
    </div>
  );
};
