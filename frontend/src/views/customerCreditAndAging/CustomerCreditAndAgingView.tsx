import React from 'react';
import {
  AlertTriangle,
  Building,
  CheckCircle2,
  PlusCircle,
  RefreshCw,
  ShieldCheck,
  X,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { useCustomerCreditData } from './useCustomerCreditData';
import { useCustomerCreditOperations } from './useCustomerCreditOperations';
import { CustomerCreditSummaryCards } from './CustomerCreditSummaryCards';
import { CustomerCreditTabs } from './CustomerCreditTabs';
import { CustomerCreditCustomerModals } from './CustomerCreditCustomerModals';
import { CustomerCreditValidationModals } from './CustomerCreditValidationModals';

export interface CustomerCreditAndAgingViewProps {
  companyId?: number;
}

export const CustomerCreditAndAgingView: React.FC<CustomerCreditAndAgingViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies } = useAuth();
  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;
  const state = useCustomerCreditData(companyId);
  const operations = useCustomerCreditOperations(state);

  const {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    kpis,
    loadData,
  } = state;

  const { setShowCreateModal, setShowValidateModal } = operations;

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Treasury.CustomerManagement">
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-customer-credit"
          code="TRZ-04"
          title={t('Cuentas por Cobrar, Políticas de Crédito y Antigüedad de Saldos')}
          subtitle={t('Gobierno comercial de crédito a clientes, control de límites, desglose de cartera vencida y aplicación de cobros.')}
          businessRulesKey="Treasury.CustomerCredit"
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
                variant="secondary"
                icon={RefreshCw}
                onClick={loadData}
                loading={loading} disabled={loading}
                size="sm"
              >
                
                {t('Actualizar')}
              </VortexButton>
              <VortexButton
                variant="secondary"
                icon={ShieldCheck}
                onClick={() => setShowValidateModal(true)}
                size="sm"
              >
                Simular Crédito
              </VortexButton>
              <VortexButton
                variant="primary"
                icon={PlusCircle}
                onClick={() => setShowCreateModal(true)}
                size="sm"
              >
                Nuevo Cliente
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-6">
            {errorMsg && (
              <div
                className="p-4 rounded-[6px] border flex items-start gap-3 text-sm"
                style={{
                  backgroundColor: tokens.semanticCritBg,
                  borderColor: tokens.semanticCritBorder,
                  color: tokens.semanticCritText,
                }}
              >
                <AlertTriangle className="w-5 h-5 shrink-0 mt-0.5" />
                <div className="flex-1">
                  <p className="font-semibold">Alerta de Validación / Sistema</p>
                  <p>{errorMsg}</p>
                </div>
                <VortexButton variant="ghost" size="xs" onClick={() => setErrorMsg(null)}>
                  <X className="w-4 h-4" />
                </VortexButton>
              </div>
            )}

            {successMsg && (
              <div
                className="p-4 rounded-[6px] border flex items-start gap-3 text-sm"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                  color: tokens.semanticOkText,
                }}
              >
                <CheckCircle2 className="w-5 h-5 shrink-0 mt-0.5" />
                <div className="flex-1">{successMsg}</div>
                <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMsg(null)}>
                  <X className="w-4 h-4" />
                </VortexButton>
              </div>
            )}

            <CustomerCreditSummaryCards kpis={kpis} />

            <CustomerCreditTabs state={state} operations={operations} />
          </div>
        </VortexBlockShell>

        <CustomerCreditCustomerModals state={state} operations={operations} />
        <CustomerCreditValidationModals state={state} operations={operations} />
      </div>
    </PermissionGuard>
  );
};

export default CustomerCreditAndAgingView;
