import { Download, Landmark, Calculator, Lock } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import {
  SuaMovementDto,
  SalaryCalculatorRequest,
  SalaryCalculationBreakdownDto,
} from '../../types/modular-engine';

interface PayrollFiscalSuaAndSimulatorTabProps {
  suaMovements: SuaMovementDto[];
  selectedSuaType: string;
  onSuaTypeChange: (val: string) => void;
  onGenerateSuaBatch: () => void;
  cryptoTokenInput: string;
  onCryptoTokenChange: (val: string) => void;
  calculatorForm: SalaryCalculatorRequest;
  onCalculatorFormChange: (form: SalaryCalculatorRequest) => void;
  onCalculateTaxes: () => void;
  calculationResult: SalaryCalculationBreakdownDto | null;
}

export function PayrollFiscalSuaAndSimulatorTab({
  suaMovements,
  selectedSuaType,
  onSuaTypeChange,
  onGenerateSuaBatch,
  cryptoTokenInput,
  onCryptoTokenChange,
  calculatorForm,
  onCalculatorFormChange,
  onCalculateTaxes,
  calculationResult,
}: PayrollFiscalSuaAndSimulatorTabProps) {
  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Landmark className="w-4 h-4 text-[var(--vtx-accentPrimary)]" />
              <span>Movimientos Afiliatorios SUA & IDSE</span>
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
              Lotes de Altas (07), Bajas (02) y Modificaciones de Salario (08).
            </p>
          </div>

          <div className="flex items-center gap-2">
            <div className="w-44">
              <VortexSelect
                value={selectedSuaType}
                onChange={(val) => onSuaTypeChange(String(val))}
                options={[
                  { value: '08', label: 'Modificación (08)' },
                  { value: '07', label: 'Alta (07)' },
                  { value: '02', label: 'Baja (02)' },
                ]}
              />
            </div>

            <VortexButton
              variant="primary"
              size="sm"
              icon={Download}
              onClick={onGenerateSuaBatch}
            >
              Generar Lote
            </VortexButton>
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-xs space-y-1.5">
          <div className="font-bold text-[var(--vtx-semanticCritText)] flex items-center gap-1.5">
            <Lock className="w-3.5 h-3.5" />
            <span>Token de Validación de Seguridad (Opcional):</span>
          </div>
          <VortexInput
            placeholder="Token de autorización..."
            value={cryptoTokenInput}
            onChange={onCryptoTokenChange}
          />
        </div>

        <div className="space-y-2 max-h-96 overflow-y-auto pr-1">
          {suaMovements.map((m) => (
            <div key={m.id} className="bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl p-3 text-xs space-y-1">
              <div className="flex items-center justify-between">
                <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">{m.socialSecurityNumberNss}</span>
                <span
                  className={`px-2 py-0.5 rounded text-[10px] ${
                    m.exportStatus === 'Exported'
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                      : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                  }`}
                >
                  {m.exportStatus}
                </span>
              </div>
              <div className="font-semibold text-[var(--vtx-textPrimary)]">{m.employeeFullName}</div>
              <div className="flex justify-between text-[var(--vtx-textMuted)] text-[11px] pt-1 border-t border-[var(--vtx-borderDefault)]">
                <span>{m.movementTypeDescription} ({m.movementTypeCode})</span>
                <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">SBC: ${m.integratedDailySalarySbc.toFixed(2)}</span>
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
        <div>
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Calculator className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
            <span>Simulador de Sueldos Bruto / Neto (Gross-Up)</span>
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
            Cálculo inverso de sueldo deseado o desglose oficial de retenciones ISR e IMSS.
          </p>
        </div>

        <div className="space-y-3 bg-[var(--vtx-bgCanvas)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] text-xs">
          <div className="flex items-center justify-between">
            <span className="text-[var(--vtx-textSecondary)] font-semibold">Modalidad de Cálculo:</span>
            <VortexCheckbox
              checked={calculatorForm.calculateGrossUp}
              onChange={(checked) => onCalculatorFormChange({ ...calculatorForm, calculateGrossUp: checked })}
              label="Calcular Gross-Up (Neto Deseado)"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">
                {calculatorForm.calculateGrossUp ? 'Sueldo Neto Meta ($):' : 'Sueldo Bruto ($):'}
              </label>
              <VortexInput
                type="number"
                value={String(calculatorForm.calculateGrossUp ? calculatorForm.targetNetSalary : calculatorForm.grossSalary)}
                onChange={(val) =>
                  onCalculatorFormChange({
                    ...calculatorForm,
                    [calculatorForm.calculateGrossUp ? 'targetNetSalary' : 'grossSalary']: parseFloat(val) || 0
                  })
                }
              />
            </div>

            <div>
              <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">Periodicidad:</label>
              <VortexSelect
                value={calculatorForm.periodicity}
                onChange={(val) => onCalculatorFormChange({ ...calculatorForm, periodicity: String(val) })}
                options={[
                  { value: 'Weekly', label: 'Semanal (7 días)' },
                  { value: 'Biweekly', label: 'Quincenal (15 días)' },
                  { value: 'Monthly', label: 'Mensual (30 días)' },
                ]}
              />
            </div>
          </div>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={onCalculateTaxes}
            className="w-full"
          >
            Ejecutar Simulación Fiscal
          </VortexButton>
        </div>

        {calculationResult && (
          <div className="bg-[var(--vtx-bgCanvas)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] space-y-2 text-xs">
            <div className="flex justify-between items-center py-1 border-b border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
              <span>Sueldo Bruto Determinado:</span>
              <strong className="text-[var(--vtx-textPrimary)] font-mono text-sm">${calculationResult.grossSalary.toFixed(2)}</strong>
            </div>
            <div className="flex justify-between items-center py-1 border-b border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
              <span>Retención ISR Art. 96:</span>
              <strong className="text-[var(--vtx-semanticCritText)] font-mono">-${calculationResult.netIsrWithholding.toFixed(2)}</strong>
            </div>
            <div className="flex justify-between items-center py-1 border-b border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
              <span>Cuota Obrera IMSS:</span>
              <strong className="text-[var(--vtx-semanticWarnText)] font-mono">-${calculationResult.imssEmployeeDeduction.toFixed(2)}</strong>
            </div>
            <div className="flex justify-between items-center py-1.5 bg-[var(--vtx-semanticOkBg)] px-3 rounded-lg border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
              <span className="font-bold">Sueldo Neto a Percibir:</span>
              <strong className="font-mono text-base font-black text-[var(--vtx-semanticOkText)]">
                ${calculationResult.netSalary.toFixed(2)}
              </strong>
            </div>
            <div className="flex justify-between items-center py-1 text-[var(--vtx-textMuted)] text-[11px]">
              <span>Carga Patronal IMSS + Infonavit:</span>
              <strong className="font-mono text-[var(--vtx-semanticCritText)]">${calculationResult.imssEmployerObligation.toFixed(2)}</strong>
            </div>
            <div className="flex justify-between items-center py-1 text-[var(--vtx-textMuted)] text-[11px]">
              <span>SBC Integrado Calculado:</span>
              <strong className="font-mono text-[var(--vtx-semanticCryoText)]">${calculationResult.integratedDailySalarySbc.toFixed(2)}</strong>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
