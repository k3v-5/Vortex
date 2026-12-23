import React from 'react';
import {
  FileText,
  FileCheck,
  DollarSign,
  Calculator,
  CreditCard,
  RefreshCw,
  Building,
  CheckCircle2,
  AlertTriangle,
} from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexKpiCard,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import { usePayrollManagementOperations } from './usePayrollManagementOperations';
import { PayrollManagementTabsContent } from './PayrollManagementTabsContent';
import { PayrollManagementModals } from './PayrollManagementModals';
import { PayrollManagementTabId } from './types';

interface PayrollManagementViewProps {
  companyId?: number;
}

export const PayrollManagementView: React.FC<PayrollManagementViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = usePayrollManagementOperations(propCompanyId);

  return (
    <PermissionGuard screenKey="Payroll.PayrollenginereceiptManagement">
      <VortexBlockShell
        blockId="blk-payrollmanagement"
        code="PAY-18"
        title={t('Motor de Nómina y Timbrado CFDI 4.0')}
        subtitle={t('Cálculo fiscal de percepciones, deducciones ISR/IMSS, dispersión bancaria y timbrado digital SAT')}
        businessRulesKey="Payroll.PayrollManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.selectedCompanyId)}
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
              onClick={ops.loadData}
              loading={ops.loading} disabled={ops.loading}
              title={t('Actualizar datos')}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.feedbackMessage && (
            <div
              className={`p-4 rounded-xl flex items-center justify-between text-sm ${
                ops.feedbackMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2">
                {ops.feedbackMessage.type === 'success' ? (
                  <CheckCircle2 className="w-5 h-5" />
                ) : (
                  <AlertTriangle className="w-5 h-5" />
                )}
                <span>{ops.feedbackMessage.text}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => ops.setFeedbackMessage(null)}>
                &times;
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
            <VortexKpiCard
              code="ACT-PER"
              title="Periodos Activos"
              value={ops.kpis?.activePeriodsCount ?? 0}
              delta="Ejercicio 2026"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="EMP-PAY"
              title="Colaboradores"
              value={ops.kpis?.totalEmployeesInPayroll ?? 0}
              delta="Activos en nómina"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="GRO-TOT"
              title="Percepciones Brutas"
              value={`$${
                ops.kpis
                  ? ops.kpis.totalGrossPerceptionsDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })
                  : '0.00'
              }`}
              delta="Total devengado"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="ISR-RET"
              title="Retención ISR"
              value={`$${
                ops.kpis
                  ? ops.kpis.totalIsrWithheld.toLocaleString('es-MX', { minimumFractionDigits: 2 })
                  : '0.00'
              }`}
              delta="Art. 96 LISR SAT"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="IMS-CUO"
              title={t('IMSS Obrero/Patronal')}
              value={`$${
                ops.kpis
                  ? ops.kpis.totalImssEmployerEmployee.toLocaleString('es-MX', { minimumFractionDigits: 2 })
                  : '0.00'
              }`}
              delta="Cuotas integradas"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="NET-DIS"
              title={t('Neto Dispersado')}
              value={`$${
                ops.kpis
                  ? ops.kpis.totalNetDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })
                  : '0.00'
              }`}
              delta={`${ops.kpis?.stampedReceiptsCount ?? 0} Timbrados CFDI`}
              deltaStatus="ok"
            />
          </div>

          <VortexTabs
            tabs={[
              { id: 'periodos', label: 'Periodos & Autorización', icon: FileText },
              { id: 'recibos', label: 'Recibos & Timbrado CFDI 4.0', icon: FileCheck },
              { id: 'conceptos', label: 'Catálogo SAT Percepciones/Deducciones', icon: DollarSign },
              { id: 'calculadora', label: 'Calculadora Inversa Neto-Bruto', icon: Calculator },
              { id: 'dispersion', label: 'Dispersión Bancaria & Layouts', icon: CreditCard },
            ]}
            activeTab={ops.activeTab}
            onChange={(tabId: string) => ops.setActiveTab(tabId as PayrollManagementTabId)}
          />

          <PayrollManagementTabsContent
            activeTab={ops.activeTab}
            periods={ops.periods}
            selectedPeriodId={ops.selectedPeriodId}
            receipts={ops.receipts}
            perceptions={ops.perceptions}
            deductions={ops.deductions}
            simTargetAmount={ops.simTargetAmount}
            setSimTargetAmount={ops.setSimTargetAmount}
            simIsNetTarget={ops.simIsNetTarget}
            setSimIsNetTarget={ops.setSimIsNetTarget}
            simPeriodType={ops.simPeriodType}
            setSimPeriodType={ops.setSimPeriodType}
            simSeniority={ops.simSeniority}
            setSimSeniority={ops.setSimSeniority}
            simCalculating={ops.simCalculating}
            simResult={ops.simResult}
            onOpenNewPeriodModal={() => ops.setShowNewPeriodModal(true)}
            onOpenNewReceiptModal={() => ops.setShowNewReceiptModal(true)}
            onOpenAuthorizeModal={(periodId: number) => {
              ops.setSelectedPeriodId(periodId);
              ops.setShowAuthorizeModal(true);
            }}
            onViewReceipts={(periodId: number) => {
              ops.setSelectedPeriodId(periodId);
              ops.setActiveTab('recibos');
            }}
            onViewReceiptDetail={(r) => ops.setSelectedReceiptDetail(r)}
            onPeriodChange={ops.handlePeriodChange}
            onStampReceipt={ops.handleStampReceipt}
            onStampAll={ops.handleStampAll}
            onSimulateGrossNet={ops.handleSimulateGrossNet}
            onGenerateLayout={(bankName: string) =>
              ops.setFeedbackMessage({
                type: 'success',
                text: `Layout ${bankName} generado correctamente.`,
              })
            }
          />

          <PayrollManagementModals
            showNewPeriodModal={ops.showNewPeriodModal}
            setShowNewPeriodModal={ops.setShowNewPeriodModal}
            newPeriodCode={ops.newPeriodCode}
            setNewPeriodCode={ops.setNewPeriodCode}
            newPeriodYear={ops.newPeriodYear}
            setNewPeriodYear={ops.setNewPeriodYear}
            newPeriodNumber={ops.newPeriodNumber}
            setNewPeriodNumber={ops.setNewPeriodNumber}
            newPeriodType={ops.newPeriodType}
            setNewPeriodType={ops.setNewPeriodType}
            newPeriodStart={ops.newPeriodStart}
            setNewPeriodStart={ops.setNewPeriodStart}
            newPeriodEnd={ops.newPeriodEnd}
            setNewPeriodEnd={ops.setNewPeriodEnd}
            newPeriodPayment={ops.newPeriodPayment}
            setNewPeriodPayment={ops.setNewPeriodPayment}
            newPeriodNotes={ops.newPeriodNotes}
            setNewPeriodNotes={ops.setNewPeriodNotes}
            handleCreatePeriod={ops.handleCreatePeriod}
            showAuthorizeModal={ops.showAuthorizeModal}
            setShowAuthorizeModal={ops.setShowAuthorizeModal}
            authFirstUser={ops.authFirstUser}
            setAuthFirstUser={ops.setAuthFirstUser}
            authSecondUser={ops.authSecondUser}
            setAuthSecondUser={ops.setAuthSecondUser}
            handleAuthorizePeriod={ops.handleAuthorizePeriod}
            showNewReceiptModal={ops.showNewReceiptModal}
            setShowNewReceiptModal={ops.setShowNewReceiptModal}
            recEmpNumber={ops.recEmpNumber}
            setRecEmpNumber={ops.setRecEmpNumber}
            recEmpName={ops.recEmpName}
            setRecEmpName={ops.setRecEmpName}
            recEmpRfc={ops.recEmpRfc}
            setRecEmpRfc={ops.setRecEmpRfc}
            recEmpCurp={ops.recEmpCurp}
            setRecEmpCurp={ops.setRecEmpCurp}
            recEmpNss={ops.recEmpNss}
            setRecEmpNss={ops.setRecEmpNss}
            recPosition={ops.recPosition}
            setRecPosition={ops.setRecPosition}
            recDepartment={ops.recDepartment}
            setRecDepartment={ops.setRecDepartment}
            recDailySalary={ops.recDailySalary}
            setRecDailySalary={ops.setRecDailySalary}
            recSeniority={ops.recSeniority}
            setRecSeniority={ops.setRecSeniority}
            recDaysWorked={ops.recDaysWorked}
            setRecDaysWorked={ops.setRecDaysWorked}
            recBonuses={ops.recBonuses}
            setRecBonuses={ops.setRecBonuses}
            recOvertime={ops.recOvertime}
            setRecOvertime={ops.setRecOvertime}
            recDeductions={ops.recDeductions}
            setRecDeductions={ops.setRecDeductions}
            recBank={ops.recBank}
            setRecBank={ops.setRecBank}
            recClabe={ops.recClabe}
            setRecClabe={ops.setRecClabe}
            handleCreateReceipt={ops.handleCreateReceipt}
            selectedReceiptDetail={ops.selectedReceiptDetail}
            setSelectedReceiptDetail={ops.setSelectedReceiptDetail}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
