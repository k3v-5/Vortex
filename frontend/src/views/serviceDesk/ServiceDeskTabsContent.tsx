import React from 'react';
import {
  Kanban,
  LifeBuoy,
  BookOpen,
  Wrench,
  Layers,
  Search,
} from 'lucide-react';
import {
  ServiceDeskTicketDto,
  ServiceDeskTaskDto,
  ServiceDeskKnowledgeArticleDto,
  ServiceDeskModuleClassificationDto,
  ServiceDeskPreventiveTaskDto,
} from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexTabs,
  VortexStatusBadge,
  VortexSelect,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  SERVICE_BROWSER_OPTIONS,
  TICKET_MODULE_OPTIONS,
  TICKET_PRIORITY_OPTIONS,
} from './types';
import { createPreventiveTaskColumns } from './serviceDeskColumns';
import { ServiceDeskKanbanTab } from './ServiceDeskKanbanTab';
import { ServiceDeskKnowledgeTab } from './ServiceDeskKnowledgeTab';

interface ServiceDeskTabsContentProps {
  companyId: number;
  activeTab: string;
  setActiveTab: (tab: string) => void;
  tasks: ServiceDeskTaskDto[];
  tickets: ServiceDeskTicketDto[];
  ticketColumns: VortexDataGridColumn<ServiceDeskTicketDto>[];
  articles: ServiceDeskKnowledgeArticleDto[];
  modules: ServiceDeskModuleClassificationDto[];
  preventiveTasks: ServiceDeskPreventiveTaskDto[];
  statusFilter: string;
  setStatusFilter: (s: string) => void;
  priorityFilter: string;
  setPriorityFilter: (p: string) => void;
  moduleFilter: string;
  setModuleFilter: (m: string) => void;
  searchQuery: string;
  setSearchQuery: (q: string) => void;
  selectedBrowserKey: string;
  setSelectedBrowserKey: (k: string) => void;
  onNewTaskClick: () => void;
  onNewArticleClick: () => void;
  onMoveKanban: (taskId: number, newCol: string) => void;
  onVoteArticle: (articleId: number) => void;
}

