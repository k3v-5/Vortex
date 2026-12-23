import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateXmlIngestionBatchCommand,
  ResolvePendingDocumentAlertCommand,
  CreatePaymentReconciliationCommand,
  CreateCustomerDebitNoteCommand,
  CreateBillingFrequencyCommand,
} from '../../types/modular-engine';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

interface BillingReconciliationSecondaryModalsProps {
  isXmlBatchModalOpen: boolean;
  setIsXmlBatchModalOpen: (open: boolean) => void;
  xmlBatchForm: CreateXmlIngestionBatchCommand;
  setXmlBatchForm: React.Dispatch<React.SetStateAction<CreateXmlIngestionBatchCommand>>;
  handleCreateXmlBatch: () => Promise<void>;

  isResolveAlertModalOpen: boolean;
  setIsResolveAlertModalOpen: (open: boolean) => void;
  resolveAlertForm: ResolvePendingDocumentAlertCommand;
  setResolveAlertForm: React.Dispatch<React.SetStateAction<ResolvePendingDocumentAlertCommand>>;
  handleResolveAlert: () => Promise<void>;

  isReconciliationModalOpen: boolean;
  setIsReconciliationModalOpen: (open: boolean) => void;
  reconciliationForm: CreatePaymentReconciliationCommand;
  setReconciliationForm: React.Dispatch<React.SetStateAction<CreatePaymentReconciliationCommand>>;
  handleCreateReconciliation: () => Promise<void>;

  isDebitNoteModalOpen: boolean;
  setIsDebitNoteModalOpen: (open: boolean) => void;
  debitNoteForm: CreateCustomerDebitNoteCommand;
  setDebitNoteForm: React.Dispatch<React.SetStateAction<CreateCustomerDebitNoteCommand>>;
  handleCreateDebitNote: () => Promise<void>;

  isFrequencyModalOpen: boolean;
  setIsFrequencyModalOpen: (open: boolean) => void;
  frequencyForm: CreateBillingFrequencyCommand;
  setFrequencyForm: React.Dispatch<React.SetStateAction<CreateBillingFrequencyCommand>>;
  handleCreateFrequency: () => Promise<void>;
}

