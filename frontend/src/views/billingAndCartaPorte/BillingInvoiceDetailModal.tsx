import React from 'react';
import { Truck, Send, FileCode, Ban, Plus } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexDataTable,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import type { InvoiceDetails } from '../../types/modular-engine';

interface BillingInvoiceDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedInvoice: InvoiceDetails | null;
  handleAddItem: (e: React.FormEvent) => Promise<void>;
  handleStampInvoice: (id: number) => Promise<void>;
  handleViewXml: (id: number) => Promise<void>;
  setShowCancelModal: (show: boolean) => void;
  newItemCode: string;
  setNewItemCode: (val: string) => void;
  newItemDesc: string;
  setNewItemDesc: (val: string) => void;
  newItemQty: string;
  setNewItemQty: (val: string) => void;
  newItemPrice: string;
  setNewItemPrice: (val: string) => void;
  newItemTaxRate: string;
  setNewItemTaxRate: (val: string) => void;
  newItemRetRate: string;
  setNewItemRetRate: (val: string) => void;
}

export const BillingInvoiceDetailModal: React.FC<BillingInvoiceDetailModalProps> = ({
  isOpen,
  onClose,
  selectedInvoice,
  handleAddItem,
  handleStampInvoice,
  handleViewXml,
  setShowCancelModal,
  newItemCode,
  setNewItemCode,
  newItemDesc,
  setNewItemDesc,
  newItemQty,
  setNewItemQty,
  newItemPrice,
  setNewItemPrice,
  newItemTaxRate,
  setNewItemTaxRate,
  newItemRetRate,
  setNewItemRetRate,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedInvoice) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Detalle de Factura: ${selectedInvoice.serie}-${selectedInvoice.folio}`}
      subtitle={`UUID: ${selectedInvoice.timbre?.uuid || 'Sin timbrar (Borrador)'}`}
      maxWidthClass="max-w-4xl"
      footer={
        <div className="flex justify-between items-center w-full">
          <div className="flex gap-2">
            {selectedInvoice.status === 'BORRADOR' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Send}
                onClick={() => handleStampInvoice(selectedInvoice.id)}
              >
                Timbrar con PAC
              </VortexButton>
            )}
            {selectedInvoice.timbre && (
              <VortexButton
                variant="secondary"
                size="sm"
                icon={FileCode}
                onClick={() => handleViewXml(selectedInvoice.id)}
              >
                Ver XML CFDI
              </VortexButton>
            )}
            {selectedInvoice.status === 'TIMBRADO' && (
              <VortexButton
                variant="danger"
                size="sm"
                icon={Ban}
                onClick={() => setShowCancelModal(true)}
              >
                Solicitar Cancelación
              </VortexButton>
            )}
          </div>
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-6 space-y-5 text-xs">
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
          <div>
            <span className="block text-[11px] text-[var(--vtx-textMuted)]">Cliente / Receptor:</span>
            <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedInvoice.clientBusinessName}</span>
          </div>
          <div>
            <span className="block text-[11px] text-[var(--vtx-textMuted)]">RFC Receptor:</span>
            <span className="font-mono text-[var(--vtx-textPrimary)]">{selectedInvoice.clientRfc}</span>
          </div>
          <div>
            <span className="block text-[11px] text-[var(--vtx-textMuted)]">Estatus Fiscal:</span>
            <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedInvoice.status}</span>
          </div>
          <div>
            <span className="block text-[11px] text-[var(--vtx-textMuted)]">Uso / Régimen:</span>
            <span className="font-mono text-[var(--vtx-textPrimary)]">
              {selectedInvoice.cfdiUse} / {selectedInvoice.clientTaxRegime}
            </span>
          </div>
        </div>

        {selectedInvoice.cartaPorte && (
          <div className="p-4 rounded-xl border border-[var(--vtx-semanticCryoBorder)] bg-[var(--vtx-semanticCryoBg)] space-y-2 text-xs">
            <div className="flex items-center gap-2 font-bold text-[var(--vtx-semanticCryoText)]">
              <Truck className="w-4 h-4" />
              <span>Complemento Carta Porte {selectedInvoice.cartaPorte.version} Incorporado</span>
            </div>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-2 text-[var(--vtx-textSecondary)]">
              <div><strong>{t('Origen:')}</strong> {selectedInvoice.cartaPorte.originLocation}</div>
              <div><strong>{t('Destino:')}</strong> {selectedInvoice.cartaPorte.destinationLocation}</div>
              <div><strong>{t('Placas:')}</strong> {selectedInvoice.cartaPorte.vehiclePlate}</div>
              <div><strong>{t('Operador:')}</strong> {selectedInvoice.cartaPorte.operatorName}</div>
            </div>
          </div>
        )}

        <div>
          <h4 className="font-bold mb-2 text-[var(--vtx-textPrimary)]">Partidas y Conceptos Facturados</h4>
          <VortexDataTable>
              <thead className="bg-[var(--vtx-bgSurface)] border-b border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
                <tr>
                  <th className="p-2.5 text-left">{t('Clave SAT')}</th>
                  <th className="p-2.5 text-left">{t('Descripción')}</th>
                  <th className="p-2.5 text-right">{t('Cantidad')}</th>
                  <th className="p-2.5 text-right">P. Unitario</th>
                  <th className="p-2.5 text-right">{t('Importe')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[var(--vtx-borderDefault)]">
                {selectedInvoice.items && selectedInvoice.items.length > 0 ? (
                  selectedInvoice.items.map((item, idx) => (
                    <tr key={idx} className="hover:bg-[var(--vtx-bgElevated)]">
                      <td className="p-2.5 font-mono text-[var(--vtx-textMuted)]">{item.productServiceCode}</td>
                      <td className="p-2.5 text-[var(--vtx-textPrimary)]">{item.description}</td>
                      <td className="p-2.5 text-right font-mono text-[var(--vtx-textSecondary)]">{item.quantity}</td>
                      <td className="p-2.5 text-right font-mono text-[var(--vtx-textSecondary)]">${item.unitPrice.toFixed(2)}</td>
                      <td className="p-2.5 text-right font-mono font-semibold text-[var(--vtx-textPrimary)]">
                        ${(item.quantity * item.unitPrice).toFixed(2)}
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={5} className="p-4 text-center text-[var(--vtx-textMuted)]">
                      No hay conceptos agregados a este comprobante.
                    </td>
                  </tr>
                )}
              </tbody>
          </VortexDataTable>
        </div>

        {selectedInvoice.status === 'BORRADOR' && (
          <form onSubmit={handleAddItem} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3">
            <h5 className="font-semibold text-[var(--vtx-textSecondary)] flex items-center gap-1.5">
              <Plus className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Agregar Nuevo Concepto</span>
            </h5>
            <div className="grid grid-cols-2 md:grid-cols-6 gap-2">
              <div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">Clave SAT:</label>
                <VortexInput
                  value={newItemCode}
                  onChange={(val) => setNewItemCode(val)}
                  placeholder="ej. 78101800"
                  className="font-mono"
                  required
                />
              </div>
              <div className="md:col-span-2">
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">{t('Descripción:')}</label>
                <VortexInput
                  value={newItemDesc}
                  onChange={(val) => setNewItemDesc(val)}
                  placeholder={t('Flete nacional...')}
                  required
                />
              </div>
              <div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">Cantidad:</label>
                <VortexInput
                  type="number"
                  value={newItemQty}
                  onChange={(val) => setNewItemQty(val)}
                  placeholder="1"
                  required
                />
              </div>
              <div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">P. Unitario:</label>
                <VortexInput
                  type="number"
                  value={newItemPrice}
                  onChange={(val) => setNewItemPrice(val)}
                  placeholder="0.00"
                  required
                />
              </div>
              <div>
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">Tasa IVA:</label>
                <VortexInput
                  value={newItemTaxRate}
                  onChange={(val) => setNewItemTaxRate(val)}
                  placeholder="0.16"
                  className="font-mono"
                  required
                />
              </div>
            </div>
            <div className="flex justify-between items-center pt-2">
              <div className="w-40">
                <label className="block text-[11px] text-[var(--vtx-textMuted)] mb-1">Tasa Retención:</label>
                <VortexInput
                  value={newItemRetRate}
                  onChange={(val) => setNewItemRetRate(val)}
                  placeholder="0.04"
                  className="font-mono"
                  required
                />
              </div>
              <VortexButton type="submit" variant="secondary" size="sm" icon={Plus}>
                Agregar Concepto
              </VortexButton>
            </div>
          </form>
        )}

        <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
          <div className="w-64 space-y-1.5 text-right">
            <div className="flex justify-between text-[var(--vtx-textMuted)]">
              <span>{t('Subtotal:')}</span>
              <span className="font-mono">
                ${(selectedInvoice.totals?.subtotal ?? 0).toFixed(2)}
              </span>
            </div>
            <div className="flex justify-between text-[var(--vtx-textMuted)]">
              <span>IVA (16%):</span>
              <span className="font-mono">
                ${(selectedInvoice.totals?.taxIvaAmount ?? 0).toFixed(2)}
              </span>
            </div>
            <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
              <span>Retención IVA (4%):</span>
              <span className="font-mono">
                -${(selectedInvoice.totals?.retentionIvaAmount ?? 0).toFixed(2)}
              </span>
            </div>
            <div className="flex justify-between text-base font-bold text-[var(--vtx-textPrimary)] pt-2 border-t border-[var(--vtx-borderDefault)]">
              <span>Total:</span>
              <span className="font-mono">
                ${(selectedInvoice.totals?.total ?? 0).toFixed(2)} {selectedInvoice.currency}
              </span>
            </div>
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
