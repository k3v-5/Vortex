import React from 'react';
import { Calendar, TrendingDown, Sliders, FileSpreadsheet, DollarSign, Building, RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexKpiCard,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { usePayrollIncidentsOperations } from './usePayrollIncidentsOperations';
import { PayrollIncidentsTabsContent } from './PayrollIncidentsTabsContent';
import { PayrollIncidentsModals } from './PayrollIncidentsModals';
import { PayrollIncidentsTabId } from './types';

interface PayrollIncidentsAndAdjustmentsViewProps {
  companyId?: number;
}

export const PayrollIncidentsAndAdjustmentsView: React.FC<PayrollIncidentsAndAdjustmentsViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = usePayrollIncidentsOperations(propCompanyId);

  return (
    <PermissionGuard screenKey="Payroll.PayrollIncidentsAndAdjustmentsManagement">
      <VortexBlockShell
        blockId="blk-payrollincidentsandadjustments"
        code="PAY-17"
        title={t('Incidencias de Nómina, Bonos y Ajustes')}
        subtitle={t('Incidencias LFT, bonos programados, layouts masivos y dispersión de tesorería operativa')}
        businessRulesKey="Payroll.PayrollIncidentsAndAdjustments"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val: string) => ops.handleCompanyChange(Number(val))}
                  options={ops.dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{ops.activeCompanyLabel}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              loading={ops.loading}
              onClick={ops.loadData}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.message && ops.message.type === 'error' && (
            <VortexErrorState
              title={t('Error en Incidencias de Nómina')}
              message={ops.message.text}
              onRetry={ops.loadData}
            />
          )}

          {ops.kpis && (
            <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
              <VortexKpiCard
                code="INC"
                title={t('Incidencias Activas')}
                value={ops.kpis.activeIncidentTypes}
                delta="Catálogo maestro LFT"
                deltaStatus="ok"
              />
              <VortexKpiCard
                code="DED"
                title={t('Deducciones Activas')}
                value={ops.kpis.scheduledDeductionsActive}
                delta="En nómina semanal"
                deltaStatus="ok"
              />
              <VortexKpiCard
                code="SAL"
                title="Saldo por Cobrar"
                value={`$${ops.kpis.totalScheduledBalanceOutstanding.toLocaleString('es-MX', {
                  minimumFractionDigits: 2,
                })}`}
                delta="Cartera de préstamos"
                deltaStatus="warn"
              />
              <VortexKpiCard
                code="LAY"
                title={t('Lotes Layout')}
                value={ops.kpis.totalLayoutBatchesProcessed}
                delta="Excel procesados"
                deltaStatus="cryo"
              />
              <VortexKpiCard
                code="TES"
                title="Tesorería No Fiscal"
                value={`$${ops.kpis.totalNonFiscalDisbursedMonth.toLocaleString('es-MX', {
                  minimumFractionDigits: 2,
                })}`}
                delta="Dispersión del mes"
                deltaStatus="ok"
              />
              <VortexKpiCard
                code="APR"
                title={t('Aprobaciones Pend.')}
                value={ops.kpis.pendingIncidentApprovalsCount}
                delta="Dirección / Tráfico"
                deltaStatus="crit"
              />
            </div>
          )}

          <VortexTabs
            activeTab={ops.activeTab}
            onChange={(tabId: string) => ops.setActiveTab(tabId as PayrollIncidentsTabId)}
            tabs={[
              { id: 'incidencias', label: 'Catálogo de Incidencias & Autorizaciones', icon: Calendar },
              { id: 'programados', label: 'Bonos & Descuentos Programados', icon: TrendingDown },
              { id: 'ajustes', label: 'Ajustes Manuales & Excepciones', icon: Sliders },
              { id: 'layouts', label: 'Carga Masiva de Layouts', icon: FileSpreadsheet },
              { id: 'tesoreria', label: 'Tesorería No Fiscal & Centros de Costo', icon: DollarSign },
            ]}
          />

          <PayrollIncidentsTabsContent
            activeTab={ops.activeTab}
            incidentTypes={ops.incidentTypes}
            clientIncidents={ops.clientIncidents}
            emailRules={ops.emailRules}
            aguinaldoConfigs={ops.aguinaldoConfigs}
            scheduledList={ops.scheduledList}
            selectedScheduled={ops.selectedScheduled}
            adjustmentsList={ops.adjustmentsList}
            layoutBatches={ops.layoutBatches}
            selectedBatchItems={ops.selectedBatchItems}
            activeBatchId={ops.activeBatchId}
            disbursements={ops.disbursements}
            accountsPayable={ops.accountsPayable}
            deptSummaries={ops.deptSummaries}
            ccSummaries={ops.ccSummaries}
            onOpenIncidentModal={() => ops.setShowIncidentModal(true)}
            onOpenClientIncModal={() => ops.setShowClientIncModal(true)}
            onOpenScheduledModal={() => ops.setShowScheduledModal(true)}
            onOpenAdjustmentModal={() => ops.setShowAdjustmentModal(true)}
            onOpenDisbursementModal={() => ops.setShowDisbursementModal(true)}
            onOpenLayoutModal={() => ops.setShowLayoutModal(true)}
            onSelectScheduled={ops.handleSelectScheduled}
            onViewBatchItems={ops.handleViewBatchItems}
          />

          <PayrollIncidentsModals
            showIncidentModal={ops.showIncidentModal}
            setShowIncidentModal={ops.setShowIncidentModal}
            newIncident={ops.newIncident}
            setNewIncident={ops.setNewIncident}
            handleCreateIncident={ops.handleCreateIncident}
            showClientIncModal={ops.showClientIncModal}
            setShowClientIncModal={ops.setShowClientIncModal}
            newClientInc={ops.newClientInc}
            setNewClientInc={ops.setNewClientInc}
            handleCreateClientInc={ops.handleCreateClientInc}
            showScheduledModal={ops.showScheduledModal}
            setShowScheduledModal={ops.setShowScheduledModal}
            newScheduled={ops.newScheduled}
            setNewScheduled={ops.setNewScheduled}
            handleCreateScheduled={ops.handleCreateScheduled}
            showAdjustmentModal={ops.showAdjustmentModal}
            setShowAdjustmentModal={ops.setShowAdjustmentModal}
            selectedScheduled={ops.selectedScheduled}
            newAdjustment={ops.newAdjustment}
            setNewAdjustment={ops.setNewAdjustment}
            handleApplyAdjustment={ops.handleApplyAdjustment}
            showDisbursementModal={ops.showDisbursementModal}
            setShowDisbursementModal={ops.setShowDisbursementModal}
            newDisbursement={ops.newDisbursement}
            setNewDisbursement={ops.setNewDisbursement}
            handleCreateDisbursement={ops.handleCreateDisbursement}
            showLayoutModal={ops.showLayoutModal}
            setShowLayoutModal={ops.setShowLayoutModal}
            layoutImportFile={ops.layoutImportFile}
            setLayoutImportFile={ops.setLayoutImportFile}
            layoutPeriodId={ops.layoutPeriodId}
            setLayoutPeriodId={ops.setLayoutPeriodId}
            layoutPeriodCode={ops.layoutPeriodCode}
            setLayoutPeriodCode={ops.setLayoutPeriodCode}
            layoutType={ops.layoutType}
            setLayoutType={ops.setLayoutType}
            handleProcessLayout={ops.handleProcessLayout}
            message={ops.message}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