export const ServiceDeskTabsContent: React.FC<ServiceDeskTabsContentProps> = ({
  companyId,
  activeTab,
  setActiveTab,
  tasks,
  tickets,
  ticketColumns,
  articles,
  modules,
  preventiveTasks,
  statusFilter,
  setStatusFilter,
  priorityFilter,
  setPriorityFilter,
  moduleFilter,
  setModuleFilter,
  searchQuery,
  setSearchQuery,
  selectedBrowserKey,
  setSelectedBrowserKey,
  onNewTaskClick,
  onNewArticleClick,
  onMoveKanban,
  onVoteArticle,
}) => {
  const { t } = useVortexI18n();
  const statusFilterOptions = [
    { value: '', label: 'Todos los Estatus' },
    { value: 'Nuevo', label: 'Nuevo' },
    { value: 'Asignado', label: 'Asignado' },
    { value: 'EnProceso', label: 'En Proceso' },
    { value: 'EnPruebas', label: 'En Pruebas' },
    { value: 'Resuelto', label: 'Resuelto' },
    { value: 'Cerrado', label: 'Cerrado' },
  ];

  const priorityFilterOptions = [
    { value: '', label: 'Todas las Prioridades' },
    ...TICKET_PRIORITY_OPTIONS,
  ];

  const moduleFilterOptions = [
    { value: '', label: 'Todos los Módulos' },
    ...TICKET_MODULE_OPTIONS,
  ];

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={setActiveTab}
        tabs={[
          { id: 'workboard', label: 'WorkBoard TI Kanban', icon: Kanban },
          { id: 'tickets', label: 'Mesa de Tickets', icon: LifeBuoy },
          { id: 'knowledge-base', label: 'Base de Conocimiento (KB)', icon: BookOpen },
          { id: 'preventive', label: 'Mantenimiento Preventivo', icon: Wrench },
          { id: 'modules', label: 'Clasificación & SLAs', icon: Layers },
          { id: 'service-reports', label: 'Consultas & Reportes de Servicio', icon: Search },
        ]}
      />

      {activeTab === 'workboard' && (
        <ServiceDeskKanbanTab
          tasks={tasks}
          onNewTaskClick={onNewTaskClick}
          onMoveKanban={onMoveKanban}
        />
      )}

      {activeTab === 'tickets' && (
        <VortexBlockShell
          title={t('Consola Operativa de Tickets de Mesa de Ayuda')}
          subtitle="Supervisión de solicitudes de soporte técnico, incidentes críticos y cumplimiento de compromisos SLA."
          headerExtra={
            <div className="flex items-center gap-2">
              <VortexSelect
                size="xs"
                value={statusFilter}
                onChange={(val) => setStatusFilter(val)}
                ariaLabel="Filtrar por estatus"
                options={statusFilterOptions}
              />

              <VortexSelect
                size="xs"
                value={priorityFilter}
                onChange={(val) => setPriorityFilter(val)}
                ariaLabel="Filtrar por prioridad"
                options={priorityFilterOptions}
              />

              <VortexSelect
                size="xs"
                value={moduleFilter}
                onChange={(val) => setModuleFilter(val)}
                ariaLabel="Filtrar por módulo"
                options={moduleFilterOptions}
              />
            </div>
          }
        >
          <VortexEnterpriseDataGrid
            columns={ticketColumns}
            data={tickets}
            title="Tickets Registrados"
          />
        </VortexBlockShell>
      )}

      {activeTab === 'knowledge-base' && (
        <ServiceDeskKnowledgeTab
          articles={articles}
          searchQuery={searchQuery}
          setSearchQuery={setSearchQuery}
          onNewArticleClick={onNewArticleClick}
          onVoteArticle={onVoteArticle}
        />
      )}

      {activeTab === 'preventive' && (
        <VortexBlockShell
          title="Rutinas y Tareas de Mantenimiento Preventivo TI"
          subtitle={t('Calendario y seguimiento de mantenimiento a infraestructura, servidores, bases de datos y respaldos.')}
        >
          <VortexDataTable
            data={preventiveTasks}
            rowKey={(pt) => String(pt.id)}
            emptyMessage="No hay rutinas preventivas programadas."
            columns={createPreventiveTaskColumns()}
          />
        </VortexBlockShell>
      )}

      {activeTab === 'modules' && (
        <VortexBlockShell
          title={t('Matriz de Clasificación de Módulos & SLAs')}
          subtitle="Tiempos de respuesta comprometidos y arquitectos líderes asignados por sistema."
        >
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {modules.map((m) => (
              <div
                key={m.id}
                className="p-4 rounded-xl bg-[color:var(--vtx-bgElevated)] border border-[color:var(--vtx-borderDefault)] space-y-3"
              >
                <div className="flex items-center justify-between">
                  <span className="font-mono text-xs font-bold text-[color:var(--vtx-semanticCryoText)]">{m.moduleCode}</span>
                  <VortexStatusBadge status={m.isActive ? 'SUCCESS' : 'DEFAULT'} labelOverride={m.isActive ? 'Activo' : 'Inactivo'} />
                </div>

                <div>
                  <h4 className="font-bold text-sm text-[var(--vtx-textPrimary)]">{m.moduleName}</h4>
                  <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">{m.description}</p>
                </div>

                <div className="pt-2 border-t border-[color:var(--vtx-borderDefault)] space-y-1.5 text-xs">
                  <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)]">
                    <span>Líder Técnico:</span>
                    <span className="font-medium text-[var(--vtx-textPrimary)]">{m.defaultAssignedLeadEngineer}</span>
                  </div>
                  <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)]">
                    <span>SLA Crítico:</span>
                    <span className="font-mono font-bold text-[color:var(--vtx-semanticCritText)]">{m.defaultSlaHoursCritical} horas</span>
                  </div>
                  <div className="flex items-center justify-between text-[color:var(--vtx-textMuted)]">
                    <span>SLA Estándar:</span>
                    <span className="font-mono text-[color:var(--vtx-semanticOkText)]">{m.defaultSlaHoursStandard} horas</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'service-reports' && (
        <VortexBlockShell
          title={t('Consultas y Reportes Operativos de Mesa de Ayuda')}
          subtitle={t('Acceso centralizado a las consultas de seguimiento de tickets, errores, asignaciones y auditorías.')}
          headerExtra={
            <VortexSelect
              size="sm"
              value={selectedBrowserKey}
              onChange={(val) => setSelectedBrowserKey(val)}
              ariaLabel="Seleccionar Reporte de Mesa de Ayuda"
              options={SERVICE_BROWSER_OPTIONS}
            />
          }
        >
          <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={companyId} />
        </VortexBlockShell>
      )}
    </div>
  );
};
