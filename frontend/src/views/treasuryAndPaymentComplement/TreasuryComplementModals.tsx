import React from 'react';
import { ShieldCheck, Stamp } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  CreatePaymentComplementPayload,
  PaymentComplementDetails,
  PaymentComplementItem,
} from './types';
import { getRelatedDocumentsColumns } from './treasuryColumns';

interface CreatePaymentComplementModalProps {
  isOpen: boolean;
  onClose: () => void;
  newComplement: CreatePaymentComplementPayload;
  setNewComplement: React.Dispatch<React.SetStateAction<CreatePaymentComplementPayload>>;
  onSubmit: (e?: React.FormEvent | React.MouseEvent) => void;
  loading: boolean;
  tokens: any;
}

export const CreatePaymentComplementModal: React.FC<CreatePaymentComplementModalProps> = ({
  isOpen,
  onClose,
  newComplement,
  setNewComplement,
  onSubmit,
  loading,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Emitir Complemento de Pago SAT (REP 2.0 - CFDI 4.0)')}
      subtitle={t('Comprobante fiscal de recepción electrónica de pagos')}
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onSubmit}
            loading={loading} disabled={loading}
          >
            Emitir Borrador
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div
          className="p-3 rounded-[6px] border text-xs"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          <p className="font-semibold text-[var(--vtx-semanticCryoText)]">Complemento de Recepción de Pagos (REP 2.0)</p>
          <p className="mt-0.5" style={{ color: tokens.textSecondary }}>
            Captura de cobro y distribución de importes e impuestos proporcionales en documentos relacionados.
          </p>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Cliente Receptor"
            type="text"
            value={newComplement.clientBusinessName}
            onChange={(val) => setNewComplement({ ...newComplement, clientBusinessName: val })}
            required
          />
          <VortexInput
            label="RFC Receptor (SAT)"
            type="text"
            value={newComplement.clientRfc}
            onChange={(val) => setNewComplement({ ...newComplement, clientRfc: val.toUpperCase() })}
            className="font-mono uppercase"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Forma de Pago SAT"
            value={newComplement.paymentForm}
            onChange={(val) => setNewComplement({ ...newComplement, paymentForm: val })}
            options={[
              { label: '03 - Transferencia electrónica de fondos (SPEI)', value: '03' },
              { label: '01 - Efectivo', value: '01' },
              { label: '02 - Cheque nominativo', value: '02' },
              { label: '04 - Tarjeta de crédito', value: '04' },
              { label: '28 - Tarjeta de débito', value: '28' },
            ]}
          />
          <VortexInput
            label={t('Moneda')}
            type="text"
            value={newComplement.currency}
            readOnly
            className="font-mono opacity-80"
          />
        </div>

        <div
          className="border rounded-[6px] p-3 space-y-3"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4 className="text-[11px] font-bold uppercase tracking-wider" style={{ color: tokens.textSecondary }}>
            Documentos Relacionados (Facturas)
          </h4>

          {newComplement.relatedDocuments?.map((doc, idx) => (
            <div
              key={idx}
              className="p-3 rounded-[6px] border grid grid-cols-4 gap-2 text-xs"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
            >
              <VortexInput
                label="ID Factura"
                type="number"
                value={doc.relatedInvoiceId.toString()}
                onChange={(val) => {
                  const updated = [...(newComplement.relatedDocuments || [])];
                  updated[idx].relatedInvoiceId = parseInt(val) || 1;
                  setNewComplement({ ...newComplement, relatedDocuments: updated });
                }}
                className="font-mono"
              />
              <VortexInput
                label="Núm. Parcialidad"
                type="number"
                value={doc.installmentNumber.toString()}
                onChange={(val) => {
                  const updated = [...(newComplement.relatedDocuments || [])];
                  updated[idx].installmentNumber = parseInt(val) || 1;
                  setNewComplement({ ...newComplement, relatedDocuments: updated });
                }}
                className="font-mono"
              />
              <VortexInput
                label={t('Saldo Anterior')}
                type="number"
                step="0.01"
                value={doc.previousBalanceAmount.toString()}
                onChange={(val) => {
                  const updated = [...(newComplement.relatedDocuments || [])];
                  updated[idx].previousBalanceAmount = parseFloat(val) || 0;
                  setNewComplement({ ...newComplement, relatedDocuments: updated });
                }}
                className="font-mono"
              />
              <VortexInput
                label="Importe Pagado"
                type="number"
                step="0.01"
                value={doc.paidAmount.toString()}
                onChange={(val) => {
                  const updated = [...(newComplement.relatedDocuments || [])];
                  updated[idx].paidAmount = parseFloat(val) || 0;
                  setNewComplement({ ...newComplement, relatedDocuments: updated });
                }}
                className="font-mono font-bold"
              />
            </div>
          ))}
        </div>
      </form>
    </VortexModal>
  );
};

