import React, { useMemo } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../../api/client';
import {
  ShieldCheck,
  User,
  Mail,
  FolderArchive,
  Building2,
  MapPin,
  KeyRound,
  RefreshCw,
  Building,
} from 'lucide-react';
import {
  CorporateSecurityAndUserCredentialsViewProps,
  CorporateSecurityTab,
} from './corporateSecurityTypes';
import { useCorporateSecurity } from './useCorporateSecurity';
import { getEmailColumns, getShareholderColumns } from './corporateSecurityColumns';
import { CorporateSecuritySummaryCards } from './CorporateSecuritySummaryCards';
import { CorporateSecurityPasswordsTab } from './CorporateSecurityPasswordsTab';
import { CorporateSecurityProfileTab } from './CorporateSecurityProfileTab';
import { CorporateSecurityEmailsTab } from './CorporateSecurityEmailsTab';
import { CorporateSecurityFilesTab } from './CorporateSecurityFilesTab';
import { CorporateSecurityShareholdersTab } from './CorporateSecurityShareholdersTab';
import { CorporateSecurityBranchesTab } from './CorporateSecurityBranchesTab';
import { CorporateSecurityModalsPart1 } from './CorporateSecurityModalsPart1';
import { CorporateSecurityModalsPart2 } from './CorporateSecurityModalsPart2';

export const CorporateSecurityAndUserCredentialsView: React.FC<
  CorporateSecurityAndUserCredentialsViewProps
> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const state = useCorporateSecurity(companyId);

  const emailColumns = useMemo(() => getEmailColumns(), []);
  const shareholderColumns = useMemo(() => getShareholderColumns(), []);

  const tabs = useMemo(
    () => [
      { id: 'seguridad_contrasenas', label: 'Seguridad y Credenciales', icon: ShieldCheck },
      { id: 'mi_perfil', label: 'Mi Perfil Ejecutivo', icon: User },
      { id: 'mensajeria_correos', label: 'Mensajería y Notificaciones', icon: Mail },
      { id: 'repositorio_archivos', label: 'Repositorio Multimedia y FTP', icon: FolderArchive },
      { id: 'accionistas_gobierno', label: 'Gobierno y Accionistas', icon: Building2 },
      { id: 'bases_sucursales', label: 'Bases y Sucursales', icon: MapPin },
    ],
    []
  );

  if (state.loading && !state.kpis) {
    return (
      <div className="flex h-96 items-center justify-center">
        <VortexSpinner label="Cargando consola de seguridad corporativa y gobierno..." />
      </div>
    );
  }

  return (
    <PermissionGuard screenKey="Executive.UsersecuritycredentialManagement">
      <VortexBlockShell
        blockId="blk-corporatesecurityandcredentials"
        code="SEC-01"
        title="Seguridad Corporativa, Perfil y Gobierno Organizacional"
        subtitle={t('Gestión de credenciales de acceso, personalización de usuario, mensajería transaccional SMTP, repositorio digital y estructura corporativa')}
        businessRulesKey="Security.CorporateSecurity"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {state.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(state.selectedCompanyId)}
                  onChange={(val) => state.handleCompanyChange(Number(val))}
                  options={state.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.currentCompanyName}</span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              icon={RefreshCw}
              onClick={state.loadData}
              loading={state.loading} disabled={state.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              icon={KeyRound}
              onClick={() => state.setShowPasswordModal(true)}
            >
              
              {t('Cambiar Contraseña')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(state.error || state.actionError) && (
            <VortexErrorState
              title={t('Error en Seguridad Corporativa')}
              message={state.error || state.actionError || ''}
              onRetry={state.loadData}
            />
          )}

          {state.actionSuccess && (
            <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-sm font-medium">
              {state.actionSuccess}
            </div>
          )}

          <CorporateSecuritySummaryCards kpis={state.kpis} />

          <VortexTabs
            tabs={tabs}
            activeTab={state.activeTab}
            onChange={(tabId) => state.setActiveTab(tabId as CorporateSecurityTab)}
          />

          {state.activeTab === 'seguridad_contrasenas' && (
            <CorporateSecurityPasswordsTab
              setShowResetModal={state.setShowResetModal}
              generatedToken={state.generatedToken}
              tokenInput={state.tokenInput}
              setTokenInput={state.setTokenInput}
              tokenValidationMessage={state.tokenValidationMessage}
              handleGenerateToken={state.handleGenerateToken}
              handleValidateToken={state.handleValidateToken}
              handleUnlockUser={state.handleUnlockUser}
            />
          )}

          {state.activeTab === 'mi_perfil' && (
            <CorporateSecurityProfileTab
              profile={state.profile}
              profileForm={state.profileForm}
              setProfileForm={state.setProfileForm}
              profileSuccessMessage={state.profileSuccessMessage}
              handleUpdateProfile={state.handleUpdateProfile}
            />
          )}

          {state.activeTab === 'mensajeria_correos' && (
            <CorporateSecurityEmailsTab
              emails={state.emails}
              emailColumns={emailColumns}
              setShowEmailModal={state.setShowEmailModal}
            />
          )}

          {state.activeTab === 'repositorio_archivos' && (
            <CorporateSecurityFilesTab
              files={state.files}
              setShowUploadModal={state.setShowUploadModal}
              setSelectedFilePreview={state.setSelectedFilePreview}
            />
          )}

          {state.activeTab === 'accionistas_gobierno' && (
            <CorporateSecurityShareholdersTab
              shareholders={state.shareholders}
              shareholderColumns={shareholderColumns}
              setShowShareholderModal={state.setShowShareholderModal}
            />
          )}

          {state.activeTab === 'bases_sucursales' && (
            <CorporateSecurityBranchesTab
              branches={state.branches}
              setShowBranchModal={state.setShowBranchModal}
            />
          )}

          <CorporateSecurityModalsPart1
            showPasswordModal={state.showPasswordModal}
            setShowPasswordModal={state.setShowPasswordModal}
            passwordForm={state.passwordForm}
            setPasswordForm={state.setPasswordForm}
            handleChangePassword={state.handleChangePassword}
            showResetModal={state.showResetModal}
            setShowResetModal={state.setShowResetModal}
            resetForm={state.resetForm}
            setResetForm={state.setResetForm}
            handleAdminResetPassword={state.handleAdminResetPassword}
            showEmailModal={state.showEmailModal}
            setShowEmailModal={state.setShowEmailModal}
            emailForm={state.emailForm}
            setEmailForm={state.setEmailForm}
            handleSendEmail={state.handleSendEmail}
          />

          <CorporateSecurityModalsPart2
            showUploadModal={state.showUploadModal}
            setShowUploadModal={state.setShowUploadModal}
            uploadForm={state.uploadForm}
            setUploadForm={state.setUploadForm}
            handleRegisterFile={state.handleRegisterFile}
            showShareholderModal={state.showShareholderModal}
            setShowShareholderModal={state.setShowShareholderModal}
            shareholderForm={state.shareholderForm}
            setShareholderForm={state.setShareholderForm}
            handleCreateShareholder={state.handleCreateShareholder}
            showBranchModal={state.showBranchModal}
            setShowBranchModal={state.setShowBranchModal}
            branchForm={state.branchForm}
            setBranchForm={state.setBranchForm}
            handleCreateBranch={state.handleCreateBranch}
            selectedFilePreview={state.selectedFilePreview}
            setSelectedFilePreview={state.setSelectedFilePreview}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CorporateSecurityAndUserCredentialsView;
