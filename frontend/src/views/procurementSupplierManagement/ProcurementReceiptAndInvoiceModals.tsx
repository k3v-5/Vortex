import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateDirectWarehouseReceiptRequest,
  MatchSupplierInvoiceRequest,
  UpdateInvoicePaymentStatusRequest,
  SupplierInvoiceMatchRecordDto,
} from '../../types/modular-engine';

interface ReceiptModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateDirectWarehouseReceiptRequest;
  setForm: (form: CreateDirectWarehouseReceiptRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const ReceiptModal: React.FC<ReceiptModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Entrada Directa a Almacén sin Orden de Compra')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Entrada"
            type="text"
            required
            value={form.receiptFolio}
            onChange={(val) => setForm({ ...form, receiptFolio: val })}
          />
          <VortexInput
            label="No. Remisión / Ticket"
            type="text"
            required
            value={form.referenceDocumentNumber}
            onChange={(val) => setForm({ ...form, referenceDocumentNumber: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Razón Social Proveedor')}
            type="text"
            required
            value={form.supplierName}
            onChange={(val) => setForm({ ...form, supplierName: val })}
          />
          <VortexInput
            label="Almacén Receptor"
            type="text"
            required
            value={form.warehouseName}
            onChange={(val) => setForm({ ...form, warehouseName: val })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Importe Total ($)"
            type="number"
            step="0.01"
            min="0.01"
            required
            value={String(form.totalAmount)}
            onChange={(val) => setForm({ ...form, totalAmount: Number(val) })}
          />
          <VortexInput
            label="Unidad Auxiliada"
            type="text"
            value={form.vehicleEconomicNumber || ''}
            onChange={(val) => setForm({ ...form, vehicleEconomicNumber: val })}
          />
          <VortexInput
            label="Recibido Por"
            type="text"
            required
            value={form.receivedByWorkerName}
            onChange={(val) => setForm({ ...form, receivedByWorkerName: val })}
          />
        </div>

        <VortexTextarea
          label="Motivo de la Entrada Directa"
          rows={2}
          required
          value={form.reasonForDirectEntry}
          onChange={(val) => setForm({ ...form, reasonForDirectEntry: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Registrando...' : 'Registrar Entrada Directa'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface InvoiceMatchModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: MatchSupplierInvoiceRequest;
  setForm: (form: MatchSupplierInvoiceRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const InvoiceMatchModal: React.FC<InvoiceMatchModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Conciliación y Validación de Factura SAT de Proveedor')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexInput
          label="Folio Fiscal (UUID SAT 36 caracteres)"
          type="text"
          required
          maxLength={36}
          value={form.fiscalUuid}
          onChange={(val) => setForm({ ...form, fiscalUuid: val.toUpperCase() })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Serie y Folio Factura"
            type="text"
            required
            value={form.invoiceSeriesFolio}
            onChange={(val) => setForm({ ...form, invoiceSeriesFolio: val })}
          />
          <VortexInput
            label="Folio Orden de Compra (OC)"
            type="text"
            value={form.purchaseOrderFolio || ''}
            onChange={(val) => setForm({ ...form, purchaseOrderFolio: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Razón Social Proveedor')}
            type="text"
            required
            value={form.supplierName}
            onChange={(val) => setForm({ ...form, supplierName: val })}
          />
          <VortexInput
            label={t('RFC Emisor')}
            type="text"
            required
            value={form.supplierRfc}
            onChange={(val) => setForm({ ...form, supplierRfc: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('Subtotal ($)')}
            type="number"
            step="0.01"
            min="0.01"
            required
            value={String(form.subtotal)}
            onChange={(val) => setForm({ ...form, subtotal: Number(val) })}
          />
          <VortexInput
            label="IVA ($)"
            type="number"
            step="0.01"
            min="0"
            required
            value={String(form.taxAmount)}
            onChange={(val) => setForm({ ...form, taxAmount: Number(val) })}
          />
          <VortexInput
            label={t('Total ($)')}
            type="number"
            step="0.01"
            min="0.01"
            required
            value={String(form.total)}
            onChange={(val) => setForm({ ...form, total: Number(val) })}
          />
        </div>

        <VortexInput
          label="Archivo XML / PDF de Evidencia"
          type="text"
          placeholder="Ej. cfdi_482910_evidencia.xml"
          value={form.proofAttachmentFileName || ''}
          onChange={(val) => setForm({ ...form, proofAttachmentFileName: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Conciliando...' : 'Conciliar Factura'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface PaymentStatusModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedInvoiceRecord: SupplierInvoiceMatchRecordDto | null;
  form: UpdateInvoicePaymentStatusRequest;
  setForm: (form: UpdateInvoicePaymentStatusRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
  actionLoading: boolean;
}

export const PaymentStatusModal: React.FC<PaymentStatusModalProps> = ({
  isOpen,
  onClose,
  selectedInvoiceRecord,
  form,
  setForm,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={selectedInvoiceRecord ? `Actualizar Pago de ${selectedInvoiceRecord.invoiceSeriesFolio}` : 'Tesorería y Pagos'}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <VortexSelect
          label="Estatus de Liquidación"
          value={form.treasuryPaymentStatus}
          onChange={(val) => setForm({ ...form, treasuryPaymentStatus: val })}
          options={[
            { value: 'PAGADO', label: 'Pagado (Transferencia Realizada)' },
            { value: 'PROGRAMADO', label: 'Programado para Pago' },
            { value: 'EN_REVISION', label: 'En Revisión de Finanzas' },
            { value: 'BLOQUEADO', label: 'Bloqueado por Discrepancia' },
          ]}
        />

        <VortexInput
          label="Fecha de Pago / Liquidación"
          type="date"
          value={form.scheduledPaymentDate || ''}
          onChange={(val) => setForm({ ...form, scheduledPaymentDate: val })}
        />

        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" loading={actionLoading} disabled={actionLoading}>
            {actionLoading ? 'Actualizando...' : 'Guardar Estatus'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
