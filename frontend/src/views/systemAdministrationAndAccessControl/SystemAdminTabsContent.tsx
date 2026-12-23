import React from 'react';
import { SystemAdminStructureTabs } from './SystemAdminStructureTabs';
import { SystemAdminGovernanceTabs } from './SystemAdminGovernanceTabs';
import { SystemAdminRbacUsersTab } from './SystemAdminRbacUsersTab';
import { SystemAdminRbacMatrixTab } from './SystemAdminRbacMatrixTab';
import {
  SystemModuleItemDto,
  SecurityProfileRoleDto,
  ScreenPonderationWeightDto,
  SystemBroadcastNoticeDto,
  TechnicalDocumentationDto,
  PageVisitAuditLogDto,
  CompanyConfigurationParameterDto,
  WorkflowActiveValidationRuleDto,
  StatusColorPaletteSchemeDto,
} from './types';

interface SystemAdminTabsContentProps {
  activeTab: string;
  isDark: boolean;
  selectedCompanyId: number;
  modules: SystemModuleItemDto[];
  securityProfiles: SecurityProfileRoleDto[];
  screenPonderations: ScreenPonderationWeightDto[];
  notices: SystemBroadcastNoticeDto[];
  technicalDocs: TechnicalDocumentationDto[];
  pageVisits: PageVisitAuditLogDto[];
  parameters: CompanyConfigurationParameterDto[];
  validationRules: WorkflowActiveValidationRuleDto[];
  statusColors: StatusColorPaletteSchemeDto[];
  onOpenModuleModal: () => void;
  onOpenProfileModal: () => void;
  onOpenPonderationModal: () => void;
  onOpenNoticeModal: () => void;
  onOpenTechnicalDocModal: () => void;
  onOpenColorModal: () => void;
  onAcknowledgeNotice: (noticeId: number) => Promise<void>;
  onToggleValidationRule: (code: string, currentStatus: boolean) => Promise<void>;
  onReloadData: () => Promise<void>;
}

export const SystemAdminTabsContent: React.FC<SystemAdminTabsContentProps> = (props) => {
  const { activeTab } = props;

  if (activeTab === 'usuarios_rbac') {
    return (
      <SystemAdminRbacUsersTab
        selectedCompanyId={props.selectedCompanyId}
        isDark={props.isDark}
      />
    );
  }

  if (activeTab === 'matriz_rbac') {
    return (
      <SystemAdminRbacMatrixTab
        selectedCompanyId={props.selectedCompanyId}
        isDark={props.isDark}
      />
    );
  }

  if (
    activeTab === 'jerarquia_modulos' ||
    activeTab === 'perfiles_seguridad' ||
    activeTab === 'ponderacion_pantallas'
  ) {
    return (
      <SystemAdminStructureTabs
        activeTab={activeTab}
        isDark={props.isDark}
        modules={props.modules}
        securityProfiles={props.securityProfiles}
        screenPonderations={props.screenPonderations}
        onOpenModuleModal={props.onOpenModuleModal}
        onOpenProfileModal={props.onOpenProfileModal}
        onOpenPonderationModal={props.onOpenPonderationModal}
      />
    );
  }

  return (
    <SystemAdminGovernanceTabs
      activeTab={activeTab}
      isDark={props.isDark}
      selectedCompanyId={props.selectedCompanyId}
      notices={props.notices}
      technicalDocs={props.technicalDocs}
      pageVisits={props.pageVisits}
      parameters={props.parameters}
      validationRules={props.validationRules}
      statusColors={props.statusColors}
      onOpenNoticeModal={props.onOpenNoticeModal}
      onOpenTechnicalDocModal={props.onOpenTechnicalDocModal}
      onOpenColorModal={props.onOpenColorModal}
      onAcknowledgeNotice={props.onAcknowledgeNotice}
      onToggleValidationRule={props.onToggleValidationRule}
      onReloadData={props.onReloadData}
    />
  );
};
