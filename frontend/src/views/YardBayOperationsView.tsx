import React from 'react';
import {
  Warehouse,
  RefreshCw,
  CheckCircle2,
  MapPin,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  VortexSelect,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  YardBaySummaryCards,
  YardBayTabs,
  YardBayModals,
  useYardBayState,
  useYardBayOperations,
} from './yardBayOperations';

export interface YardBayOperationsViewProps {
  companyId?: number;
}

export const YardBayOperationsView: React.FC<YardBayOperationsViewProps> = ({ companyId: propCompanyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const companyId = propCompanyId || getActiveCompanyId() || 1;
  const state = useYardBayState();
  const operations = useYardBayOperations(companyId, state);

  const {
    activeTab, setActiveTab,
    loading,
    error, setError,
    successMessage, setSuccessMessage,
    terminals,
    selectedTerminalId, setSelectedTerminalId,
    summary,
    terminalOptions,
    tabItems,
  } = state;

  return (
    <VortexBlockShell
      blockId="blk-yardbayoperations"
      code="YRD-01"
      title="Operaciones de Patio, Bahías y Movimientos"
      subtitle="Operaciones de Patio · Control de Bahías de Carga y Descarga, Traspasos, Entradas/Salidas y Estadía"
      businessRulesKey="Master.YardBayOperations"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs">
          <div className="flex items-center gap-4">
            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-xl">
              <Warehouse className="w-8 h-8" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)]">Operaciones de Patio & Bahías</h1>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Gestión física de andenes, rampas, cajones, maniobras internas y control de accesos de caseta.
              </p>
            </div>
          </div>

          <div className="flex items-center gap-3">
            {terminals.length > 0 && (
              <div className="flex items-center gap-2 bg-[var(--vtx-semanticCryoBg)] px-3 py-1.5 rounded-lg border border-[var(--vtx-semanticCryoBorder)] text-sm">
                <MapPin className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <VortexSelect
                  value={selectedTerminalId ? String(selectedTerminalId) : ''}
                  onChange={(val) => setSelectedTerminalId(Number(val))}
                  options={terminalOptions}
                  size="sm"
                />
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={operations.loadData}
              loading={loading} disabled={loading}
              title={t('Refrescar datos')}
            />
          </div>
        </div>

        {error && (
          <VortexErrorState
            title={t('Error en Operaciones de Patio')}
            message={error}
            onRetry={() => {
              setError(null);
              operations.loadData();
            }}
          />
        )}

        {successMessage && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded-xl flex items-center justify-between">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
              <span className="text-sm font-medium">{successMessage}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setSuccessMessage(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <YardBaySummaryCards summary={summary} />

        <VortexTabs
          tabs={tabItems}
          activeTab={activeTab}
          onChange={setActiveTab}
        />

        <YardBayTabs state={state} operations={operations} />

        <YardBayModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};
export default YardBayOperationsView;
