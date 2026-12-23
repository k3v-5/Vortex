import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexBlockShell,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
  VortexButton,
  VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import {
  EquipmentChecklistExecutionDto,
  EquipmentChecklistTemplateDto,
  EquipmentActionPlanDto,
  WorkshopTaskMasterDto,
  ScheduledTaskAssignmentDto,
  WorkshopToolItemDto,
  YardContainerInventoryDto,
  ServiceRequestTicketDto,
  AssemblyPreparationBundleDto
} from './equipmentChecklistTypes';

interface EquipmentChecklistTabsProps {
  activeTab: string;
  executions: EquipmentChecklistExecutionDto[];
  executionsColumns: VortexDataTableColumn<EquipmentChecklistExecutionDto>[];
  setShowNewExecutionModal: (show: boolean) => void;

  templates: EquipmentChecklistTemplateDto[];
  setShowNewTemplateModal: (show: boolean) => void;

  actionPlans: EquipmentActionPlanDto[];
  actionPlansColumns: VortexDataTableColumn<EquipmentActionPlanDto>[];

  taskMasters: WorkshopTaskMasterDto[];
  taskMastersColumns: VortexDataTableColumn<WorkshopTaskMasterDto>[];
  setShowNewTaskModal: (show: boolean) => void;

  scheduledTasks: ScheduledTaskAssignmentDto[];
  scheduledTasksColumns: VortexDataTableColumn<ScheduledTaskAssignmentDto>[];
  setShowScheduleTaskModal: (show: boolean) => void;

  tools: WorkshopToolItemDto[];
  toolsColumns: VortexDataTableColumn<WorkshopToolItemDto>[];
  setShowNewToolModal: (show: boolean) => void;

  containers: YardContainerInventoryDto[];
  containersColumns: VortexDataTableColumn<YardContainerInventoryDto>[];
  setShowNewContainerModal: (show: boolean) => void;

  serviceRequests: ServiceRequestTicketDto[];
  serviceRequestsColumns: VortexDataTableColumn<ServiceRequestTicketDto>[];
  setShowNewServiceRequestModal: (show: boolean) => void;

  assemblyBundles: AssemblyPreparationBundleDto[];
  setShowNewAssemblyBundleModal: (show: boolean) => void;
}

