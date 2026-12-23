import React from 'react';
import {
  AlertTriangle,
  ClipboardCheck,
  FileCheck,
  PiggyBank,
  BookOpen,
  RefreshCw,
  Package,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexKpiCard,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../../api/client';
import { useOperationsExcellenceOperations } from './useOperationsExcellenceOperations';
import { OperationsExcellenceTabsContent } from './OperationsExcellenceTabsContent';
import { OperationsExcellenceIncidentAndChecklistModals } from './OperationsExcellenceIncidentAndChecklistModals';
import { OperationsExcellenceVaultFinanceAndHelpModals } from './OperationsExcellenceVaultFinanceAndHelpModals';

interface OperationsExcellenceViewProps {
  companyId?: number;
}

export const OperationsExcellenceView: React.FC<OperationsExcellenceViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const ops = useOperationsExcellenceOperations(propCompanyId);

  const tabItems = [
    { id: 'incidencias_operativas', label: 'Incidencias & Siniestros', icon: AlertTriangle, badge: 'Operaciones' },
    { id: 'checklists_inspeccion', label: 'Inspección Físico-Mecánica', icon: ClipboardCheck, badge: 'Seguridad' },
    { id: 'evidencias_digitales', label: 'Bóveda de Evidencias Digitales', icon: FileCheck, badge: 'Custodia' },
    { id: 'catalogos_sat', label: 'Catálogos SAT Carta Porte', icon: Package, badge: 'Normatividad' },
    { id: 'caja_ahorro_viaticos', label: 'Caja de Ahorro & Viáticos', icon: PiggyBank, badge: 'Finanzas' },
    { id: 'ayuda_changelog', label: 'Mesa de Ayuda & Changelog', icon: BookOpen, badge: 'Soporte' },
  ];

  return (
    <PermissionGuard screenKey="Treasury.ExpenseconsolidatedbatchV2Browser">
      <VortexBlockShell
        code="MST-17"
        title={t('Excelencia Operativa, Calidad y Mejora Continua')}
        subtitle={t('Auditoría de incidencias, checklists físico-mecánicos, bóveda de evidencias digitales y consolidación de viáticos')}
        businessRulesKey="Master.OperationsExcellence"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={ops.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-accentSecondary)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {ops.companyOptions.find((c) => c.value === String(ops.companyId))?.label || 'Vortex ERP'}
                </span>
              </div>
            )}
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={ops.loadData}
              disabled={ops.isLoading}
              className="flex items-center gap-2 text-[color:var(--vtx-textSecondary)] hover:text-[color:var(--vtx-accentPrimaryFg)]"
            >
              <RefreshCw className={`w-4 h-4 ${ops.isLoading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {ops.error && (
            <VortexErrorState
              title={t('Error en Excelencia Operativa')}
              message={ops.error}
              onRetry={ops.loadData}
            />
          )}
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
            <VortexKpiCard
              code="KPI-MON-INCIDENTS"
              title={t('Incidencias Abiertas')}
              value={ops.kpis?.openIncidentsCount ?? 0}
              delta="En atención"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="KPI-MON-CHECKLISTS"
              title={t('Inspecciones Hoy')}
              value={ops.kpis?.checklistsConcludedTodayCount ?? 0}
              delta="Físico-Mecánico"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-MON-EVIDENCE"
              title={t('Bóveda de Evidencias')}
              value={ops.kpis?.digitalEvidencesStoredCount ?? 0}
              delta="Resguardo"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-MON-SAVINGS"
              title={t('Caja de Ahorro')}
              value={ops.kpis?.savingsFundEnrolledWorkersCount ?? 0}
              delta="Afiliados"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-MON-ADVANCES"
              title="Viáticos Consolidados"
              value={`$${((ops.kpis?.totalConsolidatedAdvancesMxn ?? 0) / 1000).toFixed(1)}k`}
              delta="Dispersión CLABE"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="KPI-MON-HELP"
              title={t('Manuales y Artículos')}
              value={ops.kpis?.publishedHelpArticlesCount ?? 0}
              delta="Base Activa"
              deltaStatus="ok"
            />
          </div>

          <VortexTabs tabs={tabItems} activeTab={ops.activeTab} onChange={ops.setActiveTab} />

          <OperationsExcellenceTabsContent
            activeTab={ops.activeTab}
            companyId={ops.companyId}
            setIsNewIncidentModalOpen={ops.setIsNewIncidentModalOpen}
            setIsNewChecklistModalOpen={ops.setIsNewChecklistModalOpen}
            setIsNewEvidenceModalOpen={ops.setIsNewEvidenceModalOpen}
            setIsNewAdvanceModalOpen={ops.setIsNewAdvanceModalOpen}
            setIsNewSupplementModalOpen={ops.setIsNewSupplementModalOpen}
            setIsNewSavingsModalOpen={ops.setIsNewSavingsModalOpen}
            setIsNewHelpArticleModalOpen={ops.setIsNewHelpArticleModalOpen}
          />

          <OperationsExcellenceIncidentAndChecklistModals
            companyId={ops.companyId}
            isSubmitting={ops.isSubmitting}
            modalError={ops.modalError}
            onClearError={ops.clearModalError}
            isNewIncidentModalOpen={ops.isNewIncidentModalOpen}
            setIsNewIncidentModalOpen={ops.setIsNewIncidentModalOpen}
            incidentForm={ops.incidentForm}
            setIncidentForm={ops.setIncidentForm}
            handleCreateIncident={ops.handleCreateIncident}
            isNewChecklistModalOpen={ops.isNewChecklistModalOpen}
            setIsNewChecklistModalOpen={ops.setIsNewChecklistModalOpen}
            checklistForm={ops.checklistForm}
            setChecklistForm={ops.setChecklistForm}
            handleCreateChecklist={ops.handleCreateChecklist}
          />

          <OperationsExcellenceVaultFinanceAndHelpModals
            companyId={ops.companyId}
            isSubmitting={ops.isSubmitting}
            modalError={ops.modalError}
            onClearError={ops.clearModalError}
            isNewEvidenceModalOpen={ops.isNewEvidenceModalOpen}
            setIsNewEvidenceModalOpen={ops.setIsNewEvidenceModalOpen}
            evidenceForm={ops.evidenceForm}
            setEvidenceForm={ops.setEvidenceForm}
            handleUploadEvidence={ops.handleUploadEvidence}
            isNewSavingsModalOpen={ops.isNewSavingsModalOpen}
            setIsNewSavingsModalOpen={ops.setIsNewSavingsModalOpen}
            savingsForm={ops.savingsForm}
            setSavingsForm={ops.setSavingsForm}
            handleEnrollSavings={ops.handleEnrollSavings}
            isNewAdvanceModalOpen={ops.isNewAdvanceModalOpen}
            setIsNewAdvanceModalOpen={ops.setIsNewAdvanceModalOpen}
            advanceForm={ops.advanceForm}
            setAdvanceForm={ops.setAdvanceForm}
            handleConsolidateAdvances={ops.handleConsolidateAdvances}
            isNewSupplementModalOpen={ops.isNewSupplementModalOpen}
            setIsNewSupplementModalOpen={ops.setIsNewSupplementModalOpen}
            supplementForm={ops.supplementForm}
            setSupplementForm={ops.setSupplementForm}
            handleCreateSupplement={ops.handleCreateSupplement}
            isNewHelpArticleModalOpen={ops.isNewHelpArticleModalOpen}
            setIsNewHelpArticleModalOpen={ops.setIsNewHelpArticleModalOpen}
            helpForm={ops.helpForm}
            setHelpForm={ops.setHelpForm}
            handleCreateHelpArticle={ops.handleCreateHelpArticle}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
