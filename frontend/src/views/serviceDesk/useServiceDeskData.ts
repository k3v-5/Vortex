import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import {
  ServiceDeskDashboardKpisDto,
  ServiceDeskTicketDto,
  ServiceDeskTaskDto,
  ServiceDeskKnowledgeArticleDto,
  ServiceDeskModuleClassificationDto,
  ServiceDeskPreventiveTaskDto,
} from '../../types/modular-engine';

export function useServiceDeskData(companyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [feedback, setFeedback] = useState<{ type: 'ok' | 'err'; text: string } | null>(null);

  const [kpis, setKpis] = useState<ServiceDeskDashboardKpisDto | null>(null);
  const [tickets, setTickets] = useState<ServiceDeskTicketDto[]>([]);
  const [tasks, setTasks] = useState<ServiceDeskTaskDto[]>([]);
  const [articles, setArticles] = useState<ServiceDeskKnowledgeArticleDto[]>([]);
  const [modules, setModules] = useState<ServiceDeskModuleClassificationDto[]>([]);
  const [preventiveTasks, setPreventiveTasks] = useState<ServiceDeskPreventiveTaskDto[]>([]);

  const [statusFilter, setStatusFilter] = useState<string>('');
  const [priorityFilter, setPriorityFilter] = useState<string>('');
  const [moduleFilter, setModuleFilter] = useState<string>('');
  const [searchQuery, setSearchQuery] = useState<string>('');

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [kpiRes, tckRes, tskRes, artRes, modRes, prevRes] = await Promise.all([
        api.serviceDesk.getDashboardKpis(companyId),
        api.serviceDesk.getTickets({
          companyId,
          status: statusFilter || undefined,
          priority: priorityFilter || undefined,
          moduleCategory: moduleFilter || undefined,
        }),
        api.serviceDesk.getWorkBoardTasks({ companyId }),
        api.serviceDesk.getKnowledgeArticles({ companyId, query: searchQuery || undefined }),
        api.serviceDesk.getModuleClassifications(companyId),
        api.serviceDesk.getPreventiveTasks(companyId),
      ]);

      setKpis(kpiRes);
      setTickets(tckRes);
      setTasks(tskRes);
      setArticles(artRes);
      setModules(modRes);
      setPreventiveTasks(prevRes);
    } catch (err: any) {
      setFeedback({ type: 'err', text: err?.message || 'Error al sincronizar datos de Mesa de Ayuda.' });
    } finally {
      setLoading(false);
    }
  }, [companyId, statusFilter, priorityFilter, moduleFilter, searchQuery]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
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
  };
}
