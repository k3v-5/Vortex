import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  CreateVacationNonTakenSettlementRequest,
  CreateEmployeeWorkIncidentRequest,
  WorkIncidentTypeDto,
} from './types';

interface EmployeeVacationSettlementAndIncidentModalsProps {
  showSettlementModal: boolean;
  setShowSettlementModal: (show: boolean) => void;
  settlementForm: CreateVacationNonTakenSettlementRequest;
  setSettlementForm: React.Dispatch<React.SetStateAction<CreateVacationNonTakenSettlementRequest>>;
  handleCreateSettlement: (e: React.FormEvent) => Promise<void>;
  showIncidentModal: boolean;
  setShowIncidentModal: (show: boolean) => void;
  incidentForm: CreateEmployeeWorkIncidentRequest;
  setIncidentForm: React.Dispatch<React.SetStateAction<CreateEmployeeWorkIncidentRequest>>;
  incidentTypes: WorkIncidentTypeDto[];
  handleCreateIncident: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const EmployeeVacationSettlementAndIncidentModals: React.FC<EmployeeVacationSettlementAndIncidentModalsProps> = ({
  showSettlementModal,
  setShowSettlementModal,
  settlementForm,
  setSettlementForm,
  handleCreateSettlement,
  showIncidentModal,
  setShowIncidentModal,
  incidentForm,
  setIncidentForm,
  incidentTypes,
  handleCreateIncident,
  loading,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showSettlementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSettlementModal(false)}
          title={<>Compensación Económica de Vacaciones No Gozadas</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateSettlement} className="space-y-4">
            <VortexInput
              label={vt('Nombre Colaborador')}
              value={settlementForm.employeeFullName}
              onChange={(val) => setSettlementForm({ ...settlementForm, employeeFullName: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Días a Liquidar"
                type="number"
                value={settlementForm.daysSettledCount}
                onChange={(val) => setSettlementForm({ ...settlementForm, daysSettledCount: Number(val) })}
                required
              />
              <VortexInput
                label={vt('Salario Diario ($)')}
                type="number"
                step="0.01"
                value={settlementForm.dailySalaryRate}
                onChange={(val) => setSettlementForm({ ...settlementForm, dailySalaryRate: Number(val) })}
                required
              />
            </div>

            <VortexInput
              label="Causa / Fundamento LFT"
              value={settlementForm.reason}
              onChange={(val) => setSettlementForm({ ...settlementForm, reason: val })}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowSettlementModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
                loading={loading}
              >
                Registrar Finiquito
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowIncidentModal(false)}
          title={<>Registrar Incidencia de Asistencia</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateIncident} className="space-y-4">
            <VortexInput
              label={vt('Colaborador')}
              value={incidentForm.employeeFullName}
              onChange={(val) => setIncidentForm({ ...incidentForm, employeeFullName: val })}
              required
            />

            <VortexSelect
              label={vt('Tipo de Incidencia')}
              value={incidentForm.incidentTypeId.toString()}
              onChange={(val) => setIncidentForm({ ...incidentForm, incidentTypeId: Number(val) })}
              options={incidentTypes.map((t) => ({
                value: t.id.toString(),
                label: `${t.name} (${t.code})`,
              }))}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={vt('Fecha')}
                type="date"
                value={incidentForm.incidentDate}
                onChange={(val) => setIncidentForm({ ...incidentForm, incidentDate: val })}
                required
              />
              <VortexInput
                label="Días Ausencia"
                type="number"
                value={incidentForm.daysCount}
                onChange={(val) => setIncidentForm({ ...incidentForm, daysCount: Number(val) })}
                required
              />
            </div>

            <VortexTextarea
              label={vt('Justificación')}
              value={incidentForm.supervisorNotes || ''}
              onChange={(val) => setIncidentForm({ ...incidentForm, supervisorNotes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowIncidentModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="submit"
                loading={loading}
              >
                
                {vt('Registrar Incidencia')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
