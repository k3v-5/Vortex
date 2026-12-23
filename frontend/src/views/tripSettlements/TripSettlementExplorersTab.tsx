import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  type VortexThemeTokens,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';

const availableBrowsers = [
  { key: 'brw-liquidaciones-socios', title: 'Navegador de Liquidaciones a Socios Comerciales' },
  { key: 'brw-recibos-amarradores', title: 'Navegador de Recibos y Maniobras de Amarradores' },
  { key: 'brw-layouts-tesoreria', title: 'Navegador de Layouts Bancarios de Dispersión' },
  { key: 'brw-conceptos-amarradores', title: 'Catálogo de Tarifas y Conceptos de Maniobras' },
  { key: 'brw-gastos-liquidaciones', title: 'Auditoría de Gastos y Vales Comprobables por Viaje' },
  { key: 'brw-desglose-viajes-socios', title: 'Desglose Detallado de Fletes y Comisiones de Aliados' },
];

const availableLookups = [
  { key: 'pick-liquidaciones-socios', title: 'Selector de Liquidaciones Autorizadas de Socios' },
  { key: 'pick-amarradores-recibos', title: 'Selector de Recibos Pendientes de Amarradores' },
  { key: 'pick-conceptos-amarres', title: 'Selector de Conceptos y Tipos de Maniobra de Patio' },
  { key: 'pick-periodos-nomina-amarradores', title: 'Selector de Periodos de Nómina de Maniobristas' },
  { key: 'pick-gastos-deducibles', title: 'Selector de Gastos Comprobables con Validación SAT' },
];

interface TripSettlementExplorersTabProps {
  activeTab: 'browsers' | 'lookups';
  selectedBrowserKey: string;
  setSelectedBrowserKey: (key: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (key: string) => void;
  selectedLookupItem: { id: string | number; description: string } | null;
  setSelectedLookupItem: (item: { id: string | number; description: string } | null) => void;
  companyId: number;
  tokens: VortexThemeTokens;
}

export const TripSettlementExplorersTab: React.FC<TripSettlementExplorersTabProps> = ({
  activeTab,
  selectedBrowserKey,
  setSelectedBrowserKey,
  selectedLookupKey,
  setSelectedLookupKey,
  selectedLookupItem,
  setSelectedLookupItem,
  companyId,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'browsers') {
    return (
      <VortexBlockShell title={t('Navegador Modular Dinámico de Liquidaciones')}>
        <div className="mb-6 flex flex-wrap gap-2">
          {availableBrowsers.map((b) => (
            <VortexButton
              key={b.key}
              variant={selectedBrowserKey === b.key ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setSelectedBrowserKey(b.key)}
            >
              {b.title}
            </VortexButton>
          ))}
        </div>
        <DynamicBrowserGrid browserKey={selectedBrowserKey} />
      </VortexBlockShell>
    );
  }

  return (
    <VortexBlockShell title={t('Búsqueda Rápida de Catálogos y Registros')}>
      <p className="text-sm text-[var(--vtx-textMuted)] mb-4">
        Componentes de selección para asignación de viajes, conceptos de maniobra y liquidaciones autorizadas.
      </p>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="space-y-4">
          <label className="text-sm font-semibold">Selector de Consulta Activa</label>
          <VortexSelect
            value={selectedLookupKey}
            onChange={(val) => setSelectedLookupKey(val)}
            size="sm"
            options={availableLookups.map((l) => ({
              value: l.key,
              label: l.title,
            }))}
          />

          <div className="pt-2">
            <label className="text-sm font-semibold mb-1 block">Búsqueda Interactiva de Registros</label>
            <LookupPicker
              lookupKey={selectedLookupKey}
              companyId={companyId}
              onSelect={(item) => setSelectedLookupItem(item)}
            />
          </div>
        </div>

        <div
          className="p-4 rounded-xl border flex flex-col justify-center"
          style={{
            borderColor: tokens.borderDefault,
            backgroundColor: tokens.bgSurface,
          }}
        >
          <h3 className="text-sm font-semibold mb-2">Elemento Seleccionado</h3>
          {selectedLookupItem ? (
            <div className="space-y-1 text-sm">
              <p>
                <span className="font-semibold text-[var(--vtx-textMuted)]">ID:</span> {selectedLookupItem.id}
              </p>
              <p>
                <span className="font-semibold text-[var(--vtx-textMuted)]">{t('Descripción:')}</span> {selectedLookupItem.description}
              </p>
              <div className="mt-2 text-xs text-[var(--vtx-semanticOkText)] flex items-center gap-1">
                <CheckCircle2 className="w-3.5 h-3.5" /> Selector validado con metadatos del sistema
              </div>
            </div>
          ) : (
            <p className="text-sm text-[var(--vtx-textMuted)] italic">Haga clic en la lupa para seleccionar un registro del catálogo.</p>
          )}
        </div>
      </div>
    </VortexBlockShell>
  );
};
