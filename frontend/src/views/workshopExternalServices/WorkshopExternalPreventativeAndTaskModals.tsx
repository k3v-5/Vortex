import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  PreventativeMaintenanceScheduleDto,
  CreatePreventativeScheduleDto,
  UpdateOdometerPreventativeDto,
  CreateMaintenanceTaskStandardDto,
  CreateTaskRequiredSupplyDto,
} from '../../types/modular-engine';
import { Clock, Cpu, ClipboardList, Package } from 'lucide-react';

interface PreventativeAndTaskModalsProps {
  showCreateScheduleModal: boolean;
  setShowCreateScheduleModal: (val: boolean) => void;
  createScheduleForm: CreatePreventativeScheduleDto;
  setCreateScheduleForm: (val: CreatePreventativeScheduleDto) => void;
  handleCreateSchedule: (e: React.FormEvent) => void;

  showUpdateOdometerModal: boolean;
  setShowUpdateOdometerModal: (val: boolean) => void;
  selectedScheduleForOdometer: PreventativeMaintenanceScheduleDto | null;
  updateOdometerForm: UpdateOdometerPreventativeDto;
  setUpdateOdometerForm: (val: UpdateOdometerPreventativeDto) => void;
  handleUpdateOdometer: (e: React.FormEvent) => void;

  showCreateTaskModal: boolean;
  setShowCreateTaskModal: (val: boolean) => void;
  createTaskForm: CreateMaintenanceTaskStandardDto;
  setCreateTaskForm: (val: CreateMaintenanceTaskStandardDto) => void;
  handleCreateTask: (e: React.FormEvent) => void;
  systemCodeOptions: { value: string; label: string }[];

  showCreateSupplyModal: boolean;
  setShowCreateSupplyModal: (val: boolean) => void;
  createSupplyForm: CreateTaskRequiredSupplyDto;
  setCreateSupplyForm: (val: CreateTaskRequiredSupplyDto) => void;
  handleCreateSupply: (e: React.FormEvent) => void;
}

