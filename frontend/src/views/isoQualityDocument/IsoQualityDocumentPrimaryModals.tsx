import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type {
  IsoQualityDocumentDto,
  CreateIsoQualityDocumentRequest,
  IssueUncontrolledCopyRequest,
} from '../../types/modular-engine';

interface NewDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateIsoQualityDocumentRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateIsoQualityDocumentRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const NewDocumentModal: React.FC<NewDocumentModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Documento Maestro SGC ISO 9001:2015</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Clave ISO"
            required
            placeholder="PR-SGC-001"
            value={form.documentCode}
            onChange={(val) => setForm({ ...form, documentCode: val })}
          />
          <VortexSelect
            label={t('Tipo de Documento')}
            required
            value={form.documentTypeName}
            onChange={(val) => setForm({ ...form, documentTypeName: val })}
            options={[
              { value: 'Manual', label: 'Manual de Calidad' },
              { value: 'Politica', label: 'Política' },
              { value: 'Procedimiento', label: 'Procedimiento' },
              { value: 'Instruccion', label: 'Instrucción de Trabajo' },
              { value: 'Formato', label: 'Formato / Registro' },
            ]}
          />
        </div>

        <VortexInput
          label="Título del Documento"
          required
          placeholder="Procedimiento para el Control de Información Documentada"
          value={form.title}
          onChange={(val) => setForm({ ...form, title: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Responsable de Elaboración"
            required
            placeholder="Ing. Roberto Méndez"
            value={form.responsibleAuthor}
            onChange={(val) => setForm({ ...form, responsibleAuthor: val })}
          />
          <VortexInput
            label={t('Departamento')}
            value={form.departmentName}
            onChange={(val) => setForm({ ...form, departmentName: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Nombre Archivo Digital"
            required
            placeholder="PR-SGC-001_ControlDocs.pdf"
            value={form.fileName}
            onChange={(val) => setForm({ ...form, fileName: val })}
          />
          <VortexInput
            label="Ubicación / Bóveda"
            value={form.locationArea}
            onChange={(val) => setForm({ ...form, locationArea: val })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Crear y Firmar Documento
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ReviseDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedDoc: IsoQualityDocumentDto | null;
  newRevisionNumber: number;
  setNewRevisionNumber: (val: number) => void;
  onConfirm: () => Promise<void>;
}

export const ReviseDocumentModal: React.FC<ReviseDocumentModalProps> = ({
  isOpen,
  onClose,
  selectedDoc,
  newRevisionNumber,
  setNewRevisionNumber,
  onConfirm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedDoc) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Incrementar Versión / Revisión</>}
      maxWidthClass="max-w-md"
    >
      <div className="space-y-4">
        <p className="text-sm text-[var(--vtx-textSecondary)]">
          Documento:{' '}
          <strong className="font-mono text-[var(--vtx-semanticCryoText)]">
            {selectedDoc.documentCode}
          </strong>{' '}
          &mdash; {selectedDoc.title}
        </p>
        <VortexInput
          label="Nueva Revisión"
          type="number"
          min={selectedDoc.revisionNumber + 1}
          value={newRevisionNumber}
          onChange={(val) => setNewRevisionNumber(Number(val))}
        />
        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="button" variant="primary" onClick={onConfirm}>
            Confirmar y Re-calcular Próxima Revisión
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface IssueCopyModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: IssueUncontrolledCopyRequest;
  setForm: React.Dispatch<React.SetStateAction<IssueUncontrolledCopyRequest>>;
  documents: IsoQualityDocumentDto[];
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const IssueCopyModal: React.FC<IssueCopyModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  documents,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && form.authorizedBy !== sessionAuthorizer) {
      setForm({ ...form, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, form.authorizedBy]);

  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Emisión de Copia No Controlada</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexSelect
          label="Documento ISO"
          required
          value={form.isoDocumentId}
          onChange={(val) => setForm({ ...form, isoDocumentId: Number(val) })}
          options={[
            { value: 0, label: 'Seleccione documento...' },
            ...documents.map((d) => ({
              value: d.id,
              label: `${d.documentCode} - ${d.title} (Rev. ${d.revisionNumber})`,
            })),
          ]}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Solicitante')}
            required
            placeholder="Carlos Alférez"
            value={form.requesterName}
            onChange={(val) => setForm({ ...form, requesterName: val })}
          />
          <VortexInput
            label={t('Departamento')}
            required
            placeholder="Mantenimiento"
            value={form.departmentName}
            onChange={(val) => setForm({ ...form, departmentName: val })}
          />
        </div>

        <VortexInput
          label="Motivo de Emisión"
          required
          placeholder={t('Consulta técnica temporal en taller de suspensiones')}
          value={form.purposeReason}
          onChange={(val) => setForm({ ...form, purposeReason: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="No. Copias (1 - 10)"
            type="number"
            required
            min={1}
            max={10}
            value={form.copiesIssued}
            onChange={(val) => setForm({ ...form, copiesIssued: Number(val) })}
          />
          <VortexInput
            label={t('Autorizado Por')}
            readOnly
            disabled
            value={sessionAuthorizer}
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Emitir y Aplicar Marca de Agua
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
