import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { DriverShiftState } from './useDriverShiftState';

interface DriverShiftCellModalsProps {
  state: DriverShiftState;
  onCreateCell: (e: React.FormEvent) => void;
  onAssignDriver: (e: React.FormEvent) => void;
  onCreateSchedule: (e: React.FormEvent) => void;
}

export const DriverShiftCellModals: React.FC<DriverShiftCellModalsProps> = ({
  state,
  onCreateCell,
  onAssignDriver,
  onCreateSchedule
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showCellModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowCellModal(false)}
          title={t('Crear Célula Operativa de Tráfico')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateCell} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Célula"
                required
                value={state.cellForm.cellCode}
                onChange={val => state.setCellForm(prev => ({ ...prev, cellCode: val }))}
              />
              <VortexInput
                label="Capacidad Conductor Objetivo"
                type="number"
                required
                value={state.cellForm.targetDriversCapacity}
                onChange={val => state.setCellForm(prev => ({ ...prev, targetDriversCapacity: parseInt(val) || 10 }))}
              />
            </div>
            <VortexInput
              label="Nombre Descriptivo de la Célula"
              required
              value={state.cellForm.cellName}
              onChange={val => state.setCellForm(prev => ({ ...prev, cellName: val }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Supervisor Asignado"
                required
                value={state.cellForm.supervisorName}
                onChange={val => state.setCellForm(prev => ({ ...prev, supervisorName: val }))}
              />
              <VortexInput
                label="Zona Operativa Primaria"
                required
                value={state.cellForm.primaryOperatingZone}
                onChange={val => state.setCellForm(prev => ({ ...prev, primaryOperatingZone: val }))}
              />
            </div>
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowCellModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Crear Célula
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showAssignDriverModal && state.selectedCell && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowAssignDriverModal(false)}
          title={`Asignar Operador a ${state.selectedCell.cellName}`}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAssignDriver} className="space-y-4">
            <VortexInput
              label={t('Nombre Operador')}
              required
              value={state.assignForm.driverName}
              onChange={val => state.setAssignForm(prev => ({ ...prev, driverName: val }))}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Categoría Operativa"
                value={state.assignForm.driverCategory}
                onChange={val => state.setAssignForm(prev => ({ ...prev, driverCategory: val }))}
                options={[
                  { value: 'SENIOR_FORANEO', label: 'Senior Foráneo' },
                  { value: 'JUNIOR_REGIONAL', label: 'Junior Regional' },
                  { value: 'LOCAL_URBANO', label: 'Local Urbano' },
                  { value: 'TRANSFER_CRUCE', label: 'Transfer Cruce' },
                  { value: 'POSTURERO_GUARDIA', label: 'Posturero de Retén' }
                ]}
              />
              <VortexInput
                label="Tracto Designado"
                value={state.assignForm.designatedTractorEconomicNumber || ''}
                onChange={val => state.setAssignForm(prev => ({ ...prev, designatedTractorEconomicNumber: val }))}
              />
            </div>
            <div className="flex gap-4">
              <VortexCheckbox
                label="Es Retén de Guardia (Posturero)"
                checked={state.assignForm.isPostureroGuard}
                onChange={checked => state.setAssignForm(prev => ({ ...prev, isPostureroGuard: checked }))}
              />
              <VortexCheckbox
                label="Team Driving Pareja"
                checked={state.assignForm.isTeamDrivingEligible}
                onChange={checked => state.setAssignForm(prev => ({ ...prev, isTeamDrivingEligible: checked }))}
              />
            </div>
            {state.assignForm.isTeamDrivingEligible && (
              <VortexInput
                label="Nombre Conductor Pareja (Team Partner)"
                value={state.assignForm.teamPartnerDriverName || ''}
                onChange={val => state.setAssignForm(prev => ({ ...prev, teamPartnerDriverName: val }))}
              />
            )}
            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowAssignDriverModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="cryo"
                type="submit"
              >
                Asignar a Célula
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showScheduleModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowScheduleModal(false)}
          title="Programar Rol Semanal de Turnos"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateSchedule} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Operador')}
                required
                value={state.scheduleForm.driverName}
                onChange={val => state.setScheduleForm(prev => ({ ...prev, driverName: val }))}
              />
              <VortexInput
                label="Esquema"
                required
                value={state.scheduleForm.shiftPatternName}
                onChange={val => state.setScheduleForm(prev => ({ ...prev, shiftPatternName: val }))}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Año')}
                type="number"
                required
                value={state.scheduleForm.year}
                onChange={val => state.setScheduleForm(prev => ({ ...prev, year: parseInt(val) || 2026 }))}
              />
              <VortexInput
                label="Semana (1-53)"
                type="number"
                required
                value={state.scheduleForm.weekNumber}
                onChange={val => state.setScheduleForm(prev => ({ ...prev, weekNumber: parseInt(val) || 1 }))}
              />
            </div>

            <div>
              <span className="text-xs text-[color:var(--vtx-textMuted)] block mb-2 font-semibold">Días Laborales Activos:</span>
              <div className="grid grid-cols-4 gap-2">
                <VortexCheckbox
                  label="Lun"
                  checked={state.scheduleForm.mondayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, mondayActive: checked }))}
                />
                <VortexCheckbox
                  label="Mar"
                  checked={state.scheduleForm.tuesdayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, tuesdayActive: checked }))}
                />
                <VortexCheckbox
                  label="Mié"
                  checked={state.scheduleForm.wednesdayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, wednesdayActive: checked }))}
                />
                <VortexCheckbox
                  label="Jue"
                  checked={state.scheduleForm.thursdayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, thursdayActive: checked }))}
                />
                <VortexCheckbox
                  label="Vie"
                  checked={state.scheduleForm.fridayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, fridayActive: checked }))}
                />
                <VortexCheckbox
                  label="Sáb"
                  checked={state.scheduleForm.saturdayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, saturdayActive: checked }))}
                />
                <VortexCheckbox
                  label="Dom"
                  checked={state.scheduleForm.sundayActive}
                  onChange={checked => state.setScheduleForm(prev => ({ ...prev, sundayActive: checked }))}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowScheduleModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Programar Rol
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
