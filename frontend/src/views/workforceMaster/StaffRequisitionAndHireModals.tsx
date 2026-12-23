import type {
  CreateStaffRequisitionPayload,
  RegisterCandidatePayload,
  HireCandidatePayload,
} from './types';
import {
  VortexButton,
  VortexModal,
  VortexValidatedInput,
} from '../../components/vortex';

interface NewRequisitionModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateStaffRequisitionPayload;
  setForm: (form: CreateStaffRequisitionPayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const NewRequisitionModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: NewRequisitionModalProps) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Crear Requisición de Personal"
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-3">
      <VortexValidatedInput
        label="Puesto Requerido"
        value={form.positionTitle}
        onChange={(val: string) => setForm({ ...form, positionTitle: val })}
        ruleType="REQUIRED"
      />
      <div className="grid grid-cols-2 gap-3">
        <VortexValidatedInput
          label="Vacantes Solicitadas"
          value={form.vacanciesRequested.toString()}
          onChange={(val: string) => setForm({ ...form, vacanciesRequested: Number(val) || 1 })}
          ruleType="DECIMAL"
        />
        <VortexValidatedInput
          label="Urgencia"
          value={form.urgencyLevel}
          onChange={(val: string) => setForm({ ...form, urgencyLevel: val })}
          placeholder="NORMAL / HIGH / CRITICAL"
        />
      </div>
      <div className="grid grid-cols-2 gap-3">
        <VortexValidatedInput
          label="Sueldo Mínimo ($)"
          value={form.salaryRangeMin.toString()}
          onChange={(val: string) => setForm({ ...form, salaryRangeMin: Number(val) || 0 })}
          ruleType="DECIMAL"
        />
        <VortexValidatedInput
          label="Sueldo Máximo ($)"
          value={form.salaryRangeMax.toString()}
          onChange={(val: string) => setForm({ ...form, salaryRangeMax: Number(val) || 0 })}
          ruleType="DECIMAL"
        />
      </div>
      <VortexValidatedInput
        label="Justificación de Apertura"
        value={form.justification}
        onChange={(val: string) => setForm({ ...form, justification: val })}
        ruleType="REQUIRED"
      />

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Crear Requisición
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface CandidateEvaluationModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: RegisterCandidatePayload;
  setForm: (form: RegisterCandidatePayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const CandidateEvaluationModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: CandidateEvaluationModalProps) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Evaluar Candidato para Requisición"
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-3">
      <VortexValidatedInput
        label="Nombre Completo del Candidato"
        value={form.candidateName}
        onChange={(val: string) => setForm({ ...form, candidateName: val })}
        ruleType="REQUIRED"
      />
      <div className="grid grid-cols-2 gap-3">
        <VortexValidatedInput
          label="RFC Candidato"
          value={form.candidateRfc}
          onChange={(val: string) => setForm({ ...form, candidateRfc: val.toUpperCase() })}
          ruleType="RFC"
        />
        <VortexValidatedInput
          label="Teléfono Móvil"
          value={form.candidatePhone}
          onChange={(val: string) => setForm({ ...form, candidatePhone: val })}
          ruleType="REQUIRED"
        />
      </div>
      <VortexValidatedInput
        label="Años de Experiencia"
        value={form.yearsOfExperience.toString()}
        onChange={(val: string) => setForm({ ...form, yearsOfExperience: Number(val) || 0 })}
        ruleType="DECIMAL"
      />
      <VortexValidatedInput
        label="Notas de Evaluación Técnica / Psicométrica"
        value={form.evaluationNotes || ''}
        onChange={(val: string) => setForm({ ...form, evaluationNotes: val })}
      />

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Registrar Candidato
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);

interface HireCandidateModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: HireCandidatePayload;
  setForm: (form: HireCandidatePayload) => void;
  onSubmit: () => void;
  isSubmitting: boolean;
}

export const HireCandidateModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  isSubmitting,
}: HireCandidateModalProps) => (
  <VortexModal
    isOpen={isOpen}
    onClose={onClose}
    title="Formalizar Contratación de Candidato"
    maxWidthClass="max-w-xl"
  >
    <div className="space-y-3">
      <p className="text-xs text-[var(--vtx-textMuted)]">
        Genera automáticamente el expediente maestro con número de nómina asignado y actualiza la requisición.
      </p>
      <VortexValidatedInput
        label="Número de Nómina a Asignar"
        value={form.employeeNumber}
        onChange={(val: string) => setForm({ ...form, employeeNumber: val })}
        ruleType="REQUIRED"
      />
      <VortexValidatedInput
        label="Fecha de Ingreso"
        value={form.hireDate}
        onChange={(val: string) => setForm({ ...form, hireDate: val })}
        ruleType="REQUIRED"
      />
      <VortexValidatedInput
        label="Salario Diario Pactado ($)"
        value={form.dailyWage.toString()}
        onChange={(val: string) => setForm({ ...form, dailyWage: Number(val) || 0 })}
        ruleType="DECIMAL"
      />

      <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
        <VortexButton variant="ghost" onClick={onClose}>
          Cancelar
        </VortexButton>
        <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
          Confirmar Contratación
        </VortexButton>
      </div>
    </div>
  </VortexModal>
);
