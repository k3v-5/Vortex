import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { TripCashAdvanceState } from './useTripCashAdvanceState';

interface TripCashAdvanceBatchAndVendorModalsProps {
  state: TripCashAdvanceState;
  onGenerateBatch: (e: React.FormEvent) => Promise<void>;
  onConfirmBank: (e: React.FormEvent) => Promise<void>;
  onRequestVendorAdvance: (e: React.FormEvent) => Promise<void>;
}

export const TripCashAdvanceBatchAndVendorModals: React.FC<TripCashAdvanceBatchAndVendorModalsProps> = ({
  state,
  onGenerateBatch,
  onConfirmBank,
  onRequestVendorAdvance,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal Generar Lote Bancario */}
      {state.isNewBatchModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewBatchModalOpen(false)}
          title={t('Generación de Lote de Dispersión Bancaria (SPEI)')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onGenerateBatch} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Banco Emisor</label>
                <VortexSelect
                  value={state.batchBankCode}
                  onChange={(val) => state.setBatchBankCode(val)}
                  options={[
                    { value: 'BBVA', label: 'BBVA Bancomer (Layout Multipagos)' },
                    { value: 'SANTANDER', label: 'Santander (Layout Enlace)' },
                    { value: 'BANORTE', label: 'Banorte (Layout BXI)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Cuenta Cargo de Origen</label>
                <VortexInput
                  required
                  value={state.batchOriginAccount}
                  onChange={(val) => state.setBatchOriginAccount(val)}
                  placeholder="0100987654"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Seleccionar Anticipos Autorizados a Incluir</label>
              <div className="max-h-48 overflow-y-auto border rounded-lg p-2 space-y-2 bg-[var(--vtx-bgElevated)]">
                {state.advances.filter(a => a.status === 'AUTORIZADO').length === 0 ? (
                  <div className="text-xs text-[var(--vtx-textMuted)] text-center py-4">No hay anticipos autorizados pendientes de dispersar.</div>
                ) : (
                  state.advances
                    .filter(a => a.status === 'AUTORIZADO')
                    .map(a => (
                      <div key={a.id} className="flex items-center gap-3 p-2 bg-[var(--vtx-bgSurface)] rounded border hover:bg-[var(--vtx-bgElevated)]">
                        <VortexCheckbox
                          checked={state.selectedAdvanceIdsForBatch.includes(a.id)}
                          onChange={(checked) => {
                            if (checked) {
                              state.setSelectedAdvanceIdsForBatch([...state.selectedAdvanceIdsForBatch, a.id]);
                            } else {
                              state.setSelectedAdvanceIdsForBatch(state.selectedAdvanceIdsForBatch.filter(id => id !== a.id));
                            }
                          }}
                        />
                        <div className="text-xs flex-1">
                          <span className="font-semibold text-[var(--vtx-textPrimary)]">{a.advanceNumber}</span> - {a.operatorName}
                          <div className="text-[var(--vtx-textMuted)]">{a.tripReference} · {a.recipientBank} ({a.recipientAccount})</div>
                        </div>
                        <div className="text-xs font-bold text-[var(--vtx-textPrimary)]">
                          ${a.amount.toLocaleString()} {a.currency}
                        </div>
                      </div>
                    ))
                )}
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsNewBatchModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit" disabled={state.selectedAdvanceIdsForBatch.length === 0}>
                Generar Archivo Layout
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Ver Layout */}
      {state.isPayloadModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsPayloadModalOpen(false)}
          title={t('Contenido del Layout Bancario Generado')}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-4">
            <pre className="p-4 bg-[var(--vtx-bgSurface)] text-[var(--vtx-semanticOkText)] font-mono text-xs rounded-lg overflow-x-auto whitespace-pre-wrap">
              {state.activePayload}
            </pre>
            <div className="flex justify-end pt-2 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsPayloadModalOpen(false)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal Confirmar Banco */}
      {state.isConfirmBankModalOpen && state.selectedBatchForConfirm && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsConfirmBankModalOpen(false)}
          title={`Confirmación Bancaria: Lote ${state.selectedBatchForConfirm.batchFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onConfirmBank} className="space-y-4">
            <div className="bg-[var(--vtx-semanticCryoBg)] p-3 rounded text-sm text-[var(--vtx-semanticCryoText)]">
              <div><strong>Banco:</strong> {state.selectedBatchForConfirm.bankCode}</div>
              <div><strong>Anticipos:</strong> {state.selectedBatchForConfirm.itemCount} registros</div>
              <div><strong>Importe Total:</strong> ${state.selectedBatchForConfirm.totalAmount.toLocaleString()} MXN</div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio de Acuse / Tracking SPEI del Banco</label>
              <VortexInput
                required
                value={state.bankResponseFolio}
                onChange={(val) => state.setBankResponseFolio(val)}
                placeholder="SPEI-BBVA-ACK-XXXXX"
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsConfirmBankModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Conciliar Dispersión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal Anticipo Proveedor */}
      {state.isNewVendorAdvanceModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setIsNewVendorAdvanceModalOpen(false)}
          title="Solicitud de Anticipo a Tercero Permisionario"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onRequestVendorAdvance} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('ID Proveedor')}</label>
                <VortexInput
                  type="number"
                  required
                  value={String(state.vendorForm.vendorId || '')}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, vendorId: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Razón Social Permisionario</label>
                <VortexInput
                  required
                  value={state.vendorForm.vendorBusinessName}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, vendorBusinessName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Folio de Viaje')}</label>
                <VortexInput
                  value={state.vendorForm.tripFolio || ''}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, tripFolio: val })}
                  placeholder="VIAJE-EXT-XXXX"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Importe Anticipo</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(state.vendorForm.amount || '')}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, amount: Number(val) })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Banco</label>
                <VortexInput
                  required
                  value={state.vendorForm.bankName}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, bankName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('CLABE Interbancaria (18 dígitos)')}</label>
                <VortexInput
                  required
                  value={state.vendorForm.clabe}
                  onChange={(val) => state.setVendorForm({ ...state.vendorForm, clabe: val })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton variant="secondary" onClick={() => state.setIsNewVendorAdvanceModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Anticipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
