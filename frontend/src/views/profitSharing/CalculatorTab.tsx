import React from 'react';
import { Calculator, CheckCircle2 } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexValidatedInput, useVortexI18n,
} from '../../components/vortex';
import type { ProfitSharingForms } from './useProfitSharingForms';

export interface CalculatorTabProps {
  forms: ProfitSharingForms;
  onRunSimulation: () => void;
}

export const CalculatorTab: React.FC<CalculatorTabProps> = ({
  forms,
  onRunSimulation,
}) => {
  const { t } = useVortexI18n();
  const { simResult } = forms;

  return (
    <VortexBlockShell code="PTU-SIM" title="Simulador de Topes y Cálculo Constitucional de PTU (LFT Art. 127)">
      <div className="p-6 space-y-6">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] space-y-3">
            <h3 className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase tracking-wider">
              1. Parámetros de la Empresa
            </h3>
            <VortexValidatedInput
              label="Bolsa Total PTU a Distribuir ($)"
              value={forms.simPoolTotal.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimPoolTotal(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Días Totales de la Empresa"
              value={forms.simTotalDays.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimTotalDays(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Masa Salarial Total Empresa ($)"
              value={forms.simTotalSalaries.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimTotalSalaries(Number(val) || 0)}
            />
          </div>

          <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] space-y-3">
            <h3 className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase tracking-wider">
              2. Datos del Trabajador
            </h3>
            <VortexValidatedInput
              label={t('ID Empleado')}
              value={forms.simEmployeeId ? String(forms.simEmployeeId) : ''}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimEmployeeId(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Valor UMA Vigente ($)"
              value={forms.umaValue ? String(forms.umaValue) : ''}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setUmaValue(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Salario Diario Ordinario ($)"
              value={forms.simDailyWage.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimDailyWage(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Días Efectivamente Laborados"
              value={forms.simDaysWorked.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimDaysWorked(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Salarios Devengados en el Año ($)"
              value={forms.simSalariesEarned.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimSalariesEarned(Number(val) || 0)}
            />
            <VortexValidatedInput
              label="Promedio PTU Últimos 3 Años ($)"
              value={forms.simAvgPtu3Y.toString()}
              ruleType="REQUIRED"
              onChange={(val: string) => forms.setSimAvgPtu3Y(Number(val) || 0)}
            />
          </div>

          <div className="p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] flex flex-col justify-between">
            <div>
              <h3 className="text-xs font-bold text-[color:var(--vtx-textPrimary)] uppercase tracking-wider mb-2">
                3. Regla Constitucional de Topes
              </h3>
              <p className="text-xs text-[color:var(--vtx-textMuted)] leading-relaxed">
                Conforme a la reforma al Art. 127 Fracc. VIII de la LFT, el monto máximo a recibir por concepto de participación de utilidades tendrá como límite el monto más favorable al trabajador entre:
              </p>
              <ul className="text-xs text-[color:var(--vtx-textMuted)] list-disc pl-4 mt-2 space-y-1">
                <li>Tres meses del salario ordinario actual (90 días de salario integrado / cuota diaria).</li>
                <li>El promedio de la participación recibida en los últimos 3 ejercicios.</li>
              </ul>
            </div>

            <VortexButton
              variant="primary"
              className="w-full mt-4"
              onClick={onRunSimulation}
            >
              <Calculator className="w-4 h-4 mr-1.5" /> Calcular Simulación
            </VortexButton>
          </div>
        </div>

        {simResult && (
          <div className="p-5 rounded-xl border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)] space-y-4">
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <h4 className="text-sm font-bold text-[var(--vtx-semanticOkText)]">Resultado del Cálculo Legal de PTU</h4>
            </div>

            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 text-xs">
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">PTU por Días (50%)</span>
                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)] mt-1 font-mono">
                  ${simResult.ptuByDays.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">PTU por Salarios (50%)</span>
                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)] mt-1 font-mono">
                  ${simResult.ptuBySalaries.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">PTU Sin Tope (Total)</span>
                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)] mt-1 font-mono">
                  ${simResult.rawPtuAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">Tope Aplicado (Art. 127)</span>
                <div className="text-sm font-bold text-[var(--vtx-semanticWarnText)] mt-1 font-mono">
                  ${simResult.appliedCap.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
            </div>

            <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 text-xs">
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">PTU Bruta a Pagar</span>
                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)] mt-1 font-mono">
                  ${simResult.grossPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">Exención Fiscal (15 UMAs)</span>
                <div className="text-sm font-bold text-[var(--vtx-semanticCryoText)] mt-1 font-mono">
                  ${simResult.exemptAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)]">
                <span className="text-[color:var(--vtx-textMuted)]">Base Gravable LISR</span>
                <div className="text-sm font-bold text-[color:var(--vtx-textPrimary)] mt-1 font-mono">
                  ${simResult.taxableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
              <div className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)]">
                <span className="text-[var(--vtx-semanticOkText)] font-semibold">Neto a Depositar</span>
                <div className="text-base font-bold text-[var(--vtx-semanticOkText)] mt-1 font-mono">
                  ${simResult.netToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </VortexBlockShell>
  );
};
