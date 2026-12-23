import React from 'react';
import { Plus, UserCheck } from 'lucide-react';
import { ServiceDeskTaskDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexSelect,
} from '../../components/vortex';
import { KANBAN_COLUMNS } from './types';

interface ServiceDeskKanbanTabProps {
  tasks: ServiceDeskTaskDto[];
  onNewTaskClick: () => void;
  onMoveKanban: (taskId: number, newCol: string) => void;
}

export const ServiceDeskKanbanTab: React.FC<ServiceDeskKanbanTabProps> = ({
  tasks,
  onNewTaskClick,
  onMoveKanban,
}) => {
  const kanbanColSelectOptions = [
    { value: 'Backlog', label: 'Mover: Backlog' },
    { value: 'ToDo', label: 'Mover: Por Hacer' },
    { value: 'InProgress', label: 'Mover: En Proceso' },
    { value: 'Testing', label: 'Mover: Pruebas' },
    { value: 'Done', label: 'Mover: Terminado' },
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-lg font-semibold">Tablero de Trabajo Kanban TI</h2>
          <p className="text-xs text-[color:var(--vtx-textMuted)]">
            Seguimiento visual de tareas técnicas, diagnósticos, despliegues y pruebas unitarias.
          </p>
        </div>
        <VortexButton
          variant="secondary"
          size="sm"
          icon={Plus}
          onClick={onNewTaskClick}
        >
          Nueva Tarea
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-5 gap-4 items-start">
        {KANBAN_COLUMNS.map((col) => {
          const colTasks = tasks.filter((t) => t.kanbanColumn === col.id);
          return (
            <div
              key={col.id}
              className="bg-[color:var(--vtx-bgElevated)] rounded-xl border border-[color:var(--vtx-borderDefault)] p-3 space-y-3 min-h-[500px]"
            >
              <div className="flex items-center justify-between border-b border-[color:var(--vtx-borderDefault)] pb-2">
                <span className="font-semibold text-xs tracking-wide uppercase text-[color:var(--vtx-textPrimary)]">
                  {col.label}
                </span>
                <span className="text-xs font-mono font-bold bg-[color:var(--vtx-bgElevated)] px-2 py-0.5 rounded-full text-[color:var(--vtx-textMuted)]">
                  {colTasks.length}
                </span>
              </div>

              <div className="space-y-2.5">
                {colTasks.map((t) => (
                  <div
                    key={t.id}
                    className="p-3 rounded-lg bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] hover:border-[color:var(--vtx-semanticCryoBorder)] transition-all space-y-2 text-xs"
                  >
                    <div className="flex items-center justify-between">
                      <span className="font-mono text-[11px] font-bold text-[color:var(--vtx-semanticCryoText)]">
                        {t.taskFolio}
                      </span>
                      <VortexStatusBadge
                        status={
                          t.priority === 'CriticaSLA'
                            ? 'DANGER'
                            : t.priority === 'Alta'
                            ? 'WARNING'
                            : t.priority === 'Media'
                            ? 'INFO'
                            : 'DEFAULT'
                        }
                        labelOverride={t.priority}
                      />
                    </div>

                    <div className="font-medium text-sm leading-tight text-[var(--vtx-textPrimary)]">
                      {t.title}
                    </div>

                    {t.description && (
                      <div className="text-[color:var(--vtx-textMuted)] line-clamp-2">
                        {t.description}
                      </div>
                    )}

                    <div className="flex items-center justify-between text-[11px] text-[color:var(--vtx-textMuted)] pt-1 border-t border-[color:var(--vtx-borderDefault)]">
                      <span className="flex items-center gap-1">
                        <UserCheck className="w-3 h-3" /> {t.assignedToUserName}
                      </span>
                      <span className="font-mono">{t.actualHours}/{t.estimatedHours}h</span>
                    </div>

                    <div className="flex items-center justify-between pt-1 gap-1">
                      <VortexSelect
                        size="xs"
                        value={t.kanbanColumn}
                        onChange={(val) => onMoveKanban(t.id, val)}
                        ariaLabel="Mover tarea en tablero Kanban"
                        className="w-full"
                        options={kanbanColSelectOptions}
                      />
                    </div>
                  </div>
                ))}
                {colTasks.length === 0 && (
                  <div className="text-center py-10 text-[color:var(--vtx-textMuted)] text-xs italic">
                    Sin tareas en columna
                  </div>
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};
