import React from 'react';
import { VortexSelect, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { LookupItem } from '../../types/modular-engine';

export interface RouteHighwayBrowsersTabProps {
  companyId?: number;
  browserSelection: string;
  setBrowserSelection: (val: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (val: string) => void;
  pickedItem: LookupItem | null;
  setPickedItem: (item: LookupItem | null) => void;
}

export const RouteHighwayBrowsersTab: React.FC<RouteHighwayBrowsersTabProps> = ({
  companyId,
  browserSelection,
  setBrowserSelection,
  selectedLookupKey,
  setSelectedLookupKey,
  pickedItem,
  setPickedItem,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <div className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] shadow-sm space-y-4">
        <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Navegadores Dinámicos de Cartografía y Rutas</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Consultas matriciales con filtros dinámicos, paginación server-side y exportación
            </p>
          </div>
          <div className="w-80">
            <VortexSelect
              value={browserSelection}
              onChange={(val) => setBrowserSelection(val)}
              options={[
                { value: 'brw-master-detalle-ruta-2', label: 'brw-master-detalle-ruta-2 (Detalle Maestro Rutas)' },
                { value: 'brw-ver-rutas-asignacion', label: 'brw-ver-rutas-asignacion (Rutas en Asignación)' },
                { value: 'brw-mapa-localidades', label: 'brw-mapa-localidades (Cartografía de Localidades)' },
                { value: 'display-mapa-last-pos-gv3-r', label: 'display-mapa-last-pos-gv3-r (Última Posición GPS V3)' },
                { value: 'display-mapa-unidades-cercas', label: 'display-mapa-unidades-cercas (Unidades en Cercanías)' },
                { value: 'display-mapa-last-pos-gv3', label: 'display-mapa-last-pos-gv3 (Monitoreo Flota GV3)' },
              ]}
            />
          </div>
        </div>

        <div className="pt-2">
          <DynamicBrowserGrid
            key={browserSelection}
            browserKey={browserSelection}
            companyId={companyId}
          />
        </div>
      </div>

      <div className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] shadow-sm space-y-4">
        <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4">
          <div>
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">Búsqueda Rápida de Rutas y Caseríos</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Localización ágil de tramos carreteros, plazas de cobro y puntos intermedios
            </p>
          </div>
          <div className="w-80">
            <VortexSelect
              value={selectedLookupKey}
              onChange={(val) => {
                setSelectedLookupKey(val);
                setPickedItem(null);
              }}
              options={[
                { value: 'pick-tramos', label: 'pick-tramos (Selector de Tramos Carreteros)' },
                { value: 'pick-localidades-rutas', label: 'pick-localidades-rutas (Localidades para Rutas)' },
                { value: 'pick-parametros-ruta-tramo', label: 'pick-parametros-ruta-tramo (Parámetros Operativos)' },
                { value: 'pick-clasificaciones-movimientos-tramo', label: 'pick-clasificaciones-movimientos-tramo' },
                { value: 'pick-localidades', label: 'pick-localidades (Catálogo Geográfico General)' },
                { value: 'pick-localidades-b', label: 'pick-localidades-b (Localidades Secundarias)' },
                { value: 'pick-agregar-codigo-postal-localidad', label: 'pick-agregar-codigo-postal-localidad' },
                { value: 'pick-mapa', label: 'pick-mapa (Geopuntos de Cartografía)' },
                { value: 'pick-distribuidor-mapa', label: 'pick-distribuidor-mapa (Distribuidores y Cedis)' },
              ]}
            />
          </div>
        </div>

        <div className="max-w-md pt-2">
          <LookupPicker
            lookupKey={selectedLookupKey}
            onSelect={(item) => setPickedItem(item)}
            placeholder={`Buscar en ${selectedLookupKey || 'catálogo'}...`}
          />

          {pickedItem && (
            <div className="mt-3 p-3 rounded-lg bg-[var(--vtx-bgElevated)] border border-[var(--vtx-semanticCryoBorder)] text-xs">
              <div className="font-semibold text-[var(--vtx-semanticCryoText)] mb-1">{t('Elemento Seleccionado:')}</div>
              <div className="text-[var(--vtx-textSecondary)]">ID: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{pickedItem.id}</span></div>
              <div className="text-[var(--vtx-textSecondary)]">{t('Descripción:')} <span className="text-[var(--vtx-textPrimary)] font-medium">{pickedItem.description}</span></div>
              {pickedItem.code && <div className="text-[var(--vtx-textSecondary)]">{t('Código:')} <span className="font-mono text-[var(--vtx-textPrimary)]">{pickedItem.code}</span></div>}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
