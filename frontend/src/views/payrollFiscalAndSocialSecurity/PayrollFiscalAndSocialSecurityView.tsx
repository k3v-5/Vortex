import React from 'react';
import {
  Building,
  RefreshCw,
  X,
  CheckCircle2,
  AlertTriangle,
  Scale,
  ShieldCheck,
  Building2,
  Layers,
  Calculator,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { usePayrollFiscalOperations } from './usePayrollFiscalOperations';
import { PayrollFiscalTabsContent } from './PayrollFiscalTabsContent';
import { PayrollFiscalSuaAndSimulatorTab } from './PayrollFiscalSuaAndSimulatorTab';
import { PayrollFiscalModals } from './PayrollFiscalModals';

interface PayrollFiscalViewProps {
  companyId?: number;
}

export const PayrollFiscalAndSocialSecurityView: React.FC<PayrollFiscalViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const ops = usePayrollFiscalOperations(propCompanyId);

  return (
    <PermissionGuard screenKey="Payroll.PayrollFiscalAndSocialSecurityManagement">
      <VortexBlockShell
        blockId="blk-payrollfiscalandsocialsecurity"
        code="PAY-16"
        title="Tablas Fiscales, Cuotas IMSS y Seguridad Social"
        subtitle="Retención ISR Art. 96, subsidio al empleo, UMA/UMI, convenio IMSS-CANACAR, variabilidad bimestral y generación SUA / IDSE"
        businessRulesKey="Payroll.PayrollFiscalAndSocialSecurity"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={ops.dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {ops.activeCompanyLabel}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              loading={ops.loading}
              onClick={ops.handleSeedDefaultTables}
            >
              {ops.loading ? 'Cargando...' : 'Sincronizar Tablas'}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.feedbackMessage && (
            <div
              className={`p-4 rounded-xl border flex items-center justify-between text-xs animate-in fade-in duration-200 ${
                ops.feedbackMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2.5">
                {ops.feedbackMessage.type === 'success' ? (
                  <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                ) : (
                  <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                )}
                <span>{ops.feedbackMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                icon={X}
                onClick={() => ops.setFeedbackMessage(null)}
              />
            </div>
          )}

          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
            <VortexKpiCard
              code="UMA"
              title="UMA Diaria DOF"
              value={`$${(ops.kpis?.currentUmaDaily || 117.89).toFixed(2)}`}
              delta={`Tope 25 UMAs: $${((ops.kpis?.currentUmaDaily || 117.89) * 25).toFixed(2)}`}
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="UMI"
              title="UMI Infonavit"
              value={`$${(ops.kpis?.currentUmiDaily || 109.45).toFixed(2)}`}
              delta="Factor Amortización Créditos"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="SMG"
              title="Salario Mínimo Gral"
              value={`$${(ops.kpis?.minimumWageGeneral || 278.80).toFixed(2)}`}
              delta={`ZLFN: $${(ops.kpis?.minimumWageBorder || 419.88).toFixed(2)}`}
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="IMSS"
              title="Tasa Patronal IMSS"
              value={`${(ops.kpis?.imssAverageEmployerRate || 26.5).toFixed(2)}%`}
              delta="Incluye RT Clase V + Infonavit"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="VAR"
              title="Variabilidad Bimestre"
              value={ops.kpis?.workersWithBimonthlyVariability || 0}
              delta="Trabajadores en Bitácora"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="SUA"
              title={t('Movimientos SUA')}
              value={ops.kpis?.pendingSuaMovementsCount || 0}
              delta="Pendientes de IDSE"
              deltaStatus="crit"
            />
          </div>

          <VortexTabs
            activeTab={ops.activeTab}
            onChange={(tabId: string) => ops.setActiveTab(tabId as any)}
            tabs={[
              { id: 'isr', label: 'Tablas de Retención ISR & Subsidio', icon: Scale },
              { id: 'imss', label: 'Cuotas IMSS & Infonavit', icon: ShieldCheck },
              { id: 'canacar', label: 'Convenio CANACAR & Integración LFT', icon: Building2 },
              { id: 'variability', label: 'Variabilidad Bimestral & SBC', icon: Layers },
              { id: 'sua_simulator', label: 'Lotes SUA/IDSE & Simulador Sueldos', icon: Calculator },
            ]}
          />

          <PayrollFiscalTabsContent
            activeTab={ops.activeTab}
            taxBrackets={ops.filteredTaxBrackets}
            selectedPeriodicity={ops.selectedPeriodicity}
            onPeriodicityChange={ops.handlePeriodicityChange}
            bracketSearch={ops.bracketSearch}
            onBracketSearchChange={ops.setBracketSearch}
            onOpenNewBracketModal={() => {
              ops.setBracketForm({
                fiscalYear: 2026,
                bracketType: 'ISR',
                periodicity: ops.selectedPeriodicity,
                lowerLimit: 0,
                upperLimit: 0,
                fixedFee: 0,
                overLimitPercentage: 0,
                employmentSubsidyAmount: 0,
                notes: ''
              });
              ops.setIsBracketModalOpen(true);
            }}
            imssRates={ops.imssRates}
            onEditRate={(r) => {
              ops.setSelectedRateForEdit(r);
              ops.setRateEditForm({
                employerRatePercentage: r.employerRatePercentage,
                employeeRatePercentage: r.employeeRatePercentage,
                riskPremiumRate: r.riskPremiumRate,
              });
              ops.setIsRateModalOpen(true);
            }}
            canacarTariffs={ops.canacarTariffs}
            seniorityFactors={ops.seniorityFactors}
            statutoryRefs={ops.statutoryRefs}
            onOpenNewRefModal={() => {
              ops.setRefForm({
                fiscalYear: 2026,
                referenceTypeCode: 'UMA',
                referenceName: 'Unidad de Medida y Actualización (UMA)',
                dailyAmount: 117.89,
                monthlyAmount: 0,
                annualAmount: 43006.27,
                effectiveDateUtc: '2026-02-01'
              });
              ops.setIsRefModalOpen(true);
            }}
            onEditRefModal={(ref) => {
              ops.setRefForm({
                fiscalYear: ref.fiscalYear,
                referenceTypeCode: ref.referenceTypeCode,
                referenceName: ref.referenceName,
                dailyAmount: ref.dailyAmount,
                monthlyAmount: ref.monthlyAmount,
                annualAmount: ref.annualAmount,
                effectiveDateUtc: ref.effectiveDateUtc
              });
              ops.setIsRefModalOpen(true);
            }}
            selectedBimester={ops.selectedBimester}
            onBimesterChange={ops.handleBimesterChange}
            onCalculateVariability={ops.handleCalculateVariability}
            onOpenApplyVariabilityModal={() => ops.setIsApplyVariabilityModalOpen(true)}
            variabilityRecords={ops.variabilityRecords}
          />

          {ops.activeTab === 'sua_simulator' && (
            <PayrollFiscalSuaAndSimulatorTab
              suaMovements={ops.suaMovements}
              selectedSuaType={ops.selectedSuaType}
              onSuaTypeChange={ops.setSelectedSuaType}
              onGenerateSuaBatch={ops.handleGenerateSuaBatch}
              cryptoTokenInput={ops.cryptoTokenInput}
              onCryptoTokenChange={ops.setCryptoTokenInput}
              calculatorForm={ops.calculatorForm}
              onCalculatorFormChange={ops.setCalculatorForm}
              onCalculateTaxes={ops.handleCalculateTaxes}
              calculationResult={ops.calculationResult}
            />
          )}

          <PayrollFiscalModals
            isBracketModalOpen={ops.isBracketModalOpen}
            onCloseBracketModal={() => ops.setIsBracketModalOpen(false)}
            bracketForm={ops.bracketForm}
            onBracketFormChange={ops.setBracketForm}
            onSaveTaxBracket={ops.handleSaveTaxBracket}

            isRateModalOpen={ops.isRateModalOpen}
            onCloseRateModal={() => ops.setIsRateModalOpen(false)}
            selectedRateForEdit={ops.selectedRateForEdit}
            rateEditForm={ops.rateEditForm}
            onRateEditFormChange={ops.setRateEditForm}
            onSaveSocialSecurityRate={ops.handleSaveSocialSecurityRate}

            isApplyVariabilityModalOpen={ops.isApplyVariabilityModalOpen}
            onCloseApplyVariabilityModal={() => ops.setIsApplyVariabilityModalOpen(false)}
            variabilityRecords={ops.variabilityRecords}
            selectedBimester={ops.selectedBimester}
            cryptoTokenInput={ops.cryptoTokenInput}
            onCryptoTokenChange={ops.setCryptoTokenInput}
            onApplyVariability={ops.handleApplyVariability}

            isSuaBatchModalOpen={ops.isSuaBatchModalOpen}
            onCloseSuaBatchModal={() => ops.setIsSuaBatchModalOpen(false)}
            generatedSuaBatch={ops.generatedSuaBatch}

            isRefModalOpen={ops.isRefModalOpen}
            onCloseRefModal={() => ops.setIsRefModalOpen(false)}
            refForm={ops.refForm}
            onRefFormChange={ops.setRefForm}
            onSaveStatutoryRef={ops.handleSaveStatutoryRef}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
