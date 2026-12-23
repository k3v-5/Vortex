import React, { useEffect } from 'react';
import { RefreshCw, PlusCircle, Search, Layers, FileText, AlertTriangle, Lock, XCircle, CheckCircle2 } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  usePodControlState,
  usePodControlOperations,
  PodControlSummaryCards,
  PodControlDossiersTab,
  PodControlDocumentsTab,
  PodControlDiscrepanciesTab,
  PodControlLiberationTab,
  PodControlCreateModal,
  PodControlUploadModal,
  PodControlAuditModal,
  PodControlDiscrepancyModal,
  PodControlResolveModal,
  PodControlLiberateModal,
  PodControlDetailModal,
} from './podControl';

export interface PodControlViewProps {
  companyId?: number;
}

export const PodControlView: React.FC<PodControlViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = usePodControlState(companyId);
  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    summary,
    dossiers,
    selectedDossier,
    setSelectedDossier,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateModal,
    setShowCreateModal,
    showUploadModal,
    setShowUploadModal,
    showAuditModal,
    setShowAuditModal,
    showDiscrepancyModal,
    setShowDiscrepancyModal,
    showResolveModal,
    setShowResolveModal,
    showLiberateModal,
    setShowLiberateModal,
    showDetailModal,
    setShowDetailModal,
    selectedFile,
    setSelectedFile,
    selectedDiscrepancy,
    setSelectedDiscrepancy,
    createForm,
    setCreateForm,
    uploadForm,
    setUploadForm,
    auditForm,
    setAuditForm,
    discrepancyForm,
    setDiscrepancyForm,
    resolveForm,
    setResolveForm,
    liberateForm,
    setLiberateForm,
  } = state;

  const ops = usePodControlOperations(state, companyId);
  const {
    loadDossiers,
    handleCreateDossier,
    handleUploadDocument,
    handleAuditDocument,
    handleRegisterDiscrepancy,
    handleResolveDiscrepancy,
    handleLiberateForBilling,
    filteredDossiers,
  } = ops;

  useEffect(() => {
    setActiveCompanyId(companyId);
    loadDossiers();
    setCreateForm((prev) => ({ ...prev, companyId }));
  }, [companyId]);

  return (
    <PermissionGuard screenKey="Master.PodControlManagement">
      <VortexBlockShell
        blockId="blk-podcontrol"
        code="BIL-09"
        title={t('Mesa de Control POD y Evidencias de Entrega')}
        subtitle={t('Gobernanza de Remisiones Selladas, Tickets de Báscula y Liberación para Facturación')}
        businessRulesKey="Billing.PodControl"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadDossiers}
              loading={loading} disabled={loading}
              icon={RefreshCw}
            >
              {loading ? 'Cargando...' : 'Actualizar'}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={() => setShowCreateModal(true)}
            >
              Nuevo Expediente POD
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-4">
          {error && (
            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-[var(--vtx-semanticCritText)] flex items-center justify-between text-sm">
              <div className="flex items-center gap-2">
                <XCircle className="w-5 h-5 flex-shrink-0" />
                <span>{error}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setError(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {successMsg && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl text-[var(--vtx-semanticOkText)] flex items-center justify-between text-sm">
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
                <span>{successMsg}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMsg(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <PodControlSummaryCards summary={summary} />

          <div className="flex flex-wrap items-center justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-3">
            <VortexTabs
              activeTab={activeTab}
              onChange={(tab) => setActiveTab(tab as any)}
              tabs={[
                { id: 'dossiers', label: `Expedientes POD (${dossiers.length})`, icon: Layers },
                { id: 'documents', label: `Evidencias y Remisiones (${selectedDossier?.files.length || 0})`, icon: FileText },
                { id: 'discrepancies', label: `Discrepancias y Mermas (${selectedDossier?.discrepancies.length || 0})`, icon: AlertTriangle },
                { id: 'liberation', label: 'Liberación Comercial Control', icon: Lock },
              ]}
            />
          </div>

          <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por folio, cliente o destino...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                icon={Search}
              />
            </div>

            <div className="flex items-center gap-1 overflow-x-auto w-full sm:w-auto pb-1 sm:pb-0">
              {['TODOS', 'PENDIENTE', 'AUDITORIA', 'APROBADO', 'DISCREPANCIA', 'RECHAZADO'].map((status) => (
                <VortexButton
                  key={status}
                  size="xs"
                  variant={statusFilter === status ? 'primary' : 'ghost'}
                  onClick={() => setStatusFilter(status)}
                >
                  {status}
                </VortexButton>
              ))}
            </div>
          </div>

          {activeTab === 'dossiers' && (
            <PodControlDossiersTab
              filteredDossiers={filteredDossiers}
              selectedDossier={selectedDossier}
              setSelectedDossier={setSelectedDossier}
              onOpenUpload={(d) => {
                setSelectedDossier(d);
                setUploadForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowUploadModal(true);
              }}
              onOpenDetail={(d) => {
                setSelectedDossier(d);
                setShowDetailModal(true);
              }}
              onOpenDiscrepancy={(d) => {
                setSelectedDossier(d);
                setDiscrepancyForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowDiscrepancyModal(true);
              }}
              onOpenLiberate={(d) => {
                setSelectedDossier(d);
                setLiberateForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowLiberateModal(true);
              }}
            />
          )}

          {activeTab === 'documents' && (
            <PodControlDocumentsTab
              selectedDossier={selectedDossier}
              onOpenUpload={(d) => {
                setUploadForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowUploadModal(true);
              }}
              onOpenAudit={(f) => {
                setSelectedFile(f);
                setAuditForm({
                  documentFileId: f.id,
                  isApproved: true,
                  isLegible: f.isLegible,
                  hasOfficialStamp: f.hasOfficialStamp,
                  hasRecipientSignature: f.hasRecipientSignature,
                  auditNotes: f.auditNotes || 'Cotejo satisfactorio de sellos y firmas.',
                  auditedByUsername: 'auditor_documental',
                });
                setShowAuditModal(true);
              }}
            />
          )}

          {activeTab === 'discrepancies' && (
            <PodControlDiscrepanciesTab
              selectedDossier={selectedDossier}
              onOpenNewDiscrepancy={(d) => {
                setDiscrepancyForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowDiscrepancyModal(true);
              }}
              onOpenResolveDiscrepancy={(disc) => {
                setSelectedDiscrepancy(disc);
                setResolveForm({
                  discrepancyId: disc.id,
                  resolutionNotes: 'Aceptada nota de crédito acordada con el cliente.',
                  resolvedByUsername: 'supervisor_cuentas',
                });
                setShowResolveModal(true);
              }}
            />
          )}

          {activeTab === 'liberation' && (
            <PodControlLiberationTab
              selectedDossier={selectedDossier}
              onOpenLiberate={(d) => {
                setLiberateForm((prev) => ({ ...prev, podTripMasterId: d.id }));
                setShowLiberateModal(true);
              }}
            />
          )}

          <PodControlCreateModal
            isOpen={showCreateModal}
            onClose={() => setShowCreateModal(false)}
            onSubmit={handleCreateDossier}
            createForm={createForm}
            setCreateForm={setCreateForm}
            loading={loading}
          />

          <PodControlUploadModal
            isOpen={showUploadModal}
            onClose={() => setShowUploadModal(false)}
            onSubmit={handleUploadDocument}
            uploadForm={uploadForm}
            setUploadForm={setUploadForm}
            loading={loading}
          />

          <PodControlAuditModal
            isOpen={showAuditModal}
            onClose={() => setShowAuditModal(false)}
            onSubmit={handleAuditDocument}
            auditForm={auditForm}
            setAuditForm={setAuditForm}
            selectedFile={selectedFile}
            loading={loading}
          />

          <PodControlDiscrepancyModal
            isOpen={showDiscrepancyModal}
            onClose={() => setShowDiscrepancyModal(false)}
            onSubmit={handleRegisterDiscrepancy}
            discrepancyForm={discrepancyForm}
            setDiscrepancyForm={setDiscrepancyForm}
            loading={loading}
          />

          <PodControlResolveModal
            isOpen={showResolveModal}
            onClose={() => setShowResolveModal(false)}
            onSubmit={handleResolveDiscrepancy}
            resolveForm={resolveForm}
            setResolveForm={setResolveForm}
            selectedDiscrepancy={selectedDiscrepancy}
            loading={loading}
          />

          <PodControlLiberateModal
            isOpen={showLiberateModal}
            onClose={() => setShowLiberateModal(false)}
            onSubmit={handleLiberateForBilling}
            liberateForm={liberateForm}
            setLiberateForm={setLiberateForm}
            selectedDossier={selectedDossier}
            loading={loading}
          />

          <PodControlDetailModal
            isOpen={showDetailModal}
            onClose={() => setShowDetailModal(false)}
            selectedDossier={selectedDossier}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
