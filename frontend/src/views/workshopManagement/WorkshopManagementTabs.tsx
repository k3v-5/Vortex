import React, { useMemo } from 'react';
import {
  Sliders,
  FileText,
  Calendar,
  ExternalLink,
  Clock,
  Plus,
  RefreshCw,
  Play,
  Square
} from 'lucide-react';
import {
  VortexTabs,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  MaintenanceRoutinePlanDto,
  WorkshopStandardTaskDto,
  WorkshopAppointmentDto,
  ExternalWorkshopOrderDto,
  WorkshopMechanicTimeLogDto,
} from './workshopManagementTypes';

interface WorkshopManagementTabsProps {
  activeTab: string;
  setActiveTab: (tab: string) => void;
  routines: MaintenanceRoutinePlanDto[];
  tasks: WorkshopStandardTaskDto[];
  appointments: WorkshopAppointmentDto[];
  externalOrders: ExternalWorkshopOrderDto[];
  activeTimeLogs: WorkshopMechanicTimeLogDto[];
  routineColumns: VortexDataTableColumn<MaintenanceRoutinePlanDto>[];
  taskColumns: VortexDataTableColumn<WorkshopStandardTaskDto>[];
  appointmentColumns: VortexDataTableColumn<WorkshopAppointmentDto>[];
  externalOrderColumns: VortexDataTableColumn<ExternalWorkshopOrderDto>[];
  onRefresh: () => void;
  onNewRoutine: () => void;
  onNewTask: () => void;
  onNewAppointment: () => void;
  onNewExternalOrder: () => void;
  onStartKiosk: () => void;
  onFinishKiosk: (log: WorkshopMechanicTimeLogDto) => void;
}

export const WorkshopManagementTabs: React.FC<WorkshopManagementTabsProps> = ({
  activeTab,
  setActiveTab,
  routines,
  tasks,
  appointments,
  externalOrders,
  activeTimeLogs,
  routineColumns,
  taskColumns,
  appointmentColumns,
  externalOrderColumns,
  onRefresh,
  onNewRoutine,
  onNewTask,
  onNewAppointment,
  onNewExternalOrder,
  onStartKiosk,
  onFinishKiosk,
}) => {
  const { t } = useVortexI18n();
  const tabItems = useMemo(() => [
    { id: 'routines', label: `Rutinas Preventivas (${routines.length})`, icon: Sliders },
    { id: 'tasks', label: `Catálogo Tareas & Tiempos (${tasks.length})`, icon: FileText },
    { id: 'appointments', label: `Citas de Taller & Bahías (${appointments.length})`, icon: Calendar },
    { id: 'externalOrders', label: `Mantenimiento Externo (${externalOrders.length})`, icon: ExternalLink },
    { id: 'kiosk', label: `Kiosco Táctil de Mecánicos (${activeTimeLogs.length} en curso)`, icon: Clock },
  ], [routines.length, tasks.length, appointments.length, externalOrders.length, activeTimeLogs.length]);

  return (
    <>
      <VortexTabs
        tabs={tabItems}
        activeTab={activeTab}
        onChange={setActiveTab}
      />

      <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-xs min-h-[400px]">
        {activeTab === 'routines' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Planes y Rutinas de Mantenimiento Preventivo</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Monitoreo de odómetro y horas de motor. Bloqueo automático para asignación de viajes al superar tolerancia.
                </p>
              </div>
              <div className="flex gap-2">
                <VortexButton
                  variant="secondary"
                  size="sm"
                  icon={RefreshCw}
                  onClick={onRefresh}
                >
                  
                  {t('Actualizar')}
                </VortexButton>
                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={Plus}
                  onClick={onNewRoutine}
                >
                  Nueva Rutina
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              columns={routineColumns}
              data={routines}
              emptyMessage="No hay rutinas preventivas registradas para esta empresa."
            />
          </div>
        )}

        {activeTab === 'tasks' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Tareas y Tiempos de Taller</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Definición de minutos estándar por operación, tarifa horaria de mano de obra y vinculación con almacén.
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onNewTask}
              >
                Nueva Tarea Estándar
              </VortexButton>
            </div>

            <VortexDataTable
              columns={taskColumns}
              data={tasks}
              emptyMessage="No hay tareas estándar registradas."
            />
          </div>
        )}

        {activeTab === 'appointments' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Agenda Maestra de Citas y Bahías de Taller</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Programación preventiva para evitar congestionamiento en patio y garantizar disponibilidad técnica.
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onNewAppointment}
              >
                Agendar Cita
              </VortexButton>
            </div>

            <VortexDataTable
              columns={appointmentColumns}
              data={appointments}
              emptyMessage="No hay citas programadas en la agenda."
            />
          </div>
        )}

        {activeTab === 'externalOrders' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Mantenimiento Externo en Agencias y Talleres Convenidos</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Presupuestos autorizados, sellado digital Control contra sobrecostos y recepción física con checklist.
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onNewExternalOrder}
              >
                Nueva Orden Externa
              </VortexButton>
            </div>

            <VortexDataTable
              columns={externalOrderColumns}
              data={externalOrders}
              emptyMessage="No hay órdenes externas registradas."
            />
          </div>
        )}

        {activeTab === 'kiosk' && (
          <div className="space-y-6">
            <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] p-4 rounded-xl">
              <div>
                <h3 className="text-lg font-bold flex items-center gap-2">
                  <Clock className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                  Kiosco Táctil de Registro de Tiempos y Mano de Obra
                </h3>
                <p className="text-xs text-[var(--vtx-textSecondary)]">
                  Interfaz táctil para técnicos en patio. Registra inicio/fin de tareas y calcula eficiencia vs estándar.
                </p>
              </div>
              <VortexButton
                variant="success"
                size="md"
                icon={Play}
                onClick={onStartKiosk}
              >
                Registrar Inicio de Tarea
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {activeTimeLogs.length === 0 ? (
                <div className="col-span-full py-12 text-center text-[var(--vtx-textMuted)] border-2 border-dashed border-[var(--vtx-borderDefault)] rounded-xl">
                  <Clock className="w-12 h-12 mx-auto text-[var(--vtx-textSecondary)] mb-2" />
                  <p className="font-semibold text-[var(--vtx-textSecondary)]">No hay tareas en proceso en el kiosco en este momento.</p>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-1">Haga clic en "Registrar Inicio de Tarea" para que un mecánico marque su actividad.</p>
                </div>
              ) : (
                activeTimeLogs.map((log) => (
                  <div key={log.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 shadow-xs flex flex-col justify-between">
                    <div>
                      <div className="flex items-center justify-between">
                        <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-bold flex items-center gap-1">
                          <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticOkText)] animate-pulse"></span>
                          
                          {t('En Proceso')}
                        </span>
                        <span className="text-xs font-mono font-bold text-[var(--vtx-textSecondary)]">{log.workOrderFolio}</span>
                      </div>

                      <h4 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-2">{log.taskName}</h4>
                      <div className="text-xs text-[var(--vtx-textSecondary)] mt-1">
                        <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.mechanicName}</span> ({log.mechanicEmployeeNumber})
                      </div>
                      {log.assistantMechanicName && (
                        <div className="text-xs text-[var(--vtx-textMuted)]">Ayudante: {log.assistantMechanicName}</div>
                      )}

                      <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-2 gap-2 text-xs">
                        <div>
                          <span className="text-[var(--vtx-textMuted)] block">Estándar:</span>
                          <span className="font-bold text-[var(--vtx-textPrimary)]">{log.standardMinutesAllocated} min</span>
                        </div>
                        <div>
                          <span className="text-[var(--vtx-textMuted)] block">Inicio:</span>
                          <span className="font-bold text-[var(--vtx-textPrimary)]">
                            {new Date(log.startDateTimeUtc).toLocaleTimeString('es-MX', { hour: '2-digit', minute: '2-digit' })}
                          </span>
                        </div>
                      </div>
                    </div>

                    <div className="mt-4">
                      <VortexButton
                        variant="danger"
                        size="sm"
                        icon={Square}
                        className="w-full justify-center"
                        onClick={() => onFinishKiosk(log)}
                      >
                        Finalizar y Marcar Salida
                      </VortexButton>
                    </div>
                  </div>
                ))
              )}
            </div>
          </div>
        )}
      </div>
    </>
  );
};
