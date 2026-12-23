import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateMasterInvoiceCommand,
  StampMasterInvoiceCommand,
  CancelMasterInvoiceCommand,
} from '../../types/modular-engine';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface BillingReconciliationInvoiceModalsProps {
  isInvoiceModalOpen: boolean;
  setIsInvoiceModalOpen: (open: boolean) => void;
  invoiceForm: CreateMasterInvoiceCommand;
  setInvoiceForm: React.Dispatch<React.SetStateAction<CreateMasterInvoiceCommand>>;
  handleCreateInvoice: () => Promise<void>;

  isStampModalOpen: boolean;
  setIsStampModalOpen: (open: boolean) => void;
  stampForm: StampMasterInvoiceCommand;
  setStampForm: React.Dispatch<React.SetStateAction<StampMasterInvoiceCommand>>;
  handleStampInvoice: () => Promise<void>;

  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelMasterInvoiceCommand;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelMasterInvoiceCommand>>;
  handleCancelInvoice: () => Promise<void>;
}

export const BillingReconciliationInvoiceModals: React.FC<BillingReconciliationInvoiceModalsProps> = ({
  isInvoiceModalOpen,
  setIsInvoiceModalOpen,
  invoiceForm,
  setInvoiceForm,
  handleCreateInvoice,
  isStampModalOpen,
  setIsStampModalOpen,
  stampForm,
  setStampForm,
  handleStampInvoice,
  isCancelModalOpen,
  setIsCancelModalOpen,
  cancelForm,
  setCancelForm,
  handleCancelInvoice,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isInvoiceModalOpen}
        onClose={() => setIsInvoiceModalOpen(false)}
        title="Registrar Nueva Factura Master CFDI 4.0"
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Folio Factura')}
              value={invoiceForm.folio}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, folio: val })}
              placeholder="Ej. F-1002"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Serie')}
              value={invoiceForm.series}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, series: val })}
              placeholder="F"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="RFC Cliente Receptor"
              value={invoiceForm.receiverRfc}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, receiverRfc: val.toUpperCase() })}
              placeholder="RFC 12-13 caracteres"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Razón Social Cliente')}
              value={invoiceForm.receiverBusinessName}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, receiverBusinessName: val })}
              placeholder="Nombre legal o empresa"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Subtotal (MXN)"
              value={String(invoiceForm.subtotalAmount)}
              onChange={(val) => {
                const sub = parseFloat(val) || 0;
                const iva = computeVatAmount(sub);
                const ret = computeFreightRetentionAmount(sub);
                const tot = sub + iva - ret;
                setInvoiceForm({
                  ...invoiceForm,
                  subtotalAmount: sub,
                  transferredIvaAmount: iva,
                  retainedIvaAmount: ret,
                  totalAmount: tot,
                });
              }}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="IVA Trasladado (16%)"
              value={String(invoiceForm.transferredIvaAmount)}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, transferredIvaAmount: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Total Factura (MXN)"
              value={String(invoiceForm.totalAmount)}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, totalAmount: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>
          <VortexValidatedInput
            label="Notas Internas / Referencia de Fletes"
            value={invoiceForm.internalNotes || ''}
            onChange={(val) => setInvoiceForm({ ...invoiceForm, internalNotes: val })}
            placeholder="Observaciones de cobranza"
            ruleType="NONE"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsInvoiceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateInvoice}>
              Crear Factura Master
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isStampModalOpen}
        onClose={() => setIsStampModalOpen(false)}
        title="Timbrado Oficial de Factura Master (PAC SAT)"
      >
        <div className="space-y-4">
          <p className="text-sm text-[var(--vtx-textMuted)]">
            Ingrese el UUID fiscal emitido por el servicio de certificación PAC SAT para asentar la validez del comprobante.
          </p>
          <VortexValidatedInput
            label="Folio Fiscal UUID"
            value={stampForm.satUuid}
            onChange={(val) => setStampForm({ ...stampForm, satUuid: val })}
            placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsStampModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleStampInvoice}>
              Asentar Timbre SAT
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isCancelModalOpen}
        onClose={() => setIsCancelModalOpen(false)}
        title={t('Cancelación de Factura Master ante el SAT')}
      >
        <div className="space-y-4">
          <p className="text-sm text-[var(--vtx-textMuted)]">
            Seleccione el motivo fiscal de cancelación y la justificación requerida por el esquema SAT CFDI 4.0.
          </p>
          <VortexValidatedInput
            label="Motivo SAT / Justificación"
            value={cancelForm.cancellationReason}
            onChange={(val) => setCancelForm({ ...cancelForm, cancellationReason: val })}
            placeholder={t('02 - Comprobante emitido con errores con relación')}
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsCancelModalOpen(false)}>
              Regresar
            </VortexButton>
            <VortexButton variant="danger" onClick={handleCancelInvoice}>
              
              {t('Confirmar Cancelación')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
