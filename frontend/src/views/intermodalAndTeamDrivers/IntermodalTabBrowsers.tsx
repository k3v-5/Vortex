import React from 'react';
import { Layers, Search } from 'lucide-react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { LookupItem } from './types';

interface IntermodalTabBrowsersProps {
  browserSelection: string;
  setBrowserSelection: (key: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (key: string) => void;
  pickedItem: LookupItem | null;
  setPickedItem: (item: LookupItem | null) => void;
  selectedCompanyId: number;
}

export const IntermodalTabBrowsers: React.FC<IntermodalTabBrowsersProps> = ({
  browserSelection,
  setBrowserSelection,
  selectedLookupKey,
  setSelectedLookupKey,
  pickedItem,
  setPickedItem,
  selectedCompanyId,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
        <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <Layers className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          Navegadores Dinámicos Oficiales (DynamicBrowserGrid)
        </h3>
        <div className="flex flex-wrap gap-2">
          {[
            { key: 'brw-inventario-contenedores', label: 'Inventario Contenedores' },
            { key: 'brw-unidades-extranjeras', label: 'Unidades Extranjeras' },
            { key: 'brw-movimientos-caja-extranjera', label: 'Movimientos Caja' },
            { key: 'brw-team-crews', label: 'Cuadrillas Team Drivers' },
            { key: 'brw-dolly-remolque', label: 'Enlaces Dolly / Full' },
            { key: 'brw-anticipos-team-b1', label: 'Cobro Anticipos Team B1' },
          ].map((b) => (
            <VortexButton
              key={b.key}
              size="sm"
              variant={browserSelection === b.key ? 'primary' : 'secondary'}
              onClick={() => setBrowserSelection(b.key)}
            >
              {b.label}
            </VortexButton>
          ))}
        </div>

        <div className="pt-2">
          <DynamicBrowserGrid browserKey={browserSelection} companyId={selectedCompanyId} />
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
        <h3 className="text-sm font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <Search className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          Selectores Emergentes Modulares (LookupPicker)
        </h3>
        <div className="flex flex-wrap gap-2">
          {[
            { key: 'pick-unidades-contenedores', label: 'Pick Unidades Contenedores' },
            { key: 'pick-unidades-extranjeras', label: 'Pick Unidades Extranjeras' },
            { key: 'pick-tipo-documentos-adjuntos-contenedores', label: 'Docs Adjuntos Contenedores' },
            { key: 'pick-evidencia-movimientos-cajas-extranjeras', label: 'Evidencia Movimientos' },
            { key: 'pick-pedido-cajas-extranjeras', label: 'Pedido Cajas Extranjeras' },
            { key: 'pick-movimientos-caja-extranjera', label: 'Pick Movimientos Caja' },
            { key: 'pick-team', label: 'Pick Team General' },
            { key: 'pick-info-team', label: 'Pick Info Team' },
            { key: 'pick-operador-team', label: 'Pick Operador Team' },
            { key: 'pick-team-asignar', label: 'Pick Team Asignar' },
            { key: 'pick-team-asignacion-consolida', label: 'Asignación Consolida' },
            { key: 'pick-team-pedido-especializado', label: 'Pedido Especializado' },
          ].map((p) => (
            <VortexButton
              key={p.key}
              size="sm"
              variant={selectedLookupKey === p.key ? 'success' : 'secondary'}
              onClick={() => setSelectedLookupKey(p.key)}
            >
              {p.label}
            </VortexButton>
          ))}
        </div>

        <div className="pt-2 max-w-md">
          <LookupPicker
            lookupKey={selectedLookupKey}
            companyId={selectedCompanyId}
            placeholder={`Seleccionar elemento de ${selectedLookupKey}...`}
            value={pickedItem?.code || ''}
            onSelect={(item: LookupItem | null) => setPickedItem(item)}
          />
          {pickedItem && (
            <div className="mt-2 p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] text-xs">
              <div className="font-semibold text-[var(--vtx-textPrimary)]">{t('Elemento Seleccionado:')}</div>
              <div className="text-[var(--vtx-textSecondary)] font-mono mt-1">{t('Código:')} {pickedItem.code}</div>
              <div className="text-[var(--vtx-textMuted)]">{t('Descripción:')} {pickedItem.description}</div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
