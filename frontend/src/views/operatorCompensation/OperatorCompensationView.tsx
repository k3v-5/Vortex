import React, { useMemo } from 'react';
import { RefreshCw, Building } from 'lucide-react';
import {
  VortexButton,
  VortexKpiCard,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../../api/client';
import { useOperatorCompensationOperations } from './useOperatorCompensationOperations';
import { buildDebtColumns } from './operatorCompensationColumns';
import { OperatorCompensationTabsContent } from './OperatorCompensationTabsContent';
import { OperatorCompensationModals } from './OperatorCompensationModals';

interface OperatorCompensationViewProps {
  companyId?: number;
}

export const OperatorCompensationView: React.FC<OperatorCompensationViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const ops = useOperatorCompensationOperations(propCompanyId);
  const debtColumns = useMemo(
    () => buildDebtColumns(ops.handleOpenPaymentModal),
    [ops.handleOpenPaymentModal]
  );

  return (
    <PermissionGuard screenKey="Billing.OperatorwagescaleOperatorwagematrixruleManagement">
      <VortexBlockShell
        code="PAY-13"
        title={t('Compensación y Matriz Salarial de Operadores')}
        subtitle="Tabuladores de pago por kilómetro, matriz salarial cargado/vacío, movimientos SUA / IMSS y control de adeudos"
        businessRulesKey="Payroll.OperatorCompensation"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={ops.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-accentSecondary)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {ops.companyOptions.find((c) => c.value === String(ops.companyId))?.label || 'Vortex ERP'}
                </span>
              </div>
            )}
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={() => {
                void ops.fetchKpis();
                void ops.fetchData();
              }}
            >
              <RefreshCw className={`w-4 h-4 mr-1 ${ops.isLoadingKpis ? 'animate-spin' : ''}`} />  {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {ops.errorMessage && (
            <VortexErrorState
              title={t('Error en Motor Salarial de Operadores')}
              message={ops.errorMessage}
              onRetry={ops.fetchKpis}
            />
          )}

          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            <VortexKpiCard
              code="TABS"
              title="Tabuladores Activos"
              value={ops.kpis?.totalActiveWageScales ?? 0}
              delta="Vigentes"
              deltaStatus="ok"
              skeleton={ops.isLoadingKpis}
            />
            <VortexKpiCard
              code="REGL"
              title="Reglas en Matriz Salarial"
              value={ops.kpis?.totalMatrixRulesCount ?? 0}
              delta="Por Rango KM"
              deltaStatus="ok"
              skeleton={ops.isLoadingKpis}
            />
            <VortexKpiCard
              code="TARI"
              title="Tarifa Promedio Cargado"
              value={`$${ops.kpis?.averageRatePerKmLoaded.toFixed(2) ?? '3.50'}/km`}
              delta="Titular Quinta Rueda"
              deltaStatus="cryo"
              skeleton={ops.isLoadingKpis}
            />
            <VortexKpiCard
              code="ADEU"
              title={t('Cartera Deudora Operadores')}
              value={`$${((ops.kpis?.totalOutstandingOperatorDebtAmount ?? 0) / 1000).toFixed(1)}k`}
              delta={`${ops.kpis?.operatorsWithActiveDebtCount ?? 0} con saldo`}
              deltaStatus={ops.kpis && ops.kpis.operatorsWithActiveDebtCount > 0 ? 'warn' : 'ok'}
              skeleton={ops.isLoadingKpis}
            />
          </div>

          <VortexTabs
            tabs={[
              { id: 'scales', label: 'Tabuladores y Matriz de Reglas Salariales' },
              { id: 'simulator', label: 'Simulador de Pago de Viaje' },
              { id: 'sua', label: 'Movimientos IMSS / SUA & Lotes IDSE' },
              { id: 'debts', label: 'Mesa de Control de Adeudos' },
              { id: 'browsers', label: 'Grillas y Reportes Dinámicos' },
            ]}
            activeTab={ops.activeTab}
            onChange={(tabId) => ops.setActiveTab(tabId)}
          />

          <OperatorCompensationTabsContent
            activeTab={ops.activeTab}
            selectedCompanyId={ops.selectedCompanyId}
            isLoadingData={ops.isLoadingData}
            wageScales={ops.wageScales}
            matrixRules={ops.matrixRules}
            suaMovements={ops.suaMovements}
            debts={ops.debts}
            debtColumns={debtColumns}
            setIsScaleModalOpen={ops.setIsScaleModalOpen}
            setIsRuleModalOpen={ops.setIsRuleModalOpen}
            setIsSuaModalOpen={ops.setIsSuaModalOpen}
            setIsDebtModalOpen={ops.setIsDebtModalOpen}
            handleExportSua={ops.handleExportSua}
            simSelectedScaleId={ops.simSelectedScaleId}
            setSimSelectedScaleId={ops.setSimSelectedScaleId}
            simLoadedKm={ops.simLoadedKm}
            setSimLoadedKm={ops.setSimLoadedKm}
            simEmptyKm={ops.simEmptyKm}
            setSimEmptyKm={ops.setSimEmptyKm}
            simIsHazMat={ops.simIsHazMat}
            setSimIsHazMat={ops.setSimIsHazMat}
            simIsFullDouble={ops.simIsFullDouble}
            setSimIsFullDouble={ops.setSimIsFullDouble}
            simIsBorderTransfer={ops.simIsBorderTransfer}
            setSimIsBorderTransfer={ops.setSimIsBorderTransfer}
            simIsPrimaryOperator={ops.simIsPrimaryOperator}
            setSimIsPrimaryOperator={ops.setSimIsPrimaryOperator}
            simEmployeeId={ops.simEmployeeId}
            setSimEmployeeId={ops.setSimEmployeeId}
            simResult={ops.simResult}
            handleCalculateTrip={ops.handleCalculateTrip}
            activeBrowserKey={ops.activeBrowserKey}
            setActiveBrowserKey={ops.setActiveBrowserKey}
          />

          <OperatorCompensationModals
            selectedCompanyId={ops.selectedCompanyId}
            modalError={ops.modalError}
            onClearError={ops.clearModalError}
            isScaleModalOpen={ops.isScaleModalOpen}
            setIsScaleModalOpen={ops.setIsScaleModalOpen}
            scaleForm={ops.scaleForm}
            setScaleForm={ops.setScaleForm}
            handleCreateScale={ops.handleCreateScale}
            isRuleModalOpen={ops.isRuleModalOpen}
            setIsRuleModalOpen={ops.setIsRuleModalOpen}
            ruleForm={ops.ruleForm}
            setRuleForm={ops.setRuleForm}
            handleCreateRule={ops.handleCreateRule}
            isSuaModalOpen={ops.isSuaModalOpen}
            setIsSuaModalOpen={ops.setIsSuaModalOpen}
            suaForm={ops.suaForm}
            setSuaForm={ops.setSuaForm}
            handleRegisterSua={ops.handleRegisterSua}
            isDebtModalOpen={ops.isDebtModalOpen}
            setIsDebtModalOpen={ops.setIsDebtModalOpen}
            debtForm={ops.debtForm}
            setDebtForm={ops.setDebtForm}
            handleRegisterDebt={ops.handleRegisterDebt}
            isPaymentModalOpen={ops.isPaymentModalOpen}
            setIsPaymentModalOpen={ops.setIsPaymentModalOpen}
            selectedDebtForPayment={ops.selectedDebtForPayment}
            paymentAmount={ops.paymentAmount}
            setPaymentAmount={ops.setPaymentAmount}
            paymentRef={ops.paymentRef}
            setPaymentRef={ops.setPaymentRef}
            handleApplyPayment={ops.handleApplyPayment}
            isSubmitting={ops.isSubmitting}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
