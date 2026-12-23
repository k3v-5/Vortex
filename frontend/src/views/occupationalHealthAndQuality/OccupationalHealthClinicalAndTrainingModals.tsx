import React from 'react';
import {
  VortexButton,
  VortexCheckbox,
  VortexInput,
  VortexModal,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateWorkerClinicalHistoryPayload,
  CreateWorkerPrescriptionPayload,
  CreateWorkforceTrainingCoursePayload,
  EnrollWorkerInCoursePayload,
  GradeCourseEnrollmentPayload,
  WorkerTrainingCourseDto,
} from '../../types/modular-engine';

interface OccupationalHealthClinicalAndTrainingModalsProps {
  showNewEvaluationModal: boolean;
  setShowNewEvaluationModal: (val: boolean) => void;
  evalForm: CreateWorkerClinicalHistoryPayload;
  setEvalForm: React.Dispatch<React.SetStateAction<CreateWorkerClinicalHistoryPayload>>;
  handleCreateEvaluation: (e: React.FormEvent) => void;
  showNewPrescriptionModal: boolean;
  setShowNewPrescriptionModal: (val: boolean) => void;
  prescriptionForm: CreateWorkerPrescriptionPayload;
  setPrescriptionForm: React.Dispatch<React.SetStateAction<CreateWorkerPrescriptionPayload>>;
  handleCreatePrescription: (e: React.FormEvent) => void;
  showNewCourseModal: boolean;
  setShowNewCourseModal: (val: boolean) => void;
  courseForm: CreateWorkforceTrainingCoursePayload;
  setCourseForm: React.Dispatch<React.SetStateAction<CreateWorkforceTrainingCoursePayload>>;
  handleCreateCourse: (e: React.FormEvent) => void;
  showEnrollModal: boolean;
  setShowEnrollModal: (val: boolean) => void;
  selectedCourse: WorkerTrainingCourseDto | null;
  enrollForm: EnrollWorkerInCoursePayload;
  setEnrollForm: React.Dispatch<React.SetStateAction<EnrollWorkerInCoursePayload>>;
  handleEnrollWorker: (e: React.FormEvent) => void;
  showGradeModal: boolean;
  setShowGradeModal: (val: boolean) => void;
  gradeForm: GradeCourseEnrollmentPayload;
  setGradeForm: React.Dispatch<React.SetStateAction<GradeCourseEnrollmentPayload>>;
  handleGradeEnrollment: (e: React.FormEvent) => void;
}

export const OccupationalHealthClinicalAndTrainingModals: React.FC<
  OccupationalHealthClinicalAndTrainingModalsProps
