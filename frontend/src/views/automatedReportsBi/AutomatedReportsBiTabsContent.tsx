import React from 'react';
import { AutomatedReportsBiReportsTabs } from './AutomatedReportsBiReportsTabs';
import { AutomatedReportsBiAnalyticsTabs } from './AutomatedReportsBiAnalyticsTabs';
import {
  AutomatedReportScheduleDto,
  AsyncReportExecutionRequestDto,
  GraphicDashboardGroupDto,
  AnalyticsMetricDefinitionDto,
  NotificationOutboxMessageDto,
  BusinessIntelligenceInsightQueryDto,
} from '../../types/modular-engine';

interface TabsContentProps {
  activeTab: string;
  isDark: boolean;
  selectedCompanyId: number;
  loading: boolean;
  schedules: AutomatedReportScheduleDto[];
  asyncQueue: AsyncReportExecutionRequestDto[];
  dashboardGroups: GraphicDashboardGroupDto[];
  metrics: AnalyticsMetricDefinitionDto[];
  outboxMessages: NotificationOutboxMessageDto[];
  biQueries: BusinessIntelligenceInsightQueryDto[];
  latestBiInsight: BusinessIntelligenceInsightQueryDto | null;
  setLatestBiInsight: (insight: BusinessIntelligenceInsightQueryDto | null) => void;
  setShowScheduleModal: (show: boolean) => void;
  setShowAsyncModal: (show: boolean) => void;
  setShowGroupModal: (show: boolean) => void;
  setShowMetricModal: (show: boolean) => void;
  setShowBiQueryModal: (show: boolean) => void;
  setNewMetricCode: (code: string) => void;
  setNewMetricName: (name: string) => void;
  handleTriggerSchedule: (id: number) => Promise<void>;
  handleDeleteSchedule: (id: number) => Promise<void>;
  handleCancelAsync: (id: number) => Promise<void>;
  handleRetryOutbox: (id: number) => Promise<void>;
}

export const AutomatedReportsBiTabsContent: React.FC<TabsContentProps> = (props) => {
  if (['schedules', 'async', 'dashboards'].includes(props.activeTab)) {
    return (
      <AutomatedReportsBiReportsTabs
        activeTab={props.activeTab}
        isDark={props.isDark}
        selectedCompanyId={props.selectedCompanyId}
        loading={props.loading}
        schedules={props.schedules}
        asyncQueue={props.asyncQueue}
        dashboardGroups={props.dashboardGroups}
        setShowScheduleModal={props.setShowScheduleModal}
        setShowAsyncModal={props.setShowAsyncModal}
        setShowGroupModal={props.setShowGroupModal}
        handleTriggerSchedule={props.handleTriggerSchedule}
        handleDeleteSchedule={props.handleDeleteSchedule}
        handleCancelAsync={props.handleCancelAsync}
      />
    );
  }

  return (
    <AutomatedReportsBiAnalyticsTabs
      activeTab={props.activeTab}
      isDark={props.isDark}
      selectedCompanyId={props.selectedCompanyId}
      metrics={props.metrics}
      outboxMessages={props.outboxMessages}
      biQueries={props.biQueries}
      latestBiInsight={props.latestBiInsight}
      setLatestBiInsight={props.setLatestBiInsight}
      setNewMetricCode={props.setNewMetricCode}
      setNewMetricName={props.setNewMetricName}
      setShowMetricModal={props.setShowMetricModal}
      setShowBiQueryModal={props.setShowBiQueryModal}
      handleRetryOutbox={props.handleRetryOutbox}
    />
  );
};
