import React, { useMemo } from 'react';
import {
  Building,
  FileText,
  CheckCircle,
  Truck,
  FileSpreadsheet,
  Link2,
  Receipt,
  RefreshCw,
  XCircle,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexKpiCard,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import type { ExtraordinaryExpensesViewProps } from './types';
import { useExtraordinaryExpensesForms } from './useExtraordinaryExpensesForms';
import { useExtraordinaryExpensesOperations } from './useExtraordinaryExpensesOperations';
import {
  getExpensesColumns,
  getAuthorizationColumns,
} from './extraordinaryExpensesColumns';
import {
  getVouchersColumns,
  getReconciliationsColumns,
} from './voucherAndReconciliationsColumns';
import { ExpensesTab } from './ExpensesTab';
import { AuthorizationTab } from './AuthorizationTab';
import { VouchersTab } from './VouchersTab';
import { ReceiptsTab } from './ReceiptsTab';
import { ReconciliationsTab } from './ReconciliationsTab';
import { AnalyticalReportTab } from './AnalyticalReportTab';
import { ExtraordinaryExpensesModals } from './ExtraordinaryExpensesModals';

export const ExtraordinaryExpensesView: React.FC<ExtraordinaryExpensesViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [selectedCompanyId, setSelectedCompanyId] = React.useState<number>(companyId || getActiveCompanyId());

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    return (availableCompanies || []).map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies]);

  const handleCompanyChange = async (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
    if (switchCompany) {
      await switchCompany(id);
    }
  };

  React.useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const forms = useExtraordinaryExpensesForms(selectedCompanyId, actorName);

  const ops = useExtraordinaryExpensesOperations({
    selectedCompanyId,
    actorName,
    newExpenseForm: forms.newExpenseForm,
    setShowNewExpenseModal: forms.setShowNewExpenseModal,
    expenseToAuthorize: forms.expenseToAuthorize,
    authApproved: forms.authApproved,
    authNotes: forms.authNotes,
    setShowAuthorizeModal: forms.setShowAuthorizeModal,
    setExpenseToAuthorize: forms.setExpenseToAuthorize,
    newVoucherForm: forms.newVoucherForm,
    setShowNewVoucherModal: forms.setShowNewVoucherModal,
    selectedDriverForReceipt: forms.selectedDriverForReceipt,
    receiptNotes: forms.receiptNotes,
    setShowGenerateReceiptModal: forms.setShowGenerateReceiptModal,
    newReconciliationForm: forms.newReconciliationForm,
    setShowNewReconciliationModal: forms.setShowNewReconciliationModal,
    setNewExpenseForm: forms.setNewExpenseForm,
    setNewVoucherForm: forms.setNewVoucherForm,
    setNewReconciliationForm: forms.setNewReconciliationForm,
  });

  const tabs = useMemo(
    () => [
      { id: 'expenses', label: `Gastos de Ruta (${ops.expenses.length})`, icon: FileText },
      {
        id: 'authorization',
        label: `Mesa de Autorización (${ops.pendingExpenses.length})`,
        icon: CheckCircle,
        badge: ops.pendingExpenses.length > 0 ? String(ops.pendingExpenses.length) : undefined,
      },
      { id: 'vouchers', label: `Vales de Maniobra (${ops.vouchers.length})`, icon: Truck },
      { id: 'receipts', label: `Recibos de Liquidación (${ops.receipts.length})`, icon: Receipt },
      { id: 'reconciliations', label: `Conciliación CXP (${ops.reconciliations.length})`, icon: Link2 },
      { id: 'report', label: 'Reporte Analítico', icon: FileSpreadsheet },
    ],
    [ops.expenses.length, ops.pendingExpenses.length, ops.vouchers.length, ops.receipts.length, ops.reconciliations.length]
  );

  const expensesColumns = useMemo(
    () =>
      getExpensesColumns((exp) => {
        forms.setSelectedExpenseDetail(exp);
        forms.setShowExpenseDetailModal(true);
      }),
    [forms]
  );

  const authorizationColumns = useMemo(
    () =>
      getAuthorizationColumns(
        ops.selectedExpenseIds,
        ops.pendingExpenses,
        (checked) => {
          if (!checked) {
            ops.setSelectedExpenseIds([]);
          } else {
            ops.setSelectedExpenseIds(ops.pendingExpenses.map((x) => x.id));
          }
        },
        (id, checked) => {
          if (!checked) {
            ops.setSelectedExpenseIds(ops.selectedExpenseIds.filter((item) => item !== id));
          } else {
            ops.setSelectedExpenseIds([...ops.selectedExpenseIds, id]);
          }
        },
        (exp, approved) => {
          forms.setExpenseToAuthorize(exp);
          forms.setAuthApproved(approved);
          forms.setAuthNotes('');
          forms.setShowAuthorizeModal(true);
        }
      ),
    [ops.selectedExpenseIds, ops.pendingExpenses, ops.setSelectedExpenseIds, forms]
  );

  const vouchersColumns = useMemo(
    () => getVouchersColumns(ops.handleAuthorizeVoucher),
    [ops.handleAuthorizeVoucher]
  );

  const reconciliationsColumns = useMemo(() => getReconciliationsColumns(), []);

  return (
    <PermissionGuard screenKey="Fleet.ExtraordinaryexpenseBrowser">
      <VortexBlockShell
        blockId="blk-extraordinaryexpenses"
        code="TRZ-05"
        title={t('Gastos Extraordinarios y Viáticos de Ruta')}
        subtitle="Tesorería y Nómina · Vales de Maniobra, Comprobación de Viáticos y Conciliación Fiscal de Maniobras"
        businessRulesKey="Treasury.ExtraordinaryExpenses"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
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
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || 'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              onClick={ops.loadData}
              loading={ops.loading}
              icon={RefreshCw}
              variant="secondary"
              size="sm"
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.feedbackMessage && ops.feedbackMessage.type === 'error' && (
            <VortexErrorState
              title={t('Error en Gastos Extraordinarios')}
              message={ops.feedbackMessage.text}
              onRetry={ops.loadData}
            />
          )}

          {ops.feedbackMessage && ops.feedbackMessage.type === 'success' && (
            <div className="p-4 rounded-lg flex items-center justify-between bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
              <div className="flex items-center gap-2">
                <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                <span className="text-sm font-medium">{ops.feedbackMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => ops.setFeedbackMessage(null)}
                icon={XCircle}
              />
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <VortexKpiCard
              code="KPI-EXP"
              title="Total Gastos de Ruta"
              value={`$${(ops.summary?.totalExpensesAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
              delta={`${ops.summary?.totalExpensesCount || 0} registros activos`}
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-PEN"
              title="Pendientes de Autorizar"
              value={ops.summary?.pendingApprovalCount || 0}
              delta={`$${(ops.summary?.pendingApprovalAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} en revisión`}
              deltaStatus={ops.summary?.pendingApprovalCount ? 'warn' : 'ok'}
            />
            <VortexKpiCard
              code="KPI-VMN"
              title="Vales de Maniobra"
              value={ops.summary?.maneuverVouchersCount || 0}
              delta={`$${(ops.summary?.maneuverVouchersTotalAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} emitidos`}
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-CXP"
              title={t('Conciliaciones CXP')}
              value={ops.summary?.reconciledInvoicesCount || 0}
              delta={`$${(ops.summary?.reconciledAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} cruzados`}
              deltaStatus="ok"
            />
          </div>

          <VortexTabs
            tabs={tabs}
            activeTab={ops.activeTab}
            onChange={(id) => ops.setActiveTab(id as any)}
          />

          {ops.activeTab === 'expenses' && (
            <ExpensesTab
              searchTerm={ops.searchTerm}
              setSearchTerm={ops.setSearchTerm}
              statusFilter={ops.statusFilter}
              setStatusFilter={ops.setStatusFilter}
              filteredExpenses={ops.filteredExpenses}
              columns={expensesColumns}
              onOpenNewExpenseModal={() => forms.setShowNewExpenseModal(true)}
            />
          )}

          {ops.activeTab === 'authorization' && (
            <AuthorizationTab
              selectedExpenseIds={ops.selectedExpenseIds}
              pendingExpenses={ops.pendingExpenses}
              columns={authorizationColumns}
              onBatchAuthorize={ops.handleBatchAuthorize}
            />
          )}

          {ops.activeTab === 'vouchers' && (
            <VouchersTab
              vouchers={ops.vouchers}
              columns={vouchersColumns}
              onOpenNewVoucherModal={() => forms.setShowNewVoucherModal(true)}
            />
          )}

          {ops.activeTab === 'receipts' && (
            <ReceiptsTab
              receipts={ops.receipts}
              onOpenGenerateReceiptModal={() => forms.setShowGenerateReceiptModal(true)}
            />
          )}

          {ops.activeTab === 'reconciliations' && (
            <ReconciliationsTab
              reconciliations={ops.reconciliations}
              columns={reconciliationsColumns}
              onOpenNewReconciliationModal={() => forms.setShowNewReconciliationModal(true)}
            />
          )}

          {ops.activeTab === 'report' && (
            <AnalyticalReportTab
              expenses={ops.expenses}
              concepts={ops.concepts}
              summary={ops.summary}
            />
          )}

          <ExtraordinaryExpensesModals
            showNewExpenseModal={forms.showNewExpenseModal}
            setShowNewExpenseModal={forms.setShowNewExpenseModal}
            newExpenseForm={forms.newExpenseForm}
            setNewExpenseForm={forms.setNewExpenseForm}
            concepts={ops.concepts}
            handleCreateExpense={ops.handleCreateExpense}
            showAuthorizeModal={forms.showAuthorizeModal}
            setShowAuthorizeModal={forms.setShowAuthorizeModal}
            expenseToAuthorize={forms.expenseToAuthorize}
            authApproved={forms.authApproved}
            authNotes={forms.authNotes}
            setAuthNotes={forms.setAuthNotes}
            handleAuthorizeSingleExpense={ops.handleAuthorizeSingleExpense}
            showNewVoucherModal={forms.showNewVoucherModal}
            setShowNewVoucherModal={forms.setShowNewVoucherModal}
            newVoucherForm={forms.newVoucherForm}
            setNewVoucherForm={forms.setNewVoucherForm}
            handleCreateVoucher={ops.handleCreateVoucher}
            showGenerateReceiptModal={forms.showGenerateReceiptModal}
            setShowGenerateReceiptModal={forms.setShowGenerateReceiptModal}
            expenses={ops.expenses}
            selectedDriverForReceipt={forms.selectedDriverForReceipt}
            setSelectedDriverForReceipt={forms.setSelectedDriverForReceipt}
            receiptNotes={forms.receiptNotes}
            setReceiptNotes={forms.setReceiptNotes}
            handleGenerateReceipt={ops.handleGenerateReceipt}
            showNewReconciliationModal={forms.showNewReconciliationModal}
            setShowNewReconciliationModal={forms.setShowNewReconciliationModal}
            newReconciliationForm={forms.newReconciliationForm}
            setNewReconciliationForm={forms.setNewReconciliationForm}
            vouchers={ops.vouchers}
            handleCreateReconciliation={ops.handleCreateReconciliation}
            showExpenseDetailModal={forms.showExpenseDetailModal}
            setShowExpenseDetailModal={forms.setShowExpenseDetailModal}
            selectedExpenseDetail={forms.selectedExpenseDetail}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ExtraordinaryExpensesView;
