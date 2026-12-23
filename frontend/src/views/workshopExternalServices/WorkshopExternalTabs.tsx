import React from 'react';
import {
  VortexTabs,
  VortexDataTable,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
  PreventativeMaintenanceScheduleDto,
  MaintenanceTaskStandardDto,
  MaintenanceTaskRequiredSupplyDto,
} from '../../types/modular-engine';
import { WorkshopExternalTabId } from './types';
import {
  Wrench,
  CalendarCheck,
  Gauge,
  ListTodo,
  PackageCheck,
  Plus,
  Search,
} from 'lucide-react';

interface WorkshopExternalTabsProps {
  activeTab: WorkshopExternalTabId;
  setActiveTab: (tab: WorkshopExternalTabId) => void;
  filteredOrders: ExternalRepairWorkOrderDto[];
  appointments: ShopBayAppointmentCalendarDto[];
  preventativeSchedules: PreventativeMaintenanceScheduleDto[];
  maintenanceTasks: MaintenanceTaskStandardDto[];
  taskSupplies: MaintenanceTaskRequiredSupplyDto[];
  orderColumns: VortexDataTableColumn<ExternalRepairWorkOrderDto>[];
  appointmentColumns: VortexDataTableColumn<ShopBayAppointmentCalendarDto>[];
  preventativeColumns: VortexDataTableColumn<PreventativeMaintenanceScheduleDto>[];
  taskColumns: VortexDataTableColumn<MaintenanceTaskStandardDto>[];
  supplyColumns: VortexDataTableColumn<MaintenanceTaskRequiredSupplyDto>[];
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  searchTerm: string;
  setSearchTerm: (val: string) => void;
  systemCodeFilter: string;
  setSystemCodeFilter: (val: string) => void;
  selectedTaskIdForSupplies: number;
  setShowCreateOrderModal: (val: boolean) => void;
  setShowCreateApptModal: (val: boolean) => void;
  setShowCreateScheduleModal: (val: boolean) => void;
  setShowCreateTaskModal: (val: boolean) => void;
  setShowCreateSupplyModal: (val: boolean) => void;
}

export const WorkshopExternalTabs: React.FC<WorkshopExternalTabsProps> = ({
  activeTab,
  setActiveTab,
  filteredOrders,
  appointments,
  preventativeSchedules,
  maintenanceTasks,
  taskSupplies,
  orderColumns,
  appointmentColumns,
  preventativeColumns,
  taskColumns,
  supplyColumns,
  statusFilter,
  setStatusFilter,
  searchTerm,
  setSearchTerm,
  systemCodeFilter,
  setSystemCodeFilter,
  selectedTaskIdForSupplies,
  setShowCreateOrderModal,
  setShowCreateApptModal,
  setShowCreateScheduleModal,
  setShowCreateTaskModal,
  setShowCreateSupplyModal,
}) => {
  const { t: vt } = useVortexI18n();
  const tabs = [
    { id: 'externalOrders', label: 'Órdenes Externas', icon: Wrench, count: filteredOrders.length },
    { id: 'appointments', label: 'Citas de Bahía', icon: CalendarCheck, count: appointments.length },
    { id: 'preventatives', label: 'Monitoreo Preventivo', icon: Gauge, count: preventativeSchedules.length },
    { id: 'tasks', label: 'Catálogo de Tareas', icon: ListTodo, count: maintenanceTasks.length },
    { id: 'supplies', label: 'Insumos Requeridos', icon: PackageCheck, count: taskSupplies.length },
  ];

  const selectedTask = maintenanceTasks.find((t) => t.id === selectedTaskIdForSupplies);

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabs}
        activeTab={activeTab}
        onChangeTab={(id) => setActiveTab(id as WorkshopExternalTabId)}
      />

      {activeTab === 'externalOrders' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3 p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg shadow-sm">
            <div className="flex flex-1 items-center gap-3 w-full sm:w-auto">
              <div className="flex-1 max-w-md">
                <VortexInput
                  leadingIcon={Search}
                  size="sm"
                  placeholder={vt('Buscar por folio, tracto o proveedor...')}
                  value={searchTerm}
                  onChange={setSearchTerm}
                />
              </div>
              <div className="w-52">
                <VortexSelect
                  size="sm"
                  ariaLabel="Filtrar por estatus"
                  value={statusFilter}
                  onChange={setStatusFilter}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'GENERADA', label: 'Generada' },
                    { value: 'AUTORIZADA', label: 'Autorizada' },
                    { value: 'EN_TALLER_EXTERNO', label: 'En Taller Externo' },
                    { value: 'CONCLUIDA', label: 'Concluida' },
                    { value: 'CONCILIADA_CXP', label: 'Conciliada CXP' },
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateOrderModal(true)}
            >
              Nueva Orden Externa
            </VortexButton>
          </div>

          <VortexDataTable
            columns={orderColumns}
            data={filteredOrders}
            emptyMessage="No se encontraron órdenes de reparación externa."
          />
        </div>
      )}

      {activeTab === 'appointments' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg shadow-sm">
            <span className="text-sm font-medium text-[var(--vtx-textSecondary)]">
              Gestión de bahías de servicio y recepción física de tractocamiones
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateApptModal(true)}
            >
              Programar Cita en Bahía
            </VortexButton>
          </div>

          <VortexDataTable
            columns={appointmentColumns}
            data={appointments}
            emptyMessage="No hay citas de bahía programadas."
          />
        </div>
      )}

      {activeTab === 'preventatives' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg shadow-sm">
            <span className="text-sm font-medium text-[var(--vtx-textSecondary)]">
              Control de odómetro, ciclos de lubricación y salud preventiva de flota
            </span>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateScheduleModal(true)}
            >
              Nuevo Plan Preventivo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={preventativeColumns}
            data={preventativeSchedules}
            emptyMessage="No se han configurado programas de mantenimiento preventivo."
          />
        </div>
      )}

      {activeTab === 'tasks' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-3 p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg shadow-sm">
            <div className="flex items-center gap-3">
              <div className="w-60">
                <VortexSelect
                  size="sm"
                  ariaLabel="Filtrar por sistema vehicular"
                  value={systemCodeFilter}
                  onChange={setSystemCodeFilter}
                  options={[
                    { value: '', label: 'Todos los Sistemas Vehiculares' },
                    { value: 'SISTEMA_FRENOS', label: 'Sistema de Frenos' },
                    { value: 'MOTOR_DIESEL', label: 'Motor Diésel' },
                    { value: 'TRANSMISION', label: 'Transmisión' },
                    { value: 'SISTEMA_ELECTRICO', label: 'Sistema Eléctrico' },
                    { value: 'SUSPENSION', label: 'Suspensión y Ejes' },
                    { value: 'SISTEMA_ENFRIAMIENTO', label: 'Sistema de Enfriamiento' },
                    { value: 'NEUMATICOS', label: 'Neumáticos' },
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateTaskModal(true)}
            >
              Nueva Tarea Estándar
            </VortexButton>
          </div>

          <VortexDataTable
            columns={taskColumns}
            data={maintenanceTasks}
            emptyMessage="No se encontraron tareas estándar para el sistema seleccionado."
          />
        </div>
      )}

      {activeTab === 'supplies' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg shadow-sm">
            <div className="text-sm text-[var(--vtx-textSecondary)]">
              Insumos y refacciones obligatorias para la tarea:{' '}
              <span className="font-semibold text-[var(--vtx-semanticCritText)]">
                {selectedTask ? `${selectedTask.taskCode} - ${selectedTask.taskName}` : 'Seleccione una tarea'}
              </span>
            </div>
            {selectedTaskIdForSupplies > 0 && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => setShowCreateSupplyModal(true)}
              >
                Asociar Insumo a Tarea
              </VortexButton>
            )}
          </div>

          <VortexDataTable
            columns={supplyColumns}
            data={taskSupplies}
            emptyMessage="No hay insumos o refacciones vinculadas a esta tarea de mantenimiento."
          />
        </div>
      )}
    </div>
  );
};
