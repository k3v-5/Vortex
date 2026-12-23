import React from 'react';
import {
  Building,
  RefreshCw,
  CheckCircle,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useCustomerPaymentRepData } from './useCustomerPaymentRepData';
import { useCustomerPaymentRepOperations } from './useCustomerPaymentRepOperations';
import { CustomerPaymentRepSummaryCards } from './CustomerPaymentRepSummaryCards';
import { CustomerPaymentRepTabs } from './CustomerPaymentRepTabs';
import { CustomerPaymentRepModalsPart1 } from './CustomerPaymentRepModalsPart1';
import { CustomerPaymentRepModalsPart2 } from './CustomerPaymentRepModalsPart2';

export interface CustomerPaymentRepViewProps {
  companyId?: number;
}

export const CustomerPaymentRepView: React.FC<CustomerPaymentRepViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const state = useCustomerPaymentRepData(companyId);
  const operations = useCustomerPaymentRepOperations(state);

  const {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    kpis,
    actionError,
    actionSuccess,
    setActionSuccess,
    loadData,
  } = state;

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Billing.PaymentComplementBrowser">
      <VortexBlockShell
        blockId="blk-customerpaymentrep"
        code="BIL-10"
        title={t('Cobranza y Complementos REP')}
        subtitle={t('Facturación y Tesorería · Cobranza Bancaria, Conciliación SPEI Banxico, Aplicación de Saldos y CFDI REP 2.0')}
        businessRulesKey="Billing.CustomerPaymentRep"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={loadData}
              disabled={loading}
            >
              <RefreshCw className={`w-3.5 h-3.5 mr-1 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {actionSuccess && (
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] px-4 py-3 rounded-lg flex items-center justify-between">
              <div className="flex items-center gap-2">
                <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                <span>{actionSuccess}</span>
              </div>
              <VortexButton size="xs" variant="ghost" onClick={() => setActionSuccess(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}
          {actionError && (
            <VortexErrorState
              title={t('Error en Cobranza y Complementos de Pago')}
              message={actionError}
              onRetry={loadData}
            />
          )}

          <CustomerPaymentRepSummaryCards kpis={kpis} />
          <CustomerPaymentRepTabs state={state} operations={operations} />
          <CustomerPaymentRepModalsPart1 operations={operations} />
          <CustomerPaymentRepModalsPart2 state={state} operations={operations} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CustomerPaymentRepView;
