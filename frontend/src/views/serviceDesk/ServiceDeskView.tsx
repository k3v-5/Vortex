import React, { useState, useEffect } from 'react';
import { Plus, RefreshCw, Building } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import { ServiceDeskViewProps } from './types';
import { createTicketColumns } from './serviceDeskColumns';
import { ServiceDeskSummaryCards } from './ServiceDeskSummaryCards';
import { useServiceDeskData } from './useServiceDeskData';
import { useServiceDeskOperations } from './useServiceDeskOperations';
import {
  CreateTicketModal,
  AssignTicketModal,
  ResolveTicketModal,
  TicketDetailModal,
} from './ServiceDeskIncidentModals';
import {
  CloseTicketModal,
  CreateTaskModal,
  CreateArticleModal,
} from './ServiceDeskSlaModals';
import { ServiceDeskTabsContent } from './ServiceDeskTabsContent';

export const ServiceDeskView: React.FC<ServiceDeskViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t: vt } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [companyId, setCompanyId] = useState<number>(propCompanyId ?? getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<string>('workboard');
  const [selectedBrowserKey, setSelectedBrowserKey] = useState<string>('brw-seguimiento-tickets');

  const dynamicCompanyOptions = availableCompanies && availableCompanies.length > 0
    ? availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` }))
    : [{ value: String(companyId), label: `Empresa ${companyId}` }];

  const handleCompanyChange = async (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const {
    feedback,
    setFeedback,
    kpis,
    tickets,
    tasks,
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
    loadData,
  } = useServiceDeskData(companyId);

  const operations = useServiceDeskOperations({
    companyId,
    userName: user?.fullName || user?.username,
    userEmail: user?.email,
    onRefresh: loadData,
    setFeedback,
  });

  const ticketColumns = createTicketColumns({
    onView: (t) => {
      operations.setSelectedTicket(t);
      operations.setShowDetailModal(true);
    },
    onAssign: (t) => {
      operations.setSelectedTicket(t);
      operations.setShowAssignModal(true);
    },
    onResolve: (t) => {
      operations.setSelectedTicket(t);
      operations.setShowResolveModal(true);
    },
    onClose: (t) => {
      operations.setSelectedTicket(t);
      operations.setShowCloseModal(true);
    },
  });

  return (
    <VortexBlockShell
      blockId="blk-servicedesk"
      code="MST-19"
      title={vt('Mesa de Ayuda TI y Soporte Técnico')}
      subtitle={vt('Gestión técnica integral de incidencias, tablero Kanban, control de SLAs y Base de Conocimiento')}
      businessRulesKey="Master.ServiceDesk"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(companyId)}
                options={dynamicCompanyOptions}
                onChange={(val) => handleCompanyChange(Number(val))}
                ariaLabel="Seleccionar empresa"
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {dynamicCompanyOptions.find((c) => c.value === String(companyId))?.label || `Empresa ${companyId}`}
              </span>
            </div>
          )}

          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={loadData}
          >
            
            {vt('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={() => operations.setShowCreateTicketModal(true)}
          >
            Nuevo Ticket
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {feedback && (
          <div
            className={`p-3 rounded-lg text-sm flex items-center justify-between border ${
              feedback.type === 'ok'
                ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border-[color:var(--vtx-semanticOkBorder)]'
                : 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border-[color:var(--vtx-semanticCritBorder)]'
            }`}
          >
            <span>{feedback.text}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setFeedback(null)}
            >
              
              {vt('Cerrar')}
            </VortexButton>
          </div>
        )}

        <ServiceDeskSummaryCards kpis={kpis} />

        <ServiceDeskTabsContent
          companyId={companyId}
          activeTab={activeTab}
          setActiveTab={setActiveTab}
          tasks={tasks}
          tickets={tickets}
          ticketColumns={ticketColumns}
          articles={articles}
          modules={modules}
          preventiveTasks={preventiveTasks}
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          priorityFilter={priorityFilter}
          setPriorityFilter={setPriorityFilter}
          moduleFilter={moduleFilter}
          setModuleFilter={setModuleFilter}
          searchQuery={searchQuery}
          setSearchQuery={setSearchQuery}
          selectedBrowserKey={selectedBrowserKey}
          setSelectedBrowserKey={setSelectedBrowserKey}
          onNewTaskClick={() => operations.setShowCreateTaskModal(true)}
          onNewArticleClick={() => operations.setShowCreateArticleModal(true)}
          onMoveKanban={operations.handleMoveKanban}
          onVoteArticle={operations.handleVoteArticle}
        />

        <CreateTicketModal
          isOpen={operations.showCreateTicketModal}
          onClose={() => operations.setShowCreateTicketModal(false)}
          form={operations.newTicketForm}
          setForm={operations.setNewTicketForm}
          onSubmit={operations.handleCreateTicket}
        />

        <AssignTicketModal
          isOpen={operations.showAssignModal}
          onClose={() => operations.setShowAssignModal(false)}
          ticket={operations.selectedTicket}
          form={operations.assignForm}
          setForm={operations.setAssignForm}
          onSubmit={operations.handleAssignTicket}
        />

        <ResolveTicketModal
          isOpen={operations.showResolveModal}
          onClose={() => operations.setShowResolveModal(false)}
          ticket={operations.selectedTicket}
          form={operations.resolveForm}
          setForm={operations.setResolveForm}
          onSubmit={operations.handleResolveTicket}
        />

        <CloseTicketModal
          isOpen={operations.showCloseModal}
          onClose={() => operations.setShowCloseModal(false)}
          ticket={operations.selectedTicket}
          form={operations.closeForm}
          setForm={operations.setCloseForm}
          onSubmit={operations.handleCloseTicket}
        />

        <CreateTaskModal
          isOpen={operations.showCreateTaskModal}
          onClose={() => operations.setShowCreateTaskModal(false)}
          tickets={tickets}
          form={operations.newTaskForm}
          setForm={operations.setNewTaskForm}
          onSubmit={operations.handleCreateTask}
        />

        <CreateArticleModal
          isOpen={operations.showCreateArticleModal}
          onClose={() => operations.setShowCreateArticleModal(false)}
          form={operations.newArticleForm}
          setForm={operations.setNewArticleForm}
          onSubmit={operations.handleCreateArticle}
        />

        <TicketDetailModal
          isOpen={operations.showDetailModal}
          onClose={() => operations.setShowDetailModal(false)}
          ticket={operations.selectedTicket}
        />
      </div>
    </VortexBlockShell>
  );
};

export default ServiceDeskView;
