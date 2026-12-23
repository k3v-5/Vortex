import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  RouteFuelVoucherDto,
  CreateRouteFuelVoucherRequest,
  ConfirmRouteFuelVoucherRequest,
  RunFuelReconciliationRequest,
} from '../../types/modular-engine';

interface FuelManagementVoucherAndReconcileModalsProps {
  showVoucherModal: boolean;
  onCloseVoucherModal: () => void;
  voucherForm: CreateRouteFuelVoucherRequest;
  onVoucherFormChange: (form: CreateRouteFuelVoucherRequest) => void;
  onCreateVoucher: (e: React.FormEvent) => void;

  showConfirmVoucherModal: boolean;
  onCloseConfirmVoucherModal: () => void;
  selectedVoucher: RouteFuelVoucherDto | null;
  confirmVoucherForm: ConfirmRouteFuelVoucherRequest;
  onConfirmVoucherFormChange: (form: ConfirmRouteFuelVoucherRequest) => void;
  onConfirmVoucher: (e: React.FormEvent) => void;

  showReconciliationModal: boolean;
  onCloseReconciliationModal: () => void;
  reconciliationForm: RunFuelReconciliationRequest;
  onReconciliationFormChange: (form: RunFuelReconciliationRequest) => void;
  onRunReconciliation: (e: React.FormEvent) => void;
}

export const FuelManagementVoucherAndReconcileModals: React.FC<FuelManagementVoucherAndReconcileModalsProps> = ({
  showVoucherModal,
  onCloseVoucherModal,
  voucherForm,
  onVoucherFormChange,
  onCreateVoucher,
  showConfirmVoucherModal,
  onCloseConfirmVoucherModal,
  selectedVoucher,
  confirmVoucherForm,
  onConfirmVoucherFormChange,
  onConfirmVoucher,
  showReconciliationModal,
  onCloseReconciliationModal,
  reconciliationForm,
  onReconciliationFormChange,
  onRunReconciliation,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showVoucherModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseVoucherModal}
          title={t('Emitir Vale de Combustible en Ruta')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onCreateVoucher} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Tractocamión')}</label>
                <VortexInput
                  required
                  value={voucherForm.economicNumber}
                  onChange={(val) => onVoucherFormChange({ ...voucherForm, economicNumber: val })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Marca Estación</label>
                <VortexSelect
                  value={voucherForm.stationBrandCode}
                  onChange={(val) => onVoucherFormChange({ ...voucherForm, stationBrandCode: val })}
                  options={[
                    { value: 'OXXO_GAS', label: 'OXXO Gas' },
                    { value: 'BP', label: 'BP' },
                    { value: 'MOBIL', label: 'Mobil' },
                    { value: 'PETRO_SEVEN', label: 'Petro Seven' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Estación y Ubicación</label>
              <VortexInput
                required
                value={voucherForm.stationName}
                onChange={(val) => onVoucherFormChange({ ...voucherForm, stationName: val })}
                placeholder="ej. Oxxo Gas Matehuala km 180"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Litros Autorizados')}</label>
                <VortexInput
                  type="number"
                  required
                  value={String(voucherForm.authorizedLiters)}
                  onChange={(val) => onVoucherFormChange({ ...voucherForm, authorizedLiters: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Importe Máx ($)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(voucherForm.maxAuthorizedAmount)}
                  onChange={(val) => onVoucherFormChange({ ...voucherForm, maxAuthorizedAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseVoucherModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Emitir Vale')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showConfirmVoucherModal && selectedVoucher && (
        <VortexModal
          isOpen={true}
          onClose={onCloseConfirmVoucherModal}
          title={<>Confirmar Despacho Vale: {selectedVoucher.voucherFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onConfirmVoucher} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Litros Despachados')}</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(confirmVoucherForm.confirmedLiters)}
                  onChange={(val) => onConfirmVoucherFormChange({ ...confirmVoucherForm, confirmedLiters: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Importe Total ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(confirmVoucherForm.confirmedTotalAmount)}
                  onChange={(val) => onConfirmVoucherFormChange({ ...confirmVoucherForm, confirmedTotalAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Factura / Ticket Gasolinera</label>
              <VortexInput
                required
                value={confirmVoucherForm.confirmedInvoiceFolio}
                onChange={(val) => onConfirmVoucherFormChange({ ...confirmVoucherForm, confirmedInvoiceFolio: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseConfirmVoucherModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconciliationModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseReconciliationModal}
          title={t('Ejecutar Conciliación Combustible CxP')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onRunReconciliation} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Proveedor')}</label>
              <VortexInput
                required
                value={reconciliationForm.vendorName}
                onChange={(val) => onReconciliationFormChange({ ...reconciliationForm, vendorName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Litros Factura</label>
                <VortexInput
                  type="number"
                  required
                  value={String(reconciliationForm.totalInvoicedLiters)}
                  onChange={(val) => onReconciliationFormChange({ ...reconciliationForm, totalInvoicedLiters: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Importe Factura ($)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(reconciliationForm.totalInvoicedAmount)}
                  onChange={(val) => onReconciliationFormChange({ ...reconciliationForm, totalInvoicedAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseReconciliationModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Ejecutar Conciliación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
