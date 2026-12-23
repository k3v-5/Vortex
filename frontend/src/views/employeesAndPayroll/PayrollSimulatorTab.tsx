import React, { useState } from 'react';
import { FileSpreadsheet, CheckCircle, Calculator } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import { EmployeeSummary, PayrollCalculationResult } from '../../types/modular-engine';
import { PayrollSimFormData } from './employeesAndPayrollTypes';

interface PayrollSimulatorTabProps {
  employees: EmployeeSummary[];
  defaultEmployeeId: number;
  calcResult: PayrollCalculationResult | null;
  calculating: boolean;
  onCalculate: (formData: PayrollSimFormData) => Promise<void>;
  tokens: any;
}

export const PayrollSimulatorTab: React.FC<PayrollSimulatorTabProps> = ({
  employees,
  defaultEmployeeId,
  calcResult,
  calculating,
  onCalculate,
  tokens,
}) => {
  const [formData, setFormData] = useState<PayrollSimFormData>({
    employeeId: defaultEmployeeId,
    kilometers: 0,
    isDoubleArticulated: false,
    absences: 0,
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onCalculate(formData);
  };

  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      {/* Parameters Column */}
      <div
        className="p-5 rounded-[6px] border space-y-4 shadow-sm"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div
          className="flex items-center gap-2 font-semibold pb-3 border-b text-xs uppercase font-mono tracking-wider"
          style={{
            borderColor: tokens.borderDefault,
            color: tokens.textSecondary,
          }}
        >
          <FileSpreadsheet
            className="w-4 h-4"
            style={{ color: tokens.accentPrimary }}
          />
          <span>Parámetros de Liquidación</span>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4 text-xs">
          <VortexSelect
            label="Operador a Liquidar:"
            value={String(formData.employeeId || defaultEmployeeId)}
            onChange={(val) => setFormData({ ...formData, employeeId: Number(val) })}
            required
            options={[
              { value: '0', label: 'Seleccionar un operador...' },
              ...employees
                .filter((e) => e.isDriver || e.status === 'ACTIVO')
                .map((e) => ({
                  value: String(e.id),
                  label: `${e.fullName} (${e.employeeNumber})`,
                })),
            ]}
          />

          <VortexInput
            type="number"
            label="Distancia Recorrida en Viaje (KM):"
            value={formData.kilometers}
            onChange={(val) => setFormData({ ...formData, kilometers: Number(val) })}
            required
          />

          <div
            className="p-3 rounded-[6px] border space-y-1"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <VortexCheckbox
              label="Configuración Doblemente Articulada (Full)"
              checked={formData.isDoubleArticulated}
              onChange={(chk) => setFormData({ ...formData, isDoubleArticulated: chk })}
            />
            <p
              className="text-[11px] leading-relaxed"
              style={{ color: tokens.textMuted }}
            >
              Bajo reglas de logística especializada, aplica un bono adicional de +$0.60/km y
              verifica la certificación de doble articulado.
            </p>
          </div>

          <VortexInput
            type="number"
            label="Faltas Injustificadas / Días de Incidencia:"
            value={formData.absences}
            onChange={(val) => setFormData({ ...formData, absences: Number(val) })}
          />

          <div className="pt-2">
            <VortexButton
              variant="primary"
              size="md"
              icon={Calculator}
              loading={calculating} disabled={calculating || !formData.employeeId}
            >
              {calculating ? 'Calculando Liquidación...' : 'Simular Liquidación'}
            </VortexButton>
          </div>
        </form>
      </div>

      {/* Results Column */}
      <div className="lg:col-span-2">
        {!calcResult ? (
          <div
            className="h-full min-h-[350px] flex flex-col items-center justify-center p-8 rounded-[6px] border text-center border-dashed"
            style={{
              borderColor: tokens.borderDefault,
              color: tokens.textMuted,
            }}
          >
            <Calculator className="w-12 h-12 stroke-[1.2] mb-3 opacity-40" />
            <h4 className="font-semibold text-sm">En Espera de Parámetros de Simulación</h4>
            <p className="text-xs max-w-sm mt-1">
              Selecciona un operador activo e ingresa la distancia en kilómetros para calcular la
              liquidación por kilometraje, bono Full, incentivos de asistencia y deducciones.
            </p>
          </div>
        ) : (
          <div
            className="p-6 rounded-[6px] border space-y-6 shadow-sm"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <div
              className="flex items-center justify-between pb-4 border-b"
              style={{ borderColor: tokens.borderDefault }}
            >
              <div>
                <span
                  className="text-[10px] font-mono uppercase tracking-wider block"
                  style={{ color: tokens.textMuted }}
                >
                  DESGLOSE DE LIQUIDACIÓN
                </span>
                <h3 className="text-lg font-bold">{calcResult.employeeName}</h3>
              </div>
              <span
                className="px-2.5 py-1 rounded text-xs font-mono font-bold flex items-center gap-1.5"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  color: tokens.semanticOkText,
                  border: `1px solid ${tokens.semanticOkBorder}`,
                }}
              >
                <CheckCircle className="w-3.5 h-3.5" />
                Auditado y Aprobado
              </span>
            </div>

            <div className="grid grid-cols-2 sm:grid-cols-3 gap-4">
              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <span className="text-xs block" style={{ color: tokens.textMuted }}>
                  Salario Base Semanal
                </span>
                <span className="text-base font-semibold font-mono">
                  ${calcResult.baseSalary.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <span className="text-xs block" style={{ color: tokens.textMuted }}>
                  Compensación por Distancia
                </span>
                <span
                  className="text-base font-semibold font-mono"
                  style={{ color: tokens.accentPrimary }}
                >
                  +${calcResult.kilometersPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <span className="text-xs block" style={{ color: tokens.textMuted }}>
                  Bono Doble Articulado
                </span>
                <span
                  className="text-base font-semibold font-mono"
                  style={{ color: tokens.semanticCryoText }}
                >
                  +${calcResult.doubleArticulatedBonus.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <span className="text-xs block" style={{ color: tokens.textMuted }}>
                  Bono de Asistencia y Puntualidad
                </span>
                <span
                  className="text-base font-semibold font-mono"
                  style={{ color: tokens.semanticOkText }}
                >
                  +${calcResult.punctualityBonus.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <span className="text-xs block" style={{ color: tokens.textMuted }}>
                  Deducciones por Faltas e Incidencias
                </span>
                <span
                  className="text-base font-semibold font-mono"
                  style={{ color: tokens.semanticCritText }}
                >
                  -${calcResult.deductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="p-3.5 rounded-[6px] border shadow-sm"
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                }}
              >
                <span
                  className="text-xs font-bold block"
                  style={{ color: tokens.semanticOkText }}
                >
                  LIQUIDACIÓN NETA A PAGAR
                </span>
                <span
                  className="text-xl font-black font-mono"
                  style={{ color: tokens.semanticOkText }}
                >
                  ${calcResult.netPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
                  MXN
                </span>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
