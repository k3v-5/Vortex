import { FormEvent } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateCourseEnrollmentRequest,
  RecordCourseAttendanceAndScoreRequest,
  CourseEnrollmentDto,
} from './employeeTrainingTypes';

interface EnrollmentModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateCourseEnrollmentRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateCourseEnrollmentRequest>>;
}

export function EnrollmentModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: EnrollmentModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Inscribir Colaborador al Curso</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexInput
          label="Número de Empleado:"
          value={form.employeeNumber}
          onChange={(val) => setForm({ ...form, employeeNumber: val })}
          placeholder="Ej. EMP-0101"
          required
        />

        <VortexInput
          label="Nombre del Colaborador:"
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
          required
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Departamento:"
            value={form.department}
            onChange={(val) => setForm({ ...form, department: val })}
          />
          <VortexInput
            label="Puesto:"
            value={form.jobPosition}
            onChange={(val) => setForm({ ...form, jobPosition: val })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Inscribir
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface EvaluateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  selectedEnrollment: CourseEnrollmentDto | null;
  form: RecordCourseAttendanceAndScoreRequest;
  setForm: React.Dispatch<React.SetStateAction<RecordCourseAttendanceAndScoreRequest>>;
}

export function EvaluateModal({
  isOpen,
  onClose,
  onSubmit,
  selectedEnrollment,
  form,
  setForm,
}: EvaluateModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedEnrollment) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Evaluar Participante</>}
      subtitle={<>{selectedEnrollment.employeeName} ({selectedEnrollment.employeeNumber})</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Sesiones Asistidas:"
            type="number"
            value={String(form.attendedSessionsCount)}
            onChange={(val) => setForm({ ...form, attendedSessionsCount: Number(val) })}
          />
          <VortexInput
            label="% de Asistencia:"
            type="number"
            value={String(form.attendancePercentage)}
            onChange={(val) => setForm({ ...form, attendancePercentage: Number(val) })}
          />
        </div>

        <VortexInput
          label="Calificación Final (0 - 100):"
          type="number"
          step="0.1"
          value={String(form.evaluationScore)}
          onChange={(val) => setForm({ ...form, evaluationScore: Number(val) })}
          required
        />

        <VortexTextarea
          label="Observaciones del Instructor:"
          value={form.remarks || ''}
          onChange={(val) => setForm({ ...form, remarks: val })}
          rows={2}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Calificación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
