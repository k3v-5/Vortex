import React, { useState, useEffect } from 'react';
import {
  Building,
  ShieldCheck,
  AlertTriangle,
  Radio,
  PowerOff,
  Plus,
  RefreshCw,
  AlertOctagon,
  CheckCircle2,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { getClaimColumns, getEngineCutColumns } from './securityRiskColumns';
import { SecurityRiskSummaryCards } from './SecurityRiskSummaryCards';
import { useSecurityRiskData } from './useSecurityRiskData';
import { useSecurityRiskOperations } from './useSecurityRiskOperations';
import { CreateClaimModal, UpdateClaimStatusModal } from './SecurityRiskClaimModals';
import {
  CreateEscortModal,
  RequestEngineCutModal,
  RestoreEngineCutModal,
} from './SecurityRiskEscortAndEngineModals';
import { SecurityRiskTabsContent } from './SecurityRiskTabsContent';

export interface SecurityAndRiskManagementViewProps {
  companyId?: number;
}

export const SecurityAndRiskManagementView: React.FC<SecurityAndRiskManagementViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const { tokens } = useVortexTheme();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<'claims' | 'escorts' | 'engineCuts'>('claims');

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const {
    loading,
    setLoading,
    dashboardSummary,
    claims,
    escorts,
    engineCuts,
    statusFilter,
    setStatusFilter,
    statusMessage,
    setStatusMessage,
    loadData,
  } = useSecurityRiskData(selectedCompanyId);

  const {
    showClaimModal,
    setShowClaimModal,
    showStatusModal,
    setShowStatusModal,
    selectedClaimForStatus,
    claimStatusForm,
    setClaimStatusForm,
    showEscortModal,
    setShowEscortModal,
    showEngineCutModal,
    setShowEngineCutModal,
    showRestoreModal,
    setShowRestoreModal,
    selectedEngineCutForRestore,
    restoreReason,
    setRestoreReason,
    newClaim,
    setNewClaim,
    newEscort,
    setNewEscort,
    newEngineCut,
    setNewEngineCut,
    handleCreateClaim,
    handleUpdateClaimStatus,
    handleCreateEscort,
    handleIncrementCheckpoint,
    handleRequestEngineCut,
    handleRestoreEngineCut,
    handleOpenStatusModal,
    handleOpenRestoreModal,
  } = useSecurityRiskOperations({
    selectedCompanyId,
    setLoading,
    setStatusMessage,
    loadData,
  });

  const claimColumns = getClaimColumns({
    tokens,
    onManageClaim: handleOpenStatusModal,
  });

  const engineCutColumns = getEngineCutColumns({
    tokens,
    onRestoreCut: handleOpenRestoreModal,
  });

  const dynamicCompanyOptions = availableCompanies.map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const currentCompanyName = availableCompanies.find((c) => c.id === selectedCompanyId)?.name || 'Vortex Transportes';

  const tabsConfig = [
    { id: 'claims', label: `Siniestros e Incidencias en Ruta (${claims.length})`, icon: AlertOctagon },
    { id: 'escorts', label: `Custodias Armadas y Satelitales (${escorts.length})`, icon: Radio },
    { id: 'engineCuts', label: `Protocolos de Paro de Motor IoT (${engineCuts.length})`, icon: PowerOff },
  ];

  return (
    <VortexBlockShell
      blockId="blk-security-risk"
      code="FLT-26"
      title="Seguridad Patrimonial, Riesgo y Prevención de Siniestros"
      subtitle={t('Gestión de siniestros viales, custodias armadas en corredores de alto riesgo y protocolos de paro de motor')}
      businessRulesKey="Fleet.SecurityAndRisk"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                aria-label="Seleccionar Empresa"
                value={String(selectedCompanyId)}
                options={dynamicCompanyOptions}
                onChange={(val) => handleCompanyChange(Number(val))}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {currentCompanyName}
              </span>
            </div>
          )}

          <VortexButton
            variant="danger"
            size="sm"
            onClick={() => setShowClaimModal(true)}
          >
            <Plus className="w-4 h-4 mr-1" />
            Reportar Siniestro
          </VortexButton>

          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setShowEscortModal(true)}
          >
            <ShieldCheck className="w-4 h-4 mr-1" />
            Programar Custodia
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowEngineCutModal(true)}
          >
            <PowerOff className="w-4 h-4 mr-1" />
            Paro de Motor
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadData}
            disabled={loading}
            className="flex items-center gap-1.5"
            title="Recargar bitácora de seguridad"
          >
            <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-6">
        {statusMessage && (
          <div
            className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
            style={{
              backgroundColor: statusMessage.type === 'error' ? tokens.semanticCritBg : tokens.semanticOkBg,
              borderColor: statusMessage.type === 'error' ? tokens.semanticCritBorder : tokens.semanticOkBorder,
              color: statusMessage.type === 'error' ? tokens.semanticCritText : tokens.semanticOkText,
            }}
          >
            <div className="flex items-center gap-2">
              {statusMessage.type === 'error' ? <AlertTriangle className="w-4 h-4 shrink-0" /> : <CheckCircle2 className="w-4 h-4 shrink-0" />}
              <span className="font-semibold">{statusMessage.text}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setStatusMessage(null)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <SecurityRiskSummaryCards summary={dashboardSummary} />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChangeTab={(tabId) => setActiveTab(tabId as 'claims' | 'escorts' | 'engineCuts')}
        />

        <SecurityRiskTabsContent
          activeTab={activeTab}
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          claims={claims}
          escorts={escorts}
          engineCuts={engineCuts}
          claimColumns={claimColumns}
          engineCutColumns={engineCutColumns}
          onIncrementCheckpoint={handleIncrementCheckpoint}
        />

        <CreateClaimModal
          isOpen={showClaimModal}
          onClose={() => setShowClaimModal(false)}
          newClaim={newClaim}
          setNewClaim={setNewClaim}
          onSubmit={handleCreateClaim}
          loading={loading}
        />

        <UpdateClaimStatusModal
          isOpen={showStatusModal}
          onClose={() => setShowStatusModal(false)}
          claim={selectedClaimForStatus}
          form={claimStatusForm}
          setForm={setClaimStatusForm}
          onSubmit={handleUpdateClaimStatus}
          loading={loading}
        />

        <CreateEscortModal
          isOpen={showEscortModal}
          onClose={() => setShowEscortModal(false)}
          newEscort={newEscort}
          setNewEscort={setNewEscort}
          onSubmit={handleCreateEscort}
          loading={loading}
        />

        <RequestEngineCutModal
          isOpen={showEngineCutModal}
          onClose={() => setShowEngineCutModal(false)}
          newEngineCut={newEngineCut}
          setNewEngineCut={setNewEngineCut}
          onSubmit={handleRequestEngineCut}
          loading={loading}
        />

        <RestoreEngineCutModal
          isOpen={showRestoreModal}
          onClose={() => setShowRestoreModal(false)}
          selectedEngineCut={selectedEngineCutForRestore}
          restoreReason={restoreReason}
          setRestoreReason={setRestoreReason}
          onSubmit={handleRestoreEngineCut}
          loading={loading}
        />
      </div>
    </VortexBlockShell>
  );
};

export default SecurityAndRiskManagementView;
