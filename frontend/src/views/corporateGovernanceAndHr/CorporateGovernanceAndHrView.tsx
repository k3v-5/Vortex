import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useVortexTheme } from '../../components/vortex';
import { Building, RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../../api/client';
import { useCorporateGovernanceAndHr } from './useCorporateGovernanceAndHr';
import { CorporateGovernanceSummaryCards } from './CorporateGovernanceSummaryCards';
import { CorporateGovernanceShareholdersTab } from './CorporateGovernanceShareholdersTab';
import { CorporateGovernanceParametersTab } from './CorporateGovernanceParametersTab';
import { CorporateGovernanceBasesTab } from './CorporateGovernanceBasesTab';
import { CorporateGovernanceStructureTab } from './CorporateGovernanceStructureTab';
import { CorporateGovernanceRequisitionsTab } from './CorporateGovernanceRequisitionsTab';
import { CorporateGovernanceChecklistsTab } from './CorporateGovernanceChecklistsTab';
import { TenantFeatureFlagsTab } from './screenControl/TenantFeatureFlagsTab';
import { ScreenManifestsGovernanceTab } from './screenControl/ScreenManifestsGovernanceTab';
import { VisualGuidesGovernanceTab } from './screenControl/VisualGuidesGovernanceTab';
import { RagKnowledgeGovernanceTab } from './screenControl/RagKnowledgeGovernanceTab';
import { McpAndQuotasGovernanceTab } from './screenControl/McpAndQuotasGovernanceTab';
import { CorporateGovernanceModalsPart1 } from './CorporateGovernanceModalsPart1';
import { CorporateGovernanceModalsPart2 } from './CorporateGovernanceModalsPart2';
import { CorporateGovernanceModalsPart3 } from './CorporateGovernanceModalsPart3';
import {
  getShareholdersColumns,
  getCompanyParametersColumns,
  getBaseParametersColumns,
  getJobPositionsColumns,
  getChecklistItemsColumns,
} from './corporateGovernanceColumns';

interface CorporateGovernanceAndHrViewProps {
  companyId?: number;
}

const tabOptions = [
  { id: 'accionistas_consorcios', label: 'Accionistas y Grupos Corporativos' },
  { id: 'parametros_empresa', label: 'Parámetros de Empresa y Base' },
  { id: 'bases_operativas', label: 'Bases y Terminales' },
  { id: 'estructura_organizacional', label: 'Departamentos y Puestos' },
  { id: 'requisiciones_personal', label: 'Requisiciones y Vacantes' },
  { id: 'checklists_ingreso', label: 'Checklist de Contratación' },
  { id: 'feature_flags_copilot', label: 'Feature Flags e IA' },
  { id: 'control_pantallas', label: 'Control de Pantallas' },
  { id: 'guias_visuales', label: 'Guías Visuales' },
  { id: 'motor_rag', label: 'Base de Conocimiento IA' },
  { id: 'mcp_cuotas', label: 'MCP y Cuotas' },
];

export const CorporateGovernanceAndHrView: React.FC<CorporateGovernanceAndHrViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useCorporateGovernanceAndHr(companyId);

  const shareholderColumns = useMemo(() => getShareholdersColumns(tokens), [tokens]);
  const companyParamColumns = useMemo(() => getCompanyParametersColumns(tokens), [tokens]);
  const baseParamColumns = useMemo(() => getBaseParametersColumns(tokens), [tokens]);
  const positionColumns = useMemo(() => getJobPositionsColumns(tokens), [tokens]);
  const checklistItemColumns = useMemo(() => getChecklistItemsColumns(tokens), [tokens]);

  return (
    <PermissionGuard screenKey="Master.TenantBusinessRuleBrowser">
      <VortexBlockShell
        businessRulesKey="master"
        title={t('Gobernanza Corporativa y Gestión de Talento Humano')}
        subtitle={t('Administración de tenencia accionaria, parámetros multitenant, estructura organizacional y requisiciones de personal')}
        headerExtra={
          <div className="flex items-center gap-3">
            {state.isPlatformOwner ? (
              <div className="flex items-center gap-2">
                <Building className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
                <span className="text-xs font-medium" style={{ color: tokens.textSecondary }}>
                  
                  {t('Empresa:')}
                </span>
                <VortexSelect
                  value={String(state.selectedCompanyId)}
                  onChange={(val) => state.handleCompanyChange(Number(val))}
                  options={state.companyOptions}
                />
              </div>
            ) : (
              <div
                className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                <Building className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
                <span className="font-semibold" style={{ color: tokens.textPrimary }}>
                  {state.currentCompanyName}
                </span>
              </div>
            )}
            <VortexButton variant="secondary" onClick={state.loadData} disabled={state.loading}>
              <RefreshCw className={`w-3.5 h-3.5 mr-1 ${state.loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(state.error || state.actionError) && (
            <VortexErrorState
              title={t('Error en Gobernanza Corporativa')}
              message={state.error || state.actionError || ''}
              onRetry={state.loadData}
            />
          )}

          <CorporateGovernanceSummaryCards kpis={state.kpis} />

          <div className="border-b" style={{ borderColor: tokens.borderDefault }}>
            <VortexTabs
              tabs={tabOptions}
              activeTab={state.activeTab}
              onChangeTab={state.setActiveTab}
            />
          </div>

          {state.activeTab === 'accionistas_consorcios' && (
            <CorporateGovernanceShareholdersTab
              shareholders={state.shareholders}
              companyGroups={state.companyGroups}
              columns={shareholderColumns}
              onOpenShareholderModal={() => state.setIsShareholderModalOpen(true)}
              onOpenGroupModal={() => state.setIsGroupModalOpen(true)}
            />
          )}

          {state.activeTab === 'parametros_empresa' && (
            <CorporateGovernanceParametersTab
              companyParameters={state.companyParameters}
              baseParameters={state.baseParameters}
              operatingBases={state.operatingBases}
              companyColumns={companyParamColumns}
              baseColumns={baseParamColumns}
              newBaseParam={state.newBaseParam}
              onBaseParamChange={state.setNewBaseParam}
              onSaveBaseParam={state.handleSaveBaseParam}
              onOpenParamModal={() => state.setIsParamModalOpen(true)}
            />
          )}

          {state.activeTab === 'bases_operativas' && (
            <CorporateGovernanceBasesTab
              operatingBases={state.operatingBases}
              onOpenBaseModal={() => state.setIsBaseModalOpen(true)}
            />
          )}

          {state.activeTab === 'estructura_organizacional' && (
            <CorporateGovernanceStructureTab
              departments={state.departments}
              jobPositions={state.jobPositions}
              positionColumns={positionColumns}
              onOpenDeptModal={() => state.setIsDeptModalOpen(true)}
              onOpenPositionModal={() => state.setIsPositionModalOpen(true)}
            />
          )}

          {state.activeTab === 'requisiciones_personal' && (
            <CorporateGovernanceRequisitionsTab
              requisitions={state.requisitions}
              onOpenRequisitionModal={() => state.setIsRequisitionModalOpen(true)}
              onApproveHr={state.handleApproveHr}
              onApproveDirector={state.handleApproveDirector}
              onRejectRequisition={state.handleRejectRequisition}
              onOpenEvidenceModal={(reqId) => {
                state.setSelectedReqId(reqId);
                state.setIsEvidenceModalOpen(true);
              }}
            />
          )}

          {state.activeTab === 'checklists_ingreso' && (
            <CorporateGovernanceChecklistsTab
              checklists={state.checklists}
              columns={checklistItemColumns}
              onOpenSectionModal={() => state.setIsSectionModalOpen(true)}
              onOpenItemModal={() => state.setIsItemModalOpen(true)}
            />
          )}

          {state.activeTab === 'feature_flags_copilot' && (
            <TenantFeatureFlagsTab
              companyId={state.selectedCompanyId}
              isPlatformOwner={state.isPlatformOwner}
            />
          )}

          {state.activeTab === 'control_pantallas' && (
            <ScreenManifestsGovernanceTab companyId={state.selectedCompanyId} />
          )}

          {state.activeTab === 'guias_visuales' && (
            <VisualGuidesGovernanceTab companyId={state.selectedCompanyId} />
          )}

          {state.activeTab === 'motor_rag' && (
            <RagKnowledgeGovernanceTab companyId={state.selectedCompanyId} />
          )}

          {state.activeTab === 'mcp_cuotas' && (
            <McpAndQuotasGovernanceTab companyId={state.selectedCompanyId} />
          )}

          <CorporateGovernanceModalsPart1
            isShareholderModalOpen={state.isShareholderModalOpen}
            setIsShareholderModalOpen={state.setIsShareholderModalOpen}
            newShareholder={state.newShareholder}
            setNewShareholder={state.setNewShareholder}
            handleCreateShareholder={state.handleCreateShareholder}
            isGroupModalOpen={state.isGroupModalOpen}
            setIsGroupModalOpen={state.setIsGroupModalOpen}
            newGroup={state.newGroup}
            setNewGroup={state.setNewGroup}
            handleCreateGroup={state.handleCreateGroup}
            isParamModalOpen={state.isParamModalOpen}
            setIsParamModalOpen={state.setIsParamModalOpen}
            newParam={state.newParam}
            setNewParam={state.setNewParam}
            handleSaveParam={state.handleSaveParam}
            isBaseModalOpen={state.isBaseModalOpen}
            setIsBaseModalOpen={state.setIsBaseModalOpen}
            newBase={state.newBase}
            setNewBase={state.setNewBase}
            handleCreateBase={state.handleCreateBase}
          />

          <CorporateGovernanceModalsPart2
            isDeptModalOpen={state.isDeptModalOpen}
            setIsDeptModalOpen={state.setIsDeptModalOpen}
            newDept={state.newDept}
            setNewDept={state.setNewDept}
            handleCreateDept={state.handleCreateDept}
            isPositionModalOpen={state.isPositionModalOpen}
            setIsPositionModalOpen={state.setIsPositionModalOpen}
            newPosition={state.newPosition}
            setNewPosition={state.setNewPosition}
            handleCreatePosition={state.handleCreatePosition}
            departments={state.departments}
            isRequisitionModalOpen={state.isRequisitionModalOpen}
            setIsRequisitionModalOpen={state.setIsRequisitionModalOpen}
            newRequisition={state.newRequisition}
            setNewRequisition={state.setNewRequisition}
            handleCreateRequisition={state.handleCreateRequisition}
            jobPositions={state.jobPositions}
            operatingBases={state.operatingBases}
          />

          <CorporateGovernanceModalsPart3
            isEvidenceModalOpen={state.isEvidenceModalOpen}
            setIsEvidenceModalOpen={state.setIsEvidenceModalOpen}
            newEvidence={state.newEvidence}
            setNewEvidence={state.setNewEvidence}
            handleAttachEvidence={state.handleAttachEvidence}
            checklists={state.checklists}
            isSectionModalOpen={state.isSectionModalOpen}
            setIsSectionModalOpen={state.setIsSectionModalOpen}
            newSection={state.newSection}
            setNewSection={state.setNewSection}
            handleCreateSection={state.handleCreateSection}
            isItemModalOpen={state.isItemModalOpen}
            setIsItemModalOpen={state.setIsItemModalOpen}
            newItem={state.newItem}
            setNewItem={state.setNewItem}
            handleCreateItem={state.handleCreateItem}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CorporateGovernanceAndHrView;