export const EquipmentChecklistTabs: React.FC<EquipmentChecklistTabsProps> = ({
  activeTab,
  executions,
  executionsColumns,
  setShowNewExecutionModal,
  templates,
  setShowNewTemplateModal,
  actionPlans,
  actionPlansColumns,
  taskMasters,
  taskMastersColumns,
  setShowNewTaskModal,
  scheduledTasks,
  scheduledTasksColumns,
  setShowScheduleTaskModal,
  tools,
  toolsColumns,
  setShowNewToolModal,
  containers,
  containersColumns,
  setShowNewContainerModal,
  serviceRequests,
  serviceRequestsColumns,
  setShowNewServiceRequestModal,
  assemblyBundles,
  setShowNewAssemblyBundleModal
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      {activeTab === 'checklists_ejecucion' && (
        <VortexBlockShell
          title="Registro y Auditoría de Checklists Ejecutados"
          subtitle={t('Historial de inspecciones preoperacionales y mecánicas con calificación y firma digital')}
        >
          {executions.length === 0 ? (
            <VortexEmptyState
              title={t('No hay checklists registrados')}
              description="Comience creando una nueva inspección preoperacional para la flota o maquinaria."
              actionLabel="Nuevo Checklist"
              onAction={() => setShowNewExecutionModal(true)}
            />
          ) : (
            <VortexDataTable
              columns={executionsColumns}
              data={executions}
              rowKey="id"
              emptyText="No hay checklists registrados"
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'diseñador_plantillas' && (
        <VortexBlockShell
          title={t('Catálogo y Diseñador de Plantillas de Inspección')}
          subtitle="Parametrización dinámica de secciones, ítems críticos y criterios de inspección por tipo de vehículo o maquinaria"
        >
          {templates.length === 0 ? (
            <VortexEmptyState
              title="No hay plantillas creadas"
              description="Defina una nueva plantilla de checklist con secciones e ítems auditables."
              actionLabel="Nueva Plantilla"
              onAction={() => setShowNewTemplateModal(true)}
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {templates.map((tpl) => (
                <div
                  key={tpl.id}
                  className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-borderStrong)] transition-all shadow-sm"
                >
                  <div className="flex items-start justify-between">
                    <div>
                      <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                        {tpl.code} v{tpl.versionNumber}
                      </span>
                      <h3 className="font-semibold text-base text-[var(--vtx-textPrimary)] mt-1.5">
                        {tpl.title}
                      </h3>
                    </div>
                    <VortexStatusBadge
                      status={tpl.isActive ? 'ACTIVE' : 'INACTIVE'}
                      labelOverride={tpl.isActive ? 'Vigente' : 'Inactiva'}
                    />
                  </div>
                  <p className="text-xs text-[var(--vtx-textSecondary)] mt-2 line-clamp-2">
                    {tpl.description}
                  </p>
                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-2 gap-2 text-xs">
                    <div>
                      <span className="text-[var(--vtx-textSecondary)]">{t('Equipo:')}</span>{' '}
                      <span className="font-semibold">{tpl.equipmentType}</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textSecondary)]">{t('Categoría:')}</span>{' '}
                      <span className="font-semibold">{tpl.category}</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textSecondary)]">Duración:</span>{' '}
                      <span className="font-semibold">{tpl.estimatedDurationMinutes} min</span>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textSecondary)]">Firma Sup.:</span>{' '}
                      <span className="font-semibold">{tpl.requiresSupervisorSign ? 'Obligatoria' : 'Opcional'}</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'planes_accion' && (
        <VortexBlockShell
          title="Planes de Acción Correctiva y Hallazgos"
          subtitle={t('Gestión y resolución de fallas críticas detectadas en inspecciones de flota y maquinaria')}
        >
          {actionPlans.length === 0 ? (
            <VortexEmptyState
              title="No hay planes de acción abiertos"
              description="Todos los hallazgos críticos han sido resueltos satisfactoriamente."
            />
          ) : (
            <VortexDataTable
              columns={actionPlansColumns}
              data={actionPlans}
              rowKey="id"
              emptyText="No hay planes de acción abiertos"
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'tareas_taller' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Catálogo Maestro de Tareas de Taller y Maquinaria')}
            subtitle="Procedimientos estándar de mantenimiento, tiempos estimados y restricciones de despacho operativo"
          >
            {taskMasters.length === 0 ? (
              <VortexEmptyState
                title="No hay tareas registradas"
                description="Agregue tareas de mantenimiento vehicular o maquinaria."
                actionLabel="Nueva Tarea"
                onAction={() => setShowNewTaskModal(true)}
              />
            ) : (
              <VortexDataTable
                columns={taskMastersColumns}
                data={taskMasters}
                rowKey="id"
                emptyText="No hay tareas registradas"
              />
            )}
          </VortexBlockShell>

          <VortexBlockShell
            title={t('Calendario y Asignaciones Programadas de Taller')}
            subtitle={t('Asignación directa de tareas a mecánicos y unidades en patio')}
          >
            {scheduledTasks.length === 0 ? (
              <VortexEmptyState
                title="No hay tareas programadas"
                description="Programe una tarea para un técnico en turno."
                actionLabel="Programar Tarea"
                onAction={() => setShowScheduleTaskModal(true)}
              />
            ) : (
              <VortexDataTable
                columns={scheduledTasksColumns}
                data={scheduledTasks}
                rowKey="id"
                emptyText="No hay tareas programadas"
              />
            )}
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'herramientas_resguardo' && (
        <VortexBlockShell
          title={t('Inventario de Herramientas de Taller, Resguardo y Calibración')}
          subtitle={t('Control de herramientas de alta precisión, registros de resguardo a mecánicos y vigencia de calibraciones')}
        >
          {tools.length === 0 ? (
            <VortexEmptyState
              title={t('No hay herramientas registradas')}
              description="Comience agregando herramientas al inventario maestro de pañol."
              actionLabel="Registrar Herramienta"
              onAction={() => setShowNewToolModal(true)}
            />
          ) : (
            <VortexDataTable
              columns={toolsColumns}
              data={tools}
              rowKey="id"
              emptyText="No hay herramientas registradas"
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'contenedores_servicios' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Inventario de Contenedores Intermodales en Patio')}
            subtitle={t('Control de entrada, inspección estructural y bahías de estacionamiento')}
          >
            {containers.length === 0 ? (
              <VortexEmptyState
                title={t('No hay contenedores registrados')}
                description="Registre la entrada de un nuevo contenedor al patio."
                actionLabel="Registrar Contenedor"
                onAction={() => setShowNewContainerModal(true)}
              />
            ) : (
              <VortexDataTable
                columns={containersColumns}
                data={containers}
                rowKey="id"
                emptyText="No hay contenedores registrados"
              />
            )}
          </VortexBlockShell>

          <VortexBlockShell
            title="Solicitudes de Auxilio Mecánico y Servicio Técnico"
            subtitle={t('Bandeja de incidencias mecánicas reportadas en ruta o base')}
          >
            {serviceRequests.length === 0 ? (
              <VortexEmptyState
                title="No hay solicitudes de servicio activas"
                description="Cree una solicitud para atender una falla mecánica o auxilio vial."
                actionLabel="Nueva Solicitud"
                onAction={() => setShowNewServiceRequestModal(true)}
              />
            ) : (
              <VortexDataTable
                columns={serviceRequestsColumns}
                data={serviceRequests}
                rowKey="id"
                emptyText="No hay solicitudes de servicio activas"
              />
            )}
          </VortexBlockShell>

          <VortexBlockShell
            title="Preparación y Armado de Componentes de Taller"
            subtitle="Paquetes de ensamblaje preventivo y piezas listas para reemplazo rápido"
          >
            <div className="flex justify-end mb-4">
              <VortexButton size="sm" variant="secondary" onClick={() => setShowNewAssemblyBundleModal(true)}>
                <Plus className="w-3.5 h-3.5 mr-1" /> Nuevo Paquete de Armado
              </VortexButton>
            </div>
            {assemblyBundles.length === 0 ? (
              <VortexEmptyState
                title="No hay paquetes de armado registrados"
                description="Prepare kits de armado para componentes de alto recambio."
              />
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                {assemblyBundles.map((ab) => (
                  <div
                    key={ab.id}
                    className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]"
                  >
                    <div className="flex justify-between items-start">
                      <div>
                        <span className="text-xs font-mono font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)]">
                          {ab.bundleCode}
                        </span>
                        <h4 className="font-semibold text-sm mt-1">{ab.name}</h4>
                      </div>
                      <VortexStatusBadge status={ab.status === 'READY' ? 'ACTIVE' : 'PENDING'} labelOverride={ab.status === 'READY' ? 'Listo' : 'En Armado'} />
                    </div>
                    <p className="text-xs text-[var(--vtx-textSecondary)] mt-2">
                      {ab.technicalSpecifications}
                    </p>
                    <div className="mt-3 pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-between text-xs">
                      <span>{ab.piecesCount} componentes</span>
                      <span className="font-mono font-semibold">${ab.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </VortexBlockShell>
        </div>
      )}
    </div>
  );
};
