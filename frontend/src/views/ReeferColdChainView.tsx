import React from 'react';
import { RefreshCw, AlertTriangle, CheckCircle, X } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton, useVortexI18n,
} from '../components/vortex';
import {
  useReeferColdChainState,
  useReeferColdChainOperations,
  ReeferColdChainSummaryCards,
  ReeferColdChainTabs,
  ReeferColdChainModals,
} from './reeferColdChain';

export interface ReeferColdChainViewProps {
  companyId?: number;
}

export const ReeferColdChainView: React.FC<ReeferColdChainViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const selectedCompanyId = companyId || getActiveCompanyId();
  const state = useReeferColdChainState();
  const operations = useReeferColdChainOperations({ selectedCompanyId, state });

  const { loading, error, setError, successMessage, setSuccessMessage, summary } = state;
  const { loadData } = operations;

  return (
    <VortexBlockShell
      blockId="blk-reefercoldchain"
      code="FLT-22"
      title={t('Cadena de Frío, Telemetría Reefer y Termógrafos')}
      subtitle={t('Monitoreo multi-zona IoT (Thermo King / Carrier), control de setpoint, excursión térmica y diésel de refrigeración')}
      businessRulesKey="Fleet.ReeferColdChain"
      headerExtra={
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={loadData}
          loading={loading} disabled={loading}
          icon={RefreshCw}
        >
          
          {t('Actualizar')}
        </VortexButton>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <div className="p-4 rounded-lg flex items-center justify-between bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
            <div className="flex items-center gap-3">
              <AlertTriangle className="w-5 h-5 flex-shrink-0" />
              <span className="text-sm font-medium">{error}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setError(null)} icon={X} />
          </div>
        )}

        {successMessage && (
          <div className="p-4 rounded-lg flex items-center justify-between bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
            <div className="flex items-center gap-3">
              <CheckCircle className="w-5 h-5 flex-shrink-0" />
              <span className="text-sm font-medium">{successMessage}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMessage(null)} icon={X} />
          </div>
        )}

        <ReeferColdChainSummaryCards summary={summary} />

        <ReeferColdChainTabs state={state} operations={operations} />

        <ReeferColdChainModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};

export default ReeferColdChainView;
