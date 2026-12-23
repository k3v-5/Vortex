import React, { useMemo } from 'react';
import {
  Plus,
  RefreshCw,
  CheckCircle2,
  AlertTriangle,
  X,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  useVortexTheme,
  useVortexI18n,
  VortexBlockShell,
  VortexButton,
} from '../components/vortex';
import {
  useAccountsPayableState,
  useAccountsPayableOperations,
  createInvoiceColumns,
  createScheduleColumns,
  AccountsPayableSummaryCards,
  AccountsPayableTabs,
  AccountsPayableModals,
} from './accountsPayable';

export interface AccountsPayableAndVendorViewProps {
  companyId?: number;
}

export const AccountsPayableAndVendorView: React.FC<AccountsPayableAndVendorViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const state = useAccountsPayableState();
  const operations = useAccountsPayableOperations(state, companyId);

  const invoiceColumns = useMemo(
    () => createInvoiceColumns(tokens, t),
    [tokens, t]
  );

  const scheduleColumns = useMemo(
    () => createScheduleColumns(tokens, t),
    [tokens, t]
  );

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-accounts-payable"
        code="TRS-01"
        title={t('accountsPayable.title', 'Cuentas por Pagar (CXP) & Proveedores')}
        subtitle={t('accountsPayable.subtitle', 'Validación fiscal CFDI 4.0, retenciones SAT (4% fletes / 1.25% RESICO), 3-Way match y contra-recibos')}
        businessRulesKey="Treasury.AccountsPayable"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3 flex-wrap">
            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              onClick={operations.loadData}
              loading={state.loading} disabled={state.loading}
              size="sm"
            >
              {t('common.sync', 'Sincronizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setShowInvoiceModal(true)}
              size="sm"
            >
              {t('accountsPayable.newInvoice', '+ Registrar Factura XML')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {state.statusMessage && (
            <div
              className="p-4 rounded-[6px] border flex items-center justify-between text-xs"
              style={{
                backgroundColor:
                  state.statusMessage.type === 'success' ? tokens.semanticOkBg : tokens.semanticCritBg,
                borderColor:
                  state.statusMessage.type === 'success' ? tokens.semanticOkBorder : tokens.semanticCritBorder,
                color:
                  state.statusMessage.type === 'success' ? tokens.semanticOkText : tokens.semanticCritText,
              }}
            >
              <div className="flex items-center gap-2">
                {state.statusMessage.type === 'success' ? (
                  <CheckCircle2 className="w-4 h-4" />
                ) : (
                  <AlertTriangle className="w-4 h-4" />
                )}
                <span>{state.statusMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => state.setStatusMessage(null)}
              >
                <X className="w-4 h-4" />
              </VortexButton>
            </div>
          )}

          <AccountsPayableSummaryCards summary={state.dashboardSummary} />

          <AccountsPayableTabs
            state={state}
            invoiceColumns={invoiceColumns}
            scheduleColumns={scheduleColumns}
          />

          <AccountsPayableModals state={state} operations={operations} />
        </div>
      </VortexBlockShell>
    </div>
  );
};

export default AccountsPayableAndVendorView;