interface PaymentComplementDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  complement: PaymentComplementDetails | null;
  onStamp: (id: number) => void;
  tokens: any;
}

export const PaymentComplementDetailModal: React.FC<PaymentComplementDetailModalProps> = ({
  isOpen,
  onClose,
  complement,
  onStamp,
  tokens,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !complement) return null;

  const relatedColumns = getRelatedDocumentsColumns(tokens);

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Complemento de Pago: ${complement.folio}`}
      subtitle="Representación oficial SAT CFDI 4.0"
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-4 text-xs">
        <div
          className="grid grid-cols-2 gap-3 p-3 rounded-[6px] border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div>
            <span style={{ color: tokens.textSecondary }}>Cliente Receptor:</span>
            <div className="font-bold" style={{ color: tokens.textPrimary }}>
              {complement.clientBusinessName}
            </div>
          </div>
          <div>
            <span style={{ color: tokens.textSecondary }}>RFC Receptor:</span>
            <div className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
              {complement.clientRfc}
            </div>
          </div>
          <div>
            <span style={{ color: tokens.textSecondary }}>Monto Total Pagado:</span>
            <div className="font-mono font-bold text-sm" style={{ color: tokens.accentPrimary }}>
              ${complement.totalAmountPaid.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN
            </div>
          </div>
          <div>
            <span style={{ color: tokens.textSecondary }}>Forma de Pago SAT:</span>
            <div className="font-medium" style={{ color: tokens.textPrimary }}>
              {complement.paymentForm === '03' ? '03 - Transferencia Electrónica (SPEI)' : complement.paymentForm}
            </div>
          </div>
        </div>

        {complement.stamp ? (
          <div
            className="border p-3 rounded-[6px] space-y-2"
            style={{
              backgroundColor: tokens.semanticOkBg,
              borderColor: tokens.semanticOkBorder,
            }}
          >
            <div
              className="flex items-center gap-1.5 font-bold"
              style={{ color: tokens.semanticOkText }}
            >
              <ShieldCheck className="w-4 h-4" />
              Timbre Digital SAT CFDI 4.0 (Verificado por PAC)
            </div>
            <div className="grid grid-cols-2 gap-2 text-[11px]">
              <div>
                <span style={{ color: tokens.textSecondary }}>UUID Fiscal:</span>
                <div className="font-mono break-all" style={{ color: tokens.textPrimary }}>
                  {complement.stamp.satUuid}
                </div>
              </div>
              <div>
                <span style={{ color: tokens.textSecondary }}>Fecha de Certificación:</span>
                <div className="font-mono" style={{ color: tokens.textPrimary }}>
                  {new Date(complement.stamp.stampedAtUtc).toLocaleString()}
                </div>
              </div>
              <div>
                <span style={{ color: tokens.textSecondary }}>Núm. Certificado SAT:</span>
                <div className="font-mono" style={{ color: tokens.textPrimary }}>
                  {complement.stamp.satCertificateNumber}
                </div>
              </div>
              <div>
                <span style={{ color: tokens.textSecondary }}>Proveedor PAC:</span>
                <div className="font-mono" style={{ color: tokens.textPrimary }}>
                  {complement.stamp.pacProvider}
                </div>
              </div>
            </div>
          </div>
        ) : (
          <div
            className="p-3 border rounded-[6px] flex items-center justify-between"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <span style={{ color: tokens.textSecondary }}>
              Comprobante en estatus borrador. Pendiente de certificación ante el PAC.
            </span>
            <VortexButton
              variant="primary"
              size="xs"
              icon={Stamp}
              onClick={() => onStamp(complement.id)}
            >
              Timbrar Ahora
            </VortexButton>
          </div>
        )}

        <div className="space-y-2">
          <h4 className="text-[11px] font-bold uppercase tracking-wider" style={{ color: tokens.textSecondary }}>
            Facturas Pagadas (DoctoRelacionado)
          </h4>
          <VortexDataTable<PaymentComplementItem>
            data={complement.relatedDocuments}
            keyExtractor={(doc) => doc.id.toString()}
            emptyMessage="Sin facturas relacionadas."
            columns={relatedColumns}
          />
        </div>
      </div>
    </VortexModal>
  );
};
