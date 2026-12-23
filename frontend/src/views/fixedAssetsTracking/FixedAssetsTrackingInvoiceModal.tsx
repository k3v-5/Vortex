import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { RegisterAssetInvoicePayload } from '../../types/modular-engine';
import { splitGrossByVat } from '../../utils/fiscalTaxRates';

interface FixedAssetsTrackingInvoiceModalProps {
  showInvoiceModal: boolean;
  setShowInvoiceModal: (show: boolean) => void;
  invoiceForm: RegisterAssetInvoicePayload;
  setInvoiceForm: React.Dispatch<
    React.SetStateAction<RegisterAssetInvoicePayload>
  >;
  handleSaveInvoice: (e: React.FormEvent) => void;
}

export function FixedAssetsTrackingInvoiceModal({
  showInvoiceModal,
  setShowInvoiceModal,
  invoiceForm,
  setInvoiceForm,
  handleSaveInvoice,
}: FixedAssetsTrackingInvoiceModalProps) {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={showInvoiceModal}
      onClose={() => setShowInvoiceModal(false)}
      title="Registrar Factura de Activo Capitalizable"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={handleSaveInvoice} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Folio de Factura
            </label>
            <VortexInput
              value={invoiceForm.invoiceFolio}
              onChange={(val) =>
                setInvoiceForm({ ...invoiceForm, invoiceFolio: val })
              }
              className="font-mono"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Moneda')}
            </label>
            <VortexSelect
              value={invoiceForm.currency}
              onChange={(val) =>
                setInvoiceForm({ ...invoiceForm, currency: val })
              }
              options={[
                { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                { value: 'USD', label: 'USD - Dólares Americanos' },
              ]}
            />
          </div>
        </div>

        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
            
            {t('UUID Fiscal')}
          </label>
          <VortexInput
            value={invoiceForm.fiscalUuid}
            onChange={(val) =>
              setInvoiceForm({ ...invoiceForm, fiscalUuid: val })
            }
            className="font-mono"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Beneficiario / Cliente
            </label>
            <VortexInput
              value={invoiceForm.beneficiaryName}
              onChange={(val) =>
                setInvoiceForm({ ...invoiceForm, beneficiaryName: val })
              }
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              RFC / Tax ID
            </label>
            <VortexInput
              value={invoiceForm.beneficiaryTaxId}
              onChange={(val) =>
                setInvoiceForm({
                  ...invoiceForm,
                  beneficiaryTaxId: val.toUpperCase(),
                })
              }
              className="font-mono"
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Total Facturado
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={invoiceForm.totalAmount}
              onChange={(val) => {
                const num = Number(val);
                setInvoiceForm({
                  ...invoiceForm,
                  totalAmount: num,
                  subtotalAmount: splitGrossByVat(num).subtotal,
                  taxesAmount: splitGrossByVat(num).vat,
                });
              }}
              className="font-mono"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Póliza Contable
            </label>
            <VortexInput
              value={invoiceForm.accountingEntryFolio}
              onChange={(val) =>
                setInvoiceForm({
                  ...invoiceForm,
                  accountingEntryFolio: val,
                })
              }
              className="font-mono"
            />
          </div>
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Factura de Exportación / Cruce Fronterizo USA"
            checked={invoiceForm.isExportUsa}
            onChange={(checked) =>
              setInvoiceForm({ ...invoiceForm, isExportUsa: checked })
            }
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton
            variant="secondary"
            onClick={() => setShowInvoiceModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            
            {t('Guardar Factura')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
