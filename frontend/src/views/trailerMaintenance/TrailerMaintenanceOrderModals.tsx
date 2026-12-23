import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  TowingEquipmentDto,
  EquipmentMaintenanceOrderDto,
  CreateEquipmentMaintenanceOrderRequest,
  CreateMaintenanceTaskItemRequest,
  MaintenanceOrderType,
} from '../../types/modular-engine';

interface TrailerMaintenanceOrderModalsProps {
  showCreateOrderModal: boolean;
  showAddTaskModal: boolean;
  selectedEquipment: TowingEquipmentDto | null;
  selectedOrder: EquipmentMaintenanceOrderDto | null;
  loading: boolean;
  newOrderForm: CreateEquipmentMaintenanceOrderRequest;
  newTaskForm: CreateMaintenanceTaskItemRequest;
  onCloseCreateOrder: () => void;
  onCloseAddTask: () => void;
  onChangeOrderForm: (form: CreateEquipmentMaintenanceOrderRequest) => void;
  onChangeTaskForm: (form: CreateMaintenanceTaskItemRequest) => void;
  onSubmitCreateOrder: (e: React.FormEvent) => void;
  onSubmitAddTask: (e: React.FormEvent) => void;
}

export const TrailerMaintenanceOrderModals: React.FC<TrailerMaintenanceOrderModalsProps> = ({
  showCreateOrderModal,
  showAddTaskModal,
  selectedEquipment,
  selectedOrder,
  loading,
  newOrderForm,
  newTaskForm,
  onCloseCreateOrder,
  onCloseAddTask,
  onChangeOrderForm,
  onChangeTaskForm,
  onSubmitCreateOrder,
  onSubmitAddTask,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateOrderModal && selectedEquipment && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateOrder}
          title={<>Nueva Orden de Mantenimiento - {selectedEquipment.equipmentCode}</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitCreateOrder} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Tipo de Servicio *</label>
                <VortexSelect
                  value={newOrderForm.orderType}
                  onChange={(val) => onChangeOrderForm({ ...newOrderForm, orderType: val as MaintenanceOrderType })}
                  options={[
                    { value: 'PreventiveScheduled', label: 'Preventivo Programado' },
                    { value: 'CorrectiveRepair', label: 'Reparación Correctiva' },
                    { value: 'ReeferCalibration', label: 'Calibración de Termógrafo' },
                    { value: 'TireReplacement', label: 'Reemplazo de Neumáticos' },
                    { value: 'BrakeOverhaul', label: 'Overhaul de Frenos de Aire' },
                    { value: 'Nom035AnnualInspection', label: 'Inspección Anual NOM-035' },
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">{t('Prioridad')}</label>
                <VortexSelect
                  value={newOrderForm.priority}
                  onChange={(val) => onChangeOrderForm({ ...newOrderForm, priority: val })}
                  options={[
                    { value: 'Normal', label: 'Normal' },
                    { value: 'Alta', label: 'Alta' },
                    { value: 'CriticaEmergencia', label: 'Crítica / Emergencia' },
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Ubicación del Taller</label>
                <VortexInput
                  value={newOrderForm.workshopLocation}
                  onChange={(val) => onChangeOrderForm({ ...newOrderForm, workshopLocation: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Costo Estimado (MXN)</label>
                <VortexInput
                  type="number"
                  value={String(newOrderForm.estimatedCostMxn)}
                  onChange={(val) => onChangeOrderForm({ ...newOrderForm, estimatedCostMxn: Number(val) })}
                />
              </div>
              <div className="col-span-2">
                <label className="text-[var(--vtx-textMuted)] block mb-1">Descripción del Trabajo o Falla *</label>
                <VortexTextarea
                  required
                  rows={2}
                  value={newOrderForm.reportedDefectDescription}
                  onChange={(val) => onChangeOrderForm({ ...newOrderForm, reportedDefectDescription: val })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseCreateOrder}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm" loading={loading} disabled={loading}>
                Abrir Orden
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAddTaskModal && selectedOrder && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAddTask}
          title={<>Agregar Tarea a Orden {selectedOrder.folio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitAddTask} className="space-y-4 text-xs">
            <div>
              <label className="text-[var(--vtx-textMuted)] block mb-1">Código de Tarea *</label>
              <VortexInput
                required
                value={newTaskForm.taskCode}
                onChange={(val) => onChangeTaskForm({ ...newTaskForm, taskCode: val })}
              />
            </div>
            <div>
              <label className="text-[var(--vtx-textMuted)] block mb-1">Nombre de la Tarea *</label>
              <VortexInput
                required
                value={newTaskForm.taskName}
                onChange={(val) => onChangeTaskForm({ ...newTaskForm, taskName: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Costo Mano Obra</label>
                <VortexInput
                  type="number"
                  value={String(newTaskForm.costLaborMxn)}
                  onChange={(val) => onChangeTaskForm({ ...newTaskForm, costLaborMxn: Number(val) })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Costo Partes / Refacciones</label>
                <VortexInput
                  type="number"
                  value={String(newTaskForm.costPartsMxn)}
                  onChange={(val) => onChangeTaskForm({ ...newTaskForm, costPartsMxn: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseAddTask}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm" loading={loading} disabled={loading}>
                Guardar Tarea
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
