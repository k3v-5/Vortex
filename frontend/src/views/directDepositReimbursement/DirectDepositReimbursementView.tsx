import React from 'react';
import {
  Building,
  RefreshCw,
  AlertCircle,
  CheckCircle2,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { useDirectDepositReimbursementData } from './useDirectDepositReimbursementData';
import { useDirectDepositReimbursementOperations } from './useDirectDepositReimbursementOperations';
import { DirectDepositReimbursementSummaryCards } from './DirectDepositReimbursementSummaryCards';
import { DirectDepositReimbursementTabs } from './DirectDepositReimbursementTabs';
import { DirectDepositReimbursementModalsPart1 } from './DirectDepositReimbursementModalsPart1';
import { DirectDepositReimbursementModalsPart2 } from './DirectDepositReimbursementModalsPart2';

export interface DirectDepositReimbursementViewProps {
  companyId?: number;
}

export const DirectDepositReimbursementView: React.FC<DirectDepositReimbursementViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const state = useDirectDepositReimbursementData(companyId);
  const operations = useDirectDepositReimbursementOperations(state);

  const {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    error,
    setError,
    successMessage,
    metrics,
    loadAllData,
  } = state;

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Treasury.DirectdepositrequestManagement">
      <VortexBlockShell
        blockId="blk-directdepositreimbursement"
        code="TRZ-05"
        title={t('Depósitos Directos y Reembolsos de Ruta')}
        subtitle="Tesorería y Nómina · Dispersión de Anticipos a Operadores, Comprobación de Gastos y Devolución de Saldos"
        businessRulesKey="Treasury.DirectDepositReimbursement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {companyOptions.length > 1 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {activeCompanyName}
                </span>
              </div>
            )}
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={loadAllData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              {loading ? 'Actualizando...' : 'Actualizar'}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-[var(--vtx-semanticCritText)] text-sm flex items-center justify-between">
              <div className="flex items-center gap-2">
                <AlertCircle className="w-5 h-5 text-[var(--vtx-semanticCritText)] flex-shrink-0" />
                <span>{error}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setError(null)}
                className="text-[var(--vtx-semanticCritText)] font-bold hover:underline"
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {successMessage && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl text-[var(--vtx-semanticOkText)] text-sm flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] flex-shrink-0" />
              <span>{successMessage}</span>
            </div>
          )}

          <DirectDepositReimbursementSummaryCards metrics={metrics} />

          <DirectDepositReimbursementTabs state={state} operations={operations} />

          <DirectDepositReimbursementModalsPart1 state={state} operations={operations} />

          <DirectDepositReimbursementModalsPart2 state={state} operations={operations} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
