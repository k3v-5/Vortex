import React from 'react';
import { Plus } from 'lucide-react';
import {
  PreventivePlanDto,
  VehiclePreventiveAssignmentDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
} from '../../components/vortex';

interface FleetPreventivePlanTabProps {
  plans: PreventivePlanDto[];
  selectedPlan: PreventivePlanDto | null;
  assignments: VehiclePreventiveAssignmentDto[];
  planColumns: VortexDataGridColumn<PreventivePlanDto>[];
  onOpenPlanModal: () => void;
  onOpenAssignModal: (planId: number) => void;
  onOpenTaskModal: (planId: number) => void;
}

export const FleetPreventivePlanTab: React.FC<FleetPreventivePlanTabProps> = ({
  plans,
  selectedPlan,
  assignments,
  planColumns,
  onOpenPlanModal,
  onOpenAssignModal,
  onOpenTaskModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
            Catálogo de Planes y Matriz de Tareas
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Definición de rutinas estándar (A, B, C) y asignación vinculada a vehículos.
          </p>
        </div>
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              if (plans.length > 0) {
                onOpenAssignModal(plans[0].id);
              }
            }}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Asignar a Unidad
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onOpenPlanModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Plan
          </VortexButton>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2">
          <VortexEnterpriseDataGrid
            columns={planColumns}
            data={plans}
            rowKey="id"
          />
        </div>

        <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] space-y-3">
          <div className="flex justify-between items-center border-b border-[var(--vtx-borderDefault)] pb-2">
            <div>
              <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)]">
                Matriz de Tareas
              </h4>
              <p className="text-xs text-[var(--vtx-textMuted)]">{selectedPlan?.planCode} - {selectedPlan?.planTitle}</p>
            </div>
            {selectedPlan && (
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => onOpenTaskModal(selectedPlan.id)}
              >
                <Plus className="w-3.5 h-3.5 mr-1" />
                Tarea
              </VortexButton>
            )}
          </div>

          <div className="space-y-2 max-h-[420px] overflow-y-auto">
            {selectedPlan?.tasks.map((task) => (
              <div
                key={task.id}
                className="p-3 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] text-xs space-y-1"
              >
                <div className="flex justify-between font-semibold text-[var(--vtx-textPrimary)]">
                  <span>{task.taskCode} - {task.taskName}</span>
                  <span className="text-[var(--vtx-semanticCryoText)]">{task.standardHours}h</span>
                </div>
                <div className="text-[var(--vtx-textMuted)] flex justify-between">
                  <span>Sistema: {task.systemName}</span>
                  <span className="italic">{task.actionType}</span>
                </div>
                {task.isCriticalSafetyItem && (
                  <span className="inline-block px-1.5 py-0.5 rounded text-[10px] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-bold">
                    Ítem Crítico de Seguridad
                  </span>
                )}
              </div>
            ))}
            {(!selectedPlan?.tasks || selectedPlan.tasks.length === 0) && (
              <p className="text-xs text-[var(--vtx-textMuted)] py-4 text-center">
                No hay tareas configuradas en este plan.
              </p>
            )}
          </div>
        </div>
      </div>

      <div className="pt-4 border-t border-[var(--vtx-borderDefault)]">
        <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)] mb-2">
          Historial de Asignaciones de Planes a Flota
        </h4>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {assignments.map((asg) => (
            <div
              key={asg.id}
              className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] space-y-2 text-xs"
            >
              <div className="flex justify-between font-bold text-sm">
                <span className="text-[var(--vtx-semanticCryoText)]">{asg.economicNumber}</span>
                <VortexStatusBadge status={asg.isActive ? 'ACTIVE' : 'INACTIVE'} labelOverride={asg.isActive ? 'Activo' : 'Baja'} />
              </div>
              <div className="font-medium text-[var(--vtx-textPrimary)]">{asg.vehicleModel}</div>
              <div className="text-[var(--vtx-textMuted)]">
                <span className="font-semibold">Plan:</span> {asg.planTitle}
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                <span className="font-semibold">Km Base:</span> {asg.startingOdometerKms.toLocaleString()} km
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                <span className="font-semibold">Fecha Asig:</span> {new Date(asg.assignedDateUtc).toLocaleDateString('es-MX')}
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
