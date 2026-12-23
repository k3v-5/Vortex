import React from 'react';
import { Search, ShieldCheck } from 'lucide-react';
import {
  VortexBlockShell,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';

interface ModularEnginesTabProps {
  companyId: number;
  activeBrowserKey: string;
  setActiveBrowserKey: (key: string) => void;
  activeLookupKey: string;
  setActiveLookupKey: (key: string) => void;
  onSelectLookup: (item: any) => void;
}

export const ModularEnginesTab: React.FC<ModularEnginesTabProps> = ({
  companyId,
  activeBrowserKey,
  setActiveBrowserKey,
  activeLookupKey,
  setActiveLookupKey,
  onSelectLookup,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Consola Unificada de Motores Modulares')}
        subtitle={t('Navegadores de reportes contables y selectores de catálogo contable y pólizas.')}
      >
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
          <div className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <label className="text-xs font-bold text-[color:var(--vtx-semanticCryoText)] uppercase tracking-wider block mb-2">
              Reportes Financieros y Balanzas
            </label>
            <VortexSelect
              value={activeBrowserKey}
              onChange={(val) => setActiveBrowserKey(val)}
              className="w-full bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)] rounded px-3 py-2 text-xs"
            >
              <option value="brw-estado-resultados">Estado de Resultados</option>
              <option value="brw-balance-general">Balance General</option>
              <option value="brw-balance-general-periodos">Balance General por Periodos</option>
              <option value="brw-reporte-balanza-fiscal">Reporte de Balanza Fiscal</option>
              <option value="brw-reportes-contables-periodos">Reportes Contables por Periodo</option>
              <option value="brw-detalle-de-auxiliar">Detalle de Auxiliar Contable</option>
            </VortexSelect>
          </div>

          <div className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-lg border border-[color:var(--vtx-borderDefault)]">
            <label className="text-xs font-bold text-[color:var(--vtx-semanticCryoText)] uppercase tracking-wider block mb-2">
              Selectores de Cuentas y Pólizas
            </label>
            <VortexSelect
              value={activeLookupKey}
              onChange={(val) => setActiveLookupKey(val)}
              className="w-full bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)] rounded px-3 py-2 text-xs"
            >
              <option value="pick-abc-estado-resultados-mayor">Estado de Resultados Mayor</option>
              <option value="pick-estado-resultados-titulo">Títulos de Estado de Resultados</option>
              <option value="pick-estado-resultados-detalle-concepto">Detalle de Conceptos</option>
              <option value="pick-estado-resultados-detalle-polizas">Detalle de Pólizas Contables</option>
              <option value="pick-cuentas-contables-estado-resultados">Cuentas de Resultados</option>
              <option value="pick-aux-contable">Auxiliar Contable General</option>
              <option value="pick-aux-contable-fiscal">Auxiliar Fiscal SAT</option>
              <option value="pick-cuenta-contable-beneficiario">Cuentas de Beneficiarios</option>
              <option value="pick-cuenta-contable-cierre">Cuentas de Cierre Anual</option>
              <option value="pick-list-cuentas-contables-afectables">Catálogo de Cuentas Afectables</option>
              <option value="pick-cuenta-contable-traspaso-detalle-poliza">Traspaso y Reclasificación de Partidas</option>
            </VortexSelect>
          </div>
        </div>

        <div className="mb-8">
          <h4 className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase mb-3 flex items-center gap-2">
            <Search className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
            Consulta Contable Activa
          </h4>
          <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={companyId} />
        </div>

        <div className="pt-6 border-t border-[color:var(--vtx-borderDefault)]">
          <h4 className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase mb-3 flex items-center gap-2">
            <ShieldCheck className="w-4 h-4 text-[color:var(--vtx-semanticCryoText)]" />
            Búsqueda en Catálogo Contable
          </h4>
          <div className="max-w-md">
            <LookupPicker
              lookupKey={activeLookupKey}
              companyId={companyId}
              label="Selector de Catálogo Contable"
              placeholder={t('Haga clic para abrir el catálogo...')}
              onSelect={onSelectLookup}
            />
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
