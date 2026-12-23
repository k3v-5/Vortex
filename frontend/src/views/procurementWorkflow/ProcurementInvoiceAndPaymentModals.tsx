import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import type { BankAccountSummary } from '../../types/modular-engine';
import type { NewInvoiceFormState, NewPaymentFormState } from './types';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

interface InvoiceAndPaymentModalsProps {
  isInvoiceModalOpen: boolean;
  setIsInvoiceModalOpen: (val: boolean) => void;
  newInvoice: NewInvoiceFormState;
  setNewInvoice: React.Dispatch<React.SetStateAction<NewInvoiceFormState>>;
  handleRegisterInvoice: (e: React.FormEvent) => Promise<void>;

  isPaymentModalOpen: boolean;
  setIsPaymentModalOpen: (val: boolean) => void;
  newPayment: NewPaymentFormState;
  setNewPayment: React.Dispatch<React.SetStateAction<NewPaymentFormState>>;
  handleRegisterPayment: (e: React.FormEvent) => Promise<void>;
  bankAccounts: BankAccountSummary[];
}

export const ProcurementInvoiceAndPaymentModals: React.FC<InvoiceAndPaymentModalsProps> = ({
  isInvoiceModalOpen,
  setIsInvoiceModalOpen,
  newInvoice,
  setNewInvoice,
  handleRegisterInvoice,
  isPaymentModalOpen,
  setIsPaymentModalOpen,
  newPayment,
  setNewPayment,
  handleRegisterPayment,
  bankAccounts,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      <VortexModal
        isOpen={isInvoiceModalOpen}
        onClose={() => setIsInvoiceModalOpen(false)}
        title="Recepción y Cotejo de Factura Fiscal CFDI"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleRegisterInvoice} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Serie')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInvoice.invoiceSeries}
                onChange={(val) => setNewInvoice({ ...newInvoice, invoiceSeries: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Folio Factura')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                required
                value={newInvoice.invoiceFolio}
                onChange={(val) => setNewInvoice({ ...newInvoice, invoiceFolio: val })}
              />
            </div>
            <div className="col-span-2">
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">UUID SAT (Folio Fiscal)</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newInvoice.fiscalUuid}
                onChange={(val) => setNewInvoice({ ...newInvoice, fiscalUuid: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Subtotal ($)')}</label>
              <VortexInput
                tokens={tokens}
                type="number"
                step="0.01"
                value={newInvoice.subtotal}
                onChange={(val) => {
                  const sub = Number(val) || 0;
                  const iva = computeVatAmount(sub);
                  setNewInvoice({ ...newInvoice, subtotal: sub, taxAmount: iva, totalAmount: sub + iva });
                }}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Total Factura ($)</label>
              <VortexInput
                tokens={tokens}
                type="number"
                step="0.01"
                value={newInvoice.totalAmount}
                onChange={(val) => setNewInvoice({ ...newInvoice, totalAmount: Number(val) || 0 })}
                className="font-bold text-[var(--vtx-semanticCryoText)]"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsInvoiceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Registrar Factura')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isPaymentModalOpen}
        onClose={() => setIsPaymentModalOpen(false)}
        title="Programación de Pago en Tesorería"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleRegisterPayment} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Folio Factura')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                required
                value={newPayment.invoiceFolio}
                onChange={(val) => setNewPayment({ ...newPayment, invoiceFolio: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Monto a Pagar ($)</label>
              <VortexInput
                tokens={tokens}
                type="number"
                step="0.01"
                value={newPayment.paymentAmount}
                onChange={(val) => setNewPayment({ ...newPayment, paymentAmount: Number(val) || 0 })}
                className="font-bold text-[var(--vtx-semanticCryoText)]"
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Método de Dispersión')}</label>
              <VortexSelect
                tokens={tokens}
                value={newPayment.paymentMethod}
                onChange={(val) => setNewPayment({ ...newPayment, paymentMethod: val })}
              >
                <option value="TRANSFER_SPEI">Transferencia SPEI</option>
                <option value="CHEQUE">Cheque Nominativo</option>
                <option value="TARJETA_EMPRESARIAL">Tarjeta Corporativa</option>
              </VortexSelect>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Cuenta Bancaria Origen</label>
              <VortexSelect
                tokens={tokens}
                value={String(newPayment.bankAccountId || '')}
                onChange={(val) => {
                  const account = bankAccounts.find((item) => item.id === Number(val));
                  setNewPayment({
                    ...newPayment,
                    bankAccountId: Number(val),
                    bankAccountName: account?.bankName || '',
                  });
                }}
                required
              >
                <option value="">Seleccionar cuenta</option>
                {bankAccounts.map((account) => (
                  <option key={account.id} value={account.id}>
                    {account.bankName} · {account.alias} · {account.accountNumber}
                  </option>
                ))}
              </VortexSelect>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Referencia Bancaria')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newPayment.bankReference}
                onChange={(val) => setNewPayment({ ...newPayment, bankReference: val })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsPaymentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Programar Pago
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
