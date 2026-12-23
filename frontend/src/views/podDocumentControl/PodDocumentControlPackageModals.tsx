import React from 'react';
import { Send } from 'lucide-react';
import {
  CreateOrUpdatePackagePayload,
  UploadProofDocumentPayload,
  ReleasePackageForBillingPayload,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface PodDocumentControlPackageModalsProps {
  showPackageModal: boolean;
  setShowPackageModal: (val: boolean) => void;
  packageForm: CreateOrUpdatePackagePayload;
  setPackageForm: React.Dispatch<React.SetStateAction<CreateOrUpdatePackagePayload>>;
  onCreatePackage: (e: React.FormEvent) => Promise<void>;

  showUploadModal: boolean;
  setShowUploadModal: (val: boolean) => void;
  uploadForm: UploadProofDocumentPayload;
  setUploadForm: React.Dispatch<React.SetStateAction<UploadProofDocumentPayload>>;
  onUploadProof: (e: React.FormEvent) => Promise<void>;

  showReleaseModal: boolean;
  setShowReleaseModal: (val: boolean) => void;
  releaseForm: ReleasePackageForBillingPayload;
  setReleaseForm: React.Dispatch<React.SetStateAction<ReleasePackageForBillingPayload>>;
  onReleasePackage: (e: React.FormEvent) => Promise<void>;
}

export const PodDocumentControlPackageModals: React.FC<PodDocumentControlPackageModalsProps> = ({
  showPackageModal,
  setShowPackageModal,
  packageForm,
  setPackageForm,
  onCreatePackage,
  showUploadModal,
  setShowUploadModal,
  uploadForm,
  setUploadForm,
  onUploadProof,
  showReleaseModal,
  setShowReleaseModal,
  releaseForm,
  setReleaseForm,
  onReleasePackage,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showPackageModal}
        onClose={() => setShowPackageModal(false)}
        title={t('Aperturar Expediente Digital de Viaje')}
        maxWidthClass="max-w-4xl"
      >
        <form onSubmit={onCreatePackage} className="space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexInput
              label="Folio de Bitácora / Viaje *"
              required
              placeholder={t('Ej. BIT-2026-001')}
              value={packageForm.tripFolio}
              onChange={(val) => setPackageForm({ ...packageForm, tripFolio: val })}
            />
            <VortexInput
              label="Orden de Carga / Asignación"
              placeholder="Ej. ORD-2026-9001"
              value={packageForm.assignmentOrderFolio}
              onChange={(val) => setPackageForm({ ...packageForm, assignmentOrderFolio: val })}
            />
            <VortexInput
              label="Cliente / Razón Social *"
              required
              placeholder={t('Ej. ACME LOGISTICS')}
              value={packageForm.clientName}
              onChange={(val) => setPackageForm({ ...packageForm, clientName: val })}
            />
            <VortexInput
              label="Fecha Estimada de Entrega"
              type="date"
              value={packageForm.deliveryDateUtc}
              onChange={(val) => setPackageForm({ ...packageForm, deliveryDateUtc: val })}
            />
            <VortexInput
              label={t('Origen')}
              placeholder="Ej. MONTERREY, NL"
              value={packageForm.origin}
              onChange={(val) => setPackageForm({ ...packageForm, origin: val })}
            />
            <VortexInput
              label={t('Destino')}
              placeholder="Ej. NUEVO LAREDO, TAMPS"
              value={packageForm.destination}
              onChange={(val) => setPackageForm({ ...packageForm, destination: val })}
            />
            <VortexInput
              label="Operador *"
              required
              placeholder="Ej. JUAN PEREZ"
              value={packageForm.driverName}
              onChange={(val) => setPackageForm({ ...packageForm, driverName: val })}
            />
            <VortexInput
              label="Tractocamión (Económico) *"
              required
              placeholder="Ej. ECO-501"
              value={packageForm.tractorNumber}
              onChange={(val) => setPackageForm({ ...packageForm, tractorNumber: val })}
            />
          </div>
          <VortexTextarea
            label="Observaciones del Viaje"
            rows={2}
            placeholder={t('Instrucciones especiales de entrega...')}
            value={packageForm.notes}
            onChange={(val) => setPackageForm({ ...packageForm, notes: val })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowPackageModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Expediente
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showUploadModal}
        onClose={() => setShowUploadModal(false)}
        title={t('Cargar Evidencia Digital de Entrega (POD)')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onUploadProof} className="space-y-4">
          <VortexSelect
            label="Tipo de Documento / Evidencia *"
            value={String(uploadForm.documentType)}
            onChange={(val) => setUploadForm({ ...uploadForm, documentType: Number(val) })}
            options={[
              { value: '0', label: 'CARTA PORTE FIRMADA' },
              { value: '1', label: 'REMISION SELLADA CLIENTE' },
              { value: '2', label: 'TICKET BASCULA' },
              { value: '3', label: 'FOTO DESCARGA' },
              { value: '4', label: 'ACTA MERMA / DISCREPANCIA' },
              { value: '5', label: 'HOJA INSPECCION' },
              { value: '6', label: 'OTRO' },
            ]}
          />
          <VortexInput
            label="Nombre de Archivo *"
            required
            placeholder="Ej. Remision_Sellada_123.pdf"
            value={uploadForm.fileName}
            onChange={(val) => setUploadForm({ ...uploadForm, fileName: val })}
          />
          <VortexInput
            label="URI / Ruta en Almacenamiento Seguro *"
            required
            placeholder="https://storage.vortex.com/pods/..."
            value={uploadForm.storageUri}
            onChange={(val) => setUploadForm({ ...uploadForm, storageUri: val })}
          />
          <VortexInput
            label="Hash Criptográfico Control *"
            placeholder={t('64 caracteres hexadecimales...')}
            required
            value={uploadForm.sha256Checksum}
            onChange={(val) => setUploadForm({ ...uploadForm, sha256Checksum: val })}
          />
          <div className="space-y-2 pt-1 border-t border-[var(--vtx-borderDefault)]">
            <VortexCheckbox
              label="Cuenta con sello físico visible del cliente"
              checked={uploadForm.hasCustomerStamp}
              onChange={(c) => setUploadForm({ ...uploadForm, hasCustomerStamp: c })}
            />
            <VortexCheckbox
              label="Cuenta con firma autorizada de recibido"
              checked={uploadForm.hasCustomerSignature}
              onChange={(c) => setUploadForm({ ...uploadForm, hasCustomerSignature: c })}
            />
            <VortexCheckbox
              label="Documento físico recibido en ventanilla"
              checked={uploadForm.hasPhysicalDocumentReceived}
              onChange={(c) => setUploadForm({ ...uploadForm, hasPhysicalDocumentReceived: c })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowUploadModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Subir y Vincular
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showReleaseModal}
        onClose={() => setShowReleaseModal(false)}
        title={t('Liberación de Expediente para Facturación')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onReleasePackage} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textSecondary)]">
            Al liberar el expediente, se certifica el cumplimiento de la política documental y la verificación de evidencias completas.
          </p>
          <VortexInput
            label="Autorizado Por *"
            required
            value={releaseForm.releasedBy}
            onChange={(val) => setReleaseForm({ ...releaseForm, releasedBy: val })}
          />
          <VortexInput
            label="Folio de Pre-Factura o Folio Fiscal Asignado"
            placeholder="Ej. FACT-2026-0045"
            value={releaseForm.billingFolio}
            onChange={(val) => setReleaseForm({ ...releaseForm, billingFolio: val })}
          />
          <VortexTextarea
            label="Notas de Liberación"
            rows={2}
            placeholder={t('Comentarios adicionales para CxC...')}
            value={releaseForm.notes}
            onChange={(val) => setReleaseForm({ ...releaseForm, notes: val })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowReleaseModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" icon={Send}>
              Confirmar Liberación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
