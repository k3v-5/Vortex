import React from 'react';
import { Calculator, Scale } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeSeveranceSettlementDto,
  CalculateSeveranceSettlementDto,
} from '../../types/modular-engine';
import {
  simulationPerceptionColumns,
  formatCurrency,
} from './employeeSeveranceColumns';

interface EmployeeSeveranceCalculatorTabProps {
  loading: boolean;
  calcForm: CalculateSeveranceSettlementDto;
  setCalcForm: React.Dispatch<React.SetStateAction<CalculateSeveranceSettlementDto>>;
  simulationResult: EmployeeSeveranceSettlementDto | null;
  onSimulateCalculation: () => void;
  onSaveCalculation: () => void;
}

export const EmployeeSeveranceCalculatorTab: React.FC<EmployeeSeveranceCalculatorTabProps> = ({
  loading,
  calcForm,
  setCalcForm,
  simulationResult,
  onSimulateCalculation,
  onSaveCalculation,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
      <div className="lg:col-span-5 bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] border-b border-[var(--vtx-borderDefault)] pb-3 flex items-center gap-2">
          <Calculator className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
          <span>Parámetros de Liquidación Laboral</span>
        </h2>

        <div className="space-y-3 text-sm">
          <VortexInput
            label="Nombre Completo del Colaborador"
            type="text"
            value={calcForm.employeeFullName}
            onChange={(val) => setCalcForm({ ...calcForm, employeeFullName: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('No. Empleado')}
              type="text"
              value={calcForm.employeeNumber}
              onChange={(val) => setCalcForm({ ...calcForm, employeeNumber: val })}
            />
            <VortexInput
              label={t('Departamento')}
              type="text"
              value={calcForm.department}
              onChange={(val) => setCalcForm({ ...calcForm, department: val })}
            />
          </div>

          <VortexInput
            label="Puesto de Trabajo"
            type="text"
            value={calcForm.jobPosition}
            onChange={(val) => setCalcForm({ ...calcForm, jobPosition: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Fecha de Ingreso"
              type="date"
              value={calcForm.hireDateUtc ? calcForm.hireDateUtc.split('T')[0] : ''}
              onChange={(val) => setCalcForm({ ...calcForm, hireDateUtc: val + 'T00:00:00Z' })}
            />
            <VortexInput
              label="Fecha de Baja / Término"
              type="date"
              value={calcForm.terminationDateUtc ? calcForm.terminationDateUtc.split('T')[0] : ''}
              onChange={(val) => setCalcForm({ ...calcForm, terminationDateUtc: val + 'T00:00:00Z' })}
            />
          </div>

          <VortexSelect
            label="Causa de Terminación Laboral"
            value={calcForm.terminationType}
            onChange={(val) => setCalcForm({ ...calcForm, terminationType: Number(val) })}
            options={[
              { value: 1, label: 'Renuncia Voluntaria (LFT Art. 46)' },
              { value: 2, label: 'Separación Justificada Patronal (LFT Art. 47)' },
              { value: 3, label: 'Despido Injustificado / Rescisión (LFT Art. 48-50)' },
              { value: 4, label: 'Mutuo Consentimiento / Amistoso (LFT Art. 53 Fracc. I)' },
              { value: 5, label: 'Incapacidad Permanente (LFT Art. 54)' },
              { value: 6, label: 'Jubilación o Retiro' },
            ]}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Salario Diario Base ($)"
              type="number"
              value={calcForm.dailyBaseSalary}
              onChange={(val) => setCalcForm({ ...calcForm, dailyBaseSalary: Number(val) })}
            />
            <VortexInput
              label="Salario Diario Integrado SDI ($)"
              type="number"
              value={calcForm.integratedDailySalarySdi}
              onChange={(val) => setCalcForm({ ...calcForm, integratedDailySalarySdi: Number(val) })}
            />
          </div>

          <VortexInput
            label="Sueldos Pendientes de Pago ($)"
            type="number"
            placeholder={t('Días trabajados no cobrados')}
            value={calcForm.workedDaysPendingAmount}
            onChange={(val) => setCalcForm({ ...calcForm, workedDaysPendingAmount: Number(val) })}
          />

          <VortexTextarea
            label="Observaciones / Notas"
            rows={2}
            value={calcForm.notes}
            onChange={(val) => setCalcForm({ ...calcForm, notes: val })}
          />

          <div className="flex gap-3 pt-2">
            <VortexButton
              variant="secondary"
              onClick={onSimulateCalculation}
              loading={loading} disabled={loading}
            >
              Simular Cálculo
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={onSaveCalculation}
              loading={loading} disabled={loading}
            >
              Generar Finiquito
            </VortexButton>
          </div>
        </div>
      </div>

      <div className="lg:col-span-7 bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] border-b border-[var(--vtx-borderDefault)] pb-3 flex items-center justify-between">
          <span className="flex items-center gap-2">
            <Scale className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            <span>Dictamen Preliminar LFT & Desglose Fiscal</span>
          </span>
          {simulationResult && (
            <span className="text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2.5 py-1 rounded-full font-semibold border border-[var(--vtx-semanticCryoBorder)]">
              Simulación Activa
            </span>
          )}
        </h2>

        {!simulationResult ? (
          <div className="py-16 text-center text-[var(--vtx-textMuted)] space-y-2">
            <Calculator className="w-12 h-12 mx-auto text-[var(--vtx-textSecondary)] stroke-1" />
            <p className="text-sm font-medium">
              Complete los parámetros a la izquierda y presione "Simular Cálculo" para visualizar las partes proporcionales e indemnizaciones.
            </p>
          </div>
        ) : (
          <div className="space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-3.5 rounded-xl grid grid-cols-3 gap-3 text-xs">
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Antigüedad Computada</span>
                <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">
                  {simulationResult.seniorityYears} años, {simulationResult.seniorityDaysInLastYear} días
                </span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Salario SDI Indemnizatorio</span>
                <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">
                  {formatCurrency(simulationResult.integratedDailySalarySdi)}
                </span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Tipo Separación</span>
                <span className="font-bold text-[var(--vtx-semanticCritText)] text-sm">
                  {simulationResult.terminationType}
                </span>
              </div>
            </div>

            <div>
              <h3 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2">
                Desglose de Percepciones & Liquidación
              </h3>
              <VortexDataTable
                data={simulationResult.perceptions}
                columns={simulationPerceptionColumns}
              />
            </div>

            <div className="bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] p-4 rounded-xl space-y-2">
              <div className="flex justify-between text-xs text-[var(--vtx-textSecondary)]">
                <span>Total Percepciones Brutas:</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(simulationResult.grossSeveranceAmount)}</span>
              </div>
              <div className="flex justify-between text-xs text-[var(--vtx-semanticOkText)]">
                <span>(-) Total Exenciones Fiscales (LISR Art. 93):</span>
                <span>-{formatCurrency(simulationResult.exemptSeveranceAmount)}</span>
              </div>
              <div className="flex justify-between text-xs text-[var(--vtx-semanticWarnText)]">
                <span>Base Gravable ISR:</span>
                <span>{formatCurrency(simulationResult.taxableSeveranceAmount)}</span>
              </div>
              <div className="flex justify-between text-xs text-[var(--vtx-semanticCritText)]">
                <span>(-) Retención Fiscal Estimada (LISR Art. 96):</span>
                <span>-{formatCurrency(simulationResult.isrWithholdingAmount)}</span>
              </div>
              <div className="border-t border-[var(--vtx-borderStrong)] pt-2 flex justify-between items-center">
                <span className="text-sm font-semibold">Neto a Dispersar al Colaborador:</span>
                <span className="text-xl font-bold text-[var(--vtx-semanticOkText)]">
                  {formatCurrency(simulationResult.netSeveranceAmountToPay)}
                </span>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
