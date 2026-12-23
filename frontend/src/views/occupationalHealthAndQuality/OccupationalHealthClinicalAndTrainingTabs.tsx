import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexEmptyState,
  VortexDataTable,
  VortexCopyChip,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  WorkerClinicalHistoryDto,
  CreateWorkerPrescriptionPayload,
  WorkerMedicalPrescriptionDto,
  WorkerTrainingCourseDto,
  EnrollWorkerInCoursePayload,
  GradeCourseEnrollmentPayload,
} from '../../types/modular-engine';
import { GraduationCap, Pill, PlusCircle, Users, Award } from 'lucide-react';
import { OccupationalHealthTabId } from './types';
import { evaluationColumns, prescriptionColumns } from './occupationalHealthColumns';

interface OccupationalHealthClinicalAndTrainingTabsProps {
  activeTab: OccupationalHealthTabId;
  evalFilterAptitude: string;
  setEvalFilterAptitude: (val: string) => void;
  setShowNewEvaluationModal: (open: boolean) => void;
  evaluations: WorkerClinicalHistoryDto[];
  selectedEvaluation: WorkerClinicalHistoryDto | null;
  setSelectedEvaluation: (ev: WorkerClinicalHistoryDto | null) => void;
  loadPrescriptions: (evaluationId: number) => void;
  setPrescriptionForm: React.Dispatch<React.SetStateAction<CreateWorkerPrescriptionPayload>>;
  setShowNewPrescriptionModal: (open: boolean) => void;
  prescriptions: WorkerMedicalPrescriptionDto[];
  courses: WorkerTrainingCourseDto[];
  setShowNewCourseModal: (open: boolean) => void;
  setSelectedCourse: (course: WorkerTrainingCourseDto | null) => void;
  setEnrollForm: React.Dispatch<React.SetStateAction<EnrollWorkerInCoursePayload>>;
  setShowEnrollModal: (open: boolean) => void;
  setGradeForm: React.Dispatch<React.SetStateAction<GradeCourseEnrollmentPayload>>;
  setShowGradeModal: (open: boolean) => void;
}

