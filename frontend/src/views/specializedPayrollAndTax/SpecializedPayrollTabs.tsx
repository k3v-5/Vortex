import React from 'react';
import {
  DollarSign,
  PieChart,
  Plus,
  RefreshCw,
  FileSpreadsheet,
  Layers,
  Building2
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTable
} from '../../components/vortex';
import {
  YearEndBonusCalculationDto,
  PtuProfitSharingCalculationDto,
  EmployeeCourtOrderedAlimonyDto,
  EmployeeFonacotCreditDto,
  FonacotLayoutBatchImportDto,
  PayrollLaborLiabilityProvisionRuleDto,
  StatePayrollTaxRateConfigurationDto
} from '../../types/modular-engine';
import { SpecializedPayrollTab } from './specializedPayrollTypes';
import {
  getBonusColumns,
  getPtuColumns,
  fonacotColumns,
  fonacotLayoutColumns,
  stateTaxColumns
} from './specializedPayrollColumns';

interface SpecializedPayrollTabsProps {
  activeTab: SpecializedPayrollTab;
  fiscalYearFilter: number;
  bonusRecords: YearEndBonusCalculationDto[];
  ptuRecords: PtuProfitSharingCalculationDto[];
  alimonyRecords: EmployeeCourtOrderedAlimonyDto[];
  fonacotCredits: EmployeeFonacotCreditDto[];
  fonacotLayouts: FonacotLayoutBatchImportDto[];
  provisionRules: PayrollLaborLiabilityProvisionRuleDto[];
  stateTaxRates: StatePayrollTaxRateConfigurationDto[];
  onOpenCalculateBonus: () => void;
  onOpenAdjustBonus: (record: YearEndBonusCalculationDto) => void;
  onOpenDisburseBonus: () => void;
  onOpenCalculatePtu: () => void;
  onOpenAdjustPtu: (record: PtuProfitSharingCalculationDto) => void;
  onOpenDisbursePtu: () => void;
  onOpenAlimonyModal: () => void;
  onOpenFonacotCreditModal: () => void;
  onOpenFonacotImportModal: () => void;
  onOpenProvisionModal: () => void;
  onOpenStateTaxModal: () => void;
}

