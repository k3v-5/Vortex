import React, { useMemo } from 'react';
import {
  FileText,
  RefreshCw,
  Calculator,
  Archive,
  BookOpen,
  Layers,
  Building,
} from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSelect,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useProfitSharingForms } from './useProfitSharingForms';
import { useProfitSharingOperations } from './useProfitSharingOperations';
import { getReceiptColumns } from './profitSharingColumns';
import { ReceiptsTab } from './ReceiptsTab';
import { CalculatorTab } from './CalculatorTab';
import { MarbetesTab } from './MarbetesTab';
import { ProvisionsTab } from './ProvisionsTab';
import { LiabilitiesTab } from './LiabilitiesTab';
import { ProfitSharingModals } from './ProfitSharingModals';
import type { ProfitSharingViewProps, ProfitSharingTabId } from './types';

export const ProfitSharingView: React.FC<ProfitSharingViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { user, activeCompanyId, availableCompanies, switchCompany } = useAuth();
  const effectiveCompanyId = propCompanyId || activeCompanyId || (availableCompanies[0]?.id ?? 1);
  const actorName = user?.fullName || user?.username || '';

  const forms = useProfitSharingForms();
  const operations = useProfitSharingOperations(effectiveCompanyId, actorName, forms);

  const companySelectOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies]);

  const receiptColumns = useMemo(
    () =>
      getReceiptColumns({
        onViewDetail: (r) => {
          forms.setSelectedReceipt(r);
          forms.setIsDetailModalOpen(true);
        },
        onAuthorize: operations.handleAuthorizeReceipt,
        onStamp: operations.handleStampReceipt,
        onCancel: operations.handleCancelReceipt,
      }),
    [forms, operations]
  );

  if (operations.isLoading) {
    return (
      <div className="flex flex-col items-center justify-center min-h-[400px]">
        <VortexSpinner size="lg" />
        <span className="mt-3 text-sm text-[color:var(--vtx-textMuted)] font-mono">
          Cargando motor de PTU y Provisiones Patronales...
        </span>
      </div>
    );
  }

  if (operations.errorMessage && !operations.kpis) {
    return (
      <div className="p-6">
        <VortexErrorState
          title={t('Error en Motor de PTU')}
          message={operations.errorMessage}
          onRetry={operations.loadData}
        />
      </div>
    );
  }

  return (
    <PermissionGuard screenKey="Payroll.ProfitsharingreceiptManagement">
      <VortexBlockShell
        blockId="blk-profitsharing"
        code="PAY-20"
        title="Reparto de Utilidades (PTU) y Provisiones Patronales"
        subtitle={t('Cálculo con topes LFT Art. 127 (3 meses o promedio 3 años), exención 15 UMAs, marbetes y dispersión bancaria SPEI')}
        businessRulesKey="Payroll.ProfitSharing"
        headerExtra={
          <div className="flex items-center gap-3 flex-wrap">
            {availableCompanies.length > 1 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(effectiveCompanyId)}
                  onChange={(val) => switchCompany(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[color:var(--vtx-bgElevated)] border-[color:var(--vtx-borderDefault)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[color:var(--vtx-textPrimary)]">
                  {availableCompanies[0]?.name || 'Vortex ERP'}
                </span>
              </div>
            )}

            <div className="w-40">
              <VortexSelect
                value={operations.selectedFiscalYear}
                onChange={(val) => operations.setSelectedFiscalYear(Number(val) || 2026)}
                options={[
                  { value: 2026, label: 'Ejercicio 2026' },
                  { value: 2025, label: 'Ejercicio 2025' },
                  { value: 2024, label: 'Ejercicio 2024' },
                ]}
                size="sm"
              />
            </div>

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={operations.loadData}
              disabled={operations.isRefreshing}
            >
              <RefreshCw className={`w-3.5 h-3.5 mr-1.5 ${operations.isRefreshing ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(operations.errorMessage || operations.actionError) && (
            <VortexErrorState
              title={t('Error en Motor de PTU')}
              message={operations.errorMessage || operations.actionError || ''}
              onRetry={operations.errorMessage ? operations.loadData : undefined}
            />
          )}

          {operations.actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <span>{operations.actionSuccess}</span>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => operations.setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {operations.kpis && (
            <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3">
              <VortexKpiCard
                code="PTU-EMP"
                title="Trabajadores"
                value={operations.kpis.totalEmployeesCalculated.toString()}
                delta={`${operations.kpis.pendingAuthorizationsCount} Pend. Autorizar`}
                deltaStatus={operations.kpis.pendingAuthorizationsCount > 0 ? 'warn' : 'ok'}
              />
              <VortexKpiCard
                code="PTU-GROSS"
                title="Total PTU Bruta"
                value={`$${(operations.kpis.totalGrossPtuDistributed / 1000).toFixed(1)}k`}
                delta="100% Determinada"
                deltaStatus="ok"
              />
              <VortexKpiCard
                code="PTU-EXEMPT"
                title={t('Exención 15 UMAs')}
                value={`$${(operations.kpis.totalPtuExemptAmount / 1000).toFixed(1)}k`}
                delta="LISR Art. 93"
                deltaStatus="cryo"
              />
              <VortexKpiCard
                code="PTU-ISR"
                title="Retención ISR"
                value={`$${(operations.kpis.totalIncomeTaxWithheld / 1000).toFixed(1)}k`}
                delta="Art. 174 RISR"
                deltaStatus="warn"
              />
              <VortexKpiCard
                code="PTU-NET"
                title={t('Neto Dispersado')}
                value={`$${(operations.kpis.totalNetPtuDispersed / 1000).toFixed(1)}k`}
                delta="SPEI Banco"
                deltaStatus="ok"
              />
              <VortexKpiCard
                code="PTU-PROV"
                title="Provisiones YTD"
                value={`$${(operations.kpis.totalAccruedProvisionsYtd / 1000).toFixed(1)}k`}
                delta="Pasivo Contable"
                deltaStatus="cryo"
              />
            </div>
          )}

          <VortexTabs
            tabs={[
              { id: 'receipts', label: 'Recibos de PTU', icon: FileText, badge: operations.receipts.length.toString() },
              { id: 'calculator', label: 'Simulador Topes LFT', icon: Calculator },
              { id: 'marbetes', label: 'Mesa de Marbetes & Firmas', icon: Archive, badge: operations.marbetes.length.toString() },
              { id: 'provisions', label: 'Provisiones de Pasivos', icon: BookOpen, badge: operations.provisions.length.toString() },
              { id: 'liabilities', label: 'Obligaciones Patronales', icon: Layers, badge: operations.liabilities.length.toString() },
            ]}
            activeTab={operations.activeTab}
            onChange={(tabId: string) => operations.setActiveTab(tabId as ProfitSharingTabId)}
          />

          {operations.activeTab === 'receipts' && (
            <ReceiptsTab
              searchTerm={operations.searchTerm}
              onSearchChange={operations.setSearchTerm}
              filteredReceipts={operations.filteredReceipts}
              columns={receiptColumns}
              onOpenNewReceiptModal={() => forms.setIsNewReceiptModalOpen(true)}
              onOpenDisperseModal={() => forms.setIsDisperseModalOpen(true)}
            />
          )}

          {operations.activeTab === 'calculator' && (
            <CalculatorTab
              forms={forms}
              onRunSimulation={operations.handleRunSimulation}
            />
          )}

          {operations.activeTab === 'marbetes' && (
            <MarbetesTab
              marbetes={operations.marbetes}
              onOpenMarbeteModal={() => forms.setIsMarbeteModalOpen(true)}
            />
          )}

          {operations.activeTab === 'provisions' && (
            <ProvisionsTab
              provisions={operations.provisions}
              provisionEntries={operations.provisionEntries}
              onPostMonthlyProvision={operations.handlePostMonthlyProvision}
            />
          )}

          {operations.activeTab === 'liabilities' && (
            <LiabilitiesTab liabilities={operations.liabilities} />
          )}

          <ProfitSharingModals forms={forms} operations={operations} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ProfitSharingView;
