import { useState, useMemo } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { RefreshCw, X, Building } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type {
  EmployeeTrainingViewProps,
  TrainingTabType,
} from './employeeTrainingTypes';
import { useEmployeeTrainingData } from './useEmployeeTrainingData';
import { useEmployeeTrainingOperations } from './useEmployeeTrainingOperations';
import { getEnrollmentColumns } from './employeeTrainingColumns';
import { EmployeeTrainingSummaryCards } from './EmployeeTrainingSummaryCards';
import { EmployeeTrainingTabs } from './EmployeeTrainingTabs';
import { CourseModal, SessionModal } from './EmployeeTrainingCourseAndSessionModals';
import { EnrollmentModal, EvaluateModal } from './EmployeeTrainingEnrollmentAndEvalModals';
import {
  Dc3Modal,
  EscuelitaModal,
  ReleaseModal,
  EvidenceModal,
} from './EmployeeTrainingCertAndEscuelitaModals';

export function EmployeeTrainingView({ companyId }: EmployeeTrainingViewProps) {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => {
    if (companyId) return companyId;
    const active = getActiveCompanyId();
    if (active) return active;
    if (availableCompanies && availableCompanies.length > 0) return availableCompanies[0].id;
    return 1;
  });

  const [activeTab, setActiveTab] = useState<TrainingTabType>('courses');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companySelectOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const activeCompanyName = useMemo(() => {
    const match = companySelectOptions.find((c) => c.value === String(selectedCompanyId));
    return match ? match.label : `Empresa ${selectedCompanyId}`;
  }, [companySelectOptions, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const {
    loading,
    statusMessage,
    setStatusMessage,
    metrics,
    courses,
    selectedCourse,
    courseSessions,
    setCourseSessions,
    enrollments,
    setEnrollments,
    certifications,
    escuelitaProfiles,
    evidences,
    setEvidences,
    loadData,
    handleSelectCourse,
  } = useEmployeeTrainingData(selectedCompanyId);

  const ops = useEmployeeTrainingOperations({
    selectedCompanyId,
    selectedCourse,
    setCourseSessions,
    setEnrollments,
    setEvidences,
    loadData,
    setStatusMessage,
  });

  const enrollmentColumns = useMemo(
    () =>
      getEnrollmentColumns((enr) => {
        ops.setSelectedEnrollmentForEval(enr);
        ops.setEvalForm({
          enrollmentId: enr.id,
          attendedSessionsCount: enr.attendedSessionsCount || 1,
          attendancePercentage: enr.attendancePercentage || 100,
          evaluationScore: enr.evaluationScore || 85,
          remarks: enr.remarks || '',
        });
        ops.setShowEvaluateModal(true);
      }),
    [ops]
  );

  return (
    <PermissionGuard screenKey="Master.TrainingcourseManagement">
      <VortexBlockShell
        blockId="blk-employeetraining"
        code="PAY-10"
        title={t('Capacitación, Adiestramiento y Escuelita de Operadores')}
        subtitle="Previsión Social y Recursos Humanos · Programas STPS (DC-3), Academia de Conductores y Certificaciones Seguridad / HazMat"
        businessRulesKey="Payroll.EmployeeTraining"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companySelectOptions}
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
              icon={RefreshCw}
              loading={loading}
              onClick={loadData}
              title={t('Refrescar datos')}
            />
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {statusMessage && (
            <div
              className={`mb-6 p-4 rounded-lg flex items-center justify-between border ${
                statusMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center gap-2">
                <span className="text-lg">{statusMessage.type === 'success' ? '✓' : '⚠️'}</span>
                <span className="text-sm font-medium">{statusMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="sm"
                icon={X}
                onClick={() => setStatusMessage(null)}
              />
            </div>
          )}

          <EmployeeTrainingSummaryCards metrics={metrics} />

          <EmployeeTrainingTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            courses={courses}
            selectedCourse={selectedCourse}
            onSelectCourse={handleSelectCourse}
            courseSessions={courseSessions}
            enrollments={enrollments}
            enrollmentColumns={enrollmentColumns}
            certifications={certifications}
            escuelitaProfiles={escuelitaProfiles}
            evidences={evidences}
            onOpenCourseModal={() => {
              ops.setCourseForm(prev => ({
                ...prev,
                courseCode: '',
                companyId: selectedCompanyId,
              }));
              ops.setShowCourseModal(true);
            }}
            onOpenSessionModal={() => {
              if (selectedCourse) {
                ops.setSessionForm(prev => ({
                  ...prev,
                  trainingCourseId: selectedCourse.id,
                  sessionOrderNumber: courseSessions.length + 1,
                  companyId: selectedCompanyId,
                }));
                ops.setShowSessionModal(true);
              }
            }}
            onOpenEnrollModal={() => {
              if (selectedCourse) {
                ops.setEnrollForm(prev => ({
                  ...prev,
                  trainingCourseId: selectedCourse.id,
                  companyId: selectedCompanyId,
                }));
                ops.setShowEnrollModal(true);
              }
            }}
            onOpenDc3Modal={() => {
              if (courses.length > 0) {
                ops.setDc3Form(prev => ({
                  ...prev,
                  trainingCourseId: selectedCourse?.id || courses[0].id,
                  companyId: selectedCompanyId,
                }));
              }
              ops.setShowDc3Modal(true);
            }}
            onOpenEscuelitaModal={() => {
              ops.setEscuelitaForm(prev => ({
                ...prev,
                companyId: selectedCompanyId,
              }));
              ops.setShowEscuelitaModal(true);
            }}
            onOpenReleaseModal={(prof) => {
              ops.setSelectedProfileForRelease(prof);
              ops.setReleaseForm({
                employeeTrainingProfileId: prof.id,
                authorizingSupervisorUserId: String(ops.user?.id || ''),
                finalReleaseNotes: '',
              });
              ops.setShowReleaseModal(true);
            }}
            onOpenEvidenceModal={() => {
              if (selectedCourse) {
                ops.setEvidenceForm(prev => ({
                  ...prev,
                  trainingCourseId: selectedCourse.id,
                  companyId: selectedCompanyId,
                }));
                ops.setShowEvidenceModal(true);
              }
            }}
          />

          <CourseModal
            isOpen={ops.showCourseModal}
            onClose={() => ops.setShowCourseModal(false)}
            onSubmit={ops.handleCreateCourse}
            form={ops.courseForm}
            setForm={ops.setCourseForm}
          />

          <SessionModal
            isOpen={ops.showSessionModal}
            onClose={() => ops.setShowSessionModal(false)}
            onSubmit={ops.handleCreateSession}
            form={ops.sessionForm}
            setForm={ops.setSessionForm}
          />

          <EnrollmentModal
            isOpen={ops.showEnrollModal}
            onClose={() => ops.setShowEnrollModal(false)}
            onSubmit={ops.handleEnroll}
            form={ops.enrollForm}
            setForm={ops.setEnrollForm}
          />

          <EvaluateModal
            isOpen={ops.showEvaluateModal}
            onClose={() => ops.setShowEvaluateModal(false)}
            onSubmit={ops.handleEvaluate}
            selectedEnrollment={ops.selectedEnrollmentForEval}
            form={ops.evalForm}
            setForm={ops.setEvalForm}
          />

          <Dc3Modal
            isOpen={ops.showDc3Modal}
            onClose={() => ops.setShowDc3Modal(false)}
            onSubmit={ops.handleIssueDc3}
            form={ops.dc3Form}
            setForm={ops.setDc3Form}
          />

          <EscuelitaModal
            isOpen={ops.showEscuelitaModal}
            onClose={() => ops.setShowEscuelitaModal(false)}
            onSubmit={ops.handleCreateProfile}
            form={ops.escuelitaForm}
            setForm={ops.setEscuelitaForm}
          />

          <ReleaseModal
            isOpen={ops.showReleaseModal}
            onClose={() => ops.setShowReleaseModal(false)}
            onSubmit={ops.handleReleaseToRoute}
            selectedProfile={ops.selectedProfileForRelease}
            form={ops.releaseForm}
            setForm={ops.setReleaseForm}
          />

          <EvidenceModal
            isOpen={ops.showEvidenceModal}
            onClose={() => ops.setShowEvidenceModal(false)}
            onSubmit={ops.handleAddEvidence}
            form={ops.evidenceForm}
            setForm={ops.setEvidenceForm}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
}
