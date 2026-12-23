import { FormEvent } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateTrainingCourseRequest,
  CreateTrainingModuleSessionRequest,
  TrainingModality,
} from './employeeTrainingTypes';

interface CourseModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateTrainingCourseRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateTrainingCourseRequest>>;
}

export function CourseModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: CourseModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Programar Nuevo Curso de Capacitación</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código de Curso:"
            value={form.courseCode}
            onChange={(val) => setForm({ ...form, courseCode: val })}
            required
          />
          <VortexSelect
            label="Modalidad:"
            value={form.modality}
            onChange={(val) => setForm({ ...form, modality: val as TrainingModality })}
            options={[
              { value: 'Presencial', label: 'Presencial' },
              { value: 'VirtualEnVivo', label: 'Virtual en Vivo' },
              { value: 'AutodirigidoEnLinea', label: 'Autodirigido en Línea' },
              { value: 'Hibrido', label: 'Híbrido' },
            ]}
          />
        </div>

        <VortexInput
          label="Nombre del Curso:"
          value={form.courseName}
          onChange={(val) => setForm({ ...form, courseName: val })}
          required
        />

        <VortexTextarea
          label="Descripción / Temario Sintético:"
          value={form.description}
          onChange={(val) => setForm({ ...form, description: val })}
          rows={2}
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Norma / Estándar STPS:"
            value={form.standardTopicNorm}
            onChange={(val) => setForm({ ...form, standardTopicNorm: val })}
          />
          <VortexInput
            label="Duración Total (Horas):"
            type="number"
            value={String(form.totalDurationHours)}
            onChange={(val) => setForm({ ...form, totalDurationHours: Number(val) })}
          />
          <VortexInput
            label="Cupo Máximo:"
            type="number"
            value={String(form.maxAttendeesCapacity)}
            onChange={(val) => setForm({ ...form, maxAttendeesCapacity: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Instructor:"
            value={form.instructorName}
            onChange={(val) => setForm({ ...form, instructorName: val })}
            required
          />
          <VortexInput
            label="RFC Instructor:"
            value={form.instructorRfc}
            onChange={(val) => setForm({ ...form, instructorRfc: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Registro STPS Agente Capacitador:"
            value={form.instructorStpsRegistrationKey}
            onChange={(val) => setForm({ ...form, instructorStpsRegistrationKey: val })}
          />
          <VortexInput
            label="Sede / Ubicación:"
            value={form.venueLocation}
            onChange={(val) => setForm({ ...form, venueLocation: val })}
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Emite Constancia Oficial de Competencias DC-3 STPS"
            checked={form.issuesStpsDc3Certificate}
            onChange={(checked) => setForm({ ...form, issuesStpsDc3Certificate: checked })}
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
            Guardar Curso
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface SessionModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateTrainingModuleSessionRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateTrainingModuleSessionRequest>>;
}

export function SessionModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: SessionModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Agregar Módulo / Sesión al Curso</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexInput
          label="Título del Módulo / Tema:"
          value={form.topicTitle}
          onChange={(val) => setForm({ ...form, topicTitle: val })}
          required
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Fecha:"
            type="date"
            value={form.sessionDateUtc}
            onChange={(val) => setForm({ ...form, sessionDateUtc: val })}
          />
          <VortexInput
            label="Duración (Horas):"
            type="number"
            value={String(form.durationHours)}
            onChange={(val) => setForm({ ...form, durationHours: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Hora Inicio:"
            value={form.startTime}
            onChange={(val) => setForm({ ...form, startTime: val })}
          />
          <VortexInput
            label="Hora Fin:"
            value={form.endTime}
            onChange={(val) => setForm({ ...form, endTime: val })}
          />
        </div>

        <VortexInput
          label="Aula / Espacio:"
          value={form.venueRoom}
          onChange={(val) => setForm({ ...form, venueRoom: val })}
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
            Agregar Sesión
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
