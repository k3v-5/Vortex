import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CalculateEmployeeSeveranceRequest,
  EmployeeTerminationCauseDto,
} from '../../types/modular-engine';
import { severanceTypeOptions } from './types';

interface CalculateSettlementModalProps {
  isOpen: boolean;
  onClose: () => void;
  calcForm: CalculateEmployeeSeveranceRequest;
  setCalcForm: React.Dispatch<React.SetStateAction<CalculateEmployeeSeveranceRequest>>;
  causes: EmployeeTerminationCauseDto[];
  onSubmit: (e: React.FormEvent) => void;
  tokens: any;
}

export const CalculateSettlementModal: React.FC<CalculateSettlementModalProps> = ({
  isOpen,
  onClose,
  calcForm,
  setCalcForm,
  causes,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Calcular Finiquito o Liquidación Laboral</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Código Empleado</label>
            <VortexInput
              required
              value={calcForm.employeeCode}
              onChange={(val) => setCalcForm({ ...calcForm, employeeCode: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Nombre Completo')}</label>
            <VortexInput
              required
              value={calcForm.employeeFullName}
              onChange={(val) => setCalcForm({ ...calcForm, employeeFullName: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Departamento')}</label>
            <VortexInput
              required
              value={calcForm.departmentName}
              onChange={(val) => setCalcForm({ ...calcForm, departmentName: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>{t('Puesto')}</label>
            <VortexInput
              required
              value={calcForm.positionTitle}
              onChange={(val) => setCalcForm({ ...calcForm, positionTitle: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Fecha Ingreso</label>
            <VortexInput
              type="date"
              required
              value={calcForm.hireDate}
              onChange={(val) => setCalcForm({ ...calcForm, hireDate: String(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Fecha Separación / Baja</label>
            <VortexInput
              type="date"
              required
              value={calcForm.terminationDate}
              onChange={(val) => setCalcForm({ ...calcForm, terminationDate: String(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Salario Diario Cuota Fija ($)</label>
            <VortexInput
              type="number"
              step={0.01}
              required
              value={calcForm.dailySalary}
              onChange={(val) => setCalcForm({ ...calcForm, dailySalary: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Salario Diario Integrado (SDI $)</label>
            <VortexInput
              type="number"
              step={0.01}
              required
              value={calcForm.integratedDailySalary}
              onChange={(val) => setCalcForm({ ...calcForm, integratedDailySalary: Number(val) })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Causa de Baja</label>
            <VortexSelect
              value={calcForm.terminationCauseId}
              options={causes.map((c) => ({ value: c.id, label: `${c.code} - ${c.description}` }))}
              onChange={(val) => {
                const cid = Number(val);
                const cause = causes.find((c) => c.id === cid);
                setCalcForm({
                  ...calcForm,
                  terminationCauseId: cid,
                  isFullSeveranceIndemnity: cause ? cause.requiresSeveranceIndemnity : false,
                });
              }}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Tipo de Liquidación</label>
            <VortexSelect
              value={calcForm.isFullSeveranceIndemnity ? 'INDEMNIZATORIO' : 'ORDINARIO'}
              options={severanceTypeOptions}
              onChange={(val) => setCalcForm({ ...calcForm, isFullSeveranceIndemnity: val === 'INDEMNIZATORIO' })}
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Días Trabajados Periodo</label>
            <VortexInput
              type="number"
              value={calcForm.workedDaysInPeriod}
              onChange={(val) => setCalcForm({ ...calcForm, workedDaysInPeriod: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Deducción Préstamos ($)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={calcForm.scheduledLoansDeduction}
              onChange={(val) => setCalcForm({ ...calcForm, scheduledLoansDeduction: Number(val) })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Otras Deducciones ($)</label>
            <VortexInput
              type="number"
              step={0.01}
              value={calcForm.otherDeductionsAmount}
              onChange={(val) => setCalcForm({ ...calcForm, otherDeductionsAmount: Number(val) })}
            />
          </div>
        </div>

        <div className="p-3 rounded-xl border" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Folio Ratificación CFCRL (Convenio Laboral)</label>
          <VortexInput
            placeholder={t('Ej. CFCRL-NL-2026-EXP-1102')}
            value={calcForm.laborConciliationRatificationFolio || ''}
            onChange={(val) => setCalcForm({ ...calcForm, laborConciliationRatificationFolio: String(val) })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            type="button"
            variant="ghost"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Calcular y Registrar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
