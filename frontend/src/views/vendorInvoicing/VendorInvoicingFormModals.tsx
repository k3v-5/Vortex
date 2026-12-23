import React from 'react';
import {
  VendorTaxInvoiceDto,
  RegisterVendorInvoiceRequest,
  VendorExpenseCategory,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  Receipt,
} from 'lucide-react';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface VendorInvoicingFormModalsProps {
  showNewInvoiceModal: boolean;
  setShowNewInvoiceModal: (open: boolean) => void;
  newInvoiceForm: RegisterVendorInvoiceRequest;
  setNewInvoiceForm: React.Dispatch<React.SetStateAction<RegisterVendorInvoiceRequest>>;
  handleRegisterInvoice: (e: React.FormEvent) => Promise<void>;
  showDetailModal: boolean;
  setShowDetailModal: (open: boolean) => void;
  selectedInvoice: VendorTaxInvoiceDto | null;
  loading: boolean;
}

export const VendorInvoicingFormModals: React.FC<VendorInvoicingFormModalsProps> = ({
  showNewInvoiceModal,
  setShowNewInvoiceModal,
  newInvoiceForm,
  setNewInvoiceForm,
  handleRegisterInvoice,
  showDetailModal,
  setShowDetailModal,
  selectedInvoice,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewInvoiceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewInvoiceModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Receipt className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Registro de Factura Proveedor CFDI 4.0 en Bóveda</span>
            </div>
          }
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleRegisterInvoice} className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <VortexInput
                label={t('Serie')}
                type="text"
                value={newInvoiceForm.series}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, series: val }))}
                required
              />
              <VortexInput
                label={t('Folio')}
                type="text"
                value={newInvoiceForm.invoiceFolio}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, invoiceFolio: val }))}
                required
              />
              <VortexSelect
                label="Categoría Gasto"
                value={newInvoiceForm.expenseCategory}
                onChange={(val) =>
                  setNewInvoiceForm((prev) => ({ ...prev, expenseCategory: val as VendorExpenseCategory }))
                }
                options={[
                  { value: 'CombustibleDiesel', label: 'Combustible Diesel' },
                  { value: 'RefaccionesTaller', label: 'Refacciones Taller' },
                  { value: 'FletePermisionarioTercero', label: 'Flete Permisionario Tercero' },
                  { value: 'ManiobrasYPensiones', label: 'Maniobras y Pensiones' },
                  { value: 'CasetasPeajeIAVE', label: 'Casetas Peaje IAVE' },
                  { value: 'ServiciosAdministrativos', label: 'Servicios Administrativos' },
                  { value: 'SegurosYPolizas', label: 'Seguros y Pólizas' },
                  { value: 'ArrendamientoFinanciero', label: 'Arrendamiento Financiero' },
                ]}
              />
            </div>

            <VortexInput
              label="UUID Fiscal SAT (36 caracteres)"
              type="text"
              value={newInvoiceForm.fiscalUuid}
              onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, fiscalUuid: val }))}
              required
            />

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <VortexInput
                label={t('RFC Proveedor')}
                type="text"
                value={newInvoiceForm.vendorRfc}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, vendorRfc: val.toUpperCase() }))}
                required
              />
              <VortexInput
                label={t('Razón Social Proveedor')}
                type="text"
                value={newInvoiceForm.vendorLegalName}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, vendorLegalName: val }))}
                required
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
              <VortexInput
                label={t('Subtotal ($)')}
                type="number"
                value={String(newInvoiceForm.subtotalAmount)}
                onChange={(val) => {
                  const sub = parseFloat(val) || 0;
                  const iva = computeVatAmount(sub);
                  const ret = newInvoiceForm.expenseCategory === 'FletePermisionarioTercero' ? computeFreightRetentionAmount(sub) : 0;
                  setNewInvoiceForm((prev) => ({
                    ...prev,
                    subtotalAmount: sub,
                    ivaAmount: iva,
                    ivaWithholdingAmount: ret,
                    totalAmount: sub + iva - ret,
                  }));
                }}
                required
              />
              <VortexInput
                label="IVA 16% ($)"
                type="number"
                value={String(newInvoiceForm.ivaAmount)}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, ivaAmount: parseFloat(val) || 0 }))}
                required
              />
              <VortexInput
                label="Retención IVA 4% ($)"
                type="number"
                value={String(newInvoiceForm.ivaWithholdingAmount || 0)}
                onChange={(val) =>
                  setNewInvoiceForm((prev) => ({ ...prev, ivaWithholdingAmount: parseFloat(val) || 0 }))
                }
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <VortexInput
                label="Orden de Compra Folio (Opcional)"
                type="text"
                value={newInvoiceForm.purchaseOrderFolio || ''}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, purchaseOrderFolio: val }))}
              />
              <VortexInput
                label="Total Calculado ($)"
                type="number"
                value={String(newInvoiceForm.totalAmount)}
                disabled
              />
            </div>

            <VortexTextarea
              label="Notas de Recepción"
              value={newInvoiceForm.notes || ''}
              onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, notes: val }))}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowNewInvoiceModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
                {loading ? 'Guardando...' : 'Registrar en Bóveda'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDetailModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDetailModal(false)}
          title={`Detalle de Comprobante Fiscal: ${selectedInvoice.internalFolio}`}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <div>
                <span className="text-[var(--vtx-textMuted)]">UUID Timbre Fiscal:</span>
                <div className="font-mono text-[var(--vtx-semanticCryoText)] font-bold break-all">{selectedInvoice.fiscalUuid}</div>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Emisión / Timbrado:</span>
                <div className="text-[var(--vtx-textPrimary)]">
                  {new Date(selectedInvoice.issuedAtUtc).toLocaleString('es-MX')}
                </div>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">{t('Proveedor:')}</span>
                <div className="text-[var(--vtx-textPrimary)] font-medium">{selectedInvoice.vendorLegalName}</div>
                <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{t('RFC:')} {selectedInvoice.vendorRfc}</div>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Importes CFDI:</span>
                <div className="font-mono text-[var(--vtx-textPrimary)]">Subtotal: ${selectedInvoice.subtotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                <div className="font-mono text-[var(--vtx-semanticOkText)] font-bold">Total: ${selectedInvoice.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {selectedInvoice.currencyCode}</div>
              </div>
            </div>

            {selectedInvoice.items && selectedInvoice.items.length > 0 && (
              <div>
                <h4 className="font-bold text-[var(--vtx-textSecondary)] mb-2">Conceptos de la Factura ({selectedInvoice.items.length})</h4>
                <div className="space-y-1.5 max-h-48 overflow-y-auto">
                  {selectedInvoice.items.map((item) => (
                    <div key={item.id} className="p-2 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] flex justify-between items-center text-[11px]">
                      <div>
                        <div className="text-[var(--vtx-textPrimary)] font-medium">{item.description}</div>
                        <div className="text-[var(--vtx-textMuted)] text-[10px] font-mono">SAT: {item.productServiceSatCode} | Cant: {item.quantity} {item.unitOfMeasureSatCode}</div>
                      </div>
                      <div className="font-mono text-right">
                        <div className="text-[var(--vtx-textPrimary)]">${item.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                        <div className="text-[var(--vtx-textMuted)] text-[10px]">P.U. ${item.unitPrice.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {selectedInvoice.addendas && selectedInvoice.addendas.length > 0 && (
              <div>
                <h4 className="font-bold text-[var(--vtx-textSecondary)] mb-2">Campos de Addenda Comercial</h4>
                <div className="grid grid-cols-2 gap-2">
                  {selectedInvoice.addendas.map((add) => (
                    <div key={add.id} className="p-2 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] text-[11px]">
                      <span className="text-[var(--vtx-textMuted)]">{add.fieldKey}:</span>
                      <div className="text-[var(--vtx-textPrimary)] font-mono">{add.fieldValue}</div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            <div className="flex justify-end pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowDetailModal(false)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
