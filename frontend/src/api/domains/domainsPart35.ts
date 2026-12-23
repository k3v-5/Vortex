// Vortex ERP - API domainsPart35
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart35 = {
serviceDesk: {
    getDashboardKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ServiceDeskDashboardKpisDto>(
        `/service-desk/dashboard${q}`
      );
    },
    getTickets: async (params?: {
      companyId?: number;
      status?: string;
      priority?: string;
      moduleCategory?: string;
      engineer?: string;
    }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.status) q.set('status', params.status);
      if (params?.priority) q.set('priority', params.priority);
      if (params?.moduleCategory) q.set('moduleCategory', params.moduleCategory);
      if (params?.engineer) q.set('engineer', params.engineer);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ServiceDeskTicketDto[]>(
        `/service-desk/tickets${query}`
      );
    },
    getTicketById: async (id: number) => {
      return request<import('../../types/modular-engine').ServiceDeskTicketDto>(
        `/service-desk/tickets/${id}`
      );
    },
    createTicket: async (payload: import('../../types/modular-engine').CreateTicketRequest) => {
      return request<import('../../types/modular-engine').ServiceDeskTicketDto>(
        '/service-desk/tickets',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    assignTicket: async (id: number, payload: import('../../types/modular-engine').AssignTicketRequest) => {
      return request<import('../../types/modular-engine').ServiceDeskTicketDto>(
        `/service-desk/tickets/${id}/assign`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    resolveTicket: async (id: number, payload: import('../../types/modular-engine').ResolveTicketRequest) => {
      return request<import('../../types/modular-engine').ServiceDeskTicketDto>(
        `/service-desk/tickets/${id}/resolve`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    closeTicket: async (id: number, payload: import('../../types/modular-engine').CloseTicketRequest) => {
      return request<import('../../types/modular-engine').ServiceDeskTicketDto>(
        `/service-desk/tickets/${id}/close`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getWorkBoardTasks: async (params?: { companyId?: number; ticketId?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.ticketId) q.set('ticketId', String(params.ticketId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ServiceDeskTaskDto[]>(
        `/service-desk/workboard${query}`
      );
    },
    createTask: async (payload: import('../../types/modular-engine').CreateTaskRequest) => {
      return request<import('../../types/modular-engine').ServiceDeskTaskDto>(
        '/service-desk/tasks',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    updateTaskKanban: async (
      taskId: number,
      payload: import('../../types/modular-engine').UpdateTaskKanbanRequest
    ) => {
      return request<import('../../types/modular-engine').ServiceDeskTaskDto>(
        `/service-desk/tasks/${taskId}/kanban`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    getKnowledgeArticles: async (params?: { companyId?: number; category?: string; query?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.category) q.set('category', params.category);
      if (params?.query) q.set('query', params.query);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ServiceDeskKnowledgeArticleDto[]>(
        `/service-desk/knowledge-articles${query}`
      );
    },
    createKnowledgeArticle: async (
      payload: import('../../types/modular-engine').CreateKnowledgeArticleRequest
    ) => {
      return request<import('../../types/modular-engine').ServiceDeskKnowledgeArticleDto>(
        '/service-desk/knowledge-articles',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    voteArticleHelpful: async (articleId: number) => {
      return request<{ success: boolean }>(
        `/service-desk/knowledge-articles/${articleId}/vote`,
        {
          method: 'POST',
        }
      );
    },
    getModuleClassifications: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ServiceDeskModuleClassificationDto[]>(
        `/service-desk/module-classifications${q}`
      );
    },
    getPreventiveTasks: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ServiceDeskPreventiveTaskDto[]>(
        `/service-desk/preventive-tasks${q}`
      );
    },
  },
};
