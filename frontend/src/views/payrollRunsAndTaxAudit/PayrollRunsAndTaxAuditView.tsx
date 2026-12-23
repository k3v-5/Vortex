import React from 'react';
import {
  VortexButton,
  VortexKpiCard,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { usePayrollRunsAndTaxAuditOperations } from './usePayrollRunsAndTaxAuditOperations';
import { PayrollRunsTab } from './PayrollRunsTab';
import { PayrollTaxAuditTabsContent } from './PayrollTaxAuditTabsContent';
import { PayrollRunsAndTaxAuditModals } from './PayrollRunsAndTaxAuditModals';
import {
  Calendar,
  TrendingUp,
  FileCheck2,
  Building2,
  Building,
  Globe,
  PlusCircle,
  RefreshCw,
} from 'lucide-react';

interface PayrollRunsAndTaxAuditViewProps {
  companyId?: number;
}

export const PayrollRunsAndTaxAuditView: React.FC<PayrollRunsAndTaxAuditViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = usePayrollRunsAndTaxAuditOperations(propCompanyId);

  if (ops.loading) {
    return (
      <div className="flex h-96 items-center justify-center">
        <VortexSpinner />
      </div>
    );
  }

  const companySelectOptions = ops.availableCompanies.map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    ops.availableCompanies.find((c) => c.id === ops.companyId)?.name || 'Empresa Activa';

  return (
    <PermissionGuard screenKey="Payroll.PayrollRunsAndTaxAuditManagement">
      <VortexBlockShell
        blockId="blk-payrollrunsandtaxaudit"
        code="PAY-19"
        title="Nómina Ordinaria, ISN y Dispersión Bancaria"
        subtitle={t('Corridas ordinarias, timbrado masivo CFDI 4.0, variabilidad bimestral IMSS, confronta SUA / INFONAVIT y nómina transfronteriza')}
        businessRulesKey="Payroll.PayrollRunsAndTaxAudit"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner && companySelectOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="ghost"
              onClick={ops.loadInitialData}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={() => ops.setShowCreateRunModal(true)}
              icon={PlusCircle}
            >
              Nueva Corrida
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6 p-6">
          {ops.error && (
            <VortexErrorState
              title={t('Error en Nómina y Concurrencia IMSS')}
              message={ops.error}
              onRetry={() => ops.loadInitialData()}
            />
          )}
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-5">
            <VortexKpiCard
              code="PAY-01"
              title="Nómina Ordinaria Mes"
              value={`$${(ops.kpis?.totalOrdinaryPayrollMonth || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
              delta="+3.2%"
              deltaStatus="ok"
              spark={[45, 52, 60, 68, 75, 82, 90]}
            />
            <VortexKpiCard
              code="PAY-02"
              title={t('Empleados en Corrida')}
              value={(ops.kpis?.totalActiveEmployeesInRun || 0).toString()}
              unit="operarios"
              delta="Activos"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="PAY-03"
              title="Timbrado CFDI 4.0"
              value={`${(ops.kpis?.stampedCfdiPercentage || 0).toFixed(1)}%`}
              unit="validado SAT"
              delta="En regla"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="PAY-04"
              title={t('Diferencias SUA')}
              value={(ops.kpis?.unresolvedSuaDifferencesCount || 0).toString()}
              unit="discrepancias"
              delta={ops.kpis?.unresolvedSuaDifferencesCount ? 'Por conciliar' : 'Conciliado'}
              deltaStatus={ops.kpis?.unresolvedSuaDifferencesCount ? 'warn' : 'ok'}
            />
            <VortexKpiCard
              code="PAY-05"
              title="Nómina USA Cruces"
              value={`$${(ops.kpis?.crossBorderDispersalUsd || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
              unit="USD"
              delta="ACH B2B"
              deltaStatus="ok"
            />
          </div>

          <VortexTabs
            tabs={[
              { id: 'runs', label: 'Corridas & Lista de Raya', icon: Calendar },
              { id: 'variability', label: 'Variabilidad Bimestral IMSS', icon: TrendingUp },
              { id: 'confronta', label: 'Confronta SUA / Infonavit', icon: FileCheck2 },
              { id: 'stateTaxes', label: 'Impuesto Estatal (ISN)', icon: Building2 },
              { id: 'crossBorder', label: 'Nómina Transfronteriza & Tabuladores', icon: Globe },
            ]}
            activeTab={ops.activeTab}
            onChange={(tabId) => ops.setActiveTab(tabId as any)}
          />

          {ops.activeTab === 'runs' && (
            <PayrollRunsTab
              payrollRuns={ops.payrollRuns}
              selectedRun={ops.selectedRun}
              setSelectedRun={ops.setSelectedRun}
              loadReceipts={ops.loadReceipts}
              setShowCreateRunModal={ops.setShowCreateRunModal}
              setShowCalculateRunModal={ops.setShowCalculateRunModal}
              setCalcRunForm={ops.setCalcRunForm}
              setShowAuthorizeRunModal={ops.setShowAuthorizeRunModal}
              setAuthRunForm={ops.setAuthRunForm}
              setShowDisperseRunModal={ops.setShowDisperseRunModal}
              setDisperseRunForm={ops.setDisperseRunForm}
              loadingReceipts={ops.loadingReceipts}
              receipts={ops.receipts}
              handleStampReceipt={ops.handleStampReceipt}
              userName={ops.user?.fullName || ops.user?.username || ''}
            />
          )}

          {ops.activeTab !== 'runs' && (
            <PayrollTaxAuditTabsContent
              activeTab={ops.activeTab}
              variabilityRecords={ops.variabilityRecords}
              varBiMonth={ops.varBiMonth}
              setVarBiMonth={ops.setVarBiMonth}
              handleRunVariabilityCalc={ops.handleRunVariabilityCalc}
              confrontaRecords={ops.confrontaRecords}
              confrontaMonth={ops.confrontaMonth}
              setConfrontaMonth={ops.setConfrontaMonth}
              setShowImportConfrontaModal={ops.setShowImportConfrontaModal}
              stateTaxConfigs={ops.stateTaxConfigs}
              costCenters={ops.costCenters}
              setShowStateTaxModal={ops.setShowStateTaxModal}
              crossBorderBatches={ops.crossBorderBatches}
              salaryBands={ops.salaryBands}
              setShowCrossBorderModal={ops.setShowCrossBorderModal}
              setShowSalaryBandModal={ops.setShowSalaryBandModal}
            />
          )}

          <PayrollRunsAndTaxAuditModals
            showCreateRunModal={ops.showCreateRunModal}
            setShowCreateRunModal={ops.setShowCreateRunModal}
            createRunForm={ops.createRunForm}
            setCreateRunForm={ops.setCreateRunForm}
            handleCreateRun={ops.handleCreateRun}
            showCalculateRunModal={ops.showCalculateRunModal}
            setShowCalculateRunModal={ops.setShowCalculateRunModal}
            calcRunForm={ops.calcRunForm}
            setCalcRunForm={ops.setCalcRunForm}
            handleCalculateRun={ops.handleCalculateRun}
            showAuthorizeRunModal={ops.showAuthorizeRunModal}
            setShowAuthorizeRunModal={ops.setShowAuthorizeRunModal}
            authRunForm={ops.authRunForm}
            setAuthRunForm={ops.setAuthRunForm}
            handleAuthorizeRun={ops.handleAuthorizeRun}
            showDisperseRunModal={ops.showDisperseRunModal}
            setShowDisperseRunModal={ops.setShowDisperseRunModal}
            disperseRunForm={ops.disperseRunForm}
            setDisperseRunForm={ops.setDisperseRunForm}
            handleDisperseRun={ops.handleDisperseRun}
            showImportConfrontaModal={ops.showImportConfrontaModal}
            setShowImportConfrontaModal={ops.setShowImportConfrontaModal}
            employerRegistrationNumber={ops.employerRegistrationNumber}
            setEmployerRegistrationNumber={ops.setEmployerRegistrationNumber}
            suaImportFile={ops.suaImportFile}
            setSuaImportFile={ops.setSuaImportFile}
            suaImportError={ops.suaImportError}
            setSuaImportError={ops.setSuaImportError}
            handleImportConfronta={ops.handleImportConfronta}
            showStateTaxModal={ops.showStateTaxModal}
            setShowStateTaxModal={ops.setShowStateTaxModal}
            stateTaxForm={ops.stateTaxForm}
            setStateTaxForm={ops.setStateTaxForm}
            handleSaveStateTax={ops.handleSaveStateTax}
            showCrossBorderModal={ops.showCrossBorderModal}
            setShowCrossBorderModal={ops.setShowCrossBorderModal}
            crossBorderForm={ops.crossBorderForm}
            setCrossBorderForm={ops.setCrossBorderForm}
            handleCreateCrossBorder={ops.handleCreateCrossBorder}
            showSalaryBandModal={ops.showSalaryBandModal}
            setShowSalaryBandModal={ops.setShowSalaryBandModal}
            salaryBandForm={ops.salaryBandForm}
            setSalaryBandForm={ops.setSalaryBandForm}
            handleSaveSalaryBand={ops.handleSaveSalaryBand}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
