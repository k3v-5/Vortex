import React from 'react';
import { VortexBlockShell, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { LookupItem } from '../../types/modular-engine';

interface DistributionNetworkLookupsTabProps {
  selectedLookupItem: LookupItem | null;
  setSelectedLookupItem: (item: LookupItem | null) => void;
}

export const DistributionNetworkLookupsTab: React.FC<DistributionNetworkLookupsTabProps> = ({
  selectedLookupItem,
  setSelectedLookupItem,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Consola de Selectores de Distribución & CEDIS')}
      subtitle="Verificación interactiva de los selectores Pick registrados en el motor modular"
    >
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Selector de Distribuidor Principal
          </label>
          <LookupPicker
            lookupKey="PICK_DISTRIBUIDOR"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder={t('Buscar distribuidor...')}
          />
        </div>

        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Distribuidor de Carga & Enlace
          </label>
          <LookupPicker
            lookupKey="PICK_DISTRIBUIDOR_CARGA"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder="Seleccionar punto de carga..."
          />
        </div>

        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Relación Cliente - Distribuidor
          </label>
          <LookupPicker
            lookupKey="PICK_DISTRIBUIDOR_CLIENTE"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder="Vincular con cliente..."
          />
        </div>

        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Acuerdos de Servicio (SLA)
          </label>
          <LookupPicker
            lookupKey="PICK_ACUERDO_SERVICIO_DISTRIBUIDOR"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder="Seleccionar acuerdo SLA..."
          />
        </div>

        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Localidades y Corredores de Ruta
          </label>
          <LookupPicker
            lookupKey="PICK_LOCALIDADES_RUTAS"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder={t('Buscar localidad de ruta...')}
          />
        </div>

        <div className="space-y-2">
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
            Parámetros de Ruta & Tramo
          </label>
          <LookupPicker
            lookupKey="PICK_PARAMETROS_RUTA_TRAMO"
            value={selectedLookupItem?.id}
            onSelect={(item) => setSelectedLookupItem(item)}
            placeholder={t('Consultar tramo...')}
          />
        </div>
      </div>

      {selectedLookupItem && (
        <div className="mt-6 p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg">
          <div className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold mb-1">Registro Seleccionado:</div>
          <div className="text-sm text-[var(--vtx-textPrimary)] font-mono">
            ID: {selectedLookupItem.id} | Descripción: {selectedLookupItem.description}
          </div>
        </div>
      )}
    </VortexBlockShell>
  );
};
