import React from 'react';
import { Plus, CheckCircle2, Gift, Layers } from 'lucide-react';
import {
  VortexSelect,
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import {
  OperatorSchoolPeriodDto,
  OperatorSchoolTariffDto,
  OperatorSchoolReceiptDto,
  CargoLashingPeriodDto,
  CargoLashingTariffDto,
  CargoLashingReceiptDto,
  SpecializedBonusRuleDto,
  CorporateBenefitPackageDto,
  FleetGroupDeductionDto,
  ExtraordinaryReceiptDto,
} from '../../types/modular-engine';
import { SpecializedPayrollTabId } from './types';
import {
  cadetReceiptsColumns,
  lashingReceiptsColumns,
  fleetDeductionsColumns,
  createExtraordinaryReceiptsColumns,
} from './specializedPayrollColumns';

interface SpecializedPayrollTabsContentProps {
  activeTab: SpecializedPayrollTabId;
  cadetPeriods: OperatorSchoolPeriodDto[];
  selectedCadetPeriodId: number | null;
  cadetTariffs: OperatorSchoolTariffDto[];
  cadetReceipts: OperatorSchoolReceiptDto[];
  lashingPeriods: CargoLashingPeriodDto[];
  selectedLashingPeriodId: number | null;
  lashingTariffs: CargoLashingTariffDto[];
  lashingReceipts: CargoLashingReceiptDto[];
  bonuses: SpecializedBonusRuleDto[];
  benefitPackages: CorporateBenefitPackageDto[];
  fleetDeductions: FleetGroupDeductionDto[];
  extraordinaryReceipts: ExtraordinaryReceiptDto[];
  onCadetPeriodSelect: (id: number) => void;
  onOpenCadetPeriodModal: () => void;
  onOpenCadetCalcModal: () => void;
  onAuthorizeCadetPeriod: () => void;
  onLashingPeriodSelect: (id: number) => void;
  onOpenLashingPeriodModal: () => void;
  onOpenLashingCalcModal: () => void;
  onAuthorizeLashingPeriod: () => void;
  onOpenBonusModal: () => void;
  onOpenBenefitModal: () => void;
  onOpenDeductionModal: () => void;
  onOpenExtraordinaryModal: () => void;
  onAuthorizeExtraordinaryReceipt: (id: number) => void;
}

export const SpecializedPayrollTabsContent: React.FC<SpecializedPayrollTabsContentProps> = ({
  activeTab,
  cadetPeriods,
  selectedCadetPeriodId,
  cadetTariffs,
  cadetReceipts,
  lashingPeriods,
  selectedLashingPeriodId,
  lashingTariffs,
  lashingReceipts,
  bonuses,
  benefitPackages,
  fleetDeductions,
  extraordinaryReceipts,
  onCadetPeriodSelect,
  onOpenCadetPeriodModal,
  onOpenCadetCalcModal,
  onAuthorizeCadetPeriod,
  onLashingPeriodSelect,
  onOpenLashingPeriodModal,
  onOpenLashingCalcModal,
  onAuthorizeLashingPeriod,
  onOpenBonusModal,
  onOpenBenefitModal,
  onOpenDeductionModal,
  onOpenExtraordinaryModal,
  onAuthorizeExtraordinaryReceipt,
}) => {
  const extraordinaryColumns = createExtraordinaryReceiptsColumns(onAuthorizeExtraordinaryReceipt);

  return (
    <>
      {activeTab === 'escuelita' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl text-xs">
            <div className="flex items-center gap-3 flex-1">
              <span className="text-[var(--vtx-textMuted)] whitespace-nowrap">Periodo Activo:</span>
              <div className="w-80">
                <VortexSelect
                  value={selectedCadetPeriodId ?? ''}
                  options={cadetPeriods.map((p) => ({
                    value: p.id,
                    label: `${p.periodFolio} - ${p.periodName} (${p.status})`,
                  }))}
                  onChange={(val) => onCadetPeriodSelect(Number(val))}
                />
              </div>
            </div>

            {cadetTariffs.length > 0 && (
              <div className="hidden lg:flex items-center gap-2 text-[11px] text-[var(--vtx-textMuted)] bg-[var(--vtx-bgCanvas)] px-3 py-1.5 rounded-lg border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">Tarifa:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{cadetTariffs[0].programLevel}</span>
                <span className="text-[var(--vtx-semanticOkText)] font-mono font-bold">
                  ${cadetTariffs[0].dailyStipendAmount.toFixed(2)}/día
                </span>
              </div>
            )}

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Plus}
                onClick={onOpenCadetPeriodModal}
              >
                Nuevo Periodo
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenCadetCalcModal}
              >
                Registrar Asistencia Cadete
              </VortexButton>

              <VortexButton
                variant="success"
                size="sm"
                icon={CheckCircle2}
                onClick={onAuthorizeCadetPeriod}
              >
                Autorizar Periodo
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={cadetReceiptsColumns}
            data={cadetReceipts}
            emptyMessage="No hay cadetes registrados en el periodo seleccionado."
          />
        </div>
      )}

      {activeTab === 'amarradores' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl text-xs">
            <div className="flex items-center gap-3 flex-1">
              <span className="text-[var(--vtx-textMuted)] whitespace-nowrap">Periodo Activo:</span>
              <div className="w-80">
                <VortexSelect
                  value={selectedLashingPeriodId ?? ''}
                  options={lashingPeriods.map((p) => ({
                    value: p.id,
                    label: `${p.periodFolio} - ${p.periodName} (${p.status})`,
                  }))}
                  onChange={(val) => onLashingPeriodSelect(Number(val))}
                />
              </div>
            </div>

            {lashingTariffs.length > 0 && (
              <div className="hidden lg:flex items-center gap-2 text-[11px] text-[var(--vtx-textMuted)] bg-[var(--vtx-bgCanvas)] px-3 py-1.5 rounded-lg border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">Tarifa:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{lashingTariffs[0].platformType}</span>
                <span className="text-[var(--vtx-semanticCryoText)] font-mono font-bold">
                  ${lashingTariffs[0].dayShiftRate.toFixed(2)} D / ${lashingTariffs[0].nightShiftRate.toFixed(2)} N
                </span>
              </div>
            )}

            <div className="flex items-center gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Plus}
                onClick={onOpenLashingPeriodModal}
              >
                Nuevo Periodo
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenLashingCalcModal}
              >
                Registrar Turnos Amarrador
              </VortexButton>

              <VortexButton
                variant="success"
                size="sm"
                icon={CheckCircle2}
                onClick={onAuthorizeLashingPeriod}
              >
                Autorizar Lote Amarradores
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={lashingReceiptsColumns}
            data={lashingReceipts}
            emptyMessage="No hay registros de trincado para el periodo seleccionado."
          />
        </div>
      )}

      {activeTab === 'bonuses' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl text-xs">
            <div>
              <div className="font-bold text-[var(--vtx-textPrimary)]">Matriz de Bonos por Rendimiento & Seguridad Vial</div>
              <p className="text-[var(--vtx-textMuted)] text-[11px] mt-0.5">
                Reglas automatizadas de bonificación por km/L diésel, entregas OTD y manejo defensivo.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenBonusModal}
            >
              Nuevo Bono
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            {bonuses.map((b) => (
              <div key={b.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 space-y-3 shadow-lg">
                <div className="flex items-center justify-between">
                  <span className="font-mono text-xs font-black text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]">
                    {b.bonusCode}
                  </span>
                  <span className="text-[10px] text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded">
                    {b.positionCategory}
                  </span>
                </div>
                <div className="font-bold text-[var(--vtx-textPrimary)] text-sm">{b.bonusName}</div>
                <div className="pt-2 border-t border-[var(--vtx-borderDefault)] space-y-1 text-xs">
                  <div className="flex justify-between text-[var(--vtx-textMuted)]">
                    <span>Métrica Objetivo:</span>
                    <strong className="text-[var(--vtx-textPrimary)] font-mono">{b.calculationMetric}</strong>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textMuted)]">
                    <span>Umbral Exigido:</span>
                    <strong className="text-[var(--vtx-semanticCryoText)] font-mono">{b.targetThreshold}</strong>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textMuted)]">
                    <span>Bono Base:</span>
                    <strong className="text-[var(--vtx-semanticOkText)] font-mono">${b.baseBonusAmount.toFixed(2)}</strong>
                  </div>
                  <div className="flex justify-between text-[var(--vtx-textMuted)]">
                    <span>Sobrecumplimiento:</span>
                    <strong className="text-[var(--vtx-semanticOkText)] font-mono">${b.overachievementBonusAmount.toFixed(2)}</strong>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'benefits_deductions' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Gift className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                  <span>Paquetes Corporativos de Previsión Social & Prestaciones</span>
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                  Vales de despensa, fondo de ahorro patronal, seguros de vida y apoyos de transporte.
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenBenefitModal}
              >
                Nuevo Paquete
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {benefitPackages.map((pkg) => (
                <div key={pkg.id} className="bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-2 text-xs">
                  <div className="flex items-center justify-between">
                    <span className="font-mono text-[11px] font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
                      {pkg.packageCode}
                    </span>
                    <span className="text-[10px] text-[var(--vtx-textMuted)]">{pkg.applicableCategory}</span>
                  </div>
                  <div className="font-bold text-[var(--vtx-textPrimary)] text-sm">{pkg.packageName}</div>
                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] space-y-1 text-[var(--vtx-textMuted)]">
                    <div className="flex justify-between">
                      <span>Vales de Despensa (Mensual):</span>
                      <strong className="text-[var(--vtx-semanticOkText)] font-mono">
                        ${pkg.groceryVoucherMonthlyAmount.toFixed(2)}
                      </strong>
                    </div>
                    <div className="flex justify-between">
                      <span>Fondo de Ahorro Empresa:</span>
                      <strong className="text-[var(--vtx-textPrimary)] font-mono">
                        {pkg.savingsFundEmployerMatchPercentage.toFixed(1)}%
                      </strong>
                    </div>
                    <div className="flex justify-between">
                      <span>Seguro de Vida Cobertura:</span>
                      <strong className="text-[var(--vtx-textPrimary)] font-mono">
                        ${pkg.lifeInsuranceCoverageAmount.toLocaleString('es-MX')}
                      </strong>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Layers className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span>Deducciones Grupales & Cuotas de Flotilla</span>
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                  Cuotas programadas aplicadas por grupo de operadores (radios, herramientas, candados).
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenDeductionModal}
              >
                Nueva Deducción Grupal
              </VortexButton>
            </div>

            <VortexDataTable
              columns={fleetDeductionsColumns}
              data={fleetDeductions}
              emptyMessage="No hay deducciones grupales registradas."
            />
          </div>
        </div>
      )}

      {activeTab === 'extraordinary' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl text-xs">
            <div>
              <div className="font-bold text-[var(--vtx-textPrimary)]">Recibos Extraordinarios, Liquidación de Viajes & Bitácoras</div>
              <p className="text-[var(--vtx-textMuted)] text-[11px] mt-0.5">
                Complementos de liquidación de fletes, maniobras foráneas extraordinarias y timbrado fiscal CFDI.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={onOpenExtraordinaryModal}
            >
              Nuevo Recibo Extraordinario
            </VortexButton>
          </div>

          <VortexDataTable
            columns={extraordinaryColumns}
            data={extraordinaryReceipts}
            emptyMessage="No hay recibos extraordinarios registrados."
          />
        </div>
      )}
    </>
  );
};
