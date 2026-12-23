import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox
} from '../../components/vortex';
import { OvertimeFormState, HomeOfficeFormState } from './types';

interface OvertimeAndHomeOfficeModalsProps {
  showOvertimeModal: boolean;
  onCloseOvertime: () => void;
  overtimeForm: OvertimeFormState;
  setOvertimeForm: React.Dispatch<React.SetStateAction<OvertimeFormState>>;
  onSubmitOvertime: (e: React.FormEvent) => Promise<void>;

  showHomeOfficeModal: boolean;
  onCloseHomeOffice: () => void;
  homeOfficeForm: HomeOfficeFormState;
  setHomeOfficeForm: React.Dispatch<React.SetStateAction<HomeOfficeFormState>>;
  onSubmitHomeOffice: (e: React.FormEvent) => Promise<void>;
}

export const OvertimeAndHomeOfficeModals: React.FC<OvertimeAndHomeOfficeModalsProps> = ({
  showOvertimeModal,
  onCloseOvertime,
  overtimeForm,
  setOvertimeForm,
  onSubmitOvertime,
  showHomeOfficeModal,
  onCloseHomeOffice,
  homeOfficeForm,
  setHomeOfficeForm,
  onSubmitHomeOffice
}) => (
  <>
    <VortexModal isOpen={showOvertimeModal} onClose={onCloseOvertime} title="Registrar Horas Extras">
      <form onSubmit={onSubmitOvertime} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Colaborador"
            value={overtimeForm.employeeFullName}
            onChange={(val) => setOvertimeForm({ ...overtimeForm, employeeFullName: val })}
            required
          />
          <VortexInput
            label="No. Empleado"
            value={overtimeForm.employeeNumber}
            onChange={(val) => setOvertimeForm({ ...overtimeForm, employeeNumber: val })}
            required
          />
        </div>
        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Fecha Turno"
            type="date"
            value={overtimeForm.shiftDate}
            onChange={(val) => setOvertimeForm({ ...overtimeForm, shiftDate: val })}
            required
          />
          <VortexInput
            label="Horas Solicitadas"
            type="number"
            step="0.5"
            min={0.5}
            max={12}
            value={overtimeForm.hoursRequested}
            onChange={(val) => setOvertimeForm({ ...overtimeForm, hoursRequested: Number(val) })}
            required
          />
          <VortexSelect
            label="Tipo de Hora"
            value={overtimeForm.overtimeType}
            onChange={(val) => setOvertimeForm({ ...overtimeForm, overtimeType: val })}
            options={[
              { value: 'DOUBLE', label: 'Doble (200%)' },
              { value: 'TRIPLE', label: 'Triple (300%)' }
            ]}
          />
        </div>
        <VortexTextarea
          label="Motivo Operativo"
          rows={3}
          value={overtimeForm.reason}
          onChange={(val) => setOvertimeForm({ ...overtimeForm, reason: val })}
          placeholder="Describa la causa operativa del turno extraordinario"
          required
        />
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onCloseOvertime}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Enviar Solicitud</VortexButton>
        </div>
      </form>
    </VortexModal>

    <VortexModal isOpen={showHomeOfficeModal} onClose={onCloseHomeOffice} title="Solicitar Teletrabajo / Home Office">
      <form onSubmit={onSubmitHomeOffice} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Colaborador"
            value={homeOfficeForm.employeeFullName}
            onChange={(val) => setHomeOfficeForm({ ...homeOfficeForm, employeeFullName: val })}
            required
          />
          <VortexInput
            label="Fecha"
            type="date"
            value={homeOfficeForm.workDate}
            onChange={(val) => setHomeOfficeForm({ ...homeOfficeForm, workDate: val })}
            required
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="IP / Conexión VPN"
            value={homeOfficeForm.ipAddress}
            onChange={(val) => setHomeOfficeForm({ ...homeOfficeForm, ipAddress: val })}
            placeholder="192.168.x.x o IP fija"
            required
          />
          <div className="flex items-center pt-6">
            <VortexCheckbox
              checked={homeOfficeForm.hasSignedAgreement}
              onChange={(checked) => setHomeOfficeForm({ ...homeOfficeForm, hasSignedAgreement: checked })}
              label="Convenio Teletrabajo Firmado"
            />
          </div>
        </div>
        <VortexTextarea
          label="Motivo y Entregables"
          rows={3}
          value={homeOfficeForm.reason}
          onChange={(val) => setHomeOfficeForm({ ...homeOfficeForm, reason: val })}
          placeholder="Actividades y entregables a realizar en la jornada"
          required
        />
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onCloseHomeOffice}>Cancelar</VortexButton>
          <VortexButton variant="primary" type="submit">Registrar Teletrabajo</VortexButton>
        </div>
      </form>
    </VortexModal>
  </>
);
