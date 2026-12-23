import React from 'react';
import {
  Calendar,
  CreditCard,
  FileText,
  DollarSign,
  CheckCircle,
  Plus,
  RefreshCw,
  ShieldCheck,
  Building,
  AlertCircle,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexDataTable,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  PayrollPeriodSummaryDto,
  PayrollReceiptSummaryDto,
  EmployeeLoanSummaryDto,
} from '../../types/modular-engine';
import {
  usePayrollExecutionOperations,
  formatPayrollCurrency,
  PayrollExecutionTabId,
} from './usePayrollExecutionOperations';
import {
  buildPayrollReceiptColumns,
  buildPayrollPeriodColumns,
  employeeLoanColumns,
} from './payrollExecutionColumns';
import { PayrollExecutionModals } from './PayrollExecutionModals';

export interface PayrollExecutionViewProps {
  companyId?: number;
}

export const PayrollExecutionView: React.FC<PayrollExecutionViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = usePayrollExecutionOperations(initialCompanyId);
  const {
    currentCompanyId,
    isPlatformOwner,
    dynamicCompanyOptions,
    activeCompanyLabel,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    dashboard,
    receipts,
    periods,
    loans,
    notification,
    loadAllData,
    setShowCalculateModal,
    setShowCreatePeriodModal,
    setShowCreateLoanModal,
    handleViewReceiptDetails,
    handleAuthorizeReceipt,
    handleStampReceipt,
    handleClosePeriod,
  } = ops;

  return (
    <PermissionGuard screenKey="Payroll.PayrollreceiptManagement">
      <VortexBlockShell
        blockId="blk-payrollexecution"
        code="PAY-15"
        title={t('Ejecución de Nómina, Periodos y Préstamos')}
        subtitle={t('Cálculo de sueldos por flete y kilómetro, retenciones ISR/IMSS, control de préstamos y timbrado SAT CFDI 4.0')}
        businessRulesKey="Payroll.PayrollExecution"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(currentCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyLabel}</span>
              </div>
            )}

            <VortexButton
              onClick={loadAllData}
              disabled={loading}
              loading={loading}
              variant="secondary"
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            {activeTab === 'receipts' && (
              <VortexButton
                onClick={() => setShowCalculateModal(true)}
                variant="primary"
                icon={Plus}
              >
                Calcular Recibo
              </VortexButton>
            )}
            {activeTab === 'periods' && (
              <VortexButton
                onClick={() => setShowCreatePeriodModal(true)}
                variant="primary"
                icon={Plus}
              >
                Nuevo Periodo
              </VortexButton>
            )}
            {activeTab === 'loans' && (
              <VortexButton
                onClick={() => setShowCreateLoanModal(true)}
                variant="primary"
                icon={Plus}
              >
                Registrar Préstamo
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {notification && (
            <div
              className={`fixed top-4 right-4 z-50 px-4 py-3 rounded-lg shadow-xl border text-sm flex items-center gap-2 transition-all ${
                notification.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              {notification.type === 'success' ? <CheckCircle className="w-5 h-5" /> : <AlertCircle className="w-5 h-5" />}
              <span>{notification.message}</span>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg">
                <Calendar className="w-6 h-6" />
              </div>
              <div>
                <div className="text-xs font-medium text-[var(--vtx-textMuted)] uppercase">Periodos Abiertos</div>
                <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{dashboard?.openPeriodsCount ?? 0}</div>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded-lg">
                <FileText className="w-6 h-6" />
              </div>
              <div>
                <div className="text-xs font-medium text-[var(--vtx-textMuted)] uppercase">Total Recibos</div>
                <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{dashboard?.totalReceiptsCount ?? 0}</div>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-lg">
                <ShieldCheck className="w-6 h-6" />
              </div>
              <div>
                <div className="text-xs font-medium text-[var(--vtx-textMuted)] uppercase">Timbrados SAT</div>
                <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{dashboard?.stampedReceiptsCount ?? 0}</div>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] rounded-lg">
                <DollarSign className="w-6 h-6" />
              </div>
              <div>
                <div className="text-xs font-medium text-[var(--vtx-textMuted)] uppercase">Dispersado Neto</div>
                <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{formatPayrollCurrency(dashboard?.totalPayrollNetDisbursed ?? 0)}</div>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] flex items-center gap-4">
              <div className="p-3 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] rounded-lg">
                <CreditCard className="w-6 h-6" />
              </div>
              <div>
                <div className="text-xs font-medium text-[var(--vtx-textMuted)] uppercase">Saldo Préstamos</div>
                <div className="text-xl font-bold text-[var(--vtx-textPrimary)]">{formatPayrollCurrency(dashboard?.totalActiveLoanBalance ?? 0)}</div>
              </div>
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] px-4 rounded-t-xl">
            <VortexTabs
              tabs={[
                { id: 'receipts', label: `Recibos de Nómina y Lista de Raya (${receipts.length})`, icon: FileText },
                { id: 'periods', label: `Periodos de Nómina (${periods.length})`, icon: Calendar },
                { id: 'loans', label: `Préstamos y Fondo de Ahorro (${loans.length})`, icon: CreditCard },
              ]}
              activeTab={activeTab}
              onChangeTab={(tabId) => setActiveTab(tabId as PayrollExecutionTabId)}
            />
          </div>

          {activeTab === 'receipts' && (
            <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
              <VortexDataTable<PayrollReceiptSummaryDto>
                data={receipts}
                keyExtractor={(r) => r.id}
                emptyText="No se encontraron recibos de nómina en este periodo."
                columns={buildPayrollReceiptColumns(
                  handleViewReceiptDetails,
                  handleAuthorizeReceipt,
                  handleStampReceipt
                )}
              />
            </div>
          )}

          {activeTab === 'periods' && (
            <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
              <VortexDataTable<PayrollPeriodSummaryDto>
                data={periods}
                keyExtractor={(p) => p.id}
                emptyText="No se encontraron periodos de nómina."
                columns={buildPayrollPeriodColumns(handleClosePeriod)}
              />
            </div>
          )}

          {activeTab === 'loans' && (
            <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
              <VortexDataTable<EmployeeLoanSummaryDto>
                data={loans}
                keyExtractor={(l) => l.id}
                emptyText="No se encontraron préstamos registrados."
                columns={employeeLoanColumns}
              />
            </div>
          )}

          <PayrollExecutionModals ops={ops} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
