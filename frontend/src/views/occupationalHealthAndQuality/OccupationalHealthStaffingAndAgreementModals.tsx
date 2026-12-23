import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexModal,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateStaffingRequisitionPayload,
  AssignWorkerToAreaPayload,
  RegisterIncidentAgreementPayload,
} from '../../types/modular-engine';

interface OccupationalHealthStaffingAndAgreementModalsProps {
  showNewRequisitionModal: boolean;
  setShowNewRequisitionModal: (val: boolean) => void;
  requisitionForm: CreateStaffingRequisitionPayload;
  setRequisitionForm: React.Dispatch<React.SetStateAction<CreateStaffingRequisitionPayload>>;
  handleCreateRequisition: (e: React.FormEvent) => void;
  showNewAssignmentModal: boolean;
  setShowNewAssignmentModal: (val: boolean) => void;
  assignmentForm: AssignWorkerToAreaPayload;
  setAssignmentForm: React.Dispatch<React.SetStateAction<AssignWorkerToAreaPayload>>;
  handleAssignWorker: (e: React.FormEvent) => void;
  showNewAgreementModal: boolean;
  setShowNewAgreementModal: (val: boolean) => void;
  agreementForm: RegisterIncidentAgreementPayload;
  setAgreementForm: React.Dispatch<React.SetStateAction<RegisterIncidentAgreementPayload>>;
  handleRegisterAgreement: (e: React.FormEvent) => void;
}

export const OccupationalHealthStaffingAndAgreementModals: React.FC<
  OccupationalHealthStaffingAndAgreementModalsProps
> = ({
  showNewRequisitionModal,
  setShowNewRequisitionModal,
  requisitionForm,
  setRequisitionForm,
  handleCreateRequisition,
  showNewAssignmentModal,
  setShowNewAssignmentModal,
  assignmentForm,
  setAssignmentForm,
  handleAssignWorker,
  showNewAgreementModal,
  setShowNewAgreementModal,
  agreementForm,
  setAgreementForm,
  handleRegisterAgreement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showNewRequisitionModal}
        onClose={() => setShowNewRequisitionModal(false)}
        title={t('Crear Requisición de Personal')}
      >
        <form onSubmit={handleCreateRequisition} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Título de la Posición"
              required
              value={requisitionForm.jobPositionTitle}
              onChange={(val) => setRequisitionForm({ ...requisitionForm, jobPositionTitle: val })}
              placeholder={t('Ej. Operador Foráneo Full')}
            />
            <VortexInput
              label="Departamento Solicitante"
              required
              value={requisitionForm.requestingDepartment}
              onChange={(val) => setRequisitionForm({ ...requisitionForm, requestingDepartment: val })}
            />
            <VortexInput
              label="Número de Plazas Vacantes"
              type="number"
              required
              min={1}
              value={requisitionForm.vacanciesCount}
              onChange={(val) => setRequisitionForm({ ...requisitionForm, vacanciesCount: Number(val) })}
            />
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Rango Salarial Propuesto</label>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  type="number"
                  value={requisitionForm.proposedSalaryRangeMin}
                  onChange={(val) => setRequisitionForm({ ...requisitionForm, proposedSalaryRangeMin: Number(val) })}
                  placeholder={t('Mín')}
                />
                <VortexInput
                  type="number"
                  value={requisitionForm.proposedSalaryRangeMax}
                  onChange={(val) => setRequisitionForm({ ...requisitionForm, proposedSalaryRangeMax: Number(val) })}
                  placeholder={t('Máx')}
                />
              </div>
            </div>
          </div>
          <VortexTextarea
            label="Justificación de la Vacante"
            required
            rows={2}
            value={requisitionForm.justificationReason}
            onChange={(val) => setRequisitionForm({ ...requisitionForm, justificationReason: val })}
            placeholder={t('Incremento en el volumen de viajes en corredor norte.')}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewRequisitionModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Requisición')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showNewAssignmentModal}
        onClose={() => setShowNewAssignmentModal(false)}
        title={t('Asignación Especializada de Colaborador a Área')}
      >
        <form onSubmit={handleAssignWorker} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Nombre del Colaborador"
              required
              value={assignmentForm.workerFullName}
              onChange={(val) => setAssignmentForm({ ...assignmentForm, workerFullName: val })}
              placeholder="Ej. Rogelio Morales"
            />
            <VortexSelect
              label="Área Operativa de Asignación"
              value={assignmentForm.assignmentAreaType}
              onChange={(val) => setAssignmentForm({ ...assignmentForm, assignmentAreaType: val })}
              options={[
                { value: 'Almacén de Refacciones', label: 'Almacén de Refacciones' },
                { value: 'Almacenes Cíclicos', label: 'Almacenes Cíclicos' },
                { value: 'Recibo y Amarradores', label: 'Recibo y Amarradores' },
                { value: 'Taller de Mantenimiento', label: 'Taller de Mantenimiento' },
                { value: 'Recepción de Unidades', label: 'Recepción de Unidades' },
                { value: 'Patio y Maniobras', label: 'Patio y Maniobras' },
              ]}
            />
            <VortexInput
              label="Ubicación Específica / Bahía"
              required
              value={assignmentForm.assignmentSpecificLocation}
              onChange={(val) => setAssignmentForm({ ...assignmentForm, assignmentSpecificLocation: val })}
              placeholder={t('Ej. Nave 3 - Andén 12')}
            />
            <VortexInput
              label="Supervisor Inmediato"
              required
              value={assignmentForm.supervisorWorkerName}
              onChange={(val) => setAssignmentForm({ ...assignmentForm, supervisorWorkerName: val })}
            />
          </div>
          <VortexTextarea
            label="Observaciones de Asignación"
            rows={2}
            value={assignmentForm.remarks}
            onChange={(val) => setAssignmentForm({ ...assignmentForm, remarks: val })}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewAssignmentModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Completar Asignación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showNewAgreementModal}
        onClose={() => setShowNewAgreementModal(false)}
        title={t('Formalización de Acta Administrativa y Acuerdo Conciliatorio')}
      >
        <form onSubmit={handleRegisterAgreement} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Colaborador Involucrado"
              required
              value={agreementForm.workerFullName}
              onChange={(val) => setAgreementForm({ ...agreementForm, workerFullName: val })}
              placeholder={t('Ej. Carlos Mendoza Ramos')}
            />
            <VortexInput
              label="Categoría del Evento"
              required
              value={agreementForm.incidentCategory}
              onChange={(val) => setAgreementForm({ ...agreementForm, incidentCategory: val })}
              placeholder={t('Ej. Daño menor en maniobra de patio')}
            />
            <VortexInput
              label="Representante de Capital Humano"
              required
              value={agreementForm.humanResourcesRepresentative}
              onChange={(val) => setAgreementForm({ ...agreementForm, humanResourcesRepresentative: val })}
            />
            <VortexInput
              label="Representante Sindical"
              required
              value={agreementForm.unionRepresentative}
              onChange={(val) => setAgreementForm({ ...agreementForm, unionRepresentative: val })}
            />
          </div>
          <VortexTextarea
            label="Descripción de los Hechos"
            required
            rows={2}
            value={agreementForm.descriptionOfFacts}
            onChange={(val) => setAgreementForm({ ...agreementForm, descriptionOfFacts: val })}
          />
          <VortexTextarea
            label="Términos y Compromisos del Acuerdo"
            required
            rows={2}
            value={agreementForm.settlementTerms}
            onChange={(val) => setAgreementForm({ ...agreementForm, settlementTerms: val })}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewAgreementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Formalizar y Firmar Acta
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
