import React from 'react';
import {
  VortexDataTable,
  VortexDataTableColumn,
  VortexButton
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { VinDeliveryPreManifestDto } from '../../types/modular-engine';

interface CarHaulerManifestsTabProps {
  manifests: VinDeliveryPreManifestDto[];
  manifestsColumns: VortexDataTableColumn<VinDeliveryPreManifestDto>[];
}

export const CarHaulerManifestsTab: React.FC<CarHaulerManifestsTabProps> = ({
  manifests,
  manifestsColumns
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div>
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Pre-Bitácoras de Embarque Nodriza FVL</h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Despacho de ruta, asignación de combustible y comprobante digital de entrega POD.
          </p>
        </div>
      </div>

      <VortexDataTable
        columns={manifestsColumns}
        data={manifests}
        keyExtractor={(m) => m.id}
        emptyMessage="No hay pre-bitácoras registradas."
      />
    </div>
  );
};

interface CarHaulerBillingTabProps {
  companyId: number;
  totalPendingBillingAmountMxn: number;
}

export const CarHaulerBillingTab: React.FC<CarHaulerBillingTabProps> = ({
  companyId,
  totalPendingBillingAmountMxn
}) => {
  return (
    <div className="space-y-4">
      <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)] flex justify-between items-center">
        <div>
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Mesa de Unidades VIN Pendientes de Facturación</h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Control de entregas comerciales validadas listas para timbrado fiscal CFDI 4.0.
          </p>
        </div>
        <div className="text-right">
          <span className="text-xs text-[var(--vtx-textMuted)]">Total Facturable Acumulado:</span>
          <div className="text-xl font-extrabold text-[var(--vtx-semanticOkText)]">
            ${totalPendingBillingAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
          </div>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] p-4">
        <DynamicBrowserGrid browserKey="browser-vines-pendientes-facturar" companyId={companyId} />
      </div>
    </div>
  );
};

interface CarHaulerBrowsersTabProps {
  companyId: number;
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
}

const CAR_HAULER_BROWSERS = [
  { key: 'browser-ligar-vines-madrina', label: '1. Asignar VINs a Madrina' },
  { key: 'browser-vines-pendientes-facturar', label: '2. VINs Pendientes Facturar' },
  { key: 'browser-vines-cambiar-direccion', label: '3. Cambiar Distribuidor VIN' },
  { key: 'browser-admin-prebitacora-vines', label: '4. Admin Pre-Bitácoras' },
  { key: 'browser-registro-danos-aiag', label: '5. Registro Daños AIAG' },
  { key: 'browser-desligar-vines', label: '6. Desligue y Desestiba' }
];

export const CarHaulerBrowsersTab: React.FC<CarHaulerBrowsersTabProps> = ({
  companyId,
  activeBrowserKey,
  setActiveBrowserKey
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-wrap gap-2 pb-2 border-b border-[var(--vtx-borderDefault)]">
        {CAR_HAULER_BROWSERS.map((b) => (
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

      <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={companyId} />
      </div>
    </div>
  );
};