> = ({
  showNewEvaluationModal,
  setShowNewEvaluationModal,
  evalForm,
  setEvalForm,
  handleCreateEvaluation,
  showNewPrescriptionModal,
  setShowNewPrescriptionModal,
  prescriptionForm,
  setPrescriptionForm,
  handleCreatePrescription,
  showNewCourseModal,
  setShowNewCourseModal,
  courseForm,
  setCourseForm,
  handleCreateCourse,
  showEnrollModal,
  setShowEnrollModal,
  selectedCourse,
  enrollForm,
  setEnrollForm,
  handleEnrollWorker,
  showGradeModal,
  setShowGradeModal,
  gradeForm,
  setGradeForm,
  handleGradeEnrollment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showNewEvaluationModal}
        onClose={() => setShowNewEvaluationModal(false)}
        title="Registro de Expediente Clínico y Examen Psicofísico"
      >
        <form onSubmit={handleCreateEvaluation} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Nombre Completo del Colaborador"
              required
              value={evalForm.workerFullName}
              onChange={(val) => setEvalForm({ ...evalForm, workerFullName: val })}
              placeholder="Ej. Juan Manuel Pérez Salazar"
            />
            <VortexInput
              label="Puesto Operativo"
              required
              value={evalForm.workerJobRole}
              onChange={(val) => setEvalForm({ ...evalForm, workerJobRole: val })}
              placeholder={t('Ej. Operador Foráneo Full')}
            />
            <VortexInput
              label="Presión Sistólica (mmHg)"
              type="number"
              required
              value={evalForm.systolicPressure}
              onChange={(val) => setEvalForm({ ...evalForm, systolicPressure: Number(val) })}
            />
            <VortexInput
              label="Presión Diastólica (mmHg)"
              type="number"
              required
              value={evalForm.diastolicPressure}
              onChange={(val) => setEvalForm({ ...evalForm, diastolicPressure: Number(val) })}
            />
            <VortexInput
              label="Glucosa en Ayuno (mg/dL)"
              type="number"
              required
              value={evalForm.glucoseMgDl}
              onChange={(val) => setEvalForm({ ...evalForm, glucoseMgDl: Number(val) })}
            />
            <VortexSelect
              label="Resultado Antidoping (Toxicología)"
              value={String(evalForm.toxicologyResult)}
              onChange={(val) => setEvalForm({ ...evalForm, toxicologyResult: Number(val) })}
              options={[
                { value: '1', label: 'Negativo (Limpio)' },
                { value: '2', label: 'Positivo (No Apto)' },
                { value: '3', label: 'Muestra Inválida' },
                { value: '4', label: 'No Aplica' },
              ]}
            />
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Peso (kg) / Altura (cm)</label>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  type="number"
                  value={evalForm.weightKg}
                  onChange={(val) => setEvalForm({ ...evalForm, weightKg: Number(val) })}
                  placeholder="Kg"
                />
                <VortexInput
                  type="number"
                  value={evalForm.heightCm}
                  onChange={(val) => setEvalForm({ ...evalForm, heightCm: Number(val) })}
                  placeholder="Cm"
                />
              </div>
            </div>
            <div className="flex items-center gap-3 pt-6">
              <VortexCheckbox
                label="Requiere Lentes Graduados durante la Conducción"
                checked={evalForm.requiresCorrectiveLenses}
                onChange={(checked) => setEvalForm({ ...evalForm, requiresCorrectiveLenses: checked })}
              />
            </div>
          </div>
          <VortexTextarea
            label="Diagnóstico Clínico Integral"
            required
            rows={3}
            value={evalForm.clinicalDiagnosis}
            onChange={(val) => setEvalForm({ ...evalForm, clinicalDiagnosis: val })}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewEvaluationModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Expediente
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showNewPrescriptionModal}
        onClose={() => setShowNewPrescriptionModal(false)}
        title={t('Emisión de Receta Médica y Control Farmacológico')}
      >
        <form onSubmit={handleCreatePrescription} className="space-y-4">
          <VortexInput
            label="Nombre Comercial / Genérico del Fármaco"
            required
            value={prescriptionForm.medicationName}
            onChange={(val) => setPrescriptionForm({ ...prescriptionForm, medicationName: val })}
            placeholder={t('Ej. Paracetamol 500mg, Ketorolaco 10mg')}
          />
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Dosis y Frecuencia"
              required
              value={prescriptionForm.dosageAndFrequency}
              onChange={(val) => setPrescriptionForm({ ...prescriptionForm, dosageAndFrequency: val })}
              placeholder={t('Ej. 1 tableta cada 8 horas')}
            />
            <VortexInput
              label="Duración del Tratamiento (Días)"
              type="number"
              required
              value={prescriptionForm.treatmentDurationDays}
              onChange={(val) => setPrescriptionForm({ ...prescriptionForm, treatmentDurationDays: Number(val) })}
            />
          </div>
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
            <VortexCheckbox
              label="Contraindicado para Operación de Unidades Pesadas o Maquinaria (Causa somnolencia o lentitud de reflejos)"
              checked={prescriptionForm.contraindicatedForDriving}
              onChange={(checked) => setPrescriptionForm({ ...prescriptionForm, contraindicatedForDriving: checked })}
            />
          </div>
          <VortexTextarea
            label="Indicaciones Adicionales"
            rows={2}
            value={prescriptionForm.instructions}
            onChange={(val) => setPrescriptionForm({ ...prescriptionForm, instructions: val })}
            placeholder="Tomar después de los alimentos. Hidratación constante."
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewPrescriptionModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Emitir Receta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showNewCourseModal}
        onClose={() => setShowNewCourseModal(false)}
        title="Programar Curso de Capacitación Laboral STPS"
      >
        <form onSubmit={handleCreateCourse} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Clave de Curso"
              required
              value={courseForm.courseCode}
              onChange={(val) => setCourseForm({ ...courseForm, courseCode: val })}
              placeholder={t('Ej. CURSO-SEG-01')}
            />
            <VortexInput
              label="Nombre Oficial del Curso"
              required
              value={courseForm.courseName}
              onChange={(val) => setCourseForm({ ...courseForm, courseName: val })}
              placeholder={t('Ej. Manejo Defensivo y NOM-012')}
            />
            <VortexInput
              label="Instructor / Agente Capacitador"
              required
              value={courseForm.instructorName}
              onChange={(val) => setCourseForm({ ...courseForm, instructorName: val })}
              placeholder={t('Ej. Ing. Rodolfo Alanís')}
            />
            <VortexInput
              label="Duración (Horas)"
              type="number"
              required
              value={courseForm.durationHours}
              onChange={(val) => setCourseForm({ ...courseForm, durationHours: Number(val) })}
            />
          </div>
          <VortexTextarea
            label="Descripción y Objetivos de Aprendizaje"
            required
            rows={2}
            value={courseForm.description}
            onChange={(val) => setCourseForm({ ...courseForm, description: val })}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowNewCourseModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Programar Curso
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showEnrollModal}
        onClose={() => setShowEnrollModal(false)}
        title={`Inscribir Colaborador a ${selectedCourse?.courseName || 'Curso'}`}
      >
        <form onSubmit={handleEnrollWorker} className="space-y-4">
          <VortexInput
            label="Nombre Completo del Colaborador"
            required
            value={enrollForm.workerFullName}
            onChange={(val) => setEnrollForm({ ...enrollForm, workerFullName: val })}
            placeholder="Ej. Roberto Morales Sánchez"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Número de Empleado"
              required
              value={enrollForm.workerEmployeeNumber}
              onChange={(val) => setEnrollForm({ ...enrollForm, workerEmployeeNumber: val })}
            />
            <VortexInput
              label={t('Puesto')}
              required
              value={enrollForm.workerJobRole}
              onChange={(val) => setEnrollForm({ ...enrollForm, workerJobRole: val })}
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowEnrollModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Completar Inscripción
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showGradeModal}
        onClose={() => setShowGradeModal(false)}
        title={t('Asentar Calificación y Expedir Constancia STPS DC-3')}
      >
        <form onSubmit={handleGradeEnrollment} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Calificación Obtenida (0-100)"
              type="number"
              step="0.5"
              required
              value={gradeForm.finalGrade}
              onChange={(val) => setGradeForm({ ...gradeForm, finalGrade: Number(val) })}
            />
            <VortexInput
              label="Asistencia (%)"
              type="number"
              required
              value={gradeForm.attendancePercentage}
              onChange={(val) => setGradeForm({ ...gradeForm, attendancePercentage: Number(val) })}
            />
          </div>
          <VortexTextarea
            label="Comentarios del Instructor"
            rows={2}
            value={gradeForm.instructorComments || ''}
            onChange={(val) => setGradeForm({ ...gradeForm, instructorComments: val })}
            placeholder={t('Desempeño técnico sobresaliente en evaluaciones prácticas.')}
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setShowGradeModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Dictamen')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
