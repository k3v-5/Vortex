import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexFileInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { UpsertMachinerySpecRequest, ShippingOrderDto } from '../../types/modular-engine';

const documentCategoryOptions = [
  { value: 'UsaCommercialInvoice', label: 'Factura Comercial USA (Border Crossing)' },
  { value: 'BillOfLading', label: 'Bill of Lading / Carta Porte Original' },
  { value: 'CustomsPedimento', label: 'Pedimento Aduanal de Importación/Exportación' },
  { value: 'HazmatManifest', label: 'Manifiesto de Carga Peligrosa (Hazmat)' },
  { value: 'TechnicalSheet', label: 'Ficha Técnica / Certificado de Calidad' },
];

export interface ShippingOrderMachineryModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: UpsertMachinerySpecRequest;
  setForm: (form: UpsertMachinerySpecRequest) => void;
  loading: boolean;
}

export const ShippingOrderMachineryModal: React.FC<ShippingOrderMachineryModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Ficha Técnica de Maquinaria Especializada')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Tipo de Maquinaria"
            required
            value={form.machineryType}
            onChange={(val) => setForm({ ...form, machineryType: val })}
          />
          <VortexInput
            label={t('Marca')}
            required
            value={form.brand}
            onChange={(val) => setForm({ ...form, brand: val })}
          />
          <VortexInput
            label={t('Modelo')}
            required
            value={form.model}
            onChange={(val) => setForm({ ...form, model: val })}
          />
        </div>

        <div className="grid grid-cols-4 gap-3">
          <VortexInput
            label="Peso (Ton)"
            type="number"
            step="0.1"
            required
            value={form.operatingWeightTons}
            onChange={(val) => setForm({ ...form, operatingWeightTons: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Largo (m)"
            type="number"
            step="0.1"
            value={form.lengthMeters}
            onChange={(val) => setForm({ ...form, lengthMeters: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Ancho (m)"
            type="number"
            step="0.1"
            value={form.widthMeters}
            onChange={(val) => setForm({ ...form, widthMeters: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Alto (m)"
            type="number"
            step="0.1"
            value={form.heightMeters}
            onChange={(val) => setForm({ ...form, heightMeters: parseFloat(val) || 0 })}
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Folio Permiso SICT Sobredimensión"
            value={form.overweightPermitFolio || ''}
            onChange={(val) => setForm({ ...form, overweightPermitFolio: val })}
          />
          <VortexInput
            label="Folio Escolta / Piloto"
            value={form.escortFolio || ''}
            onChange={(val) => setForm({ ...form, escortFolio: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            Guardar Ficha
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

export interface ShippingOrderDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: {
    category: string;
    fileName: string;
    description: string;
    fileContentBase64: string;
    contentType: string;
  };
  setForm: React.Dispatch<React.SetStateAction<{
    category: string;
    fileName: string;
    description: string;
    fileContentBase64: string;
    contentType: string;
  }>>;
  loading: boolean;
}

export const ShippingOrderDocumentModal: React.FC<ShippingOrderDocumentModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Adjuntar Archivo al Expediente')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexSelect
          label="Categoría Documental"
          value={form.category}
          options={documentCategoryOptions}
          onChange={(val) => setForm({ ...form, category: String(val) })}
        />

        <VortexFileInput
          label="Archivo"
          file={form.fileContentBase64 ? new File([], form.fileName, { type: form.contentType }) : null}
          onFileChange={async (file) => {
            if (!file) {
              setForm({ ...form, fileName: '', fileContentBase64: '', contentType: '' });
              return;
            }
            const dataUrl = await new Promise<string>((resolve, reject) => {
              const reader = new FileReader();
              reader.onload = () => resolve(String(reader.result || ''));
              reader.onerror = () => reject(reader.error);
              reader.readAsDataURL(file);
            });
            setForm({
              ...form,
              fileName: file.name,
              contentType: file.type || 'application/octet-stream',
              fileContentBase64: dataUrl.split(',')[1] || '',
            });
          }}
          required
        />

        <VortexTextarea
          label="Descripción / Observaciones"
          rows={2}
          value={form.description}
          onChange={(val) => setForm({ ...form, description: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading || !form.fileContentBase64}
          >
            {loading ? 'Subiendo...' : 'Firmar y Adjuntar'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

export interface ShippingOrderSealModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedOrder: ShippingOrderDto | null;
}

export const ShippingOrderSealModal: React.FC<ShippingOrderSealModalProps> = ({
  isOpen,
  onClose,
  selectedOrder,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedOrder) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Certificado Digital Control de Despacho')}
      maxWidthClass="max-w-lg"
    >
      <div className="space-y-3 text-xs">
        <div className="p-3 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block text-[10px] uppercase font-bold">Cadena de Firma Inmutable</span>
          <p className="font-mono text-[var(--vtx-semanticOkText)] break-all mt-1 bg-[var(--vtx-bgSubtle)] p-2 rounded text-[11px]">
            {selectedOrder.dispatchDigitalSealSha256}
          </p>
        </div>

        <div className="text-[var(--vtx-textMuted)] space-y-1">
          <div>• Folio: <strong>{selectedOrder.folio}</strong></div>
          <div>• Cliente: <strong>{selectedOrder.customerName}</strong></div>
          <div>• Peso Certificado: <strong>{selectedOrder.totalWeightKg.toLocaleString()} kg</strong></div>
          <div>• Verificación: <strong>Aprobado por Mesa de Control Vortex</strong></div>
        </div>

        <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="primary"
            onClick={onClose}
          >
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