export const OccupationalHealthClinicalAndTrainingTabs = ({
  activeTab,
  evalFilterAptitude,
  setEvalFilterAptitude,
  setShowNewEvaluationModal,
  evaluations,
  selectedEvaluation,
  setSelectedEvaluation,
  loadPrescriptions,
  setPrescriptionForm,
  setShowNewPrescriptionModal,
  prescriptions,
  courses,
  setShowNewCourseModal,
  setSelectedCourse,
  setEnrollForm,
  setShowEnrollModal,
  setGradeForm,
  setShowGradeModal,
}: OccupationalHealthClinicalAndTrainingTabsProps) => {
  const { t } = useVortexI18n();
  if (activeTab === 'clinical') {
    return (
      <div className="space-y-6">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div className="flex items-center gap-3">
            <label className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
              Filtrar Aptitud:
            </label>
            <VortexSelect
              value={evalFilterAptitude}
              onChange={setEvalFilterAptitude}
              options={[
                { value: 'ALL', label: 'Todos los dictámenes' },
                { value: '1', label: 'Aptos' },
                { value: '2', label: 'Apto con Restricciones' },
                { value: '3', label: 'No Apto Temporal' },
                { value: '4', label: 'No Apto Definitivo' },
              ]}
            />
          </div>
          <VortexButton variant="primary" onClick={() => setShowNewEvaluationModal(true)}>
            <PlusCircle className="w-4 h-4 mr-2" />
            Nueva Evaluación Clínica
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2">
            <VortexBlockShell title={t('Historial de Evaluaciones Psicofísicas de Colaboradores')}>
              {evaluations.length === 0 ? (
                <VortexEmptyState
                  title={t('No hay expedientes clínicos registrados')}
                  description="Inicia registrando el examen psicofísico y toxicológico de ingreso o periódico."
                  actionLabel="Registrar Examen"
                  onAction={() => setShowNewEvaluationModal(true)}
                />
              ) : (
                <VortexDataTable
                  data={evaluations.filter(
                    (e) =>
                      evalFilterAptitude === 'ALL' ||
                      e.aptitudeStatus.toString() === evalFilterAptitude
                  )}
                  columns={evaluationColumns}
                  onRowClick={(ev) => {
                    setSelectedEvaluation(ev);
                    loadPrescriptions(ev.id);
                  }}
                  emptyMessage="No se encontraron expedientes clínicos registrados."
                />
              )}
            </VortexBlockShell>
          </div>

          <div>
            <VortexBlockShell title={t('Ficha Técnica del Expediente Clínico')}>
              {selectedEvaluation ? (
                <div className="space-y-4">
                  <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-3">
                    <div className="flex items-center justify-between">
                      <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                        Folio Clínico
                      </span>
                      <VortexCopyChip
                        value={`MED-${selectedEvaluation.id.toString().padStart(6, '0')}`}
                      />
                    </div>
                    <div>
                      <h4 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                        {selectedEvaluation.workerFullName}
                      </h4>
                      <p className="text-xs text-[var(--vtx-textMuted)]">
                        {selectedEvaluation.workerJobRole} • Edad: {selectedEvaluation.workerAge}{' '}
                        años ({selectedEvaluation.gender})
                      </p>
                    </div>
                    <div className="pt-2 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between">
                      <span className="text-xs text-[var(--vtx-textMuted)]">Tipo Sanguíneo:</span>
                      <span className="font-mono text-sm font-bold text-[var(--vtx-semanticCritText)]">
                        {selectedEvaluation.bloodType}
                      </span>
                    </div>
                    <div className="flex items-center justify-between">
                      <span className="text-xs text-[var(--vtx-textMuted)]">Médico Responsable:</span>
                      <span className="text-xs text-[var(--vtx-textPrimary)] font-medium">
                        {selectedEvaluation.responsibleDoctor} (
                        {selectedEvaluation.medicalLicenseNumber})
                      </span>
                    </div>
                  </div>

                  <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-2">
                    <div className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                      Signos Vitales y Biometría
                    </div>
                    <div className="grid grid-cols-2 gap-2 text-xs pt-1">
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Presión:</span>
                        <span className="ml-1 font-mono text-[var(--vtx-textPrimary)]">
                          {selectedEvaluation.systolicPressure}/
                          {selectedEvaluation.diastolicPressure}
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Pulso:</span>
                        <span className="ml-1 font-mono text-[var(--vtx-textPrimary)]">
                          {selectedEvaluation.heartRateBpm} lpm
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Glucosa:</span>
                        <span className="ml-1 font-mono text-[var(--vtx-textPrimary)]">
                          {selectedEvaluation.glucoseMgDl} mg/dL
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Peso/Estatura:</span>
                        <span className="ml-1 font-mono text-[var(--vtx-textPrimary)]">
                          {selectedEvaluation.weightKg}kg / {selectedEvaluation.heightCm}cm
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Agudeza Visual:</span>
                        <span className="ml-1 font-mono text-[var(--vtx-textPrimary)]">
                          OI: {selectedEvaluation.visualAcuityLeftEye} | OD:{' '}
                          {selectedEvaluation.visualAcuityRightEye}
                        </span>
                      </div>
                      <div>
                        <span className="text-[var(--vtx-textMuted)]">Lentes Graduados:</span>
                        <span className="ml-1 text-[var(--vtx-textPrimary)]">
                          {selectedEvaluation.requiresCorrectiveLenses
                            ? 'Obligatorio'
                            : 'No requiere'}
                        </span>
                      </div>
                    </div>
                  </div>

                  <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-2">
                    <div className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                      Diagnóstico y Observaciones
                    </div>
                    <p className="text-xs text-[var(--vtx-textPrimary)] leading-relaxed">
                      {selectedEvaluation.clinicalDiagnosis}
                    </p>
                    {selectedEvaluation.medicalObservations && (
                      <p className="text-xs text-[var(--vtx-textMuted)] italic mt-1 border-t border-[var(--vtx-borderStrong)] pt-1">
                        Observaciones: {selectedEvaluation.medicalObservations}
                      </p>
                    )}
                  </div>

                  <div className="pt-2 flex gap-2">
                    <VortexButton
                      variant="secondary"
                      className="w-full text-xs"
                      onClick={() => {
                        setPrescriptionForm((prev) => ({
                          ...prev,
                          clinicalHistoryId: selectedEvaluation.id,
                        }));
                        setShowNewPrescriptionModal(true);
                      }}
                    >
                      <Pill className="w-3.5 h-3.5 mr-1.5 text-[var(--vtx-semanticOkText)]" />
                      Emitir Receta Médica
                    </VortexButton>
                  </div>
                </div>
              ) : (
                <VortexEmptyState
                  title="Selecciona una evaluación"
                  description="Haz clic en cualquier colaborador de la grilla para ver su expediente y emitir prescripciones."
                />
              )}
            </VortexBlockShell>
          </div>
        </div>
      </div>
    );
  }

  if (activeTab === 'prescriptions') {
    return (
      <div className="space-y-6">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Pill className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Control de Recetas Médicas y Fármacos Contraindicados
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Monitoreo de tratamientos terapéuticos que pueden alterar los reflejos o causar somnolencia durante la operación de vehículos pesados.
            </p>
          </div>
          {selectedEvaluation && (
            <VortexButton variant="primary" onClick={() => setShowNewPrescriptionModal(true)}>
              <PlusCircle className="w-4 h-4 mr-2" />
              Nueva Receta Médica
            </VortexButton>
          )}
        </div>

        <VortexBlockShell
          title={
            selectedEvaluation
              ? `Recetas Emitidas para: ${selectedEvaluation.workerFullName}`
              : 'Recetas Médicas Generales'
          }
        >
          {prescriptions.length === 0 ? (
            <VortexEmptyState
              title="Sin recetas registradas para este expediente"
              description="Presiona 'Nueva Receta Médica' para registrar el medicamento y verificar contraindicaciones para la conducción."
              actionLabel={selectedEvaluation ? 'Emitir Receta' : undefined}
              onAction={selectedEvaluation ? () => setShowNewPrescriptionModal(true) : undefined}
            />
          ) : (
            <VortexDataTable
              data={prescriptions}
              columns={prescriptionColumns}
              emptyMessage="Sin recetas registradas para este expediente."
            />
          )}
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'training') {
    return (
      <div className="space-y-6">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <GraduationCap className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Matriz de Capacitación Laboral y Acreditaciones STPS / SICT
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Programación de cursos técnicos, normativos y expedición automatizada de constancias de competencias laborales DC-3.
            </p>
          </div>
          <VortexButton variant="primary" onClick={() => setShowNewCourseModal(true)}>
            <PlusCircle className="w-4 h-4 mr-2" />
            Programar Nuevo Curso
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {courses.map((c) => (
            <div
              key={c.id}
              className="bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] p-5 hover:border-[var(--vtx-semanticOkBorder)] transition-all flex flex-col justify-between"
            >
              <div className="space-y-3">
                <div className="flex items-center justify-between">
                  <span className="font-mono text-xs font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
                    {c.courseCode}
                  </span>
                  <VortexStatusBadge
                    status={c.status === 'PROGRAMADO' ? 'PENDIENTE' : 'APROBADO'}
                    labelOverride={c.status}
                    codeOverride={c.status === 'PROGRAMADO' ? 'PROG' : 'CURS'}
                  />
                </div>
                <div>
                  <h4 className="text-base font-bold text-[var(--vtx-textPrimary)] leading-snug">
                    {c.courseName}
                  </h4>
                  <p className="text-xs text-[var(--vtx-textMuted)] mt-1 line-clamp-2">{c.description}</p>
                </div>
                <div className="pt-2 border-t border-[var(--vtx-borderStrong)] space-y-1.5 text-xs text-[var(--vtx-textSecondary)]">
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Instructor:</span>
                    <span className="font-medium text-[var(--vtx-textPrimary)]">{c.instructorName}</span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Duración:</span>
                    <span className="font-mono text-[var(--vtx-textPrimary)]">{c.durationHours} horas</span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Calificación Mínima:</span>
                    <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
                      {c.minimumPassingGrade} pts
                    </span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Constancia DC-3:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{c.stpsFormDc3Required}</span>
                  </div>
                </div>
              </div>

              <div className="pt-4 mt-4 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between gap-2">
                <VortexButton
                  variant="secondary"
                  className="w-full text-xs"
                  onClick={() => {
                    setSelectedCourse(c);
                    setEnrollForm((prev) => ({ ...prev, courseId: c.id }));
                    setShowEnrollModal(true);
                  }}
                >
                  <Users className="w-3.5 h-3.5 mr-1" />
                  Inscribir Colaborador
                </VortexButton>
                <VortexButton
                  variant="primary"
                  className="w-full text-xs"
                  onClick={() => {
                    setSelectedCourse(c);
                    setGradeForm((prev) => ({ ...prev, enrollmentId: 1 }));
                    setShowGradeModal(true);
                  }}
                >
                  <Award className="w-3.5 h-3.5 mr-1" />
                  Calificar / DC-3
                </VortexButton>
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  return null;
};
