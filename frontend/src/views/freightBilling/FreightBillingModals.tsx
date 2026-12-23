import React, { useMemo } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { FreightBillingState } from './useFreightBillingState';
import type { FreightBillingOperations } from './useFreightBillingOperations';
import { getItemsColumns } from './freightBillingColumns';
import type { FreightInvoiceCancellationReason } from '../../types/modular-engine';

interface FreightBillingModalsProps {
  state: FreightBillingState;
  ops: FreightBillingOperations;
}

export const FreightBillingModals: React.FC<FreightBillingModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const itemsColumns = useMemo(() => getItemsColumns(), []);

  return (
    <>
      {/* 1. Modal de Timbrado PAC */}
      {state.stampModalInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setStampModalInvoice(null)}
          title="⚡ Timbrado CFDI 4.0 con PAC SAT"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
            Está a punto de enviar la factura{' '}
            <strong className="text-[var(--vtx-textPrimary)]">{state.stampModalInvoice.folio}</strong> al
            Proveedor Autorizado de Certificación (PAC).
          </p>

          <div className="mt-4 p-4 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] text-xs space-y-2">
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Receptor:</span>
              <span className="font-bold text-[var(--vtx-textPrimary)]">{state.stampModalInvoice.customerName}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('RFC:')}</span>
              <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{state.stampModalInvoice.customerRfc}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Importe Total:</span>
              <span className="font-mono font-bold text-[var(--vtx-semanticOkText)] text-sm">
                ${state.stampModalInvoice.totalAmount.toFixed(2)} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Complemento:</span>
              <span className="font-bold text-[var(--vtx-semanticCryoText)]">Carta Porte 3.1 Activo</span>
            </div>
          </div>

          <div className="mt-4">
            <VortexCheckbox
              id="forceFailover"
              checked={state.forceFailover}
              onChange={(checked) => state.setForceFailover(checked)}
              label="Forzar prueba de Failover a PAC Secundario (Simular contingencia)"
            />
          </div>

          <div className="mt-6 flex justify-end gap-2">
            <VortexButton
              variant="secondary"
              onClick={() => state.setStampModalInvoice(null)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={ops.handleStampInvoice}
              loading={state.loading} disabled={state.loading}
            >
              {state.loading ? 'Timbrando...' : 'Confirmar & Timbrar con PAC'}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {/* 2. Modal de Cancelación Formal ante el SAT */}
      {state.cancelModalInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setCancelModalInvoice(null)}
          title="❌ Cancelación Formal ante el SAT"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
            Cancelación de comprobante fiscal digital para la factura{' '}
            <strong className="text-[var(--vtx-textPrimary)]">{state.cancelModalInvoice.folio}</strong>{' '}
            (UUID: {state.cancelModalInvoice.fiscalUuid}).
          </p>

          <div className="mt-4 space-y-3">
            <VortexSelect
              label="Motivo Oficial SAT"
              value={state.cancelForm.reasonCode}
              onChange={(val) =>
                state.setCancelForm({
                  ...state.cancelForm,
                  reasonCode: val as FreightInvoiceCancellationReason,
                })
              }
              options={[
                { label: '02 - Comprobante emitido con errores sin relación', value: 'Motivo02_ErroresSinRelacion' },
                { label: '01 - Comprobante emitido con errores con relación (Exige UUID sustituto)', value: 'Motivo01_ErroresConRelacion' },
                { label: '03 - No se llevó a cabo la operación', value: 'Motivo03_NoSeLlevoACabo' },
                { label: '04 - Operación nominativa relacionada en la factura global', value: 'Motivo04_OperacionNominativaGlobal' },
              ]}
            />

            {state.cancelForm.reasonCode === 'Motivo01_ErroresConRelacion' && (
              <VortexInput
                label="UUID Sustituto (Mandatorio RFC 4122) *"
                type="text"
                placeholder={t('Ej. 12345678-ABCD-1234-EF01-1234567890AB')}
                value={state.cancelForm.substituteUuid}
                onChange={(val) =>
                  state.setCancelForm({ ...state.cancelForm, substituteUuid: val })
                }
              />
            )}

            <VortexTextarea
              label="Justificación de la Cancelación"
              rows={2}
              value={state.cancelForm.reasonDescription}
              onChange={(val) =>
                state.setCancelForm({ ...state.cancelForm, reasonDescription: val })
              }
            />

            <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg text-[11px] text-[var(--vtx-semanticWarnText)] space-y-1">
              <div className="font-bold">Validación de Cancelación Fiscal</div>
              <div>La factura no debe contar con contrarecibo emitido ni viaje liquidado.</div>
            </div>
          </div>

          <div className="mt-6 flex justify-end gap-2">
            <VortexButton
              variant="secondary"
              onClick={() => state.setCancelModalInvoice(null)}
            >
              Regresar
            </VortexButton>
            <VortexButton
              variant="danger"
              onClick={ops.handleCancelInvoice}
              loading={state.loading} disabled={state.loading}
            >
              {state.loading ? 'Cancelando...' : 'Confirmar Cancelación SAT'}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {/* 3. Modal de Inyección de Addenda */}
      {state.addendaModalInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setAddendaModalInvoice(null)}
          title="📑 Inyección de Addenda Comercial"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
            Inyecte los metadatos requeridos por el cliente{' '}
            <strong className="text-[var(--vtx-textPrimary)]">{state.addendaModalInvoice.customerName}</strong>.
          </p>

          <div className="mt-4 space-y-3">
            <VortexInput
              label="Orden de Compra (P.O. / Purchase Order) *"
              type="text"
              value={state.addendaForm.poNumber}
              onChange={(val) => state.setAddendaForm({ ...state.addendaForm, poNumber: val })}
            />

            <VortexInput
              label="Número de Remisión / Hoja de Entrada *"
              type="text"
              value={state.addendaForm.deliveryNote}
              onChange={(val) => state.setAddendaForm({ ...state.addendaForm, deliveryNote: val })}
            />

            <VortexInput
              label="Código de Tienda / CEDIS Destino"
              type="text"
              value={state.addendaForm.storeCedis}
              onChange={(val) => state.setAddendaForm({ ...state.addendaForm, storeCedis: val })}
            />
          </div>

          <div className="mt-6 flex justify-end gap-2">
            <VortexButton
              variant="secondary"
              onClick={() => state.setAddendaModalInvoice(null)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={ops.handleInjectAddenda}
              loading={state.loading} disabled={state.loading}
            >
              {state.loading ? 'Generando...' : 'Inyectar Addenda XML'}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {/* 4. Modal de Detalle de Factura */}
      {state.detailModalInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setDetailModalInvoice(null)}
          title={`Factura ${state.detailModalInvoice.invoice.folio}`}
          maxWidthClass="max-w-3xl"
        >
          <div className="grid grid-cols-2 md:grid-cols-4 gap-3 mt-4 text-xs bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div>
              <span className="text-[var(--vtx-textMuted)] block font-bold text-[10px]">RECEPTOR</span>
              <span className="font-bold text-[var(--vtx-textPrimary)]">{state.detailModalInvoice.invoice.customerName}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block font-bold text-[10px]">RFC RECEPTOR</span>
              <span className="font-mono text-[var(--vtx-textPrimary)]">{state.detailModalInvoice.invoice.customerRfc}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block font-bold text-[10px]">{t('UUID SAT')}</span>
              <span className="font-mono text-[10px] text-[var(--vtx-textPrimary)] break-all">{state.detailModalInvoice.invoice.fiscalUuid || 'SIN TIMBRAR'}</span>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block font-bold text-[10px]">TOTAL CFDI</span>
              <span className="font-mono text-sm font-black text-[var(--vtx-semanticOkText)]">
                ${state.detailModalInvoice.invoice.totalAmount.toFixed(2)} MXN
              </span>
            </div>
          </div>

          <div className="mt-4">
            <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-2">Partidas Facturadas (Conceptos 78101802)</h4>
            <VortexDataTable
              columns={itemsColumns}
              data={state.detailModalInvoice.items}
              emptyText="No hay partidas registradas"
            />
          </div>

          {state.detailModalInvoice.addendaPayloads.length > 0 && (
            <div className="mt-4">
              <h4 className="text-xs font-bold text-[var(--vtx-semanticCritText)] uppercase tracking-wider mb-2">Payload de Addenda Comercial Inyectada</h4>
              <div className="bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] p-3 rounded-lg text-xs font-mono overflow-x-auto">
                <pre>{state.detailModalInvoice.addendaPayloads[0].payloadXml}</pre>
              </div>
            </div>
          )}

          <div className="mt-6 flex justify-end">
            <VortexButton
              variant="secondary"
              onClick={() => state.setDetailModalInvoice(null)}
            >
              Cerrar Visor
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {/* 5. Modal de Nueva Factura Manual o Consolidada */}
      {state.newInvoiceModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setNewInvoiceModalOpen(false)}
          title="➕ Emisión de Factura de Flete"
          maxWidthClass="max-w-lg"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
            Configure los parámetros fiscales para la factura {state.selectedTripIds.length > 0 ? `(${state.selectedTripIds.length} viajes seleccionados)` : 'manual'}.
          </p>

          <div className="mt-4 space-y-3">
            <VortexSelect
              label={t('Cliente')}
              value={state.newInvoiceForm.customerId}
              onChange={(val) => {
                const cid = Number(val);
                const customer = state.customers.find((item) => item.id === cid);
                state.setNewInvoiceForm({
                  ...state.newInvoiceForm,
                  customerId: cid,
                  customerName: customer?.legalName || '',
                  customerRfc: customer?.taxProfile?.rfc || '',
                  customerZipCode: customer?.taxProfile?.fiscalPostalCode || '',
                  taxRegime: customer?.taxProfile?.fiscalRegime || state.newInvoiceForm.taxRegime,
                  cfdiUse: customer?.taxProfile?.defaultCfdiUsage || state.newInvoiceForm.cfdiUse,
                  addendaType: 'None',
                });
              }}
              options={state.customers.map((customer) => ({
                label: `${customer.legalName} (${customer.taxProfile?.rfc || customer.customerCode})`,
                value: customer.id,
              }))}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Régimen Fiscal Receptor"
                type="text"
                value={state.newInvoiceForm.taxRegime}
                onChange={(val) => state.setNewInvoiceForm({ ...state.newInvoiceForm, taxRegime: val })}
              />
              <VortexInput
                label="Código Postal Receptor"
                type="text"
                value={state.newInvoiceForm.customerZipCode}
                onChange={(val) => state.setNewInvoiceForm({ ...state.newInvoiceForm, customerZipCode: val })}
              />
            </div>

            <div className="flex items-center gap-4 pt-2">
              <VortexCheckbox
                label="Retención IVA 4% (Fletes)"
                checked={state.newInvoiceForm.applyVatRetention}
                onChange={(checked) => state.setNewInvoiceForm({ ...state.newInvoiceForm, applyVatRetention: checked })}
              />

              <VortexCheckbox
                label="Complemento Carta Porte 3.1"
                checked={state.newInvoiceForm.hasCartaPorte}
                onChange={(checked) => state.setNewInvoiceForm({ ...state.newInvoiceForm, hasCartaPorte: checked })}
              />
            </div>
          </div>

          <div className="mt-6 flex justify-end gap-2">
            <VortexButton
              variant="secondary"
              onClick={() => state.setNewInvoiceModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              onClick={ops.handleCreateMassInvoice}
              loading={state.loading} disabled={state.loading}
            >
              {state.loading ? 'Generando...' : 'Crear Factura CFDI 4.0'}
            </VortexButton>
          </div>
        </VortexModal>
      )}
    </>
  );
};
