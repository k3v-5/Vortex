import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import {
  AutomatedReportScheduleDto,
  AsyncReportExecutionRequestDto,
  GraphicDashboardGroupDto,
  AnalyticsMetricDefinitionDto,
  NotificationOutboxMessageDto,
  BusinessIntelligenceInsightQueryDto,
  AutomatedReportsBiKpisDto,
} from '../../types/modular-engine';
import { NotificationFeedback } from './types';

export function useAutomatedReportsBiData() {
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<NotificationFeedback | null>(null);

  const [kpis, setKpis] = useState<AutomatedReportsBiKpisDto | null>(null);
  const [schedules, setSchedules] = useState<AutomatedReportScheduleDto[]>([]);
  const [asyncQueue, setAsyncQueue] = useState<AsyncReportExecutionRequestDto[]>([]);
  const [dashboardGroups, setDashboardGroups] = useState<GraphicDashboardGroupDto[]>([]);
  const [metrics, setMetrics] = useState<AnalyticsMetricDefinitionDto[]>([]);
  const [outboxMessages, setOutboxMessages] = useState<NotificationOutboxMessageDto[]>([]);
  const [biQueries, setBiQueries] = useState<BusinessIntelligenceInsightQueryDto[]>([]);
  const [latestBiInsight, setLatestBiInsight] = useState<BusinessIntelligenceInsightQueryDto | null>(null);

  const showNotification = useCallback((type: 'ok' | 'error', text: string) => {
    setFeedback({ type, text });
    setTimeout(() => setFeedback(null), 5000);
  }, []);

  const clearNotification = useCallback(() => {
    setFeedback(null);
  }, []);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, schRes, asyncRes, grpRes, metRes, outRes, biRes] = await Promise.all([
        api.automatedReportsBi.getKpis(),
        api.automatedReportsBi.getSchedules(),
        api.automatedReportsBi.getAsyncQueue(),
        api.automatedReportsBi.getDashboardGroups(),
        api.automatedReportsBi.getMetrics(),
        api.automatedReportsBi.getOutboxMessages(),
        api.automatedReportsBi.getRecentBiQueries(),
      ]);

      if (kpiRes) setKpis(kpiRes);
      setSchedules(schRes || []);
      setAsyncQueue(asyncRes || []);
      setDashboardGroups(grpRes || []);
      setMetrics(metRes || []);
      setOutboxMessages(outRes || []);
      setBiQueries(biRes || []);
      if (biRes && biRes.length > 0) setLatestBiInsight(biRes[0]);
    } catch {
      showNotification('error', 'Error al cargar los datos analíticos y de reportes.');
    } finally {
      setLoading(false);
    }
  }, [showNotification]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  return {
    loading,
    feedback,
    showNotification,
    clearNotification,
    kpis,
    schedules,
    asyncQueue,
    dashboardGroups,
    metrics,
    outboxMessages,
    biQueries,
    latestBiInsight,
    setLatestBiInsight,
    loadAllData,
  };
}
