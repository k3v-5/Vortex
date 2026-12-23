import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import {
  WorkshopTaskMasterDto,
  TaskClassificationDto,
  PreventativeClassificationDto,
  TaskMasterFormState,
  ScheduleTaskFormState
} from './equipmentChecklistTypes';

interface EquipmentChecklistTaskModalsProps {
  showNewTaskModal: boolean;
  onCloseNewTaskModal: () => void;
  handleCreateTask: (e: React.FormEvent) => void;
  taskMasterForm: TaskMasterFormState;
  setTaskMasterForm: React.Dispatch<React.SetStateAction<TaskMasterFormState>>;
  taskClassifications: TaskClassificationDto[];
  preventativeClassifications: PreventativeClassificationDto[];

  showScheduleTaskModal: boolean;
  onCloseScheduleTaskModal: () => void;
  handleScheduleTask: (e: React.FormEvent) => void;
  scheduleTaskForm: ScheduleTaskFormState;
  setScheduleTaskForm: React.Dispatch<React.SetStateAction<ScheduleTaskFormState>>;
  taskMasters: WorkshopTaskMasterDto[];
}

export const EquipmentChecklistTaskModals: React.FC<EquipmentChecklistTaskModalsProps> = ({
  showNewTaskModal,
  onCloseNewTaskModal,
  handleCreateTask,
  taskMasterForm,
  setTaskMasterForm,
  taskClassifications,
  preventativeClassifications,
  showScheduleTaskModal,
  onCloseScheduleTaskModal,
  handleScheduleTask,
  scheduleTaskForm,
  setScheduleTaskForm,
  taskMasters
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewTaskModal && (
        <VortexModal
          title={t('Crear Tarea Maestra de Taller')}
          isOpen={showNewTaskModal}
          onClose={onCloseNewTaskModal}
        >
          <form onSubmit={handleCreateTask} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Tarea"
                type="text"
                required
                placeholder="TSK-MEC-01"
                className="uppercase"
                value={taskMasterForm.taskCode}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, taskCode: val.toUpperCase() })}
              />
              <VortexSelect
                label={t('Tipo de Equipo')}
                value={taskMasterForm.targetEquipmentType}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, targetEquipmentType: val })}
              >
                <option value="TRACTOCAMION">{t('Tractocamión')}</option>
                <option value="REMOLQUE">{t('Remolque')}</option>
                <option value="MAQUINARIA">Maquinaria Pesada</option>
                <option value="MONTACARGAS">Montacargas</option>
              </VortexSelect>
            </div>

            <VortexInput
              label="Nombre de la Tarea"
              type="text"
              required
              placeholder={t('Ajuste y Calibración de Frenos Neumáticos')}
              value={taskMasterForm.name}
              onChange={(val) => setTaskMasterForm({ ...taskMasterForm, name: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Clasificación de Sistema"
                value={taskMasterForm.taskClassificationId ?? ''}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, taskClassificationId: val ? parseInt(val) : null })}
              >
                <option value="">-- General / Sin Clasificación --</option>
                {taskClassifications.map((tc) => (
                  <option key={tc.id} value={tc.id}>
                    {tc.code} - {tc.name} ({tc.vehicleSystem})
                  </option>
                ))}
              </VortexSelect>
              <VortexSelect
                label="Clasificación Preventiva"
                value={taskMasterForm.preventativeClassificationId ?? ''}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, preventativeClassificationId: val ? parseInt(val) : null })}
              >
                <option value="">-- No Preventiva / Correctiva --</option>
                {preventativeClassifications.map((pc) => (
                  <option key={pc.id} value={pc.id}>
                    {pc.code} - {pc.name} ({pc.intervalKilometers} km / {pc.intervalDays} d)
                  </option>
                ))}
              </VortexSelect>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Horas Estándar"
                type="number"
                step="0.5"
                min="0.5"
                required
                value={taskMasterForm.standardHours}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, standardHours: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Costo Estimado Mano de Obra (MXN)"
                type="number"
                step="50"
                min="0"
                required
                value={taskMasterForm.estimatedLaborCostMxn}
                onChange={(val) => setTaskMasterForm({ ...taskMasterForm, estimatedLaborCostMxn: parseFloat(val) || 0 })}
              />
            </div>

            <VortexTextarea
              label="Procedimiento Operativo Estándar (SOP)"
              rows={2}
              value={taskMasterForm.standardOperatingProcedure}
              onChange={(val) => setTaskMasterForm({ ...taskMasterForm, standardOperatingProcedure: val })}
            />

            <div className="flex gap-4">
              <VortexCheckbox
                label="Requiere Técnico Certificado"
                checked={taskMasterForm.requiresCertification}
                onChange={(checked) => setTaskMasterForm({ ...taskMasterForm, requiresCertification: checked })}
              />
              <VortexCheckbox
                label="Bloquea Despacho Operativo"
                checked={taskMasterForm.blocksVehicleDispatch}
                onChange={(checked) => setTaskMasterForm({ ...taskMasterForm, blocksVehicleDispatch: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewTaskModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScheduleTaskModal && (
        <VortexModal
          title="Programar Asignación de Tarea en Taller"
          isOpen={showScheduleTaskModal}
          onClose={onCloseScheduleTaskModal}
        >
          <form onSubmit={handleScheduleTask} className="space-y-4">
            <VortexSelect
              label="Tarea Maestra a Ejecutar"
              value={scheduleTaskForm.taskMasterId}
              onChange={(val) => setScheduleTaskForm({ ...scheduleTaskForm, taskMasterId: parseInt(val) || 0 })}
            >
              {taskMasters.map((tm) => (
                <option key={tm.id} value={tm.id}>
                  {tm.taskCode} - {tm.name} ({tm.standardHours} hrs)
                </option>
              ))}
            </VortexSelect>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Unidad')}
                type="text"
                required
                value={scheduleTaskForm.equipmentEconomicNumber}
                onChange={(val) => setScheduleTaskForm({ ...scheduleTaskForm, equipmentEconomicNumber: val })}
              />
              <VortexInput
                label={t('Fecha Programada')}
                type="date"
                required
                value={scheduleTaskForm.scheduledDateUtc}
                onChange={(val) => setScheduleTaskForm({ ...scheduleTaskForm, scheduledDateUtc: val })}
              />
            </div>

            <VortexInput
              label="Técnico Asignado"
              type="text"
              required
              value={scheduleTaskForm.assignedTechnician}
              onChange={(val) => setScheduleTaskForm({ ...scheduleTaskForm, assignedTechnician: val })}
            />

            <VortexTextarea
              label="Instrucciones / Notas Técnicas"
              rows={2}
              value={scheduleTaskForm.technicianNotes}
              onChange={(val) => setScheduleTaskForm({ ...scheduleTaskForm, technicianNotes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseScheduleTaskModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Programar Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
