import React, { useMemo } from 'react';
import {
  Building,
  RefreshCw,
  Plus,
  Wrench,
  Scale,
  Clock,
  FileCheck2,
} from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexKpiCard,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useNormativeComplianceForms } from './useNormativeComplianceForms';
import { useNormativeComplianceOperations } from './useNormativeComplianceOperations';
import {
  getInspectionColumns,
  getWeightColumns,
  getEldColumns,
  getPermitColumns,
} from './normativeComplianceColumns';
import { InspectionsTab } from './InspectionsTab';
import { WeightsTab } from './WeightsTab';
import { EldLogsTab } from './EldLogsTab';
import { PermitsTab } from './PermitsTab';
import { NormativeComplianceModals } from './NormativeComplianceModals';
import type { NormativeComplianceViewProps } from './types';

export const NormativeComplianceView: React.FC<NormativeComplianceViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { activeCompanyId, availableCompanies, switchCompany, user } = useAuth();
  const companyId = propCompanyId || activeCompanyId || 1;

  const companyOptions = useMemo(() => {
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: c.name,
    }));
  }, [availableCompanies]);

  const activeCompanyName = useMemo(() => {
    return availableCompanies.find((c) => c.id === companyId)?.name || 'Vortex ERP';
  }, [availableCompanies, companyId]);

  const forms = useNormativeComplianceForms();
  const operations = useNormativeComplianceOperations({
    companyId,
    userName: user?.fullName || user?.username || 'Usuario',
    inspectionForm: forms.inspectionForm,
    weightForm: forms.weightForm,
    eldForm: forms.eldForm,
    permitForm: forms.permitForm,
    ackNotes: forms.ackNotes,
    selectedLogId: forms.selectedLogId,
    setShowInspectionModal: forms.setShowInspectionModal,
    setShowWeightModal: forms.setShowWeightModal,
    setShowEldModal: forms.setShowEldModal,
    setShowPermitModal: forms.setShowPermitModal,
    setShowAcknowledgeModal: forms.setShowAcknowledgeModal,
  });

  const inspectionColumns = useMemo(
    () =>
      getInspectionColumns((inspection) => {
        forms.setSelectedInspection(inspection);
        forms.setShowDetailInspectionModal(true);
      }),
    [forms]
  );

  const weightColumns = useMemo(() => getWeightColumns(), []);

  const eldColumns = useMemo(
    () =>
      getEldColumns((logId) => {
        forms.setSelectedLogId(logId);
        forms.setShowAcknowledgeModal(true);
      }),
    [forms]
  );

  const permitColumns = useMemo(() => getPermitColumns(), []);

  return (
    <PermissionGuard screenKey="Executive.VehicleweightanddimensionauditBrowser">
      <VortexBlockShell
        blockId="blk-normativecompliance"
        code="MST-14"
        title={t('Auditoría y Cumplimiento Normativo SICT')}
        subtitle={t('NOM-012 Pesos y Dimensiones, Físico-Mecánica Carretera, Horas de Servicio Bitácora Electrónica (ELD) y Permisos SICT')}
        businessRulesKey="Executive.NormativeCompliance"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {companyOptions.length > 1 ? (
              <div className="w-72">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => switchCompany(Number(val))}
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
              onClick={operations.loadData}
              loading={operations.loading} disabled={operations.loading}
              icon={RefreshCw}
              className={operations.loading ? 'animate-spin' : ''}
              title={t('Actualizar datos')}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {operations.activeTab === 'inspections' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => forms.setShowInspectionModal(true)}
              >
                Nueva Inspección
              </VortexButton>
            )}
            {operations.activeTab === 'weights' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => forms.setShowWeightModal(true)}
              >
                Nueva Auditoría Pesos
              </VortexButton>
            )}
            {operations.activeTab === 'eld-logs' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => forms.setShowEldModal(true)}
              >
                Registrar Bitácora ELD
              </VortexButton>
            )}
            {operations.activeTab === 'permits' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => forms.setShowPermitModal(true)}
              >
                Registrar Permiso SICT
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {operations.error && (
            <VortexErrorState
              title={t('Error en Cumplimiento Normativo SICT')}
              message={operations.error}
              onRetry={operations.loadData}
            />
          )}

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <VortexKpiCard
              code="INSP-TOT"
              title={t('Inspecciones Realizadas')}
              value={operations.summary?.totalInspectionsCount ?? 0}
              unit={`${operations.summary?.approvedInspectionsCount ?? 0} Aprobadas`}
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="INSP-OOS"
              title={t('Fuera de Servicio (OOS)')}
              value={operations.summary?.outOfServiceUnitsCount ?? 0}
              unit={`${operations.summary?.pendingMaintenanceOrdersCount ?? 0} Ligadas Taller`}
              deltaStatus="crit"
            />
            <VortexKpiCard
              code="PESO-NOM"
              title={t('Incidencias Peso NOM-012')}
              value={operations.summary?.overweightAuditsCount ?? 0}
              unit="Báscula & Conectividad"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="ELD-NOM"
              title={t('Alertas ELD Horas de Servicio')}
              value={operations.summary?.activeEldAlertsCount ?? 0}
              unit="Exceso Conducción >5h"
              deltaStatus="cryo"
            />
          </div>

          <div className="border-b border-[var(--vtx-borderDefault)]">
            <VortexTabs
              activeTab={operations.activeTab}
              onChange={(id) => operations.setActiveTab(id as 'inspections' | 'weights' | 'eld-logs' | 'permits')}
              tabs={[
                { id: 'inspections', label: 'Físico-Mecánica', icon: Wrench, badge: operations.inspections.length },
                { id: 'weights', label: 'Pesos y Dimensiones NOM-012', icon: Scale, badge: operations.weightAudits.length },
                { id: 'eld-logs', label: 'Bitácora Conductor Horas de Servicio', icon: Clock, badge: operations.eldLogs.length },
                { id: 'permits', label: 'Permisos SICT & Governance', icon: FileCheck2, badge: operations.permits.length },
              ]}
            />
          </div>

          {operations.activeTab === 'inspections' && (
            <InspectionsTab
              inspections={operations.inspections}
              columns={inspectionColumns}
              onOpenNewInspectionModal={() => forms.setShowInspectionModal(true)}
            />
          )}

          {operations.activeTab === 'weights' && (
            <WeightsTab
              weightAudits={operations.weightAudits}
              columns={weightColumns}
              onOpenNewWeightModal={() => forms.setShowWeightModal(true)}
            />
          )}

          {operations.activeTab === 'eld-logs' && (
            <EldLogsTab
              eldLogs={operations.eldLogs}
              columns={eldColumns}
              onOpenNewEldModal={() => forms.setShowEldModal(true)}
            />
          )}

          {operations.activeTab === 'permits' && (
            <PermitsTab
              permits={operations.permits}
              columns={permitColumns}
              onOpenNewPermitModal={() => forms.setShowPermitModal(true)}
            />
          )}
        </div>

        <NormativeComplianceModals forms={forms} operations={operations} />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default NormativeComplianceView;
