import React from 'react';
import {
  DeliveryDiscrepancyType,
  RegisterPodDiscrepancyRequest,
  ResolvePodDiscrepancyRequest,
  LiberatePodForBillingRequest,
  PodTripMasterDto,
  PodDeliveryDiscrepancyDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  AlertTriangle,
  FileSignature,
  Stamp,
} from 'lucide-react';

interface PodControlDiscrepancyModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  discrepancyForm: RegisterPodDiscrepancyRequest;
  setDiscrepancyForm: React.Dispatch<React.SetStateAction<RegisterPodDiscrepancyRequest>>;
  loading: boolean;
}

export const PodControlDiscrepancyModal: React.FC<PodControlDiscrepancyModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  discrepancyForm,
  setDiscrepancyForm,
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
          <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
          Registrar Merma / Discrepancia de Entrega
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <VortexSelect
          label="Tipo de Discrepancia *"
          value={discrepancyForm.discrepancyType}
          onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, discrepancyType: Number(val) })}
          options={[
            { value: DeliveryDiscrepancyType.FaltanteMercancia, label: 'Faltante de Mercancía' },
            { value: DeliveryDiscrepancyType.DanoOMercanciaRota, label: 'Daño o Mercancía Rota' },
            { value: DeliveryDiscrepancyType.SobranteNoEspecificado, label: 'Sobrante No Especificado' },
            { value: DeliveryDiscrepancyType.RechazoTotalCarga, label: 'Rechazo Total de Carga' },
            { value: DeliveryDiscrepancyType.SelloSeguridadViolado, label: 'Sello de Seguridad Violado' },
          ]}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="SKU / Clave Producto *"
            required
            value={discrepancyForm.productSku}
            onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, productSku: val })}
          />
          <VortexInput
            label="Descripción del Producto *"
            required
            value={discrepancyForm.productDescription}
            onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, productDescription: val })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Cant. Esperada *"
            type="number"
            step="any"
            required
            value={discrepancyForm.expectedQuantity}
            onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, expectedQuantity: Number(val) })}
          />
          <VortexInput
            label="Cant. Entregada *"
            type="number"
            step="any"
            required
            value={discrepancyForm.deliveredQuantity}
            onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, deliveredQuantity: Number(val) })}
          />
          <VortexInput
            label="Unidad de Medida *"
            required
            value={discrepancyForm.unitOfMeasure}
            onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, unitOfMeasure: val })}
          />
        </div>

        <VortexInput
          label="Monto Estimado de Pérdida ($ MXN)"
          type="number"
          step="any"
          value={discrepancyForm.estimatedLossAmount}
          onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, estimatedLossAmount: Number(val) })}
        />

        <VortexTextarea
          label="Notas y Hechos de la Discrepancia *"
          rows={2}
          required
          value={discrepancyForm.discrepancyNotes}
          onChange={(val) => setDiscrepancyForm({ ...discrepancyForm, discrepancyNotes: val })}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="danger" loading={loading} disabled={loading}>
            {loading ? 'Guardando...' : 'Registrar Discrepancia'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PodControlResolveModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  resolveForm: ResolvePodDiscrepancyRequest;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolvePodDiscrepancyRequest>>;
  selectedDiscrepancy: PodDeliveryDiscrepancyDto | null;
  loading: boolean;
}

export const PodControlResolveModal: React.FC<PodControlResolveModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  resolveForm,
  setResolveForm,
  selectedDiscrepancy,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedDiscrepancy) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <FileSignature className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Resolver y Aclarar Discrepancia
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <p className="font-semibold text-[var(--vtx-textPrimary)]">
            {selectedDiscrepancy.productSku} - {selectedDiscrepancy.productDescription}
          </p>
          <p className="text-[var(--vtx-semanticCritText)] text-[11px] mt-0.5">
            Faltante: {selectedDiscrepancy.shortageQuantity} {selectedDiscrepancy.unitOfMeasure} ($
            {selectedDiscrepancy.estimatedLossAmount.toLocaleString('es-MX')} MXN)
          </p>
        </div>

        <VortexTextarea
          label="Acuerdo de Resolución y Folio Nota de Crédito / Acta *"
          rows={3}
          required
          value={resolveForm.resolutionNotes}
          onChange={(val) => setResolveForm({ ...resolveForm, resolutionNotes: val })}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
            {loading ? 'Resolviendo...' : 'Firmar Resolución'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PodControlLiberateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  liberateForm: LiberatePodForBillingRequest;
  setLiberateForm: React.Dispatch<React.SetStateAction<LiberatePodForBillingRequest>>;
  selectedDossier: PodTripMasterDto | null;
  loading: boolean;
}

export const PodControlLiberateModal: React.FC<PodControlLiberateModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  liberateForm,
  setLiberateForm,
  selectedDossier,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedDossier) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <Stamp className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Liberación Comercial y Sellado Digital Control
        </>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="mt-4 space-y-3 text-xs">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] space-y-1">
          <p className="font-semibold text-[var(--vtx-textPrimary)]">
            Expediente: <span className="font-mono text-[var(--vtx-semanticOkText)]">{selectedDossier.folio}</span>
          </p>
          <p className="text-[var(--vtx-textMuted)]">{t('Cliente:')} {selectedDossier.customerName}</p>
          <p className="text-[var(--vtx-textMuted)]">
            Evidencias Auditadas: {selectedDossier.files.length} | Discrepancias Resueltas:{' '}
            {selectedDossier.discrepancies.filter((d) => d.isResolved).length}
          </p>
        </div>

        <VortexInput
          label="Auditor Documental Responsable *"
          required
          value={liberateForm.auditorUsername}
          onChange={(val) => setLiberateForm({ ...liberateForm, auditorUsername: val })}
        />

        <VortexInput
          label="Supervisor de Facturación (Doble Firma Seguridad / Seguridad)"
          placeholder="Opcional según política de alta seguridad"
          value={liberateForm.supervisorUsername || ''}
          onChange={(val) => setLiberateForm({ ...liberateForm, supervisorUsername: val })}
        />

        <VortexTextarea
          label="Observaciones de Aprobación Final"
          rows={2}
          value={liberateForm.approvalNotes}
          onChange={(val) => setLiberateForm({ ...liberateForm, approvalNotes: val })}
        />

        <div className="pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-2">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" loading={loading} disabled={loading} icon={Stamp}>
            {loading ? 'Sellando...' : 'Firmar y Liberar'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
