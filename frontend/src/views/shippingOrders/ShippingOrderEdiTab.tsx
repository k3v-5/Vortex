import React from 'react';
import { VortexButton, VortexModal, VortexInput, VortexTextarea, useVortexI18n } from '../../components/vortex';
import { ShippingOrderDto, IngestEdi204Request } from '../../types/modular-engine';

export interface ShippingOrderEdiTabProps {
  selectedOrder: ShippingOrderDto | null;
  showEdiModal: boolean;
  setShowEdiModal: (show: boolean) => void;
  ediForm: IngestEdi204Request;
  setEdiForm: (form: IngestEdi204Request) => void;
  onIngestEdi: (e: React.FormEvent) => void;
  onEdi990: (code: 'A' | 'D') => void;
  loading: boolean;
}

export const ShippingOrderEdiTab: React.FC<ShippingOrderEdiTabProps> = ({
  selectedOrder,
  showEdiModal,
  setShowEdiModal,
  ediForm,
  setEdiForm,
  onIngestEdi,
  onEdi990,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-2xl border border-[var(--vtx-borderStrong)] p-5 space-y-4">
      <div className="flex items-center justify-between pb-4 border-b border-[var(--vtx-borderStrong)]">
        <div>
          <h2 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <span>⚡</span> Integración EDI 204 (Tender de Carga) & EDI 990 (Aceptación/Rechazo)
          </h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Intercambio Electrónico de Datos estándar ANSI X12 para transportistas y clientes corporativos.
          </p>
        </div>
        <div className="flex items-center gap-2">
          <VortexButton
            variant="primary"
            onClick={() => setShowEdiModal(true)}
          >
            Simular Tender EDI 204
          </VortexButton>
          {selectedOrder && (
            <>
              <VortexButton
                variant="success"
                onClick={() => onEdi990('A')}
              >
                Aceptar (EDI 990)
              </VortexButton>
              <VortexButton
                variant="danger"
                onClick={() => onEdi990('D')}
              >
                Rechazar (EDI 990)
              </VortexButton>
            </>
          )}
        </div>
      </div>

      {selectedOrder?.ediTransactions && selectedOrder.ediTransactions.length > 0 ? (
        <div className="space-y-3">
          {selectedOrder.ediTransactions.map((tx) => (
            <div key={tx.id} className="p-3 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] font-mono text-xs">
              <div className="flex items-center justify-between text-[var(--vtx-textMuted)] border-b border-[var(--vtx-borderDefault)] pb-2 mb-2">
                <span>
                  Transacción: <strong className="text-[var(--vtx-semanticCryoText)]">EDI {tx.transactionSetId}</strong> ({tx.direction})
                </span>
                <span>Control: {tx.controlNumber} | Estado: {tx.status}</span>
              </div>
              <div className="text-[var(--vtx-textSecondary)] break-all bg-[var(--vtx-bgSubtle)] p-2 rounded text-[11px]">
                {tx.rawEdiPayload}
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="text-center py-10 text-[var(--vtx-textMuted)] text-xs">
          No se registran transacciones EDI para el pedido seleccionado.
        </div>
      )}

      {showEdiModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowEdiModal(false)}
          title="Simulación de Tender EDI 204 Inbound"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onIngestEdi} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Partner Code"
                required
                value={ediForm.partnerCode}
                onChange={(val) => setEdiForm({ ...ediForm, partnerCode: val })}
              />
              <VortexInput
                label="Control Number"
                required
                value={ediForm.controlNumber}
                onChange={(val) => setEdiForm({ ...ediForm, controlNumber: val })}
              />
            </div>

            <VortexTextarea
              label="Payload RAW EDI 204 (ANSI X12)"
              rows={4}
              required
              value={ediForm.rawEdiPayload}
              onChange={(val) => setEdiForm({ ...ediForm, rawEdiPayload: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowEdiModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                {loading ? 'Procesando...' : 'Ingestar Tender EDI'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </div>
  );
};
