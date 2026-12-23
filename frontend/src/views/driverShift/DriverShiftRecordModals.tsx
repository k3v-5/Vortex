import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { DriverShiftState } from './useDriverShiftState';

interface DriverShiftRecordModalsProps {
  state: DriverShiftState;
  onRegisterDaily: (e: React.FormEvent) => void;
  onEvaluateRest: (e: React.FormEvent) => void;
  onRegisterAbsence: (e: React.FormEvent) => void;
  onApproveAbsence: () => void;
}

export const DriverShiftRecordModals: React.FC<DriverShiftRecordModalsProps> = ({
  state,
  onRegisterDaily,
  onEvaluateRest,
  onRegisterAbsence,
  onApproveAbsence
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showDailyModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDailyModal(false)}
          title="Registrar Disponibilidad Diaria de Operador"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onRegisterDaily} className="space-y-4">
            <VortexInput
              label={t('Operador')}
              required
              value={state.dailyForm.driverName}
              onChange={val => state.setDailyForm(prev => ({ ...prev, driverName: val }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Nómina"
                required
                value={state.dailyForm.driverEmployeeNumber}
                onChange={val => state.setDailyForm(prev => ({ ...prev, driverEmployeeNumber: val }))}
              />
              <VortexInput
                label={t('Fecha')}
                type="date"
                required
                value={state.dailyForm.availabilityDateUtc}
                onChange={val => state.setDailyForm(prev => ({ ...prev, availabilityDateUtc: val }))}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="No. Ec. Tracto"
                value={state.dailyForm.tractorEconomicNumber || ''}
                onChange={val => state.setDailyForm(prev => ({ ...prev, tractorEconomicNumber: val }))}
              />
              <VortexInput
                label="No. Ec. Remolque"
                value={state.dailyForm.trailerEconomicNumber || ''}
                onChange={val => state.setDailyForm(prev => ({ ...prev, trailerEconomicNumber: val }))}
              />
            </div>
            <div className="grid grid-cols-3 gap-3">
              <VortexSelect
                label={t('Estatus')}
                value={state.dailyForm.availabilityStatus}
                onChange={val => state.setDailyForm(prev => ({ ...prev, availabilityStatus: val }))}
                options={[
                  { value: 'DISPONIBLE', label: 'DISPONIBLE' },
                  { value: 'EN_TRANSITO', label: 'EN_TRANSITO' },
                  { value: 'DESCANSO_PROGRAMADO', label: 'DESCANSO_PROGRAMADO' },
                  { value: 'GUARDIA_POSTURERO', label: 'GUARDIA_POSTURERO' }
                ]}
              />
              <VortexInput
                label="Horas Cond."
                type="number"
                step="0.5"
                value={state.dailyForm.drivingHoursAccumulated}
                onChange={val => state.setDailyForm(prev => ({ ...prev, drivingHoursAccumulated: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label="Horas Desc."
                type="number"
                step="0.5"
                value={state.dailyForm.restHoursAccumulated}
                onChange={val => state.setDailyForm(prev => ({ ...prev, restHoursAccumulated: parseFloat(val) || 0 }))}
              />
            </div>
            <div className="flex gap-4">
              <VortexCheckbox
                label="Es Retén de Guardia (Posturero)"
                checked={state.dailyForm.isOnCallGuard}
                onChange={checked => state.setDailyForm(prev => ({ ...prev, isOnCallGuard: checked }))}
              />
              <VortexCheckbox
                label="Apto Team Driving"
                checked={state.dailyForm.isTeamDrivingEligible}
                onChange={checked => state.setDailyForm(prev => ({ ...prev, isTeamDrivingEligible: checked }))}
              />
            </div>
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowDailyModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Disponibilidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showRestModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowRestModal(false)}
          title={t('Auditoría de Descanso y No Fatiga')}
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[color:var(--vtx-semanticCryoText)] mb-4">
            Evaluación conforme a la política vigente de no fatiga y pausas obligatorias.
          </p>
          <form onSubmit={onEvaluateRest} className="space-y-4">
            <VortexInput
              label={t('Nombre Operador')}
              required
              value={state.restForm.driverName}
              onChange={val => state.setRestForm(prev => ({ ...prev, driverName: val }))}
            />
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Horas Conducción"
                type="number"
                step="0.5"
                required
                value={state.restForm.drivingHoursAccumulated}
                onChange={val => state.setRestForm(prev => ({ ...prev, drivingHoursAccumulated: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label="Horas Sin Pausa"
                type="number"
                step="0.5"
                required
                value={state.restForm.continuousDrivingHoursWithoutBreak}
                onChange={val => state.setRestForm(prev => ({ ...prev, continuousDrivingHoursWithoutBreak: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label="Duración Pausa (min)"
                type="number"
                required
                value={state.restForm.lastBreakDurationMinutes}
                onChange={val => state.setRestForm(prev => ({ ...prev, lastBreakDurationMinutes: parseInt(val) || 0 }))}
              />
            </div>
            <VortexInput
              label="Horas Consecutivas de Descanso Previo"
              type="number"
              step="0.5"
              required
              value={state.restForm.restHoursAccumulated}
              onChange={val => state.setRestForm(prev => ({ ...prev, restHoursAccumulated: parseFloat(val) || 0 }))}
            />
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowRestModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Emitir Dictamen y Sello
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showAbsenceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAbsenceModal(false)}
          title="Registrar Solicitud de Ausencia o Permiso"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[color:var(--vtx-textMuted)] mb-4">
            Se validará la antelación mínima requerida para el aviso previo conforme a la política laboral.
          </p>
          <form onSubmit={onRegisterAbsence} className="space-y-4">
            <VortexInput
              label={t('Nombre Operador')}
              required
              value={state.absenceForm.driverName}
              onChange={val => state.setAbsenceForm(prev => ({ ...prev, driverName: val }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Ausencia"
                value={state.absenceForm.absenceTypeCode}
                onChange={code => {
                  const name = code === 'PERMISO_GOCE' ? 'Permiso con Goce' :
                               code === 'PERMISO_SIN_GOCE' ? 'Permiso sin Goce' :
                               code === 'INCAPACIDAD_IMSS' ? 'Incapacidad Médica IMSS' : 'Falta Injustificada';
                  state.setAbsenceForm(prev => ({ ...prev, absenceTypeCode: code, absenceTypeName: name }));
                }}
                options={[
                  { value: 'PERMISO_GOCE', label: 'Permiso con Goce' },
                  { value: 'PERMISO_SIN_GOCE', label: 'Permiso sin Goce' },
                  { value: 'INCAPACIDAD_IMSS', label: 'Incapacidad IMSS' },
                  { value: 'FALTA_INJUSTIFICADA', label: 'Falta Injustificada' }
                ]}
              />
              <VortexInput
                label="Días Solicitados"
                type="number"
                required
                value={state.absenceForm.totalDaysCount}
                onChange={val => state.setAbsenceForm(prev => ({ ...prev, totalDaysCount: parseInt(val) || 1 }))}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Fecha Inicio')}
                type="date"
                required
                value={state.absenceForm.startDateUtc}
                onChange={val => state.setAbsenceForm(prev => ({ ...prev, startDateUtc: val }))}
              />
              <VortexInput
                label="Fecha Término"
                type="date"
                required
                value={state.absenceForm.endDateUtc}
                onChange={val => state.setAbsenceForm(prev => ({ ...prev, endDateUtc: val }))}
              />
            </div>
            <VortexInput
              label="Folio Documento Soporte (IMSS / Oficio)"
              value={state.absenceForm.supportingDocumentFolio}
              onChange={val => state.setAbsenceForm(prev => ({ ...prev, supportingDocumentFolio: val }))}
            />
            <VortexTextarea
              label={t('Motivo / Justificación')}
              rows={2}
              value={state.absenceForm.reason}
              onChange={val => state.setAbsenceForm(prev => ({ ...prev, reason: val }))}
            />
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowAbsenceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Ausencia
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showApproveAbsenceModal && state.selectedAbsenceForApproval && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowApproveAbsenceModal(false)}
          title={`Autorizar Incidencia ${state.selectedAbsenceForApproval.incidentFolio}`}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[color:var(--vtx-textMuted)] mb-4">
            
            {t('Operador:')} <span className="text-[var(--vtx-textPrimary)] font-semibold">{state.selectedAbsenceForApproval.driverName}</span> — {state.selectedAbsenceForApproval.absenceTypeName}
          </p>
          <div className="space-y-4">
            <VortexTextarea
              label="Notas de Resolución / Autorización"
              rows={3}
              value={state.approveAbsenceNotes}
              onChange={state.setApproveAbsenceNotes}
            />
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowApproveAbsenceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={onApproveAbsence}
              >
                Confirmar Aprobación
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
