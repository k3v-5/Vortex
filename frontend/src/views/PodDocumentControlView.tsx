import React, { useEffect, useMemo } from 'react';
import { RefreshCw, Plus, CheckCircle2, AlertTriangle } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSpinner,
 useVortexI18n, } from '../components/vortex';
import {
  usePodDocumentControlState,
  usePodDocumentControlOperations,
  getPackageColumns,
  getRequirementColumns,
  getProofValidationColumns,
  PodDocumentControlSummaryCards,
  PodDocumentControlPackagesTab,
  PodDocumentControlProofValidationTab,
  PodDocumentControlRequirementsTab,
  PodDocumentControlGroupsTab,
  PodDocumentControlBrowsersAndPickersTab,
  PodDocumentControlPackageModals,
  PodDocumentControlActionModals,
  PodDocumentControlDetailModal,
} from './podDocumentControl';

export interface PodDocumentControlViewProps {
  companyId?: number;
}

export const PodDocumentControlView: React.FC<PodDocumentControlViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const companyId = propCompanyId || getActiveCompanyId() || 1;
  const state = usePodDocumentControlState();
  const operations = usePodDocumentControlOperations(state, companyId);

  const {
    activeTab,
    setActiveTab,
    loading,
    summary,
    packages,
    clientRequirements,
    attachmentGroups,
    setSelectedPackageId,
    packageDetail,
    loadingDetail,
    showPackageModal,
    setShowPackageModal,
    showUploadModal,
    setShowUploadModal,
    showValidateModal,
    setShowValidateModal,
    showReleaseModal,
    setShowReleaseModal,
    showRequirementModal,
    setShowRequirementModal,
    showGroupModal,
    setShowGroupModal,
    showDetailModal,
    setShowDetailModal,
    selectedProof,
    setSelectedProof,
    statusMessage,
    setStatusMessage,
    packageForm,
    setPackageForm,
    uploadForm,
    setUploadForm,
    validateForm,
    setValidateForm,
    releaseForm,
    setReleaseForm,
    reqForm,
    setReqForm,
    groupForm,
    setGroupForm,
  } = state;

  useEffect(() => {
    operations.loadAllData();
  }, [companyId]);

  const handleOpenDetail = (id: number) => {
    setSelectedPackageId(id);
    setShowDetailModal(true);
    operations.loadPackageDetail(id);
  };

  const handleOpenUpload = (id: number) => {
    setSelectedPackageId(id);
    setShowUploadModal(true);
  };

  const handleValidateProof = (proof: any) => {
    setSelectedProof(proof);
    setShowValidateModal(true);
  };

  const packageColumns = useMemo(
    () => getPackageColumns(handleOpenDetail, handleOpenUpload),
    []
  );

  const requirementColumns = useMemo(
    () => getRequirementColumns(),
    []
  );

  const proofColumns = useMemo(
    () => getProofValidationColumns(handleValidateProof),
    []
  );

  const tabs = [
    { id: 'active-packages', label: 'Expedientes de Viaje' },
    { id: 'proof-validation', label: 'Auditoría & Dictamen POD' },
    { id: 'client-requirements', label: 'Requisitos por Cliente' },
    { id: 'attachment-groups', label: 'Grupos de Adjunto' },
    { id: 'browsers-lookups', label: 'Explorador y Selectores' },
  ];

  return (
    <PermissionGuard screenKey="Fleet.TripdocumentpackageManagement">
      <VortexBlockShell
        blockId="blk-pod-doc-control"
        code="BIL-10"
        title={t('Mesa de Control Documental y Evidencias POD')}
        subtitle={t('Gestión integral de evidencias digitales de entrega, remisiones selladas, tickets de báscula y liberación para facturación')}
        businessRulesKey="Billing.PodDocumentControl"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexButton
              variant="secondary"
              onClick={operations.loadAllData}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={() => setShowPackageModal(true)}
              icon={Plus}
            >
              Nuevo Expediente
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {statusMessage && (
            <div
              className={`p-4 rounded-lg flex items-center justify-between border ${
                statusMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2">
                {statusMessage.type === 'success' ? (
                  <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
                ) : (
                  <AlertTriangle className="w-5 h-5 flex-shrink-0" />
                )}
                <span className="text-sm font-medium">{statusMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setStatusMessage(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <PodDocumentControlSummaryCards summary={summary} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          {loading && !packages.length ? (
            <div className="p-12 flex justify-center items-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <>
              {activeTab === 'active-packages' && (
                <PodDocumentControlPackagesTab
                  packages={packages}
                  columns={packageColumns}
                  onOpenNewPackageModal={() => setShowPackageModal(true)}
                />
              )}

              {activeTab === 'proof-validation' && (
                <PodDocumentControlProofValidationTab
                  packages={packages}
                  onInspectPackage={handleOpenDetail}
                />
              )}

              {activeTab === 'client-requirements' && (
                <PodDocumentControlRequirementsTab
                  requirements={clientRequirements}
                  columns={requirementColumns}
                  onOpenNewRequirementModal={() => setShowRequirementModal(true)}
                />
              )}

              {activeTab === 'attachment-groups' && (
                <PodDocumentControlGroupsTab
                  groups={attachmentGroups}
                  onOpenNewGroupModal={() => setShowGroupModal(true)}
                />
              )}

              {activeTab === 'browsers-lookups' && (
                <PodDocumentControlBrowsersAndPickersTab
                  companyId={companyId}
                />
              )}
            </>
          )}

          <PodDocumentControlPackageModals
            showPackageModal={showPackageModal}
            setShowPackageModal={setShowPackageModal}
            packageForm={packageForm}
            setPackageForm={setPackageForm}
            onCreatePackage={operations.handleCreateOrUpdatePackage}
            showUploadModal={showUploadModal}
            setShowUploadModal={setShowUploadModal}
            uploadForm={uploadForm}
            setUploadForm={setUploadForm}
            onUploadProof={operations.handleUploadProof}
            showReleaseModal={showReleaseModal}
            setShowReleaseModal={setShowReleaseModal}
            releaseForm={releaseForm}
            setReleaseForm={setReleaseForm}
            onReleasePackage={operations.handleReleasePackage}
          />

          <PodDocumentControlActionModals
            showValidateModal={showValidateModal}
            setShowValidateModal={setShowValidateModal}
            validateForm={validateForm}
            setValidateForm={setValidateForm}
            selectedProof={selectedProof}
            onValidateProof={operations.handleValidateProof}
            showRequirementModal={showRequirementModal}
            setShowRequirementModal={setShowRequirementModal}
            reqForm={reqForm}
            setReqForm={setReqForm}
            onConfigureRequirement={operations.handleConfigureRequirement}
            showGroupModal={showGroupModal}
            setShowGroupModal={setShowGroupModal}
            groupForm={groupForm}
            setGroupForm={setGroupForm}
            onManageGroup={operations.handleManageGroup}
          />

          <PodDocumentControlDetailModal
            isOpen={showDetailModal}
            onClose={() => setShowDetailModal(false)}
            loadingDetail={loadingDetail}
            packageDetail={packageDetail}
            proofColumns={proofColumns}
            onOpenUploadModal={() => setShowUploadModal(true)}
            onOpenReleaseModal={() => setShowReleaseModal(true)}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default PodDocumentControlView;