export const SpecializedPayrollTabs: React.FC<SpecializedPayrollTabsProps> = ({
  activeTab,
  fiscalYearFilter,
  bonusRecords,
  ptuRecords,
  alimonyRecords,
  fonacotCredits,
  fonacotLayouts,
  provisionRules,
  stateTaxRates,
  onOpenCalculateBonus,
  onOpenAdjustBonus,
  onOpenDisburseBonus,
  onOpenCalculatePtu,
  onOpenAdjustPtu,
  onOpenDisbursePtu,
  onOpenAlimonyModal,
  onOpenFonacotCreditModal,
  onOpenFonacotImportModal,
  onOpenProvisionModal,
  onOpenStateTaxModal
}) => {
  const bonusCols = React.useMemo(() => getBonusColumns(onOpenAdjustBonus), [onOpenAdjustBonus]);
  const ptuCols = React.useMemo(() => getPtuColumns(onOpenAdjustPtu), [onOpenAdjustPtu]);

  return (
    <div className="space-y-4">
      {activeTab === 'bonus' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>Padrón de Aguinaldo Anual (Ejercicio {fiscalYearFilter})</span>
                <span className="text-xs text-[var(--vtx-textMuted)] font-normal">
                  — Base legal Art. 87 LFT / Condiciones contractuales por empresa
                </span>
              </h2>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onOpenCalculateBonus}
                icon={RefreshCw}
              >
                Recalcular Lote Aguinaldos
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenDisburseBonus}
                icon={DollarSign}
              >
                Autorizar Dispersión Bancaria
              </VortexButton>
            </div>
          </div>

          <VortexDataTable<YearEndBonusCalculationDto>
            data={bonusRecords}
            columns={bonusCols}
            emptyMessage="No se encontraron registros de aguinaldo para el ejercicio seleccionado."
          />
        </div>
      )}

      {activeTab === 'ptu' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>Participación de los Trabajadores en las Utilidades (PTU)</span>
                <span className="text-xs text-[var(--vtx-textMuted)] font-normal">
                  — Art. 127 LFT Fracc VIII: Tope a 3 meses de salario o promedio últimos 3 años
                </span>
              </h2>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onOpenCalculatePtu}
                icon={PieChart}
              >
                Generar Reparto PTU
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenDisbursePtu}
                icon={DollarSign}
              >
                Dispersar PTU
              </VortexButton>
            </div>
          </div>

          <VortexDataTable<PtuProfitSharingCalculationDto>
            data={ptuRecords}
            columns={ptuCols}
            emptyMessage="No hay cálculos de PTU registrados para este ejercicio."
          />
        </div>
      )}

      {activeTab === 'alimony' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <span>Órdenes Judiciales de Pensión Alimenticia</span>
                <span className="text-xs text-[var(--vtx-textMuted)] font-normal">
                  — Retención forzosa por mandato de Juzgados de lo Familiar
                </span>
              </h2>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenAlimonyModal}
              icon={Plus}
            >
              Registrar Mandato Judicial
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {alimonyRecords.map((a) => (
              <div key={a.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-5 rounded-2xl space-y-3">
                <div className="flex items-start justify-between">
                  <div>
                    <span className="text-[10px] font-mono px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] font-bold">
                      {a.courtOrderNumber}
                    </span>
                    <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-2">{a.employeeFullName} ({a.employeeNumber})</h3>
                    <p className="text-xs text-[var(--vtx-textMuted)]">{a.familyCourtName}</p>
                  </div>
                  <span className="text-xs font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
                    {a.status}
                  </span>
                </div>

                <div className="bg-[var(--vtx-bgCanvas)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] space-y-1.5 text-xs">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Beneficiaria Acreedora:</span>
                    <strong className="text-[var(--vtx-textPrimary)]">{a.beneficiaryName}</strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Tipo de Retención:</span>
                    <strong className="text-[var(--vtx-semanticCritText)] font-mono">
                      {a.discountType === 'PORCENTAJE' ? `${a.discountPercentage}% Percepciones Netas` : `$${a.fixedDiscountAmount.toFixed(2)} Cuota Fija`}
                    </strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Aplica a Aguinaldo/PTU:</span>
                    <span className={a.applyToBonusAndPtu ? 'text-[var(--vtx-semanticOkText)] font-bold' : 'text-[var(--vtx-textMuted)]'}>
                      {a.applyToBonusAndPtu ? 'SÍ (Obligatorio)' : 'NO'}
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Cuenta Depósito:</span>
                    <span className="font-mono text-[var(--vtx-textSecondary)]">{a.beneficiaryBankName} •••• {a.beneficiaryAccountNumber.slice(-4)}</span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">CLABE Interbancaria:</span>
                    <span className="font-mono text-[var(--vtx-textMuted)]">{a.beneficiaryClabe}</span>
                  </div>
                </div>

                <div className="text-[11px] text-[var(--vtx-textMuted)] italic">
                  "{a.observations}"
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'fonacot' && (
        <div className="space-y-6">
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <span>Créditos Activos FONACOT de Trabajadores</span>
                </h2>
              </div>
              <div className="flex items-center gap-2">
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={onOpenFonacotImportModal}
                  icon={FileSpreadsheet}
                >
                  Importar Cédula Mensual
                </VortexButton>
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={onOpenFonacotCreditModal}
                  icon={Plus}
                >
                  Registrar Crédito FONACOT
                </VortexButton>
              </div>
            </div>

            <VortexDataTable<EmployeeFonacotCreditDto>
              data={fonacotCredits}
              columns={fonacotColumns}
              emptyMessage="No hay créditos FONACOT registrados."
            />
          </div>

          <div className="space-y-3">
            <h3 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider">
              Historial de Cédulas de Confronta FONACOT vs Nómina
            </h3>
            <VortexDataTable<FonacotLayoutBatchImportDto>
              data={fonacotLayouts}
              columns={fonacotLayoutColumns}
              emptyMessage="No hay cédulas de confronta FONACOT registradas."
            />
          </div>
        </div>
      )}

      {activeTab === 'provisions_tax' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Layers className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                  <span>Provisiones de Pasivos Laborales</span>
                </h2>
                <p className="text-[11px] text-[var(--vtx-textMuted)]">Devengamiento mensual automático a libro mayor</p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenProvisionModal}
                icon={Plus}
              >
                Nueva Provisión
              </VortexButton>
            </div>

            <div className="space-y-3">
              {provisionRules.map((r) => (
                <div key={r.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl space-y-2">
                  <div className="flex items-center justify-between">
                    <div>
                      <span className="text-[10px] font-mono px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] font-bold">
                        {r.provisionCode}
                      </span>
                      <h4 className="text-xs font-bold text-[var(--vtx-textPrimary)] mt-1">{r.name}</h4>
                    </div>
                    <span className="text-sm font-bold text-[var(--vtx-semanticCritText)] font-mono">
                      {r.monthlyAccrualPercentage}% / mes
                    </span>
                  </div>
                  <p className="text-[11px] text-[var(--vtx-textMuted)]">{r.description}</p>
                  <div className="flex items-center justify-between text-[10px] font-mono pt-2 border-t border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
                    <span>Gasto: <strong className="text-[var(--vtx-textPrimary)]">{r.accountingAccountCode}</strong></span>
                    <span>Pasivo: <strong className="text-[var(--vtx-textPrimary)]">{r.liabilityAccountCode}</strong></span>
                    <span>Alcance: <strong className="text-[var(--vtx-semanticOkText)]">{r.departmentScope}</strong></span>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Building2 className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                  <span>Tasas de Impuesto Sobre Nómina (ISN)</span>
                </h2>
                <p className="text-[11px] text-[var(--vtx-textMuted)]">Porcentajes estatales sobre nómina por entidad</p>
              </div>
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onOpenStateTaxModal}
                icon={Plus}
              >
                Configurar Tasa ISN
              </VortexButton>
            </div>

            <VortexDataTable<StatePayrollTaxRateConfigurationDto>
              data={stateTaxRates}
              columns={stateTaxColumns}
              emptyMessage="No hay tasas ISN configuradas."
            />
          </div>
        </div>
      )}
    </div>
  );
};
