import React from 'react';
import {
  VendorTaxInvoiceDto,
  BatchPostVendorInvoicesRequest,
  AttachVendorCarrierComplementRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput, useVortexI18n,
} from '../../components/vortex';
import {
  Layers,
  Truck,
} from 'lucide-react';

interface VendorInvoicingBatchAndCarrierModalsProps {
  showBatchPostModal: boolean;
  setShowBatchPostModal: (open: boolean) => void;
  batchPostForm: BatchPostVendorInvoicesRequest;
  setBatchPostForm: React.Dispatch<React.SetStateAction<BatchPostVendorInvoicesRequest>>;
  handleBatchPost: (e: React.FormEvent) => Promise<void>;
  selectedInvoiceIds: number[];
  companyId: number;

  showCarrierComplementModal: boolean;
  setShowCarrierComplementModal: (open: boolean) => void;
  carrierComplementForm: AttachVendorCarrierComplementRequest;
  setCarrierComplementForm: React.Dispatch<React.SetStateAction<AttachVendorCarrierComplementRequest>>;
  handleAttachCarrierComplement: (e: React.FormEvent) => Promise<void>;

  selectedInvoice: VendorTaxInvoiceDto | null;
  loading: boolean;
}

export const VendorInvoicingBatchAndCarrierModals: React.FC<VendorInvoicingBatchAndCarrierModalsProps> = ({
  showBatchPostModal,
  setShowBatchPostModal,
  batchPostForm,
  setBatchPostForm,
  handleBatchPost,
  selectedInvoiceIds,
  companyId,
  showCarrierComplementModal,
  setShowCarrierComplementModal,
  carrierComplementForm,
  setCarrierComplementForm,
  handleAttachCarrierComplement,
  selectedInvoice,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showBatchPostModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBatchPostModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Layers className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
              <span>Confirmar Póliza Contable Masiva</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleBatchPost} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1 text-[var(--vtx-textSecondary)]">
              <div>Facturas seleccionadas para contabilizar: <strong className="text-[var(--vtx-textPrimary)]">{selectedInvoiceIds.length}</strong></div>
              <div>Empresa Contable: <strong className="text-[var(--vtx-semanticCryoText)] font-mono">Empresa #{companyId}</strong></div>
            </div>

            <VortexInput
              label="Periodo Contable (YYYY-MM)"
              type="text"
              value={batchPostForm.accountingPeriodCode}
              onChange={(val) => setBatchPostForm((prev) => ({ ...prev, accountingPeriodCode: val }))}
              placeholder="YYYY-MM (ej. 2026-10)"
              required
            />

            <VortexInput
              label="Contador Responsable"
              type="text"
              value={batchPostForm.postedByUsername}
              onChange={(val) => setBatchPostForm((prev) => ({ ...prev, postedByUsername: val }))}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowBatchPostModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="success" loading={loading} disabled={loading}>
                {loading ? 'Generando...' : 'Generar Pólizas CXP'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCarrierComplementModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCarrierComplementModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Truck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Complemento Carta Porte de Transportista</span>
            </div>
          }
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleAttachCarrierComplement} className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <VortexInput
                label="Permiso SCT Transportista"
                type="text"
                value={carrierComplementForm.carrierPermitNumberSct}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, carrierPermitNumberSct: val }))}
                required
              />
              <VortexInput
                label="Placas Tractocamión"
                type="text"
                value={carrierComplementForm.vehicleTractorPlate}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, vehicleTractorPlate: val.toUpperCase() }))}
                required
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <VortexInput
                label="Nombre Operador Conductor"
                type="text"
                value={carrierComplementForm.driverFullName}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, driverFullName: val }))}
                required
              />
              <VortexInput
                label="Licencia de Conducir"
                type="text"
                value={carrierComplementForm.driverLicenseNumber}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, driverLicenseNumber: val }))}
                required
              />
            </div>

            <VortexInput
              label="Origen (Ubicación / Dirección)"
              type="text"
              value={carrierComplementForm.originLocationAddress}
              onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, originLocationAddress: val }))}
              required
            />
            <VortexInput
              label="Destino (Ubicación / Dirección)"
              type="text"
              value={carrierComplementForm.destinationLocationAddress}
              onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, destinationLocationAddress: val }))}
              required
            />

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <VortexInput
                label="Distancia (Km)"
                type="number"
                value={String(carrierComplementForm.totalDistanceKm)}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, totalDistanceKm: parseFloat(val) || 0 }))}
                required
              />
              <VortexInput
                label="Peso Carga (Ton)"
                type="number"
                value={String(carrierComplementForm.totalWeightTons)}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, totalWeightTons: parseFloat(val) || 0 }))}
                required
              />
              <VortexInput
                label="Sello de Seguridad"
                type="text"
                value={carrierComplementForm.securitySealNumber}
                onChange={(val) => setCarrierComplementForm((prev) => ({ ...prev, securitySealNumber: val }))}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowCarrierComplementModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
                {loading ? 'Guardando...' : 'Vincular Complemento'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
