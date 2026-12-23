import React from 'react';
import { Calculator, CreditCard, RefreshCw } from 'lucide-react';
import { VortexButton, VortexInput, VortexSelect } from '../../components/vortex';
import {
  PayrollEngineReceiptDto,
  PayrollEngineGrossNetSimulationResponse,
  PayrollPeriodType,
} from '../../types/modular-engine';

export interface PayrollManagementCalculatorAndDispersionTabProps {
  activeTab: 'calculadora' | 'dispersion';
  receipts: PayrollEngineReceiptDto[];
  simTargetAmount: number;
  setSimTargetAmount: (val: number) => void;
  simIsNetTarget: boolean;
  setSimIsNetTarget: (val: boolean) => void;
  simPeriodType: PayrollPeriodType;
  setSimPeriodType: (val: PayrollPeriodType) => void;
  simSeniority: number;
  setSimSeniority: (val: number) => void;
  simCalculating: boolean;
  simResult: PayrollEngineGrossNetSimulationResponse | null;
  onSimulateGrossNet: (e: React.FormEvent) => void;
  onGenerateLayout: (bankName: string) => void;
}

export const PayrollManagementCalculatorAndDispersionTab: React.FC<
  PayrollManagementCalculatorAndDispersionTabProps
> = ({
  activeTab,
  receipts,
  simTargetAmount,
  setSimTargetAmount,
  simIsNetTarget,
  setSimIsNetTarget,
  simPeriodType,
  setSimPeriodType,
  simSeniority,
  setSimSeniority,
  simCalculating,
  simResult,
  onSimulateGrossNet,
  onGenerateLayout,
}) => {
  if (activeTab === 'calculadora') {
    return (
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-6">
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
            <Calculator className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
            Simulador Inverso de Nómina
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)] mb-6">
            Permite calcular el salario bruto exacto requerido para entregar un sueldo neto convenido, aplicando tablas
            progresivas de ISR Art. 96 y cuotas IMSS.
          </p>

          <form onSubmit={onSimulateGrossNet} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Monto Objetivo ($ MXN)"
                type="number"
                step="0.01"
                value={simTargetAmount}
                onChange={(val: string) => setSimTargetAmount(Number(val))}
                required
              />
              <VortexSelect
                label="Tipo de Monto"
                value={simIsNetTarget ? 'net' : 'gross'}
                onChange={(val: string) => setSimIsNetTarget(val === 'net')}
                options={[
                  { value: 'net', label: 'Sueldo Neto Deseado' },
                  { value: 'gross', label: 'Sueldo Bruto Base' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Periodicidad"
                value={simPeriodType}
                onChange={(val: string) => setSimPeriodType(val as PayrollPeriodType)}
                options={[
                  { value: 'Semanal', label: 'Semanal (7 días)' },
                  { value: 'Catorcenal', label: 'Catorcenal (14 días)' },
                  { value: 'Quincenal', label: 'Quincenal (15 días)' },
                  { value: 'Mensual', label: 'Mensual (30 días)' },
                ]}
              />
              <VortexInput
                label="Años de Antigüedad"
                type="number"
                min={1}
                max={40}
                value={simSeniority}
                onChange={(val: string) => setSimSeniority(Number(val))}
              />
            </div>

            <VortexButton
              type="submit"
              loading={simCalculating} disabled={simCalculating}
              variant="primary"
              icon={simCalculating ? RefreshCw : undefined}
              className="w-full justify-center py-2.5"
            >
              Calcular Desglose Fiscal Inverso
            </VortexButton>
          </form>
        </div>

        <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-6">
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)] mb-4">Resultado del Desglose Fiscal</h3>

          {simResult ? (
            <div className="space-y-4">
              <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl">
                <div className="text-xs text-[var(--vtx-textMuted)]">Sueldo Bruto Requerido</div>
                <div className="text-2xl font-bold font-mono text-[var(--vtx-semanticOkText)]">
                  ${simResult.grossSalary.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </div>
              </div>

              <div className="grid grid-cols-2 gap-3">
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">SBC Diario Integrado:</span>
                  <div className="font-mono font-semibold text-[var(--vtx-textPrimary)]">${simResult.sbc.toFixed(2)}</div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">Retención ISR Art. 96:</span>
                  <div className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">${simResult.isrWithheld.toFixed(2)}</div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">Cuota IMSS Trabajador:</span>
                  <div className="font-mono font-semibold text-[var(--vtx-semanticWarnText)]">${simResult.employeeImss.toFixed(2)}</div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">Subsidio al Empleo:</span>
                  <div className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
                    ${simResult.employmentSubsidy.toFixed(2)}
                  </div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">Cuota Patronal IMSS:</span>
                  <div className="font-mono font-semibold text-[var(--vtx-textSecondary)]">${simResult.employerImss.toFixed(2)}</div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg">
                  <span className="text-xs text-[var(--vtx-textMuted)]">Impuesto Estatal Nómina (3%):</span>
                  <div className="font-mono font-semibold text-[var(--vtx-textSecondary)]">${simResult.stateTax.toFixed(2)}</div>
                </div>
              </div>

              <div className="p-4 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl flex items-center justify-between">
                <div>
                  <div className="text-xs text-[var(--vtx-semanticCryoText)]">Costo Total Empresa</div>
                  <div className="text-lg font-bold font-mono text-[var(--vtx-textPrimary)]">
                    ${simResult.totalEmployerCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
                <div className="text-right">
                  <div className="text-xs text-[var(--vtx-semanticCryoText)]">Sueldo Neto a Recibir</div>
                  <div className="text-lg font-bold font-mono text-[var(--vtx-semanticCryoText)]">
                    ${simResult.netSalary.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
              </div>
            </div>
          ) : (
            <div className="h-64 flex flex-col items-center justify-center text-[var(--vtx-textMuted)] border border-dashed border-[var(--vtx-borderStrong)] rounded-xl">
              <Calculator className="w-12 h-12 mb-2 stroke-1" />
              <p className="text-sm">Ingrese los datos para simular el desglose de nómina.</p>
            </div>
          )}
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-6">
        <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
          <CreditCard className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Generador de Layouts de Dispersión Bancaria
        </h3>
        <p className="text-xs text-[var(--vtx-textMuted)] mb-6">
          Exportación de layouts masivos para dispersión por banca electrónica (BBVA Bancomer, Banorte, Santander).
        </p>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-6">
          <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl">
            <h4 className="font-semibold text-[var(--vtx-textPrimary)] mb-1">BBVA Bancomer</h4>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-3">Layout TXT Pagos Interbancarios SPEI</p>
            <VortexButton
              variant="secondary"
              className="w-full justify-center"
              onClick={() => onGenerateLayout('BBVA')}
            >
              Descargar Layout BBVA
            </VortexButton>
          </div>

          <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl">
            <h4 className="font-semibold text-[var(--vtx-textPrimary)] mb-1">Banorte</h4>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-3">Layout PayW Nómina Electrónica</p>
            <VortexButton
              variant="secondary"
              className="w-full justify-center"
              onClick={() => onGenerateLayout('Banorte')}
            >
              Descargar Layout Banorte
            </VortexButton>
          </div>

          <div className="p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl">
            <h4 className="font-semibold text-[var(--vtx-textPrimary)] mb-1">Santander</h4>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-3">Layout Enlace Financiero</p>
            <VortexButton
              variant="secondary"
              className="w-full justify-center"
              onClick={() => onGenerateLayout('Santander')}
            >
              Descargar Layout Santander
            </VortexButton>
          </div>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-4">
          <h4 className="text-sm font-semibold text-[var(--vtx-textPrimary)] mb-3">Resumen de Cuentas para Dispersión</h4>
          <div className="space-y-2">
            {receipts.map((r) => (
              <div key={r.id} className="flex items-center justify-between text-xs py-1.5 border-b border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textPrimary)] font-medium">
                  {r.employeeName} ({r.employeeNumber})
                </span>
                <span className="font-mono text-[var(--vtx-textMuted)]">
                  {r.bankName} - {r.bankClabe}
                </span>
                <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${r.netSalaryToPay.toFixed(2)}</span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};
