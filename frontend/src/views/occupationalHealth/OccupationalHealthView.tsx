import React, { useMemo } from 'react';
import {
  FileText,
  ShieldAlert,
  Stethoscope,
  Clock,
  Pill,
  RefreshCw,
  Plus,
  Building,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { OccupationalHealthViewProps, OccupationalHealthTab } from './types';
import { useOccupationalHealthOperations } from './useOccupationalHealthOperations';
import { OccupationalHealthSummaryCards } from './OccupationalHealthSummaryCards';
import {
  buildExamColumns,
  buildDisabilityColumns,
} from './occupationalHealthColumns';
import { OccupationalHealthTabsContent } from './OccupationalHealthTabsContent';
import { OccupationalHealthExamAndDrugModals } from './OccupationalHealthExamAndDrugModals';
import { OccupationalHealthDisabilityFatigueAndRxModals } from './OccupationalHealthDisabilityFatigueAndRxModals';

export const OccupationalHealthView: React.FC<OccupationalHealthViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = useOccupationalHealthOperations(propCompanyId);

  const examColumns = useMemo(
    () =>
      buildExamColumns((item) => {
        ops.setSelectedExam(item);
        ops.setShowCriterionModal(true);
      }),
    [ops.setSelectedExam, ops.setShowCriterionModal]
  );

  const disabilityColumns = useMemo(
    () =>
      buildDisabilityColumns((item) => {
        ops.setSelectedDisability(item);
        ops.setShowAuthModal(true);
      }),
    [ops.setSelectedDisability, ops.setShowAuthModal]
  );

  const tabItems = [
    { id: 'exams', label: 'Expedientes Médicos & Dictámenes', icon: FileText, badge: ops.exams.length },
    { id: 'drugs', label: 'Control Toxicológico & Antidoping', icon: ShieldAlert, badge: ops.drugTests.length },
    { id: 'disabilities', label: 'Incapacidades Laborales IMSS', icon: Stethoscope, badge: ops.disabilities.length },
    { id: 'fatigue', label: 'Filtro Horas de Servicio & Fatiga', icon: Clock, badge: ops.fatigueList.length },
    { id: 'prescriptions', label: 'Consultas & Recetas Planta', icon: Pill, badge: ops.prescriptions.length },
  ];

  const dynamicCompanyOptions = useMemo(
    () =>
      ops.availableCompanies.map((c) => ({
        value: String(c.id),
        label: c.name,
      })),
    [ops.availableCompanies]
  );

  return (
    <PermissionGuard screenKey="Payroll.OccupationalHealthManagement">
      <VortexBlockShell
        blockId="blk-occupationalhealth"
        code="PAY-12"
        title={t('Medicina Laboral y Salud Ocupacional')}
        subtitle="Nómina y Gobernanza de Personal · Exámenes Médicos Psicofísicos, Antidoping con Cadena de Custodia, Filtros Pre-Despacho e Incapacidades IMSS"
        businessRulesKey="Payroll.OccupationalHealth"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {ops.isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {dynamicCompanyOptions.find((c) => c.value === String(ops.companyId))?.label ||
                    `Empresa #${ops.companyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => ops.loadData()}
              loading={ops.loading} disabled={ops.loading}
              icon={RefreshCw}
              className={ops.loading ? 'animate-spin' : ''}
              title={t('Actualizar datos')}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {ops.activeTab === 'exams' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowExamModal(true)}
              >
                Nuevo Examen Médico
              </VortexButton>
            )}

            {ops.activeTab === 'drugs' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowDrugModal(true)}
              >
                Nuevo Antidoping
              </VortexButton>
            )}

            {ops.activeTab === 'disabilities' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowDisabilityModal(true)}
              >
                Nueva Incapacidad IMSS
              </VortexButton>
            )}

            {ops.activeTab === 'fatigue' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowFatigueModal(true)}
              >
                Filtro Pre-Despacho
              </VortexButton>
            )}

            {ops.activeTab === 'prescriptions' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowPrescriptionModal(true)}
              >
                Nueva Consulta / Receta
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.error && (
            <div className="bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] px-4 py-3 rounded-lg text-sm flex items-center justify-between">
              <span>{ops.error}</span>
              <VortexButton variant="ghost" size="xs" onClick={() => ops.setError(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          {ops.successMessage && (
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] px-4 py-3 rounded-lg text-sm flex items-center justify-between">
              <span>{ops.successMessage}</span>
              <VortexButton variant="ghost" size="xs" onClick={() => ops.setSuccessMessage(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <OccupationalHealthSummaryCards summary={ops.summary} />

          <VortexTabs
            tabs={tabItems}
            activeTab={ops.activeTab}
            onChange={(id) => ops.setActiveTab(id as OccupationalHealthTab)}
          />

          <OccupationalHealthTabsContent
            activeTab={ops.activeTab}
            exams={ops.exams}
            examFilter={ops.examFilter}
            setExamFilter={ops.setExamFilter}
            examStatusFilter={ops.examStatusFilter}
            setExamStatusFilter={ops.setExamStatusFilter}
            examColumns={examColumns}
            drugTests={ops.drugTests}
            drugFilter={ops.drugFilter}
            setDrugFilter={ops.setDrugFilter}
            drugStatusFilter={ops.drugStatusFilter}
            setDrugStatusFilter={ops.setDrugStatusFilter}
            disabilities={ops.disabilities}
            disabilityFilter={ops.disabilityFilter}
            setDisabilityFilter={ops.setDisabilityFilter}
            disabilityStatusFilter={ops.disabilityStatusFilter}
            setDisabilityStatusFilter={ops.setDisabilityStatusFilter}
            disabilityColumns={disabilityColumns}
            fatigueList={ops.fatigueList}
            fatigueFilter={ops.fatigueFilter}
            setFatigueFilter={ops.setFatigueFilter}
            fatigueStatusFilter={ops.fatigueStatusFilter}
            setFatigueStatusFilter={ops.setFatigueStatusFilter}
            prescriptions={ops.prescriptions}
            prescriptionFilter={ops.prescriptionFilter}
            setPrescriptionFilter={ops.setPrescriptionFilter}
          />

          <OccupationalHealthExamAndDrugModals
            showExamModal={ops.showExamModal}
            setShowExamModal={ops.setShowExamModal}
            examForm={ops.examForm}
            setExamForm={ops.setExamForm}
            handleCreateExam={ops.handleCreateExam}
            showCriterionModal={ops.showCriterionModal}
            setShowCriterionModal={ops.setShowCriterionModal}
            selectedExam={ops.selectedExam}
            criterionForm={ops.criterionForm}
            setCriterionForm={ops.setCriterionForm}
            handleAddCriterion={ops.handleAddCriterion}
            showDrugModal={ops.showDrugModal}
            setShowDrugModal={ops.setShowDrugModal}
            drugForm={ops.drugForm}
            setDrugForm={ops.setDrugForm}
            handleCreateDrugTest={ops.handleCreateDrugTest}
          />

          <OccupationalHealthDisabilityFatigueAndRxModals
            showDisabilityModal={ops.showDisabilityModal}
            setShowDisabilityModal={ops.setShowDisabilityModal}
            disabilityForm={ops.disabilityForm}
            setDisabilityForm={ops.setDisabilityForm}
            handleCreateDisability={ops.handleCreateDisability}
            showAuthModal={ops.showAuthModal}
            setShowAuthModal={ops.setShowAuthModal}
            selectedDisability={ops.selectedDisability}
            authForm={ops.authForm}
            setAuthForm={ops.setAuthForm}
            handleAuthorizeDisability={ops.handleAuthorizeDisability}
            showFatigueModal={ops.showFatigueModal}
            setShowFatigueModal={ops.setShowFatigueModal}
            fatigueForm={ops.fatigueForm}
            setFatigueForm={ops.setFatigueForm}
            handleCreateFatigue={ops.handleCreateFatigue}
            showPrescriptionModal={ops.showPrescriptionModal}
            setShowPrescriptionModal={ops.setShowPrescriptionModal}
            prescriptionForm={ops.prescriptionForm}
            setPrescriptionForm={ops.setPrescriptionForm}
            handleCreatePrescription={ops.handleCreatePrescription}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default OccupationalHealthView;
