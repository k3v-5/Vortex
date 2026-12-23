import React, { useMemo } from 'react';
import { Sliders, FileText } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  MaintenanceRoutinePlanDto,
  VEHICLE_TARGET_OPTIONS,
  SPECIALTY_OPTIONS,
} from './workshopManagementTypes';
import { useWorkshopManagementForms } from './useWorkshopManagementForms';

interface RoutineTaskModalsProps {
  forms: ReturnType<typeof useWorkshopManagementForms>;
  routines: MaintenanceRoutinePlanDto[];
  onCreateRoutine: (e: React.FormEvent) => Promise<void>;
  onCreateTask: (e: React.FormEvent) => Promise<void>;
}

export const WorkshopManagementRoutineTaskModals: React.FC<RoutineTaskModalsProps> = ({
  forms,
  routines,
  onCreateRoutine,
  onCreateTask,
}) => {
  const { t } = useVortexI18n();
  const routineSelectOptions = useMemo(() => [
    { value: '', label: '-- Sin Vincular / Tarea Independiente --' },
    ...routines.map((r) => ({
      value: String(r.id),
      label: `${r.routineCode} - ${r.routineName}`,
    })),
  ], [routines]);

  return (
    <>
      {forms.showNewRoutineModal && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowNewRoutineModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Sliders className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Nueva Rutina de Mantenimiento Preventivo
            </span>
          }
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onCreateRoutine} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Código de Rutina</label>
                <VortexInput
                  required
                  value={forms.routineCode}
                  onChange={forms.setRoutineCode}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tipo de Unidad Objetivo</label>
                <VortexSelect
                  value={forms.vehicleTargetType}
                  onChange={forms.setVehicleTargetType}
                  options={VEHICLE_TARGET_OPTIONS}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Nombre Descriptivo de la Rutina</label>
              <VortexInput
                required
                value={forms.routineName}
                onChange={forms.setRoutineName}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Cada Kilómetros</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.everyKm)}
                  onChange={(val) => forms.setEveryKm(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Cada Horas Motor</label>
                <VortexInput
                  type="number"
                  value={String(forms.everyHours)}
                  onChange={(val) => forms.setEveryHours(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Cada Días</label>
                <VortexInput
                  type="number"
                  value={String(forms.everyDays)}
                  onChange={(val) => forms.setEveryDays(Number(val))}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">1er Aviso (Km Previos)</label>
                <VortexInput
                  type="number"
                  value={String(forms.warningKm1)}
                  onChange={(val) => forms.setWarningKm1(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">2do Aviso Crítico (Km)</label>
                <VortexInput
                  type="number"
                  value={String(forms.warningKm2)}
                  onChange={(val) => forms.setWarningKm2(Number(val))}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Costo Estándar Estimado ($)</label>
                <VortexInput
                  type="number"
                  value={String(forms.estimatedCost)}
                  onChange={(val) => forms.setEstimatedCost(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Duración Estimada (Minutos)</label>
                <VortexInput
                  type="number"
                  value={String(forms.estimatedDurationMin)}
                  onChange={(val) => forms.setEstimatedDurationMin(Number(val))}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                label="Bloquear automáticamente vehículo para asignación de viajes si se excede la tolerancia"
                checked={forms.blocksOnOverdue}
                onChange={forms.setBlocksOnOverdue}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">{t('Observaciones')}</label>
              <VortexTextarea
                rows={2}
                value={forms.routineNotes}
                onChange={forms.setRoutineNotes}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowNewRoutineModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Rutina
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {forms.showNewTaskModal && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setShowNewTaskModal(false)}
          title={
            <span className="flex items-center gap-2">
              <FileText className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Nueva Tarea Estándar de Taller
            </span>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateTask} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Código Tarea</label>
                <VortexInput
                  required
                  value={forms.taskCode}
                  onChange={forms.setTaskCode}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Especialidad</label>
                <VortexSelect
                  value={forms.specialtyCategory}
                  onChange={forms.setSpecialtyCategory}
                  options={SPECIALTY_OPTIONS}
                />
              </div>
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Vincular a Rutina Preventiva (Opcional)</label>
              <VortexSelect
                value={forms.taskRoutineId ? String(forms.taskRoutineId) : ''}
                onChange={(val) => forms.setTaskRoutineId(val ? Number(val) : undefined)}
                options={routineSelectOptions}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Nombre de la Tarea</label>
              <VortexInput
                required
                value={forms.taskName}
                onChange={forms.setTaskName}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tiempo Estándar (Minutos)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.taskStandardMin)}
                  onChange={(val) => forms.setTaskStandardMin(Number(val))}
                />
              </div>
              <div>
                <label className="font-semibold text-[var(--vtx-textSecondary)]">Tarifa M.O. ($ / Hora)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(forms.taskLaborRate)}
                  onChange={(val) => forms.setTaskLaborRate(Number(val))}
                />
              </div>
            </div>

            <div className="space-y-2 pt-2">
              <VortexCheckbox
                label="Requiere insumos / refacciones de almacén"
                checked={forms.taskRequiresParts}
                onChange={forms.setTaskRequiresParts}
              />
              <VortexCheckbox
                label="Punto crítico de seguridad obligatoria (Frenos, Dirección, Neumáticos)"
                checked={forms.taskIsMandatorySecurity}
                onChange={forms.setTaskIsMandatorySecurity}
              />
            </div>

            <div>
              <label className="font-semibold text-[var(--vtx-textSecondary)]">Descripción Procedimiento</label>
              <VortexTextarea
                rows={2}
                value={forms.taskDesc}
                onChange={forms.setTaskDesc}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => forms.setShowNewTaskModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
