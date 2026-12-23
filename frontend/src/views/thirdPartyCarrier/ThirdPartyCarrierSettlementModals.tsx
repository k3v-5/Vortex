import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';
import { ThirdPartyCarrierOperations } from './useThirdPartyCarrierOperations';

export interface SettlementModalsProps {
  state: ThirdPartyCarrierState;
  operations: ThirdPartyCarrierOperations;
}

export const ThirdPartyCarrierSettlementModals: React.FC<SettlementModalsProps> = ({
  state,
  operations,
}) => {
  const { t: vt } = useVortexI18n();
  const {
    loading,
    trips,
    settlements,
    showSettleModal,
    setShowSettleModal,
    newSettle,
    setNewSettle,
    showInvoiceModal,
    setShowInvoiceModal,
    newInvoice,
    setNewInvoice,
  } = state;

  const {
    handleCreateSettlement,
    handleReconcileInvoice,
  } = operations;

  return (
    <>
      {showSettleModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSettleModal(false)}
          title={vt('Generar Liquidación con Retención 4% LIVA')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateSettlement} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Viaje Concluido a Liquidar *
              </label>
              <VortexSelect
                value={newSettle.subcontractedTripAssignmentId}
                onChange={(val) => setNewSettle({ ...newSettle, subcontractedTripAssignmentId: Number(val) })}
                options={trips.map((t) => ({
                  value: t.id,
                  label: `${t.assignmentFolio} - ${t.clientName} ($${t.agreedFreightRate.toLocaleString()})`
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Maniobras / Estadías
                </label>
                <VortexInput
                  type="number"
                  value={newSettle.maneuversAndAccessorials.toString()}
                  onChange={(val) => setNewSettle({ ...newSettle, maneuversAndAccessorials: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Deducción Daños a Carga
                </label>
                <VortexInput
                  type="number"
                  value={newSettle.cargoDamageDeduction.toString()}
                  onChange={(val) => setNewSettle({ ...newSettle, cargoDamageDeduction: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                label="Transportista en Régimen RESICO (Aplica 1.25% retención adicional ISR)"
                checked={newSettle.isResico}
                onChange={(checked) => setNewSettle({ ...newSettle, isResico: checked })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded text-xs text-[var(--vtx-textSecondary)] space-y-1">
              <div className="font-semibold text-[var(--vtx-accentPrimary)]">Regla Fiscal Aplicada:</div>
              <div>• IVA 16% sobre flete y maniobras.</div>
              <div>• Retención obligatoria del 4% de IVA conforme al Art. 1-A Fracc. II inciso c) de la Ley del IVA.</div>
              <div>• Deducción total de anticipos entregados al permisionario en ruta.</div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => setShowSettleModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
                loading={loading}
              >
                Calcular y Generar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showInvoiceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowInvoiceModal(false)}
          title={vt('Conciliar Factura CFDI de Permisionario')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleReconcileInvoice} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Liquidación Asociada *
              </label>
              <VortexSelect
                value={newInvoice.carrierFreightSettlementId}
                onChange={(val) => setNewInvoice({ ...newInvoice, carrierFreightSettlementId: Number(val) })}
                options={settlements.map((s) => ({
                  value: s.id,
                  label: `${s.settlementFolio} - ${s.carrierName} ($${s.netPayableAmount.toLocaleString()})`
                }))}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                UUID Fiscal CFDI (36 caracteres) *
              </label>
              <VortexInput
                value={newInvoice.cfdiUuid}
                onChange={(val) => setNewInvoice({ ...newInvoice, cfdiUuid: val })}
                placeholder="A1B2C3D4-E5F6-7890-ABCD-EF1234567890"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  
                  {vt('Serie')}
                </label>
                <VortexInput
                  value={newInvoice.invoiceSeries}
                  onChange={(val) => setNewInvoice({ ...newInvoice, invoiceSeries: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Folio Factura *
                </label>
                <VortexInput
                  value={newInvoice.invoiceFolio}
                  onChange={(val) => setNewInvoice({ ...newInvoice, invoiceFolio: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Total Facturado *
                </label>
                <VortexInput
                  type="number"
                  value={newInvoice.invoiceTotalAmount.toString()}
                  onChange={(val) => setNewInvoice({ ...newInvoice, invoiceTotalAmount: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  IVA Retenido (4%) *
                </label>
                <VortexInput
                  type="number"
                  value={newInvoice.invoiceIvaWithheld.toString()}
                  onChange={(val) => setNewInvoice({ ...newInvoice, invoiceIvaWithheld: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => setShowInvoiceModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
                loading={loading}
              >
                Validar y Conciliar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
