import React, { useState, useEffect } from 'react';
import {
  RefreshCw,
  KeyRound,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useVortexTheme } from '../../components/vortex/VortexThemeContext';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { SYSTEM_ADMIN_TABS, SystemAdministrationAndAccessControlViewProps } from './types';
import { SystemAdminSummaryCards } from './SystemAdminSummaryCards';
import { useSystemAdminData } from './useSystemAdminData';
import { useSystemAdminOperations } from './useSystemAdminOperations';
import { SystemAdminHierarchyAndRbacModals } from './SystemAdminHierarchyAndRbacModals';
import { SystemAdminNoticeAndDocModals } from './SystemAdminNoticeAndDocModals';
import { SystemAdminTabsContent } from './SystemAdminTabsContent';

export const SystemAdministrationAndAccessControlView: React.FC<SystemAdministrationAndAccessControlViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<string>('usuarios_rbac');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const {
    kpis,
    modules,
    securityProfiles,
    screenPonderations,
    notices,
    technicalDocs,
    pageVisits,
    parameters,
    validationRules,
    statusColors,
    error,
    setError,
    loadData,
  } = useSystemAdminData(selectedCompanyId);

  const operations = useSystemAdminOperations(selectedCompanyId, loadData, setError);

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    availableCompanies?.[0]?.name ||
    'Vortex Transportes';

  return (
    <PermissionGuard screenKey="Master.UserBrowser">
      <VortexBlockShell
        blockId="blk-systemadministrationandaccesscontrol"
        code="MST-21"
        title={t('Administración Central del Sistema y Control de Accesos')}
        subtitle={t('Gobernanza TI · Jerarquía Modular, Perfiles RBAC, Criticidad Operativa, Comunicados y Parámetros Globales')}
        businessRulesKey="Master.SystemAdministrationAndAccessControl"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && companyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => {
                operations.setPasswordRecoveryResult(null);
                operations.setIsPasswordRecoveryModalOpen(true);
              }}
              icon={KeyRound}
            >
              Recuperar Contraseña
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Administración del Sistema')}
              message={error}
              onRetry={loadData}
            />
          )}

          <SystemAdminSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={SYSTEM_ADMIN_TABS}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId)}
          />

          <SystemAdminTabsContent
            activeTab={activeTab}
            isDark={isDark}
            selectedCompanyId={selectedCompanyId}
            modules={modules}
            securityProfiles={securityProfiles}
            screenPonderations={screenPonderations}
            notices={notices}
            technicalDocs={technicalDocs}
            pageVisits={pageVisits}
            parameters={parameters}
            validationRules={validationRules}
            statusColors={statusColors}
            onOpenModuleModal={() => operations.setIsModuleModalOpen(true)}
            onOpenProfileModal={() => operations.setIsProfileModalOpen(true)}
            onOpenPonderationModal={() => operations.setIsPonderationModalOpen(true)}
            onOpenNoticeModal={() => operations.setIsNoticeModalOpen(true)}
            onOpenTechnicalDocModal={() => operations.setIsTechnicalDocModalOpen(true)}
            onOpenColorModal={() => operations.setIsColorModalOpen(true)}
            onAcknowledgeNotice={operations.handleAcknowledgeNotice}
            onToggleValidationRule={operations.handleToggleValidationRule}
            onReloadData={loadData}
          />

          <SystemAdminHierarchyAndRbacModals
            isModuleModalOpen={operations.isModuleModalOpen}
            setIsModuleModalOpen={operations.setIsModuleModalOpen}
            moduleForm={operations.moduleForm}
            setModuleForm={operations.setModuleForm}
            handleCreateModule={operations.handleCreateModule}
            isProfileModalOpen={operations.isProfileModalOpen}
            setIsProfileModalOpen={operations.setIsProfileModalOpen}
            profileForm={operations.profileForm}
            setProfileForm={operations.setProfileForm}
            handleCreateProfile={operations.handleCreateProfile}
            isPonderationModalOpen={operations.isPonderationModalOpen}
            setIsPonderationModalOpen={operations.setIsPonderationModalOpen}
            ponderationForm={operations.ponderationForm}
            setPonderationForm={operations.setPonderationForm}
            handleCreatePonderation={operations.handleCreatePonderation}
          />

          <SystemAdminNoticeAndDocModals
            isNoticeModalOpen={operations.isNoticeModalOpen}
            setIsNoticeModalOpen={operations.setIsNoticeModalOpen}
            noticeForm={operations.noticeForm}
            setNoticeForm={operations.setNoticeForm}
            handleCreateNotice={operations.handleCreateNotice}
            isTechnicalDocModalOpen={operations.isTechnicalDocModalOpen}
            setIsTechnicalDocModalOpen={operations.setIsTechnicalDocModalOpen}
            technicalDocForm={operations.technicalDocForm}
            setTechnicalDocForm={operations.setTechnicalDocForm}
            handleCreateTechnicalDoc={operations.handleCreateTechnicalDoc}
            isColorModalOpen={operations.isColorModalOpen}
            setIsColorModalOpen={operations.setIsColorModalOpen}
            colorForm={operations.colorForm}
            setColorForm={operations.setColorForm}
            handleCreateColor={operations.handleCreateColor}
            isPasswordRecoveryModalOpen={operations.isPasswordRecoveryModalOpen}
            setIsPasswordRecoveryModalOpen={operations.setIsPasswordRecoveryModalOpen}
            passwordRecoveryForm={operations.passwordRecoveryForm}
            setPasswordRecoveryForm={operations.setPasswordRecoveryForm}
            passwordRecoveryResult={operations.passwordRecoveryResult}
            setPasswordRecoveryResult={operations.setPasswordRecoveryResult}
            handlePasswordRecovery={operations.handlePasswordRecovery}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default SystemAdministrationAndAccessControlView;
