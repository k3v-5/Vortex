import React from 'react';
import {
  ArrowDownLeft,
  DollarSign,
  AlertTriangle,
  RefreshCw,
  ArrowRightLeft,
  Building,
  Layers
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
  VortexSelect, useVortexI18n } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { usePettyCashAndExpensesOperations } from './usePettyCashAndExpensesOperations';
import { usePettyCashColumns } from './pettyCashColumns';
import { PettyCashFundsTab } from './PettyCashFundsTab';
import { PettyCashMovementsAndVouchersTab } from './PettyCashMovementsAndVouchersTab';
import { PettyCashExtraordinaryExpensesTab } from './PettyCashExtraordinaryExpensesTab';
import { PettyCashReplenishmentsAndBrowsersTabs } from './PettyCashReplenishmentsAndBrowsersTabs';
import { PettyCashAndExpensesModals } from './PettyCashAndExpensesModals';
import { PettyCashAndExpensesViewProps, PettyCashTabType } from './types';

export const PettyCashAndExpensesView: React.FC<PettyCashAndExpensesViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const ops = usePettyCashAndExpensesOperations(propCompanyId);
  const { movementColumns, extraordinaryExpenseColumns } = usePettyCashColumns(ops.openAuthModal);

  const tabsConfig = [
    { id: 'funds', label: `Fondos Fijos y Terminales (${ops.funds.length})`, icon: Building },
    { id: 'movements', label: `Movimientos y Vouchers (${ops.movements.length})`, icon: ArrowDownLeft },
    { id: 'extraordinary', label: `Gastos de Ruta (${ops.extraordinaryExpenses.length})`, icon: AlertTriangle },
    { id: 'replenishments', label: 'Políticas de Reposición', icon: DollarSign },
    { id: 'browsers', label: 'Navegadores Dinámicos', icon: Layers },
  ];

  return (
    <PermissionGuard screenKey="Fleet.OperationalcashmovementManagement">
      <VortexBlockShell
        blockId="blk-petty-cash"
        code="TRS-05"
        title={t('Caja Chica, Fondos Fijos y Gastos Operativos')}
        subtitle={t('Gobernanza centralizada de fondos fijos de terminal, comprobaciones digitales CFDI y autorización de gastos extraordinarios en ruta')}
        businessRulesKey="Treasury.PettyCash"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2 flex-wrap">
            {ops.isPlatformOwner && (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={ops.companyOptions}
                />
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.openTransferModal}
            >
              <ArrowRightLeft className="w-4 h-4 mr-1 text-[var(--vtx-semanticCryoText)]" />
              Transferir Fondos
            </VortexButton>

            <VortexButton
              variant="ghost"
              size="sm"
              onClick={ops.fetchData}
              disabled={ops.loading}
            >
              <RefreshCw className={`w-4 h-4 mr-1 ${ops.loading ? 'animate-spin' : ''}`} />
              
              {t('Sincronizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <VortexKpiCard
              code="CSH-01"
              title="Saldo Disponible Consolidado"
              value={ops.summary ? `$${ops.summary.totalAvailableBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}` : '$0.00'}
              delta={`${ops.summary ? ops.summary.totalActiveFunds : 0} fondos fijos activos`}
              deltaStatus="ok"
            />

            <VortexKpiCard
              code="CSH-02"
              title={t('Desembolsos Mensuales de Efectivo')}
              value={ops.summary ? `$${ops.summary.monthlyDisbursementsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}` : '$0.00'}
              delta={`${ops.summary ? ops.summary.monthlyMovementsCount : 0} movimientos registrados`}
              deltaStatus="cryo"
            />

            <VortexKpiCard
              code="CSH-03"
              title={t('Gastos por Incidencias en Ruta')}
              value={ops.summary ? `$${ops.summary.extraordinaryExpensesMxn.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}` : '$0.00'}
              delta={`${ops.summary ? ops.summary.extraordinaryExpensesCount : 0} incidencias reportadas`}
              deltaStatus="warn"
            />

            <VortexKpiCard
              code="CSH-04"
              title="Tasa de Cumplimiento Fiscal CFDI"
              value={ops.summary ? `${ops.summary.fiscalCfdiComplianceRate.toFixed(1)}%` : '0.0%'}
              delta={`${ops.summary ? ops.summary.pendingReplenishmentsCount : 0} reposiciones pendientes`}
              deltaStatus={ops.summary && ops.summary.fiscalCfdiComplianceRate >= 80 ? 'ok' : 'warn'}
            />
          </div>

          <VortexTabs
            tabs={tabsConfig}
            activeTab={ops.activeTab}
            onChange={tabId => ops.setActiveTab(tabId as PettyCashTabType)}
          />

          {ops.loading && ops.funds.length === 0 && (
            <div className="p-12 flex justify-center items-center">
              <VortexSpinner size="lg" />
            </div>
          )}

          {ops.error && (
            <VortexErrorState
              title={t('Error de Operación')}
              message={ops.error}
              onRetry={ops.fetchData}
            />
          )}

          {ops.activeTab === 'funds' && (
            <PettyCashFundsTab
              funds={ops.funds}
              filteredFunds={ops.filteredFunds}
              fundsSearch={ops.fundsSearch}
              setFundsSearch={ops.setFundsSearch}
              openFundCreate={ops.openFundCreate}
              openFundEdit={ops.openFundEdit}
              openMovementCreate={ops.openMovementCreate}
              setSelectedFundId={ops.setSelectedFundId}
              setActiveTab={ops.setActiveTab}
            />
          )}

          {ops.activeTab === 'movements' && (
            <PettyCashMovementsAndVouchersTab
              movementsSearch={ops.movementsSearch}
              setMovementsSearch={ops.setMovementsSearch}
              selectedFundId={ops.selectedFundId}
              setSelectedFundId={ops.setSelectedFundId}
              funds={ops.funds}
              openMovementCreate={ops.openMovementCreate}
              filteredMovements={ops.filteredMovements}
              movementColumns={movementColumns}
              selectedMovement={ops.selectedMovement}
              loadMovementVouchers={ops.loadMovementVouchers}
              vouchers={ops.vouchers}
              loadingVouchers={ops.loadingVouchers}
              setVoucherForm={ops.setVoucherForm}
              setShowVoucherModal={ops.setShowVoucherModal}
            />
          )}

          {ops.activeTab === 'extraordinary' && (
            <PettyCashExtraordinaryExpensesTab
              expenseFilterStatus={ops.expenseFilterStatus}
              setExpenseFilterStatus={ops.setExpenseFilterStatus}
              openExpenseCreate={ops.openExpenseCreate}
              filteredExtraordinaryExpenses={ops.filteredExtraordinaryExpenses}
              extraordinaryExpenseColumns={extraordinaryExpenseColumns}
            />
          )}

          {(ops.activeTab === 'replenishments' || ops.activeTab === 'browsers') && (
            <PettyCashReplenishmentsAndBrowsersTabs
              activeTab={ops.activeTab}
              funds={ops.funds}
              companyId={ops.companyId}
              browserSelection={ops.browserSelection}
              setBrowserSelection={ops.setBrowserSelection}
              setMovementForm={ops.setMovementForm}
              setShowMovementModal={ops.setShowMovementModal}
            />
          )}

          <PettyCashAndExpensesModals
            showFundModal={ops.showFundModal}
            setShowFundModal={ops.setShowFundModal}
            editingFund={ops.editingFund}
            fundForm={ops.fundForm}
            setFundForm={ops.setFundForm}
            handleSaveFund={ops.handleSaveFund}
            showMovementModal={ops.showMovementModal}
            setShowMovementModal={ops.setShowMovementModal}
            movementForm={ops.movementForm}
            setMovementForm={ops.setMovementForm}
            handleSaveMovement={ops.handleSaveMovement}
            funds={ops.funds}
            showVoucherModal={ops.showVoucherModal}
            setShowVoucherModal={ops.setShowVoucherModal}
            voucherForm={ops.voucherForm}
            setVoucherForm={ops.setVoucherForm}
            handleSaveVoucher={ops.handleSaveVoucher}
            showExpenseModal={ops.showExpenseModal}
            setShowExpenseModal={ops.setShowExpenseModal}
            expenseForm={ops.expenseForm}
            setExpenseForm={ops.setExpenseForm}
            handleSaveExpense={ops.handleSaveExpense}
            showTransferModal={ops.showTransferModal}
            setShowTransferModal={ops.setShowTransferModal}
            transferForm={ops.transferForm}
            setTransferForm={ops.setTransferForm}
            handleSaveTransfer={ops.handleSaveTransfer}
            showAuthModal={ops.showAuthModal}
            setShowAuthModal={ops.setShowAuthModal}
            authTarget={ops.authTarget}
            authApproved={ops.authApproved}
            authNotes={ops.authNotes}
            setAuthNotes={ops.setAuthNotes}
            handleExecuteAuthorization={ops.handleExecuteAuthorization}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default PettyCashAndExpensesView;
