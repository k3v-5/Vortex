import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import type {
  EmployeeVacationBalanceResponseDto,
  CreateEmployeeVacationBalanceDto,
  SubmitVacationRequestDto,
  RegisterLaborIncidentDto
} from './humanResourcesTypes';

interface VacationModalsProps {
  showVacationModal: boolean;
  setShowVacationModal: (show: boolean) => void;
  vacationForm: CreateEmployeeVacationBalanceDto;
  setVacationForm: React.Dispatch<React.SetStateAction<CreateEmployeeVacationBalanceDto>>;
  handleSaveVacationBalance: (e: React.FormEvent) => Promise<void>;

  showRequestModal: boolean;
  setShowRequestModal: (show: boolean) => void;
  requestForm: SubmitVacationRequestDto;
  setRequestForm: React.Dispatch<React.SetStateAction<SubmitVacationRequestDto>>;
  handleSubmitVacationRequest: (e: React.FormEvent) => Promise<void>;
  vacationBalances: EmployeeVacationBalanceResponseDto[];

  showIncidentModal: boolean;
  setShowIncidentModal: (show: boolean) => void;
  incidentForm: RegisterLaborIncidentDto;
  setIncidentForm: React.Dispatch<React.SetStateAction<RegisterLaborIncidentDto>>;
  handleRegisterIncident: (e: React.FormEvent) => Promise<void>;
}

export function HumanResourcesVacationModals({
  showVacationModal,
  setShowVacationModal,
  vacationForm,
  setVacationForm,
  handleSaveVacationBalance,
  showRequestModal,
  setShowRequestModal,
  requestForm,
  setRequestForm,
  handleSubmitVacationRequest,
  vacationBalances,
  showIncidentModal,
  setShowIncidentModal,
  incidentForm,
  setIncidentForm,
  handleRegisterIncident
}: VacationModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showVacationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowVacationModal(false)}
          title="Registrar Saldo Vacacional LFT"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleSaveVacationBalance} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('No. Empleado')}</label>
                <VortexInput
                  required
                  value={vacationForm.employeeNumber}
                  onChange={(val) => setVacationForm({ ...vacationForm, employeeNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Nombre Completo')}</label>
                <VortexInput
                  required
                  value={vacationForm.employeeFullName}
                  onChange={(val) => setVacationForm({ ...vacationForm, employeeFullName: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Puesto')}</label>
                <VortexInput
                  required
                  value={vacationForm.jobPosition}
                  onChange={(val) => setVacationForm({ ...vacationForm, jobPosition: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Departamento')}</label>
                <VortexInput
                  required
                  value={vacationForm.department}
                  onChange={(val) => setVacationForm({ ...vacationForm, department: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Fecha Ingreso</label>
                <VortexInput
                  type="date"
                  required
                  value={vacationForm.hireDateUtc ? vacationForm.hireDateUtc.split('T')[0] : ''}
                  onChange={(val) => setVacationForm({ ...vacationForm, hireDateUtc: new Date(val).toISOString() })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Salario Diario Base ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(vacationForm.dailyBaseSalary)}
                  onChange={(val) => setVacationForm({ ...vacationForm, dailyBaseSalary: Number(val) })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Notas / Observaciones')}</label>
              <VortexTextarea
                value={vacationForm.notes || ''}
                onChange={(val) => setVacationForm({ ...vacationForm, notes: val })}
                rows={2}
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowVacationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Calcular y Guardar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRequestModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRequestModal(false)}
          title="Programar Solicitud de Vacaciones"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleSubmitVacationRequest} className="space-y-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Colaborador Solicitante</label>
              <VortexSelect
                value={requestForm.vacationBalanceId}
                onChange={(val) => {
                  const bal = vacationBalances.find(b => b.id === Number(val));
                  if (bal) {
                    setRequestForm({
                      ...requestForm,
                      vacationBalanceId: bal.id,
                      employeeId: bal.employeeId,
                      employeeFullName: bal.employeeFullName
                    });
                  }
                }}
                options={vacationBalances.map(b => ({
                  value: b.id,
                  label: `${b.employeeFullName} (${b.employeeNumber}) - ${b.daysPendingEnjoyment} días disponibles`
                }))}
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Fecha de Inicio')}</label>
                <VortexInput
                  type="date"
                  required
                  value={requestForm.startDateUtc}
                  onChange={(val) => setRequestForm({ ...requestForm, startDateUtc: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Fecha de Fin</label>
                <VortexInput
                  type="date"
                  required
                  value={requestForm.endDateUtc}
                  onChange={(val) => setRequestForm({ ...requestForm, endDateUtc: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Fecha Regreso a Laborar</label>
                <VortexInput
                  type="date"
                  required
                  value={requestForm.returnToWorkDateUtc}
                  onChange={(val) => setRequestForm({ ...requestForm, returnToWorkDateUtc: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Días Solicitados</label>
                <VortexInput
                  type="number"
                  min="1"
                  required
                  value={String(requestForm.daysRequested)}
                  onChange={(val) => setRequestForm({ ...requestForm, daysRequested: Number(val) })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Operador / Empleado Sustituto
              </label>
              <VortexInput
                placeholder="Nombre de quien cubre ruta o turno..."
                value={requestForm.substituteEmployeeName || ''}
                onChange={(val) => setRequestForm({ ...requestForm, substituteEmployeeId: 109, substituteEmployeeName: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Notas / Justificación')}</label>
              <VortexTextarea
                value={requestForm.notes || ''}
                onChange={(val) => setRequestForm({ ...requestForm, notes: val })}
                rows={2}
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowRequestModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Enviar a Aprobación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowIncidentModal(false)}
          title="Registrar Incidencia Laboral"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterIncident} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Colaborador')}</label>
                <VortexInput
                  required
                  placeholder="Nombre completo"
                  value={incidentForm.employeeFullName}
                  onChange={(val) => setIncidentForm({ ...incidentForm, employeeFullName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Tipo de Incidencia')}</label>
                <VortexSelect
                  value={incidentForm.incidentType}
                  onChange={(val) => setIncidentForm({ ...incidentForm, incidentType: String(val) })}
                  options={[
                    { value: 'FaltaInjustificada', label: 'Falta Injustificada' },
                    { value: 'FaltaJustificada', label: 'Falta Justificada' },
                    { value: 'PermisoConGoce', label: 'Permiso con Goce' },
                    { value: 'PermisoSinGoce', label: 'Permiso sin Goce' },
                    { value: 'Retardo', label: 'Retardo' },
                    { value: 'SuspensionDisciplinaria', label: 'Suspensión Disciplinaria' },
                    { value: 'HorasExtras', label: 'Horas Extras' },
                  ]}
                />
              </div>
            </div>
            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Fecha')}</label>
                <VortexInput
                  type="date"
                  required
                  value={incidentForm.incidentDateUtc}
                  onChange={(val) => setIncidentForm({ ...incidentForm, incidentDateUtc: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Días')}</label>
                <VortexInput
                  type="number"
                  min="0"
                  value={String(incidentForm.totalDays)}
                  onChange={(val) => setIncidentForm({ ...incidentForm, totalDays: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Horas</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  min="0"
                  value={String(incidentForm.totalHours)}
                  onChange={(val) => setIncidentForm({ ...incidentForm, totalHours: Number(val) })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Motivo / Causa Oficial</label>
              <VortexTextarea
                required
                placeholder={t('Describa el motivo de la falta, retardo o permiso...')}
                value={incidentForm.reasonOrCause}
                onChange={(val) => setIncidentForm({ ...incidentForm, reasonOrCause: val })}
                rows={2}
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowIncidentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
