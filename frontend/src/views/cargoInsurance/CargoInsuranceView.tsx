import React, { useState, useEffect } from 'react';
import {
  ShieldCheck,
  FileText,
  AlertTriangle,
  RefreshCw,
  X,
  CheckCircle,
  CreditCard,
  Building,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { CargoInsuranceViewProps, CargoInsuranceTabType } from './types';
import { CargoInsuranceSummaryCards } from './CargoInsuranceSummaryCards';
import { useCargoInsuranceData } from './useCargoInsuranceData';
import { useCargoInsuranceOperations } from './useCargoInsuranceOperations';
import { CargoInsuranceTabsContent } from './CargoInsuranceTabsContent';
import { CargoInsuranceModals } from './CargoInsuranceModals';

export const CargoInsuranceView: React.FC<CargoInsuranceViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [activeTab, setActiveTab] = useState<CargoInsuranceTabType>('policies');
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    'Vortex Transportes';

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId]);

  const {
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    dashboardSummary,
    policies,
    siniestros,
    claims,
    indemnifications,
    loadData,
  } = useCargoInsuranceData(selectedCompanyId);

  const ops = useCargoInsuranceOperations({
    selectedCompanyId,
    loadData,
    setLoading,
    setError,
    setSuccessMessage,
  });

  return (
    <VortexBlockShell
      blockId="blk-cargoinsurance"
      code="MST-INS-01"
      title="Seguros de Carga, Pólizas y Siniestros"
      subtitle={t('Gobernanza y Gestión de Riesgos · Pólizas de Seguro, Siniestralidad Vial, Dictámenes de Ajustador y Deducibles')}
      businessRulesKey="Master.CargoInsurance"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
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
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {activeCompanyName}
              </span>
            </div>
          )}

          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={loadData}
            loading={loading}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <div className="bg-[var(--vtx-semanticCritBg)] border-l-4 border-[var(--vtx-semanticCritBorder)] p-4 rounded-r-lg flex items-center justify-between">
            <div className="flex items-center gap-3">
              <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              <span className="text-sm text-[var(--vtx-semanticCritText)] font-medium">{error}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="sm"
              icon={X}
              onClick={() => setError(null)}
            />
          </div>
        )}

        {successMessage && (
          <div className="bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] p-4 rounded-r-lg flex items-center justify-between">
            <div className="flex items-center gap-3">
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              <span className="text-sm text-[var(--vtx-semanticOkText)] font-medium">{successMessage}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="sm"
              icon={X}
              onClick={() => setSuccessMessage(null)}
            />
          </div>
        )}

        <CargoInsuranceSummaryCards summary={dashboardSummary} />

        <div className="bg-[var(--vtx-bgSurface)] rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
          <VortexTabs
            tabs={[
              { id: 'policies', label: `Pólizas de Seguro (${policies.length})`, icon: ShieldCheck },
              { id: 'siniestros', label: `Siniestros & Accidentes (${siniestros.length})`, icon: AlertTriangle },
              { id: 'claims', label: `Reclamaciones de Carga (${claims.length})`, icon: FileText },
              { id: 'indemnifications', label: `Indemnizaciones & Recuperaciones (${indemnifications.length})`, icon: CreditCard },
            ]}
            activeTab={activeTab}
            onChange={(tab) => setActiveTab(tab as CargoInsuranceTabType)}
          />

          <CargoInsuranceTabsContent
            activeTab={activeTab}
            policies={policies}
            siniestros={siniestros}
            claims={claims}
            indemnifications={indemnifications}
            setIsPolicyModalOpen={ops.setIsPolicyModalOpen}
            setIsSiniestroModalOpen={ops.setIsSiniestroModalOpen}
            setIsClaimModalOpen={ops.setIsClaimModalOpen}
            setIsRecoveryModalOpen={ops.setIsRecoveryModalOpen}
            onDictaminar={ops.handleOpenAssessmentModal}
            onResolveClaim={ops.handleResolveClaim}
          />
        </div>

        <CargoInsuranceModals
          isPolicyModalOpen={ops.isPolicyModalOpen}
          setIsPolicyModalOpen={ops.setIsPolicyModalOpen}
          newPolicy={ops.newPolicy}
          setNewPolicy={ops.setNewPolicy}
          handleCreatePolicy={ops.handleCreatePolicy}
          isSiniestroModalOpen={ops.isSiniestroModalOpen}
          setIsSiniestroModalOpen={ops.setIsSiniestroModalOpen}
          newSiniestro={ops.newSiniestro}
          setNewSiniestro={ops.setNewSiniestro}
          handleCreateSiniestro={ops.handleCreateSiniestro}
          isAssessmentModalOpen={ops.isAssessmentModalOpen}
          setIsAssessmentModalOpen={ops.setIsAssessmentModalOpen}
          selectedSiniestroId={ops.selectedSiniestroId}
          newAssessment={ops.newAssessment}
          setNewAssessment={ops.setNewAssessment}
          handleRegisterAssessment={ops.handleRegisterAssessment}
          isClaimModalOpen={ops.isClaimModalOpen}
          setIsClaimModalOpen={ops.setIsClaimModalOpen}
          newClaim={ops.newClaim}
          setNewClaim={ops.setNewClaim}
          handleCreateClaim={ops.handleCreateClaim}
          isRecoveryModalOpen={ops.isRecoveryModalOpen}
          setIsRecoveryModalOpen={ops.setIsRecoveryModalOpen}
          newRecovery={ops.newRecovery}
          setNewRecovery={ops.setNewRecovery}
          handleRegisterRecovery={ops.handleRegisterRecovery}
          loading={loading}
        />
      </div>
    </VortexBlockShell>
  );
};
