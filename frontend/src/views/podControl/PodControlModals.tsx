import React from 'react';
import {
  PodDocumentType,
  CreatePodTripMasterRequest,
  UploadPodDocumentFileRequest,
  AuditPodDocumentFileRequest,
  PodDocumentFileDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  PlusCircle,
  CheckSquare,
} from 'lucide-react';

interface PodControlCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  createForm: CreatePodTripMasterRequest;
  setCreateForm: React.Dispatch<React.SetStateAction<CreatePodTripMasterRequest>>;
  loading: boolean;
}

export const PodControlCreateModal: React.FC<PodControlCreateModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  createForm,
  setCreateForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <PlusCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Registrar Nuevo Expediente POD
        </>
      }
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Asignación / Viaje *"
            required
            value={createForm.assignmentOrderFolio}
            onChange={(val) => setCreateForm({ ...createForm, assignmentOrderFolio: val })}
          />
          <VortexInput
            label="Folio Torre de Control"
            value={createForm.tripTrackingFolio}
            onChange={(val) => setCreateForm({ ...createForm, tripTrackingFolio: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código Cliente *"
            required
            value={createForm.customerCode}
            onChange={(val) => setCreateForm({ ...createForm, customerCode: val })}
          />
          <VortexInput
            label="Razón Social Cliente *"
            required
            value={createForm.customerName}
            onChange={(val) => setCreateForm({ ...createForm, customerName: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Ciudad Destino *"
            required
            value={createForm.deliveryDestinationCity}
            onChange={(val) => setCreateForm({ ...createForm, deliveryDestinationCity: val })}
          />
          <VortexInput
            label="Dirección / Muelle de Descarga *"
            required
            value={createForm.deliveryAddress}
            onChange={(val) => setCreateForm({ ...createForm, deliveryAddress: val })}
          />
        </div>

        <VortexTextarea
          label="Notas y Condiciones de Descarga"
          rows={2}
          value={createForm.notes}
          onChange={(val) => setCreateForm({ ...createForm, notes: val })}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
            {loading ? 'Creando...' : 'Crear Expediente'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PodControlUploadModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  uploadForm: UploadPodDocumentFileRequest;
  setUploadForm: React.Dispatch<React.SetStateAction<UploadPodDocumentFileRequest>>;
  loading: boolean;
}

export const PodControlUploadModal: React.FC<PodControlUploadModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  uploadForm,
  setUploadForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <PlusCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Cargar Evidencia Digital (POD)
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <VortexSelect
          label="Tipo de Evidencia / Documento *"
          value={uploadForm.documentType}
          onChange={(val) => setUploadForm({ ...uploadForm, documentType: Number(val) })}
          options={[
            { value: PodDocumentType.RemisionSelladaCliente, label: 'Remisión Sellada del Cliente' },
            { value: PodDocumentType.CartaPorteOriginalSellada, label: 'Carta Porte Original Sellada' },
            { value: PodDocumentType.TicketBasculaDescarga, label: 'Ticket de Báscula de Descarga' },
            { value: PodDocumentType.HojaInspeccionDescarga, label: 'Hoja de Inspección de Descarga' },
            { value: PodDocumentType.FotoRampaManiobras, label: 'Foto de Rampa / Maniobras' },
            { value: PodDocumentType.CertificadoCalidadTemperatura, label: 'Certificado de Calidad / Termógrafo' },
            { value: PodDocumentType.ActaDiscrepanciaOMerma, label: 'Acta de Discrepancia o Merma' },
          ]}
        />

        <VortexInput
          label="Nombre de Archivo *"
          required
          value={uploadForm.fileName}
          onChange={(val) => setUploadForm({ ...uploadForm, fileName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Nombre Completo del Receptor"
            value={uploadForm.recipientFullName}
            onChange={(val) => setUploadForm({ ...uploadForm, recipientFullName: val })}
          />
          <VortexInput
            label="Identificación / Gafete Receptor"
            value={uploadForm.recipientIdNumber}
            onChange={(val) => setUploadForm({ ...uploadForm, recipientIdNumber: val })}
          />
        </div>

        <VortexInput
          label="Hash Criptográfico Control (Generado Automáticamente)"
          readOnly
          value={uploadForm.fileHashSha256}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
            {loading ? 'Subiendo...' : 'Registrar Evidencia'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PodControlAuditModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  auditForm: AuditPodDocumentFileRequest;
  setAuditForm: React.Dispatch<React.SetStateAction<AuditPodDocumentFileRequest>>;
  selectedFile: PodDocumentFileDto | null;
  loading: boolean;
}

export const PodControlAuditModal: React.FC<PodControlAuditModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  auditForm,
  setAuditForm,
  selectedFile,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedFile) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <CheckSquare className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Auditoría de Calidad Documental
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] text-[11px] block">Documento Seleccionado:</span>
          <p className="font-semibold text-[var(--vtx-textPrimary)]">{selectedFile.fileName}</p>
          <p className="text-[var(--vtx-textMuted)] text-[11px] font-mono">{selectedFile.documentTypeName}</p>
        </div>

        <div className="space-y-2 pt-2">
          <VortexCheckbox
            label="100% Legible (Sin manchas, reflejos ni cortes)"
            checked={auditForm.isLegible}
            onChange={(checked) => setAuditForm({ ...auditForm, isLegible: checked })}
          />

          <VortexCheckbox
            label="Sello Oficial de Recepción Presente"
            checked={auditForm.hasOfficialStamp}
            onChange={(checked) => setAuditForm({ ...auditForm, hasOfficialStamp: checked })}
          />

          <VortexCheckbox
            label="Firma de Recepción del Cliente Presente"
            checked={auditForm.hasRecipientSignature}
            onChange={(checked) => setAuditForm({ ...auditForm, hasRecipientSignature: checked })}
          />
        </div>

        <VortexSelect
          label="Dictamen del Auditor *"
          value={auditForm.isApproved ? 'APROBADO' : 'RECHAZADO'}
          onChange={(val) => setAuditForm({ ...auditForm, isApproved: val === 'APROBADO' })}
          options={[
            { value: 'APROBADO', label: 'APROBADO (Cumple criterios de calidad)' },
            { value: 'RECHAZADO', label: 'RECHAZADO (Ilegible / Incompleto)' },
          ]}
        />

        <VortexTextarea
          label="Observaciones de Auditoría *"
          rows={2}
          required
          value={auditForm.auditNotes}
          onChange={(val) => setAuditForm({ ...auditForm, auditNotes: val })}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
            {loading ? 'Guardando...' : 'Registrar Dictamen'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
