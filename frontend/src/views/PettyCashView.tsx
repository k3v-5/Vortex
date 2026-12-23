import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  usePettyCashState,
  usePettyCashOperations,
  PettyCashSummaryCards,
  PettyCashTabs,
  PettyCashModals,
} from './pettyCash';

export interface PettyCashViewProps {
  companyId?: number;
}

export const PettyCashView: React.FC<PettyCashViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const activeCompany = companyId || getActiveCompanyId();
  const userFullName = user?.fullName || user?.username || '';

  const state = usePettyCashState(activeCompany, userFullName);
  const operations = usePettyCashOperations(activeCompany, state, userFullName);

  useEffect(() => {
    setActiveCompanyId(activeCompany);
    operations.fetchData();
  }, [activeCompany]);

  return (
    <VortexBlockShell
      blockId="blk-pettycash"
      code="TRS-06"
      title={t('Caja Chica y Fondos Fijos Operativos')}
      subtitle={t('Fondos en patio, comprobación de gastos menores, arqueos de caja y reposición bancaria con CFDI SAT')}
      businessRulesKey="Treasury.PettyCashManagement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            onClick={operations.fetchData}
            disabled={state.loading}
            variant="secondary"
          >
            <RefreshCw className={`w-4 h-4 mr-1.5 ${state.loading ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Caja Chica y Fondos Fijos')}
            message={state.error || state.actionError || ''}
            onRetry={() => {
              state.setError(null);
              state.setActionError(null);
              operations.fetchData();
            }}
          />
        )}
        <PettyCashSummaryCards summary={state.summary} />
        <PettyCashTabs state={state} operations={operations} />
        <PettyCashModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};
