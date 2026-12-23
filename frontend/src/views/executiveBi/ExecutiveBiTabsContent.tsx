import React from 'react';
import { ControlTowerAlertDto, ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { ExecutiveBiTabId } from './types';
import { ExecutiveBiControlTowerTab } from './ExecutiveBiControlTowerTab';
import { ExecutiveBiKpisTab } from './ExecutiveBiKpisTab';
import { ExecutiveBiFinancialTab } from './ExecutiveBiFinancialTab';
import { ExecutiveBiPoliciesTab } from './ExecutiveBiPoliciesTab';

interface ExecutiveBiTabsContentProps {
  activeTab: ExecutiveBiTabId;
  summary: ExecutiveBiSummaryDto | null;
  openResolveModal: (alert: ControlTowerAlertDto) => void;
  onOpenCreateTargetModal: () => void;
}

export const ExecutiveBiTabsContent: React.FC<ExecutiveBiTabsContentProps> = ({
  activeTab,
  summary,
  openResolveModal,
  onOpenCreateTargetModal,
}) => {
  switch (activeTab) {
    case 'control-tower':
      return (
        <ExecutiveBiControlTowerTab
          summary={summary}
          openResolveModal={openResolveModal}
        />
      );
    case 'kpis':
      return (
        <ExecutiveBiKpisTab
          summary={summary}
          onOpenCreateTargetModal={onOpenCreateTargetModal}
        />
      );
    case 'financial':
      return <ExecutiveBiFinancialTab summary={summary} />;
    case 'policies':
      return <ExecutiveBiPoliciesTab summary={summary} />;
    default:
      return null;
  }
};
