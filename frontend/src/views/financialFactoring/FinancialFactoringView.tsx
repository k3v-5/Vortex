import React from 'react';
import {
  Landmark,
  DollarSign,
  Plus,
  RefreshCw,
  Building,
  CheckCircle2,
  Receipt,
  Layers,
  ShieldCheck,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexKpiCard,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import {
  FinancialFactoringViewProps,
  FactoringTabKey,
  formatCurrency,
} from './types';
import { useFinancialFactoringForms } from './useFinancialFactoringForms';
import { useFinancialFactoringOperations } from './useFinancialFactoringOperations';
import { FactoringContractsTab } from './FactoringContractsTab';
import { ClientDepositsTab } from './ClientDepositsTab';
import { PaymentApplicationTab } from './PaymentApplicationTab';
import { FactoringBrowsersTab } from './FactoringBrowsersTab';
import { FactoringAuditTab } from './FactoringAuditTab';
import { FinancialFactoringModals } from './FinancialFactoringModals';

export const FinancialFactoringView: React.FC<FinancialFactoringViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, activeCompanyId, switchCompany } = useAuth();
  const currentCompanyId = companyId || activeCompanyId || 1;
  const currentCompany = (availableCompanies || []).find((c) => c.id === currentCompanyId);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const forms = useFinancialFactoringForms();
  const operations = useFinancialFactoringOperations({
    companyId: currentCompanyId,
    username: user?.username,
    statusFilter: forms.statusFilter,
    searchTerm: forms.searchTerm,
  });

  const companySelectOptions = (availableCompanies || []).map((c) => ({
    value: c.id,
    label: `${c.id} - ${c.name}`,
  }));

  const tabs = [
    { id: 'contratos', label: `Contratos de Factoraje (${operations.contracts.length})`, icon: Landmark },
    { id: 'depositos', label: `Depósitos de Clientes (${operations.deposits.length})`, icon: DollarSign },
    { id: 'aplicacion', label: 'Aplicación Contable de Pagos', icon: Receipt },
    { id: 'navegadores', label: 'Consultas y Reportes Dinámicos', icon: Layers },
    { id: 'auditoria', label: `Bitácora Criptográfica (${operations.auditLogs.length})`, icon: ShieldCheck },
  ];

  return (
    <PermissionGuard screenKey="Treasury.FinancialfactoringcontractManagement">
      <VortexBlockShell
        blockId="blk-financialfactoring"
        code="TRZ-06"
        title={t('Factoraje Financiero y Aplicaciones de Depósitos')}
        subtitle="Tesorería y Flujo de Efectivo · Cesión de Derechos, Aforos Bancarios, Conciliación de Cobranza y CFDI 4.0 REP"
        businessRulesKey="Treasury.FinancialFactoring"
        showBusinessRules={true}
      >
        <div className="p-4 space-y-6">
          <div className="flex flex-col md:flex-row md:items-center md:justify-between pb-6 border-b border-[var(--vtx-borderDefault)] gap-4">
            <div>
              <div className="flex items-center gap-3">
                <div className="p-2.5 bg-[var(--vtx-accentPrimary)] text-[var(--vtx-accentPrimaryFg)] rounded-xl shadow-md">
                  <Landmark className="w-6 h-6" />
                </div>
                <div>
                  <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)] tracking-tight">
                    
                    {t('Factoraje Financiero y Aplicaciones de Depósitos')}
                  </h1>
                  <p className="text-sm text-[var(--vtx-textSecondary)]">
                    Cesión de derechos de cobro, aforos bancarios, conciliación de cobranza y complementos de recepción de pagos SAT CFDI 4.0.
                  </p>
                </div>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-3">
              {isPlatformOwner ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={currentCompanyId}
                    onChange={(val) => switchCompany(Number(val))}
                    options={companySelectOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {currentCompany ? `${currentCompany.id} - ${currentCompany.name}` : `Empresa ${currentCompanyId}`}
                  </span>
                </div>
              )}

              <VortexButton
                onClick={() => forms.setShowCreateContractModal(true)}
                variant="primary"
                icon={Plus}
              >
                Nuevo Contrato
              </VortexButton>

              <VortexButton
                onClick={() => forms.setShowCreateDepositModal(true)}
                variant="success"
                icon={DollarSign}
              >
                Registrar Depósito
              </VortexButton>

              <VortexButton
                onClick={operations.loadAllData}
                loading={operations.loading}
                variant="secondary"
                icon={RefreshCw}
              >
                
                {t('Refrescar')}
              </VortexButton>
            </div>
          </div>

          {operations.error && (
            <VortexErrorState
              title={t('Error en Factoraje Financiero')}
              message={operations.error}
              onRetry={() => {
                operations.setError(null);
                operations.loadAllData();
              }}
            />
          )}

          {operations.successMessage && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] rounded-r-lg flex items-start gap-3 shadow-sm border border-[var(--vtx-semanticOkBorder)]">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] mt-0.5 flex-shrink-0" />
              <div className="flex-1">
                <h4 className="text-sm font-semibold text-[var(--vtx-semanticOkText)]">Éxito</h4>
                <p className="text-sm text-[var(--vtx-semanticOkText)] mt-0.5">{operations.successMessage}</p>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => operations.setSuccessMessage(null)}>
                &times;
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
            <VortexKpiCard
              code="KPI-ACT"
              title={t('Contratos Activos')}
              value={operations.metrics?.totalActiveContracts ?? 0}
              delta="Autorizados y Cedidos"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-FIN"
              title={t('Cartera Financiada')}
              value={formatCurrency(operations.metrics?.totalFinancedPortfolioAmount)}
              delta="Neto dispersado por factor"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-RES"
              title="Reserva Retenida"
              value={formatCurrency(operations.metrics?.totalRetainedReservesAmount)}
              delta="Garantía de aforo (15%-20%)"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-DEP"
              title={t('Depósitos Pendientes')}
              value={operations.metrics?.totalPendingDepositsCount ?? 0}
              delta="Por conciliar o aplicar"
              deltaStatus={operations.metrics?.totalPendingDepositsCount ? 'warn' : 'ok'}
            />
            <VortexKpiCard
              code="KPI-SAL"
              title="Saldo No Aplicado"
              value={formatCurrency(operations.metrics?.totalUnallocatedDepositBalance)}
              delta="Fondos libres en cuentas"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-COB"
              title={t('Cobranza del Mes')}
              value={formatCurrency(operations.metrics?.totalCollectedMonthAmount)}
              delta={`${operations.metrics?.totalPaymentApplicationsMonthCount ?? 0} pagos aplicados`}
              deltaStatus="ok"
            />
          </div>

          <div>
            <VortexTabs
              tabs={tabs}
              activeTab={forms.activeTab}
              onChange={(tabId) => forms.setActiveTab(tabId as FactoringTabKey)}
            />
          </div>

          {forms.activeTab === 'contratos' && (
            <FactoringContractsTab
              contracts={operations.contracts}
              searchTerm={forms.searchTerm}
              onSearchChange={forms.setSearchTerm}
              statusFilter={forms.statusFilter}
              onStatusFilterChange={forms.setStatusFilter}
              onAuthorize={(c) => {
                forms.setSelectedContractToAuth(c);
                forms.setShowAuthorizeModal(true);
              }}
            />
          )}

          {forms.activeTab === 'depositos' && (
            <ClientDepositsTab
              deposits={operations.deposits}
              searchTerm={forms.searchTerm}
              onSearchChange={forms.setSearchTerm}
              onApplyPayment={(d) => {
                forms.setSelectedDepositId(d.id);
                forms.setActiveTab('aplicacion');
              }}
              onAttachDoc={(d) => {
                forms.setSelectedDepositForDoc(d);
                forms.setShowAttachDocModal(true);
              }}
            />
          )}

          {forms.activeTab === 'aplicacion' && (
            <PaymentApplicationTab
              deposits={operations.deposits}
              selectedDepositId={forms.selectedDepositId}
              onDepositChange={forms.setSelectedDepositId}
              appInvoiceId={forms.appInvoiceId}
              onInvoiceIdChange={forms.setAppInvoiceId}
              appInvoiceSeries={forms.appInvoiceSeries}
              onInvoiceSeriesChange={forms.setAppInvoiceSeries}
              appInvoiceFolio={forms.appInvoiceFolio}
              onInvoiceFolioChange={forms.setAppInvoiceFolio}
              appInvoiceUuid={forms.appInvoiceUuid}
              onInvoiceUuidChange={forms.setAppInvoiceUuid}
              appPreviousBalance={forms.appPreviousBalance}
              onPreviousBalanceChange={forms.setAppPreviousBalance}
              appAmountToApply={forms.appAmountToApply}
              onAmountToApplyChange={forms.setAppAmountToApply}
              loading={operations.loading}
              onSubmit={(e) => {
                e.preventDefault();
                if (!forms.selectedDepositId) {
                  operations.setError('Seleccione un depósito bancario con saldo disponible.');
                  return;
                }
                operations.handleApplyPayment(
                  {
                    clientBankDepositId: Number(forms.selectedDepositId),
                    invoicesToApply: [
                      {
                        invoiceId: forms.appInvoiceId,
                        invoiceUuid: forms.appInvoiceUuid,
                        invoiceSeries: forms.appInvoiceSeries,
                        invoiceFolio: forms.appInvoiceFolio,
                        previousBalance: Number(forms.appPreviousBalance),
                        amountToApply: Number(forms.appAmountToApply),
                        commissionDeduction: 0,
                      },
                    ],
                  },
                  forms.resetPaymentApplication
                );
              }}
            />
          )}

          {forms.activeTab === 'navegadores' && (
            <FactoringBrowsersTab
              activeBrowserKey={forms.activeBrowserKey}
              onBrowserKeyChange={forms.setActiveBrowserKey}
            />
          )}

          {forms.activeTab === 'auditoria' && (
            <FactoringAuditTab auditLogs={operations.auditLogs} />
          )}

          <FinancialFactoringModals
            showCreateContractModal={forms.showCreateContractModal}
            onCloseCreateContract={() => forms.setShowCreateContractModal(false)}
            newContract={forms.newContract}
            setNewContract={forms.setNewContract}
            onCreateContractSubmit={(e) => {
              e.preventDefault();
              operations.handleCreateContract(forms.newContract, () => {
                forms.setShowCreateContractModal(false);
                forms.resetNewContract();
              });
            }}
            showAuthorizeModal={forms.showAuthorizeModal}
            selectedContractToAuth={forms.selectedContractToAuth}
            onCloseAuthorize={() => {
              forms.setShowAuthorizeModal(false);
              forms.setSelectedContractToAuth(null);
            }}
            onConfirmAuthorize={() => {
              if (forms.selectedContractToAuth) {
                operations.handleAuthorizeContract(forms.selectedContractToAuth, () => {
                  forms.setShowAuthorizeModal(false);
                  forms.setSelectedContractToAuth(null);
                });
              }
            }}
            showCreateDepositModal={forms.showCreateDepositModal}
            onCloseCreateDeposit={() => forms.setShowCreateDepositModal(false)}
            newDeposit={forms.newDeposit}
            setNewDeposit={forms.setNewDeposit}
            bankAccounts={operations.bankAccounts}
            onCreateDepositSubmit={(e) => {
              e.preventDefault();
              operations.handleCreateDeposit(forms.newDeposit, () => {
                forms.setShowCreateDepositModal(false);
                forms.resetNewDeposit();
              });
            }}
            showAttachDocModal={forms.showAttachDocModal}
            selectedDepositForDoc={forms.selectedDepositForDoc}
            onCloseAttachDoc={() => {
              forms.setShowAttachDocModal(false);
              forms.resetDocAttachment();
            }}
            docFileName={forms.docFileName}
            onDocFileNameChange={forms.setDocFileName}
            docType={forms.docType}
            onDocTypeChange={forms.setDocType}
            onAttachDocSubmit={(e) => {
              e.preventDefault();
              if (forms.selectedDepositForDoc) {
                operations.handleAttachDocument(
                  {
                    clientBankDepositId: forms.selectedDepositForDoc.id,
                    fileName: forms.docFileName,
                    documentType: forms.docType,
                    fileSizeBytes: 204800,
                    fileSha256: 'E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855',
                    storagePath: `/storage/deposits/2026/${forms.docFileName}`,
                    contentType: 'application/pdf',
                  },
                  forms.selectedDepositForDoc.depositFolio,
                  () => {
                    forms.setShowAttachDocModal(false);
                    forms.resetDocAttachment();
                  }
                );
              }
            }}
            loading={operations.loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default FinancialFactoringView;
