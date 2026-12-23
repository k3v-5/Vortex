import React from 'react';
import {
  Building,
  RefreshCw,
  Plus,
  CheckCircle2,
  HeartPulse,
  Pill,
  GraduationCap,
  Users,
  FileCheck2,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexSpinner,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { OccupationalHealthAndQualityViewProps, OccupationalHealthTabId } from './types';
import { useOccupationalHealthOperations } from './useOccupationalHealthOperations';
import { OccupationalHealthSummaryCards } from './OccupationalHealthSummaryCards';
import { OccupationalHealthClinicalAndTrainingTabs } from './OccupationalHealthClinicalAndTrainingTabs';
import { OccupationalHealthStaffingAndAgreementsTabs } from './OccupationalHealthStaffingAndAgreementsTabs';
import { OccupationalHealthClinicalAndTrainingModals } from './OccupationalHealthClinicalAndTrainingModals';
import { OccupationalHealthStaffingAndAgreementModals } from './OccupationalHealthStaffingAndAgreementModals';

const TABS_CONFIG = [
  { id: 'clinical', label: 'Expedientes Clínicos & Psicofísicos', icon: HeartPulse },
  { id: 'prescriptions', label: 'Recetas Médicas & Prescripciones', icon: Pill },
  { id: 'training', label: 'Capacitación STPS & Acreditaciones DC-3', icon: GraduationCap },
  { id: 'staffing', label: 'Requisiciones & Asignaciones de Área', icon: Users },
  { id: 'agreements', label: 'Acuerdos de Incidencias & Actas', icon: FileCheck2 },
];

export const OccupationalHealthAndQualityView: React.FC<
  OccupationalHealthAndQualityViewProps
> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const ops = useOccupationalHealthOperations(propCompanyId);

  if (ops.loading) {
    return (
      <div className="flex flex-col items-center justify-center p-16">
        <VortexSpinner size="lg" />
        <p className="mt-4 text-sm font-medium text-[var(--vtx-textMuted)]">
          Cargando Salud Ocupacional y Matriz de Capacitación...
        </p>
      </div>
    );
  }

  return (
    <PermissionGuard screenKey="Master.WorkerclinicalhistoryManagement">
      <VortexBlockShell
        blockId="blk-occupationalhealth-quality"
        code="MST-15"
        title="Salud Ocupacional, Capacitación STPS y Talento Operativo"
        subtitle={t('Aptitud psicofísica de operadores, toxicología, constancias DC-3, requisiciones y actas administrativas')}
        businessRulesKey="Master.OccupationalHealthQuality"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {ops.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(ops.companyId)}
                  onChange={(val) => ops.handleCompanyChange(Number(val))}
                  options={ops.availableCompanies.map((c) => ({
                    value: String(c.id),
                    label: `${c.id} - ${c.name}`,
                  }))}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {ops.availableCompanies.find((c) => c.id === ops.companyId)?.name ||
                    'Vortex Logistics'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={ops.loadData}
              loading={ops.loading} disabled={ops.loading}
              icon={RefreshCw}
              className={ops.loading ? 'animate-spin' : ''}
              title={t('Actualizar datos')}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {ops.activeTab === 'clinical' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewEvaluationModal(true)}
              >
                Nueva Evaluación
              </VortexButton>
            )}
            {ops.activeTab === 'prescriptions' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewPrescriptionModal(true)}
              >
                Nueva Receta
              </VortexButton>
            )}
            {ops.activeTab === 'training' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewCourseModal(true)}
              >
                Nuevo Curso DC-3
              </VortexButton>
            )}
            {ops.activeTab === 'staffing' && (
              <div className="flex items-center gap-2">
                <VortexButton
                  variant="secondary"
                  size="sm"
                  icon={Plus}
                  onClick={() => ops.setShowNewRequisitionModal(true)}
                >
                  
                  {t('Nueva Requisición')}
                </VortexButton>
                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={Plus}
                  onClick={() => ops.setShowNewAssignmentModal(true)}
                >
                  Asignar Área
                </VortexButton>
              </div>
            )}
            {ops.activeTab === 'agreements' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewAgreementModal(true)}
              >
                Nueva Acta Administrativa
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {ops.actionMessage?.type === 'error' && (
            <VortexErrorState
              title={t('Error en Salud Ocupacional y Calidad')}
              message={ops.actionMessage.text}
              onRetry={ops.loadData}
            />
          )}

          {ops.actionMessage?.type === 'success' && (
            <div className="p-4 rounded-lg flex items-center gap-3 text-sm font-medium bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              {ops.actionMessage.text}
            </div>
          )}

          <OccupationalHealthSummaryCards kpis={ops.kpis} />

          <VortexTabs
            tabs={TABS_CONFIG}
            activeTab={ops.activeTab}
            onChange={(tab) => ops.setActiveTab(tab as OccupationalHealthTabId)}
          />

          <OccupationalHealthClinicalAndTrainingTabs
            activeTab={ops.activeTab}
            evalFilterAptitude={ops.evalFilterAptitude}
            setEvalFilterAptitude={ops.setEvalFilterAptitude}
            setShowNewEvaluationModal={ops.setShowNewEvaluationModal}
            evaluations={ops.evaluations}
            selectedEvaluation={ops.selectedEvaluation}
            setSelectedEvaluation={ops.setSelectedEvaluation}
            loadPrescriptions={ops.loadPrescriptions}
            setPrescriptionForm={ops.setPrescriptionForm}
            setShowNewPrescriptionModal={ops.setShowNewPrescriptionModal}
            prescriptions={ops.prescriptions}
            courses={ops.courses}
            setShowNewCourseModal={ops.setShowNewCourseModal}
            setSelectedCourse={ops.setSelectedCourse}
            setEnrollForm={ops.setEnrollForm}
            setShowEnrollModal={ops.setShowEnrollModal}
            setGradeForm={ops.setGradeForm}
            setShowGradeModal={ops.setShowGradeModal}
          />

          <OccupationalHealthStaffingAndAgreementsTabs
            activeTab={ops.activeTab}
            requisitions={ops.requisitions}
            assignments={ops.assignments}
            agreements={ops.agreements}
            onOpenNewRequisitionModal={() => ops.setShowNewRequisitionModal(true)}
            onOpenNewAssignmentModal={() => ops.setShowNewAssignmentModal(true)}
            onOpenNewAgreementModal={() => ops.setShowNewAgreementModal(true)}
          />

          <OccupationalHealthClinicalAndTrainingModals
            showNewEvaluationModal={ops.showNewEvaluationModal}
            setShowNewEvaluationModal={ops.setShowNewEvaluationModal}
            evalForm={ops.evalForm}
            setEvalForm={ops.setEvalForm}
            handleCreateEvaluation={ops.handleCreateEvaluation}
            showNewPrescriptionModal={ops.showNewPrescriptionModal}
            setShowNewPrescriptionModal={ops.setShowNewPrescriptionModal}
            prescriptionForm={ops.prescriptionForm}
            setPrescriptionForm={ops.setPrescriptionForm}
            handleCreatePrescription={ops.handleCreatePrescription}
            showNewCourseModal={ops.showNewCourseModal}
            setShowNewCourseModal={ops.setShowNewCourseModal}
            courseForm={ops.courseForm}
            setCourseForm={ops.setCourseForm}
            handleCreateCourse={ops.handleCreateCourse}
            showEnrollModal={ops.showEnrollModal}
            setShowEnrollModal={ops.setShowEnrollModal}
            selectedCourse={ops.selectedCourse}
            enrollForm={ops.enrollForm}
            setEnrollForm={ops.setEnrollForm}
            handleEnrollWorker={ops.handleEnrollWorker}
            showGradeModal={ops.showGradeModal}
            setShowGradeModal={ops.setShowGradeModal}
            gradeForm={ops.gradeForm}
            setGradeForm={ops.setGradeForm}
            handleGradeEnrollment={ops.handleGradeEnrollment}
          />

          <OccupationalHealthStaffingAndAgreementModals
            showNewRequisitionModal={ops.showNewRequisitionModal}
            setShowNewRequisitionModal={ops.setShowNewRequisitionModal}
            requisitionForm={ops.requisitionForm}
            setRequisitionForm={ops.setRequisitionForm}
            handleCreateRequisition={ops.handleCreateRequisition}
            showNewAssignmentModal={ops.showNewAssignmentModal}
            setShowNewAssignmentModal={ops.setShowNewAssignmentModal}
            assignmentForm={ops.assignmentForm}
            setAssignmentForm={ops.setAssignmentForm}
            handleAssignWorker={ops.handleAssignWorker}
            showNewAgreementModal={ops.showNewAgreementModal}
            setShowNewAgreementModal={ops.setShowNewAgreementModal}
            agreementForm={ops.agreementForm}
            setAgreementForm={ops.setAgreementForm}
            handleRegisterAgreement={ops.handleRegisterAgreement}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default OccupationalHealthAndQualityView;
