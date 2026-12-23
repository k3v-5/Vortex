import React, { useMemo } from 'react';
import { Building, RefreshCw } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { GeneralLedgerViewProps } from './types';
import { useGeneralLedgerData } from './useGeneralLedgerData';
import { useGeneralLedgerOperations } from './useGeneralLedgerOperations';
import { createEntryColumns } from './generalLedgerColumns';
import { GeneralLedgerSummaryCards } from './GeneralLedgerSummaryCards';
import { GeneralLedgerTabs } from './GeneralLedgerTabs';
import { GeneralLedgerModals } from './GeneralLedgerModals';

export const GeneralLedgerView: React.FC<GeneralLedgerViewProps> = ({ companyId: initialCompanyId }) => {
  const { t } = useVortexI18n();
  const data = useGeneralLedgerData(initialCompanyId);
  const ops = useGeneralLedgerOperations({
    selectedCompanyId: data.selectedCompanyId,
    fiscalYear: data.fiscalYear,
    fiscalMonth: data.fiscalMonth,
    loadData: data.loadData,
  });

  const entryColumns = useMemo(
    () =>
      createEntryColumns({
        onViewDetail: ops.handleViewEntryDetail,
        onApply: ops.handleApplyEntry,
        onCancel: ops.handleCancelEntry,
      }),
    [ops.handleViewEntryDetail, ops.handleApplyEntry, ops.handleCancelEntry]
  );

  return (
    <PermissionGuard screenKey="Treasury.AccountingjournalentryManagement">
      <VortexBlockShell
        blockId="blk-generalledger"
        code="MST-07"
        title={t('Contabilidad Integral y Libro Mayor')}
        subtitle={t('Gobernanza Maestra e Integridad Contable · Pólizas de Diario, Ingresos y Egresos, Balanza de Comprobación SAT Anexo 24, DIOT A-29 y Cierres de Periodo')}
        businessRulesKey="Master.GeneralLedger"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {data.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.selectedCompanyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={data.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {data.companyOptions.find((c) => c.value === String(data.selectedCompanyId))?.label ||
                    `Empresa ${data.selectedCompanyId}`}
                </span>
              </div>
            )}

            <div className="w-28">
              <VortexSelect
                size="sm"
                value={String(data.fiscalYear)}
                onChange={(val) => data.setFiscalYear(Number(val))}
                options={[
                  { value: '2026', label: '2026' },
                  { value: '2025', label: '2025' },
                ]}
              />
            </div>

            <div className="w-40">
              <VortexSelect
                size="sm"
                value={String(data.fiscalMonth)}
                onChange={(val) => data.setFiscalMonth(Number(val))}
                options={[
                  ...Array.from({ length: 12 }, (_, i) => i + 1).map((m) => ({
                    value: String(m),
                    label: `${m.toString().padStart(2, '0')} - ${
                      ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'][
                        m - 1
                      ]
                    }`,
                  })),
                  { value: '13', label: '13 - Cierre Anual' },
                ]}
              />
            </div>

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              disabled={data.loading}
            >
              <RefreshCw className={`w-4 h-4 ${data.loading ? 'animate-spin' : ''}`} />
              <span>{t('Actualizar')}</span>
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setNewEntryModalOpen(true)}
            >
              + Nueva Póliza
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Contabilidad Integral')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}

          {ops.actionMessage && (
            <div
              className={`fixed bottom-6 right-6 z-50 px-4 py-3 rounded-lg border shadow-xl text-sm font-medium transition-all ${
                ops.actionMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : ops.actionMessage.type === 'error'
                  ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                  : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
              }`}
            >
              {ops.actionMessage.text}
            </div>
          )}

          <GeneralLedgerSummaryCards stats={data.stats} />

          <GeneralLedgerTabs
            activeTab={data.activeTab}
            setActiveTab={data.setActiveTab}
            searchTerm={data.searchTerm}
            setSearchTerm={data.setSearchTerm}
            entryTypeFilter={data.entryTypeFilter}
            setEntryTypeFilter={data.setEntryTypeFilter}
            filteredEntries={data.filteredEntries}
            entryColumns={entryColumns}
            fiscalYear={data.fiscalYear}
            fiscalMonth={data.fiscalMonth}
            loadData={data.loadData}
            showToast={ops.showToast}
            trialBalance={data.trialBalance}
            accounts={data.accounts}
            setNewAccountModalOpen={ops.setNewAccountModalOpen}
            diotRecords={data.diotRecords}
            handleGenerateDiotLayout={ops.handleGenerateDiotLayout}
            periods={data.periods}
            setPeriodLocksModal={ops.setPeriodLocksModal}
          />

          <GeneralLedgerModals
            newEntryModalOpen={ops.newEntryModalOpen}
            setNewEntryModalOpen={ops.setNewEntryModalOpen}
            newEntryForm={ops.newEntryForm}
            setNewEntryForm={ops.setNewEntryForm}
            handleCreateEntry={ops.handleCreateEntry}
            detailEntryModal={ops.detailEntryModal}
            setDetailEntryModal={ops.setDetailEntryModal}
            newAccountModalOpen={ops.newAccountModalOpen}
            setNewAccountModalOpen={ops.setNewAccountModalOpen}
            newAccountForm={ops.newAccountForm}
            setNewAccountForm={ops.setNewAccountForm}
            handleCreateAccount={ops.handleCreateAccount}
            periodLocksModal={ops.periodLocksModal}
            setPeriodLocksModal={ops.setPeriodLocksModal}
            handleUpdatePeriodLocks={ops.handleUpdatePeriodLocks}
            diotResultModal={ops.diotResultModal}
            setDiotResultModal={ops.setDiotResultModal}
            showToast={ops.showToast}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
