import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  CreateOperatorSchoolPeriodRequest,
  CalculateCadetPayrollRequest,
  CreateCargoLashingPeriodRequest,
  CalculateCargoLashingPayrollRequest,
} from '../../types/modular-engine';

interface CadetPeriodModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOperatorSchoolPeriodRequest;
  setForm: (val: CreateOperatorSchoolPeriodRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const CadetPeriodModal: React.FC<CadetPeriodModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Nuevo Periodo de Escuelita</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Año Fiscal:"
            type="number"
            value={form.fiscalYear}
            onChange={(val) => setForm({ ...form, fiscalYear: parseInt(val) || 2026 })}
            required
          />
          <VortexInput
            label="No. Periodo Semanal:"
            type="number"
            value={form.periodNumber}
            onChange={(val) => setForm({ ...form, periodNumber: parseInt(val) || 1 })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Descriptivo:"
          value={form.periodName}
          onChange={(val) => setForm({ ...form, periodName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Fecha Inicio:"
            type="date"
            value={form.startDate}
            onChange={(val) => setForm({ ...form, startDate: val })}
            required
          />
          <VortexInput
            label="Fecha Fin:"
            type="date"
            value={form.endDate}
            onChange={(val) => setForm({ ...form, endDate: val })}
            required
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Crear Periodo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface CadetCalcModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CalculateCadetPayrollRequest;
  setForm: (val: CalculateCadetPayrollRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const CadetCalcModal: React.FC<CadetCalcModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Asistencia & Simulador Cadete</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Empleado Cadete:"
            value={form.operatorEmployeeNumber}
            onChange={(val) => setForm({ ...form, operatorEmployeeNumber: val })}
            required
          />
          <VortexInput
            label="ID Operador:"
            type="number"
            value={form.operatorId}
            onChange={(val) => setForm({ ...form, operatorId: parseInt(val) || 0 })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Completo Alumno:"
          value={form.operatorName}
          onChange={(val) => setForm({ ...form, operatorName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Días Asistidos (máx 6):"
            type="number"
            step="0.5"
            value={form.daysAttended}
            onChange={(val) => setForm({ ...form, daysAttended: parseFloat(val) || 0 })}
            required
          />
          <VortexInput
            label="Evaluación Simulador (0-100):"
            type="number"
            value={form.simulatorEvaluationScore}
            onChange={(val) => setForm({ ...form, simulatorEvaluationScore: parseFloat(val) || 0 })}
            required
          />
        </div>
        <VortexInput
          label="CLABE Dispersión Bancaria:"
          value={form.bankClabe ?? ''}
          onChange={(val) => setForm({ ...form, bankClabe: val })}
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Calcular Beca
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface LashingPeriodModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateCargoLashingPeriodRequest;
  setForm: (val: CreateCargoLashingPeriodRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const LashingPeriodModal: React.FC<LashingPeriodModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Nuevo Periodo de Amarradores</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Año Fiscal:"
            type="number"
            value={form.fiscalYear}
            onChange={(val) => setForm({ ...form, fiscalYear: parseInt(val) || 2026 })}
            required
          />
          <VortexInput
            label="No. Periodo Semanal:"
            type="number"
            value={form.periodNumber}
            onChange={(val) => setForm({ ...form, periodNumber: parseInt(val) || 1 })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Periodo:"
          value={form.periodName}
          onChange={(val) => setForm({ ...form, periodName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Fecha Inicio:"
            type="date"
            value={form.startDate}
            onChange={(val) => setForm({ ...form, startDate: val })}
            required
          />
          <VortexInput
            label="Fecha Fin:"
            type="date"
            value={form.endDate}
            onChange={(val) => setForm({ ...form, endDate: val })}
            required
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Crear Periodo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface LashingCalcModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CalculateCargoLashingPayrollRequest;
  setForm: (val: CalculateCargoLashingPayrollRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const LashingCalcModal: React.FC<LashingCalcModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Turnos de Trincado Amarrador</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Amarrador:"
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
            required
          />
          <VortexInput
            label="ID Operario:"
            type="number"
            value={form.workerId}
            onChange={(val) => setForm({ ...form, workerId: parseInt(val) || 0 })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Completo:"
          value={form.workerName}
          onChange={(val) => setForm({ ...form, workerName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Turnos Diurnos:"
            type="number"
            value={form.dayShiftsCompleted}
            onChange={(val) => setForm({ ...form, dayShiftsCompleted: parseInt(val) || 0 })}
            required
          />
          <VortexInput
            label="Turnos Nocturnos:"
            type="number"
            value={form.nightShiftsCompleted}
            onChange={(val) => setForm({ ...form, nightShiftsCompleted: parseInt(val) || 0 })}
            required
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Turnos Festivos:"
            type="number"
            value={form.holidayShiftsCompleted}
            onChange={(val) => setForm({ ...form, holidayShiftsCompleted: parseInt(val) || 0 })}
          />
          <VortexInput
            label="Trincados HazMat Químicos:"
            type="number"
            value={form.hazmatLashingsCompleted}
            onChange={(val) => setForm({ ...form, hazmatLashingsCompleted: parseInt(val) || 0 })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Calcular Pago
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