export const BillingReconciliationSecondaryModals: React.FC<BillingReconciliationSecondaryModalsProps> = ({
  isXmlBatchModalOpen,
  setIsXmlBatchModalOpen,
  xmlBatchForm,
  setXmlBatchForm,
  handleCreateXmlBatch,
  isResolveAlertModalOpen,
  setIsResolveAlertModalOpen,
  resolveAlertForm,
  setResolveAlertForm,
  handleResolveAlert,
  isReconciliationModalOpen,
  setIsReconciliationModalOpen,
  reconciliationForm,
  setReconciliationForm,
  handleCreateReconciliation,
  isDebitNoteModalOpen,
  setIsDebitNoteModalOpen,
  debitNoteForm,
  setDebitNoteForm,
  handleCreateDebitNote,
  isFrequencyModalOpen,
  setIsFrequencyModalOpen,
  frequencyForm,
  setFrequencyForm,
  handleCreateFrequency,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isXmlBatchModalOpen}
        onClose={() => setIsXmlBatchModalOpen(false)}
        title={t('Cargar Paquete Masivo de XML CFDI')}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Folio del Lote"
              value={xmlBatchForm.batchFolio}
              onChange={(val) => setXmlBatchForm({ ...xmlBatchForm, batchFolio: val })}
              placeholder="BATCH-XML-2026-01"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre Archivo / Contenedor"
              value={xmlBatchForm.packageFileName}
              onChange={(val) => setXmlBatchForm({ ...xmlBatchForm, packageFileName: val })}
              placeholder="paquete_cfdi_octubre.zip"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Total de Comprobantes"
              value={String(xmlBatchForm.totalFilesCount)}
              onChange={(val) => setXmlBatchForm({ ...xmlBatchForm, totalFilesCount: parseInt(val, 10) || 1 })}
              ruleType="NUMBER"
            />
            <VortexValidatedInput
              label="Monto Acumulado (MXN)"
              value={String(xmlBatchForm.totalBatchAmount)}
              onChange={(val) => setXmlBatchForm({ ...xmlBatchForm, totalBatchAmount: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsXmlBatchModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateXmlBatch}>
              Ingestar Lote
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isResolveAlertModalOpen}
        onClose={() => setIsResolveAlertModalOpen(false)}
        title="Solventar Alerta de Documento Pendiente"
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Acción Realizada / Nota de Auditoría"
            value={resolveAlertForm.resolutionActionNotes}
            onChange={(val) => setResolveAlertForm({ ...resolveAlertForm, resolutionActionNotes: val })}
            placeholder={t('Ej. Facturado con folio F-1004 tras aclaración con cliente')}
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsResolveAlertModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleResolveAlert}>
              Marcar como Resuelto
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isReconciliationModalOpen}
        onClose={() => setIsReconciliationModalOpen(false)}
        title={t('Aplicar Cobro / Conciliación de Pago (REP 2.0)')}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Folio Complemento REP"
              value={reconciliationForm.paymentComplementFolio}
              onChange={(val) => setReconciliationForm({ ...reconciliationForm, paymentComplementFolio: val })}
              placeholder="REP-2026-05"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="UUID Fiscal del Pago"
              value={reconciliationForm.paymentUuid}
              onChange={(val) => setReconciliationForm({ ...reconciliationForm, paymentUuid: val })}
              placeholder="UUID de timbre del cobro"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Monto Cobrado / Aplicado"
              value={String(reconciliationForm.paidAmount)}
              onChange={(val) => setReconciliationForm({ ...reconciliationForm, paidAmount: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Número de Parcialidad"
              value={String(reconciliationForm.installmentNumber)}
              onChange={(val) => setReconciliationForm({ ...reconciliationForm, installmentNumber: parseInt(val, 10) || 1 })}
              ruleType="NUMBER"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsReconciliationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateReconciliation}>
              Aplicar a Cartera
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isDebitNoteModalOpen}
        onClose={() => setIsDebitNoteModalOpen(false)}
        title={t('Crear Nota de Cargo a Cliente')}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Folio Nota Cargo"
              value={debitNoteForm.debitNoteFolio}
              onChange={(val) => setDebitNoteForm({ ...debitNoteForm, debitNoteFolio: val })}
              placeholder="NC-2026-004"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Razón Social Cliente')}
              value={debitNoteForm.customerName}
              onChange={(val) => setDebitNoteForm({ ...debitNoteForm, customerName: val })}
              placeholder="Nombre del cliente"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Folio Factura Relacionada"
              value={debitNoteForm.relatedInvoiceFolio}
              onChange={(val) => setDebitNoteForm({ ...debitNoteForm, relatedInvoiceFolio: val })}
              placeholder="Opcional: F-1001"
              ruleType="NONE"
            />
            <VortexValidatedInput
              label="Subtotal Cargo (MXN)"
              value={String(debitNoteForm.debitAmount)}
              onChange={(val) => {
                const sub = parseFloat(val) || 0;
                setDebitNoteForm({
                  ...debitNoteForm,
                  debitAmount: sub,
                  taxAmount: computeVatAmount(sub),
                });
              }}
              ruleType="DECIMAL"
            />
          </div>
          <VortexValidatedInput
            label="Justificación / Motivo Operativo"
            value={debitNoteForm.justificationText || ''}
            onChange={(val) => setDebitNoteForm({ ...debitNoteForm, justificationText: val })}
            placeholder={t('Detalle de demoras, maniobra extraordinaria o diferencia tarifaria')}
            ruleType="REQUIRED"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsDebitNoteModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateDebitNote}>
              Guardar Nota de Cargo
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isFrequencyModalOpen}
        onClose={() => setIsFrequencyModalOpen(false)}
        title={t('Configurar Esquema de Frecuencia de Facturación')}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Cliente')}
              value={frequencyForm.customerName}
              onChange={(val) => setFrequencyForm({ ...frequencyForm, customerName: val })}
              placeholder="Nombre del cliente"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Código de Frecuencia"
              value={frequencyForm.frequencyCode}
              onChange={(val) => setFrequencyForm({ ...frequencyForm, frequencyCode: val })}
              placeholder="SEMANAL_LUNES"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Día de Corte (1-31)"
              value={String(frequencyForm.cutoffDay)}
              onChange={(val) => setFrequencyForm({ ...frequencyForm, cutoffDay: parseInt(val, 10) || 1 })}
              ruleType="NUMBER"
            />
            <VortexValidatedInput
              label="Días de Crédito Otorgados"
              value={String(frequencyForm.paymentTermsDays)}
              onChange={(val) => setFrequencyForm({ ...frequencyForm, paymentTermsDays: parseInt(val, 10) || 0 })}
              ruleType="NUMBER"
            />
          </div>
          <VortexValidatedInput
            label="Correo de Contacto para Envío de CFDI"
            value={frequencyForm.billingContactEmail}
            onChange={(val) => setFrequencyForm({ ...frequencyForm, billingContactEmail: val })}
            placeholder="facturacion@cliente.com"
            ruleType="EMAIL"
          />
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={() => setIsFrequencyModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateFrequency}>
              Guardar Esquema
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
