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
  IssueDc3CertificateRequest,
  CreateEmployeeTrainingProfileRequest,
  ReleaseEmployeeToRouteRequest,
  CreateCourseAttachmentEvidenceRequest,
  EmployeeTrainingProfileDto,
  TrainingEvidenceType,
} from './employeeTrainingTypes';

interface Dc3ModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: IssueDc3CertificateRequest;
  setForm: React.Dispatch<React.SetStateAction<IssueDc3CertificateRequest>>;
}

export function Dc3Modal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: Dc3ModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Emisión de Constancia DC-3 STPS</>}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Número de Empleado:"
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
            required
          />
          <VortexInput
            label="CURP (18 caracteres):"
            value={form.employeeCurp}
            onChange={(val) => setForm({ ...form, employeeCurp: val.toUpperCase() })}
            maxLength={18}
            required
          />
        </div>

        <VortexInput
          label="Nombre del Colaborador:"
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
          required
        />

        <VortexInput
          label="Ocupación Específica STPS:"
          value={form.employeeOccupationCategory}
          onChange={(val) => setForm({ ...form, employeeOccupationCategory: val })}
          required
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Calificación Final:"
            type="number"
            step="0.1"
            value={String(form.finalGrade)}
            onChange={(val) => setForm({ ...form, finalGrade: Number(val) })}
          />
          <VortexInput
            label="Registro Agente STPS:"
            value={form.stpsTrainerRegistrationNumber}
            onChange={(val) => setForm({ ...form, stpsTrainerRegistrationNumber: val })}
          />
        </div>

        <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
          <p className="font-bold text-[var(--vtx-textSecondary)]">Firmas Requeridas STPS:</p>
          <VortexInput
            label="Instructor / Agente Capacitador:"
            value={form.stpsTrainerRepresentativeSignature}
            onChange={(val) => setForm({ ...form, stpsTrainerRepresentativeSignature: val })}
          />
          <VortexInput
            label="Representante Legal de la Empresa:"
            value={form.companyLegalRepresentativeSignature}
            onChange={(val) => setForm({ ...form, companyLegalRepresentativeSignature: val })}
          />
          <VortexInput
            label="Representante de los Trabajadores (Comisión Mixta):"
            value={form.jointCommissionRepresentativeSignature}
            onChange={(val) => setForm({ ...form, jointCommissionRepresentativeSignature: val })}
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Acreditación de Seguridad en Cadena de Suministro Seguridad Operativa"
            checked={form.isCtpatEndorsed}
            onChange={(checked) => setForm({ ...form, isCtpatEndorsed: checked })}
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
            variant="success"
            type="submit"
          >
            Emitir y Timbrar DC-3
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface EscuelitaModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateEmployeeTrainingProfileRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateEmployeeTrainingProfileRequest>>;
}

