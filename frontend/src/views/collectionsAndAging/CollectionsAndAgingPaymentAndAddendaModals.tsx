import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  AccountsReceivableInvoiceDto,
  CollectionChannel,
  RetailAddendaType,
} from '../../types/modular-engine';

interface CollectionsAndAgingPaymentAndAddendaModalsProps {
  tokens: any;
  showReconcileModal: boolean;
  setShowReconcileModal: (show: boolean) => void;
  selectedInvoice: AccountsReceivableInvoiceDto | null;
  reconcileForm: any;
  setReconcileForm: any;
  onReconcilePayment: () => void;

  showAddendaModal: boolean;
  setShowAddendaModal: (show: boolean) => void;
  addendaForm: any;
  setAddendaForm: any;
  onAttachAddenda: () => void;
}

export const CollectionsAndAgingPaymentAndAddendaModals: React.FC<
  CollectionsAndAgingPaymentAndAddendaModalsProps
> = ({
  tokens,
  showReconcileModal,
  setShowReconcileModal,
  selectedInvoice,
  reconcileForm,
  setReconcileForm,
  onReconcilePayment,
  showAddendaModal,
  setShowAddendaModal,
  addendaForm,
  setAddendaForm,
  onAttachAddenda,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal: Conciliación Bancaria SPEI */}
      {showReconcileModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileModal(false)}
          title={t('Conciliación Bancaria SPEI')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <p className="text-xs mb-4" style={{ color: tokens.textMuted }}>
              
              {t('Factura:')} <strong className="font-mono" style={{ color: tokens.accentPrimary }}>{selectedInvoice.invoiceFolio}</strong> &bull; Saldo: ${selectedInvoice.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </p>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Importe a Cobrar (MXN):</label>
              <VortexInput
                type="number"
                size="sm"
                required
                value={String(reconcileForm.actualCollectedAmount)}
                onChange={(val) => setReconcileForm({ ...reconcileForm, actualCollectedAmount: Number(val) })}
              />
            </div>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Clave de Rastreo SPEI / Referencia Bancaria:</label>
              <VortexInput
                size="sm"
                required
                value={reconcileForm.bankReferenceTrackingKey}
                onChange={(val) => setReconcileForm({ ...reconcileForm, bankReferenceTrackingKey: val })}
                placeholder={t('Clave de rastreo SPEI o referencia bancaria')}
              />
            </div>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Canal de Cobro:</label>
              <VortexSelect
                size="sm"
                value={reconcileForm.channel}
                onChange={(val) => setReconcileForm({ ...reconcileForm, channel: val as CollectionChannel })}
                options={[
                  { value: 'TransferenciaSPEI', label: 'Transferencia Electrónica SPEI' },
                  { value: 'Cheque', label: 'Cheque Bancario' },
                  { value: 'TarjetaCorporativa', label: 'Tarjeta Corporativa' },
                  { value: 'CompensacionContraflujo', label: 'Compensación Contraflujo' },
                ]}
              />
            </div>
            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onReconcilePayment}
              >
                Confirmar Cobro
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Adjuntar Addenda */}
      {showAddendaModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddendaModal(false)}
          title={t('Inyectar Addenda Retail Masiva')}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-3 text-xs">
            <p className="text-xs mb-4" style={{ color: tokens.textMuted }}>
              
              {t('Factura:')} <strong className="font-mono" style={{ color: tokens.accentPrimary }}>{selectedInvoice.invoiceFolio}</strong> &bull; Cliente: {selectedInvoice.customerName}
            </p>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Tipo de Addenda:</label>
                <VortexSelect
                  size="sm"
                  value={addendaForm.addendaType}
                  onChange={(val) => setAddendaForm({ ...addendaForm, addendaType: val as RetailAddendaType })}
                  options={[
                    { value: '', label: 'Seleccione tipo de addenda...' },
                    { value: 'Walmart', label: 'Walmart México' },
                    { value: 'Liverpool', label: 'Liverpool S.A.' },
                    { value: 'Soriana', label: 'Soriana Híper' },
                    { value: 'FEMSA', label: 'Coca-Cola FEMSA' },
                    { value: 'Chedraui', label: 'Grupo Chedraui' },
                  ]}
                />
              </div>
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Orden de Compra (OC):</label>
                <VortexInput
                  size="sm"
                  value={addendaForm.purchaseOrderNumber}
                  onChange={(val) => setAddendaForm({ ...addendaForm, purchaseOrderNumber: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>GLN Proveedor:</label>
                <VortexInput
                  size="sm"
                  value={addendaForm.vendorGlnNumber}
                  onChange={(val) => setAddendaForm({ ...addendaForm, vendorGlnNumber: val })}
                />
              </div>
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Código Tienda / CEDIS:</label>
                <VortexInput
                  size="sm"
                  value={addendaForm.deliveryStoreOrCedisCode}
                  onChange={(val) => setAddendaForm({ ...addendaForm, deliveryStoreOrCedisCode: val })}
                />
              </div>
            </div>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Número de Cita en Muelle:</label>
              <VortexInput
                size="sm"
                value={addendaForm.dockAppointmentNumber}
                onChange={(val) => setAddendaForm({ ...addendaForm, dockAppointmentNumber: val })}
              />
            </div>
            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowAddendaModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onAttachAddenda}
              >
                Validar e Inyectar Addenda
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
