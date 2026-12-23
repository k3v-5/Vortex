import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea
} from '../../components/vortex';
import { TimeOffFormState, PunchFormState } from './types';

interface TimeOffAndPunchModalsProps {
  showTimeOffModal: boolean;
  onCloseTimeOff: () => void;
  timeOffForm: TimeOffFormState;
  setTimeOffForm: React.Dispatch<React.SetStateAction<TimeOffFormState>>;
  onSubmitTimeOff: (e: React.FormEvent) => Promise<void>;

  showPunchModal: boolean;
  onClosePunch: () => void;
  punchForm: PunchFormState;
  setPunchForm: React.Dispatch<React.SetStateAction<PunchFormState>>;
  onSubmitPunch: (e: React.FormEvent) => Promise<void>;
}

export const TimeOffAndPunchModals: React.FC<TimeOffAndPunchModalsProps> = ({
  showTimeOffModal,
  onCloseTimeOff,
  timeOffForm,
  setTimeOffForm,
  onSubmitTimeOff,
  showPunchModal,
  onClosePunch,
  punchForm,
  setPunchForm,
  onSubmitPunch
}) => (
  <>
    <VortexModal isOpen={showTimeOffModal} onClose={onCloseTimeOff} title="Solicitar Permiso / Time OFF">
      <form onSubmit={onSubmitTimeOff} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Colaborador"
            value={timeOffForm.employeeFullName}
            onChange={(val) => setTimeOffForm({ ...timeOffForm, employeeFullName: val })}
            required
          />
          <VortexSelect
            label="Tipo de Permiso"
            value={timeOffForm.leaveType}
            onChange={(val) => setTimeOffForm({ ...timeOffForm, leaveType: val })}
            options={[
              { value: 'VACATION', label: 'Vacaciones Anuales' },
              { value: 'MEDICAL', label: 'Incapacidad Médica / IMSS' },
              { value: 'PERSONAL_WITH_PAY', label: 'Permiso con Goce de Sueldo' },
              { value: 'PERSONAL_WITHOUT_PAY', label: 'Permiso sin Goce de Sueldo' },
              { value: 'MATERNITY_PATERNITY', label: 'Paternidad / Maternidad' },
              { value: 'COMPASSIONATE', label: 'Duelo / Causa Grave' }
            ]}
          />
        </div>
        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Fecha Inicio"
            type="date"
            value={timeOffForm.startDate}
            onChange={(val) => setTimeOffForm({ ...timeOffForm, startDate: val })}
            required
          />
          <VortexInput
            label="Fecha Fin"
            type="date"
            value={timeOffForm.endDate}
            onChange={(val) => setTimeOffForm({ ...timeOffForm, endDate: val })}
            required
          />
          <VortexInput
            label="Total Días"
            type="number"
            min={1}
            value={timeOffForm.totalDays}
            onChange={(val) => setTimeOffForm({ ...timeOffForm, totalDays: Number(val) })}
            required
          />
        </div>
        <VortexTextarea
          label="Justificación"
          rows={3}
          value={timeOffForm.reason}
          onChange={(val) => setTimeOffForm({ ...timeOffForm, reason: val })}
          placeholder="Motivo detallado de la ausencia justificada"
          required
        />
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onCloseTimeOff}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Enviar Solicitud</VortexButton>
        </div>
      </form>
    </VortexModal>

    <VortexModal isOpen={showPunchModal} onClose={onClosePunch} title="Registrar Checada en Reloj">
      <form onSubmit={onSubmitPunch} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="ID Dispositivo"
            value={punchForm.deviceId}
            onChange={(val) => setPunchForm({ ...punchForm, deviceId: val })}
            required
          />
          <VortexInput
            label="Nombre Reloj"
            value={punchForm.deviceName}
            onChange={(val) => setPunchForm({ ...punchForm, deviceName: val })}
            required
          />
        </div>
        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Colaborador"
            value={punchForm.employeeFullName}
            onChange={(val) => setPunchForm({ ...punchForm, employeeFullName: val })}
            required
          />
          <VortexSelect
            label="Tipo Checada"
            value={punchForm.checkType}
            onChange={(val) => setPunchForm({ ...punchForm, checkType: val })}
            options={[
              { value: 'IN', label: 'Entrada (IN)' },
              { value: 'OUT', label: 'Salida (OUT)' },
              { value: 'LUNCH_OUT', label: 'Salida Comedor (LUNCH_OUT)' },
              { value: 'LUNCH_IN', label: 'Entrada Comedor (LUNCH_IN)' }
            ]}
          />
          <VortexSelect
            label="Método"
            value={punchForm.verificationMethod}
            onChange={(val) => setPunchForm({ ...punchForm, verificationMethod: val })}
            options={[
              { value: 'FINGERPRINT', label: 'Huella Digital' },
              { value: 'FACIAL', label: 'Reconocimiento Facial' },
              { value: 'RFID', label: 'Tarjeta RFID' },
              { value: 'MANUAL', label: 'Manual (Excepción)' }
            ]}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClosePunch}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Confirmar Checada</VortexButton>
        </div>
      </form>
    </VortexModal>
  </>
);