export const WorkshopExternalPreventativeAndTaskModals: React.FC<PreventativeAndTaskModalsProps> = ({
  showCreateScheduleModal,
  setShowCreateScheduleModal,
  createScheduleForm,
  setCreateScheduleForm,
  handleCreateSchedule,
  showUpdateOdometerModal,
  setShowUpdateOdometerModal,
  selectedScheduleForOdometer,
  updateOdometerForm,
  setUpdateOdometerForm,
  handleUpdateOdometer,
  showCreateTaskModal,
  setShowCreateTaskModal,
  createTaskForm,
  setCreateTaskForm,
  handleCreateTask,
  systemCodeOptions,
  showCreateSupplyModal,
  setShowCreateSupplyModal,
  createSupplyForm,
  setCreateSupplyForm,
  handleCreateSupply,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateScheduleModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateScheduleModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Clock className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Crear Programa de Mantenimiento Preventivo
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateSchedule} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Tracto Económico</label>
                <VortexInput
                  required
                  value={createScheduleForm.tractorEconomicNumber}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, tractorEconomicNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Placas')}</label>
                <VortexInput
                  required
                  value={createScheduleForm.tractorPlate}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, tractorPlate: val })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nombre del Plan Preventivo</label>
              <VortexInput
                required
                value={createScheduleForm.maintenancePlanName}
                onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, maintenancePlanName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Intervalo en Km</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createScheduleForm.serviceIntervalKm)}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, serviceIntervalKm: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Intervalo en Días</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createScheduleForm.serviceIntervalDays)}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, serviceIntervalDays: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Último Odómetro (km)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createScheduleForm.lastMaintenanceOdometerKm)}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, lastMaintenanceOdometerKm: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Odómetro Actual (km)')}</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createScheduleForm.currentOdometerKm)}
                  onChange={(val) => setCreateScheduleForm({ ...createScheduleForm, currentOdometerKm: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateScheduleModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Plan Preventivo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showUpdateOdometerModal && selectedScheduleForOdometer && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowUpdateOdometerModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Cpu className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Sincronizar Odómetro ({selectedScheduleForOdometer.tractorEconomicNumber})
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleUpdateOdometer} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nuevo Odómetro Registrado (km)</label>
              <VortexInput
                type="number"
                required
                value={String(updateOdometerForm.currentOdometerKm)}
                onChange={(val) => setUpdateOdometerForm({ ...updateOdometerForm, currentOdometerKm: Number(val) })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowUpdateOdometerModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Sincronizar Odómetro
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateTaskModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTaskModal(false)}
          title={
            <span className="flex items-center gap-2">
              <ClipboardList className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Nueva Tarea Estándar de Taller
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateTask} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Código de Tarea</label>
                <VortexInput
                  required
                  value={createTaskForm.taskCode}
                  onChange={(val) => setCreateTaskForm({ ...createTaskForm, taskCode: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Sistema Vehicular</label>
                <VortexSelect
                  value={createTaskForm.vehicleSystemCode}
                  onChange={(val) => setCreateTaskForm({ ...createTaskForm, vehicleSystemCode: val })}
                  options={systemCodeOptions.filter((o) => o.value !== '')}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Nombre de la Tarea</label>
              <VortexInput
                required
                value={createTaskForm.taskName}
                onChange={(val) => setCreateTaskForm({ ...createTaskForm, taskName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Horas Estándar</label>
                <VortexInput
                  type="number"
                  value={String(createTaskForm.standardHours)}
                  onChange={(val) => setCreateTaskForm({ ...createTaskForm, standardHours: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Minutos Estándar</label>
                <VortexInput
                  type="number"
                  value={String(createTaskForm.standardMinutes)}
                  onChange={(val) => setCreateTaskForm({ ...createTaskForm, standardMinutes: Number(val) })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Descripción')}</label>
              <VortexTextarea
                rows={2}
                value={createTaskForm.description}
                onChange={(val) => setCreateTaskForm({ ...createTaskForm, description: val })}
              />
            </div>

            <div>
              <VortexCheckbox
                label="Bloquea despacho operativo si está vencida"
                checked={createTaskForm.blocksUnitDispatch}
                onChange={(checked) => setCreateTaskForm({ ...createTaskForm, blocksUnitDispatch: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateTaskModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Tarea Estándar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateSupplyModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateSupplyModal(false)}
          title={
            <span className="flex items-center gap-2">
              <Package className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Asociar Insumo / Refacción Requerida
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateSupply} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Código de Parte / Refacción</label>
              <VortexInput
                required
                value={createSupplyForm.partItemCode}
                onChange={(val) => setCreateSupplyForm({ ...createSupplyForm, partItemCode: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Descripción de la Refacción</label>
              <VortexInput
                required
                value={createSupplyForm.partDescription}
                onChange={(val) => setCreateSupplyForm({ ...createSupplyForm, partDescription: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Cantidad Estándar</label>
                <VortexInput
                  type="number"
                  required
                  value={String(createSupplyForm.standardQuantity)}
                  onChange={(val) => setCreateSupplyForm({ ...createSupplyForm, standardQuantity: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Unidad de Medida')}</label>
                <VortexInput
                  required
                  value={createSupplyForm.unitOfMeasure}
                  onChange={(val) => setCreateSupplyForm({ ...createSupplyForm, unitOfMeasure: val })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Costo Estimado Unitario (MXN)</label>
              <VortexInput
                type="number"
                value={String(createSupplyForm.estimatedUnitCostMxn)}
                onChange={(val) => setCreateSupplyForm({ ...createSupplyForm, estimatedUnitCostMxn: Number(val) })}
              />
            </div>

            <div>
              <VortexCheckbox
                label="Reemplazo mandatorio en cada servicio"
                checked={createSupplyForm.isMandatoryReplacement}
                onChange={(checked) => setCreateSupplyForm({ ...createSupplyForm, isMandatoryReplacement: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateSupplyModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Asociar a Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