export function EscuelitaModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: EscuelitaModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Alta de Aprendiz a "La Escuelita"</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Número de Empleado:"
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
            required
          />
          <VortexInput
            label="Nombre del Aprendiz:"
            value={form.employeeName}
            onChange={(val) => setForm({ ...form, employeeName: val })}
            required
          />
        </div>

        <VortexInput
          label="Mentor / Operador Instructor:"
          value={form.mentorInstructorName || ''}
          onChange={(val) => setForm({ ...form, mentorInstructorName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Horas Aula Teórica:"
            type="number"
            value={String(form.classroomHoursCompleted)}
            onChange={(val) => setForm({ ...form, classroomHoursCompleted: Number(val) })}
          />
          <VortexInput
            label="Horas Simulador:"
            type="number"
            value={String(form.simulatorHoursCompleted)}
            onChange={(val) => setForm({ ...form, simulatorHoursCompleted: Number(val) })}
          />
          <VortexInput
            label="Horas Maniobras Patio:"
            type="number"
            value={String(form.yardManeuverHoursCompleted)}
            onChange={(val) => setForm({ ...form, yardManeuverHoursCompleted: Number(val) })}
          />
          <VortexInput
            label="Horas Ruta Supervisada:"
            type="number"
            value={String(form.supervisedRouteHoursCompleted)}
            onChange={(val) => setForm({ ...form, supervisedRouteHoursCompleted: Number(val) })}
          />
        </div>

        <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
          <p className="font-bold text-[var(--vtx-textSecondary)]">Requisitos Previos Obligatorios:</p>
          <VortexCheckbox
            label="Examen Psicofísico Médico Vigente"
            checked={form.hasPassedMedicalPsychophysicalExam}
            onChange={(checked) => setForm({ ...form, hasPassedMedicalPsychophysicalExam: checked })}
          />
          <VortexCheckbox
            label="Examen Antidoping Aprobado (7 parámetros)"
            checked={form.hasPassedToxicologyAntidopingExam}
            onChange={(checked) => setForm({ ...form, hasPassedToxicologyAntidopingExam: checked })}
          />
          <VortexCheckbox
            label="Investigación de Antecedentes Seguridad"
            checked={form.hasPassedCtpatBackgroundSecurityCheck}
            onChange={(checked) => setForm({ ...form, hasPassedCtpatBackgroundSecurityCheck: checked })}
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
            Registrar Expediente
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface ReleaseModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  selectedProfile: EmployeeTrainingProfileDto | null;
  form: ReleaseEmployeeToRouteRequest;
  setForm: React.Dispatch<React.SetStateAction<ReleaseEmployeeToRouteRequest>>;
}

export function ReleaseModal({
  isOpen,
  onClose,
  onSubmit,
  selectedProfile,
  form,
  setForm,
}: ReleaseModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedProfile) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Autorización de Liberación a Ruta Autónoma</>}
      subtitle={<>{t('Colaborador:')} <strong>{selectedProfile.employeeName}</strong> ({selectedProfile.employeeNumber})</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexInput
          label="Supervisor / Evaluador que autoriza:"
          value={form.authorizingSupervisorUserId}
          onChange={(val) => setForm({ ...form, authorizingSupervisorUserId: val })}
          required
        />

        <VortexTextarea
          label="Dictamen y Notas de Liberación:"
          value={form.finalReleaseNotes}
          onChange={(val) => setForm({ ...form, finalReleaseNotes: val })}
          rows={3}
          required
        />

        <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-lg border border-[var(--vtx-semanticWarnBorder)] text-[11px] text-[var(--vtx-semanticWarnText)]">
          ⚠️ Al confirmar la liberación, el sistema validará que el aprendiz cumpla con la company policy: horas mínimas de formación, simulador y exámenes médicos vigentes.
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="success"
            type="submit"
          >
            Confirmar Liberación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface EvidenceModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: CreateCourseAttachmentEvidenceRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateCourseAttachmentEvidenceRequest>>;
}

export function EvidenceModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: EvidenceModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Adjuntar Evidencia de Capacitación</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexSelect
          label="Tipo de Documento:"
          value={form.evidenceType}
          onChange={(val) => setForm({ ...form, evidenceType: val as TrainingEvidenceType })}
          options={[
            { value: 'ConstanciaDc3Firmada', label: 'Constancia DC-3 STPS Firmada' },
            { value: 'DiplomaCertificadoAcreditacion', label: 'Diploma / Certificado Institucional' },
            { value: 'ListaAsistenciaFirmada', label: 'Lista de Asistencia Firmada' },
            { value: 'EvidenciaFotograficaCapacitacion', label: 'Evidencia Fotográfica de Sesión' },
            { value: 'EvaluacionExamenFisicoEscrito', label: 'Examen Escrito / Práctico Calificado' },
            { value: 'LicenciaAptoMedico', label: 'Licencia / Certificado Médico' },
          ]}
        />

        <VortexInput
          label="Título del Documento:"
          value={form.documentTitle}
          onChange={(val) => setForm({ ...form, documentTitle: val })}
          placeholder={t('Ej. Lista Asistencia - Manejo Defensivo Día 1')}
          required
        />

        <VortexInput
          label="Nombre de Archivo Digital:"
          value={form.fileName}
          onChange={(val) => setForm({ ...form, fileName: val })}
          required
        />

        <VortexInput
          label="Nombre de Participante (Opcional):"
          value={form.employeeName || ''}
          onChange={(val) => setForm({ ...form, employeeName: val })}
          placeholder={t('Dejar en blanco si es lista grupal')}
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
            Adjuntar Documento
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
