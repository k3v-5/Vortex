import React from 'react';
import { Plus, ListTodo, User } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexInput,
  VortexDataTable,
} from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { WorkOrderDetails } from './types';
import type { WorkOrdersFormsReturn } from './useWorkOrdersForms';

interface WorkOrderTasksSectionProps {
  order: WorkOrderDetails;
  companyId: number;
  forms: WorkOrdersFormsReturn;
  onAddTask: (e: React.FormEvent) => void;
}

export const WorkOrderTasksSection: React.FC<WorkOrderTasksSectionProps> = ({
  order,
  companyId,
  forms,
  onAddTask,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  return (
    <div className="space-y-2">
      <div className="flex items-center justify-between">
        <div
          style={{ color: tokens.textPrimary }}
          className="flex items-center gap-2 text-xs font-bold"
        >
          <ListTodo style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
          <span>
            {t('workOrders.tasks', 'Tareas de Taller')} ({order.tasks.length})
          </span>
        </div>
        {order.status !== 'COMPLETADA' && order.status !== 'CANCELADA' && (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => forms.setIsAddTaskOpen(!forms.isAddTaskOpen)}
            icon={Plus}
          >
            {t('workOrders.addTask', 'Agregar Tarea')}
          </VortexButton>
        )}
      </div>

      {forms.isAddTaskOpen && (
        <form
          onSubmit={onAddTask}
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
          className="p-3 rounded-xl border space-y-2"
        >
          <div className="grid grid-cols-1 md:grid-cols-3 gap-2 text-xs">
            <VortexInput
              size="sm"
              type="text"
              placeholder={t(
                'workOrders.taskDescPlaceholder',
                'Descripción de la tarea (ej. Reemplazo de balatas)'
              )}
              value={forms.taskForm.taskName}
              onChange={(val) => forms.setTaskForm({ ...forms.taskForm, taskName: val })}
              required
            />
            <LookupPicker
              lookupKey="mecanicos-taller"
              companyId={companyId}
              placeholder={t('workOrders.assignMechanic', 'Asignar mecánico...')}
              onSelect={(item) =>
                forms.setTaskForm({
                  ...forms.taskForm,
                  mechanicId: item ? parseInt(item.id, 10) : undefined,
                  mechanicName: item ? item.description : '',
                })
              }
            />
            <div className="flex items-center gap-2">
              <VortexInput
                size="sm"
                type="number"
                step="0.5"
                placeholder={t('workOrders.estHours', 'Horas')}
                value={forms.taskForm.estimatedHours}
                onChange={(val) =>
                  forms.setTaskForm({ ...forms.taskForm, estimatedHours: parseFloat(val) || 0 })
                }
                required
                className="w-24 text-center font-mono"
              />
              <VortexButton type="submit" variant="primary" size="xs" icon={Plus}>
                {t('workOrders.saveTask', 'Guardar Tarea')}
              </VortexButton>
            </div>
          </div>
        </form>
      )}

      {order.tasks.length === 0 ? (
        <p
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textMuted,
          }}
          className="text-xs italic p-2 rounded border"
        >
          {t('workOrders.noTasks', 'No se han registrado tareas de mano de obra.')}
        </p>
      ) : (
        <VortexDataTable>
          <thead
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textSecondary,
            }}
            className="font-semibold border-b"
          >
            <tr>
              <th className="py-2 px-3">{t('workOrders.task', 'Tarea')}</th>
              <th className="py-2 px-3">{t('workOrders.mechanic', 'Mecánico Asignado')}</th>
              <th className="py-2 px-3 text-center">{t('workOrders.estHours', 'Horas Est.')}</th>
              <th className="py-2 px-3 text-center">{t('workOrders.actHours', 'Horas Reales')}</th>
              <th className="py-2 px-3">{t('common.status', 'Estado')}</th>
            </tr>
          </thead>
          <tbody style={{ borderColor: tokens.borderDefault }} className="divide-y">
            {order.tasks.map((task) => (
              <tr key={task.id}>
                <td style={{ color: tokens.textPrimary }} className="py-2 px-3 font-medium">
                  {task.taskName}
                </td>
                <td style={{ color: tokens.textSecondary }} className="py-2 px-3">
                  {task.mechanicName ? (
                    <span className="inline-flex items-center gap-1">
                      <User className="w-3 h-3" /> {task.mechanicName}
                    </span>
                  ) : (
                    <span style={{ color: tokens.textMuted }}>
                      {t('common.unassigned', 'Sin asignar')}
                    </span>
                  )}
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-center"
                >
                  {task.estimatedHours} hrs
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-center"
                >
                  {task.actualHours} hrs
                </td>
                <td className="py-2 px-3">
                  <span
                    style={{
                      backgroundColor: tokens.bgElevated,
                      color: tokens.textSecondary,
                    }}
                    className="text-[10px] font-mono px-1.5 py-0.5 rounded"
                  >
                    {task.status}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </VortexDataTable>
      )}
    </div>
  );
};
