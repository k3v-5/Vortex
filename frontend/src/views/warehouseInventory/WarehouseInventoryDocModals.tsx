import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { WarehouseDispatchType } from '../../types/modular-engine';
import { WarehouseInventoryState } from './useWarehouseInventoryState';

interface WarehouseInventoryDocModalsProps {
  state: WarehouseInventoryState;
  handleCreateInbound: (e: React.FormEvent) => Promise<void>;
  handleCreateOutbound: (e: React.FormEvent) => Promise<void>;
}

export const WarehouseInventoryDocModals: React.FC<WarehouseInventoryDocModalsProps> = ({
  state,
  handleCreateInbound,
  handleCreateOutbound,
}) => {
  const { t } = useVortexI18n();
  const {
    stores,
    showCreateInboundModal,
    setShowCreateInboundModal,
    showCreateOutboundModal,
    setShowCreateOutboundModal,
    newInboundForm,
    setNewInboundForm,
    newOutboundForm,
    setNewOutboundForm,
  } = state;

  return (
    <>
      {showCreateInboundModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateInboundModal(false)}
          title="Registrar Entrada / Remisión Proveedor"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateInbound} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Entrada"
                value={newInboundForm.receiptFolio}
                onChange={(val) => setNewInboundForm({ ...newInboundForm, receiptFolio: val })}
                placeholder="REC-001 (automático si vacío)"
              />
              <VortexSelect
                label={t('Almacén Destino')}
                value={String(newInboundForm.warehouseStoreId)}
                onChange={(val) =>
                  setNewInboundForm({ ...newInboundForm, warehouseStoreId: Number(val) })
                }
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Proveedor')}
                required
                value={newInboundForm.supplierName}
                onChange={(val) => setNewInboundForm({ ...newInboundForm, supplierName: val })}
              />
              <VortexInput
                label={t('RFC Proveedor')}
                required
                value={newInboundForm.supplierRfc}
                onChange={(val) => setNewInboundForm({ ...newInboundForm, supplierRfc: val.toUpperCase() })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Factura / Remisión"
                required
                value={newInboundForm.supplierInvoiceOrRemision}
                onChange={(val) =>
                  setNewInboundForm({ ...newInboundForm, supplierInvoiceOrRemision: val })
                }
              />
              <VortexInput
                label="Orden de Compra Folio"
                value={newInboundForm.purchaseOrderFolio || ''}
                onChange={(val) =>
                  setNewInboundForm({ ...newInboundForm, purchaseOrderFolio: val })
                }
              />
            </div>

            <div className="border-t pt-3">
              <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase mb-2">Partida a Ingresar</h4>
              <div className="grid grid-cols-3 gap-2">
                <VortexInput
                  label="Código SKU"
                  required
                  value={newInboundForm.items[0]?.productCode || ''}
                  onChange={(val) => {
                    const items = [...newInboundForm.items];
                    items[0].productCode = val.toUpperCase();
                    setNewInboundForm({ ...newInboundForm, items });
                  }}
                />
                <VortexInput
                  type="number"
                  label={t('Cantidad')}
                  required
                  value={String(newInboundForm.items[0]?.quantityReceived || 1)}
                  onChange={(val) => {
                    const items = [...newInboundForm.items];
                    items[0].quantityReceived = Number(val);
                    setNewInboundForm({ ...newInboundForm, items });
                  }}
                />
                <VortexInput
                  type="number"
                  label="Costo Unitario ($)"
                  required
                  value={String(newInboundForm.items[0]?.unitCost || 0)}
                  onChange={(val) => {
                    const items = [...newInboundForm.items];
                    items[0].unitCost = Number(val);
                    setNewInboundForm({ ...newInboundForm, items });
                  }}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateInboundModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Entrada
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateOutboundModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateOutboundModal(false)}
          title="Registrar Despacho de Refacciones"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateOutbound} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Despacho"
                value={newOutboundForm.dispatchType}
                onChange={(val) =>
                  setNewOutboundForm({
                    ...newOutboundForm,
                    dispatchType: val as WarehouseDispatchType,
                  })
                }
                options={[
                  { value: 'WorkshopWorkOrder', label: 'Orden de Trabajo (Taller)' },
                  { value: 'InterWarehouseTransfer', label: 'Traspaso Inter-Bodega' },
                  { value: 'DirectVehicleAssignment', label: 'Asignación Directa a Unidad' },
                  { value: 'ShrinkageWasteAdjustment', label: 'Ajuste de Merma / Baja' },
                ]}
              />
              <VortexSelect
                label="Almacén Origen"
                value={String(newOutboundForm.warehouseStoreId)}
                onChange={(val) =>
                  setNewOutboundForm({ ...newOutboundForm, warehouseStoreId: Number(val) })
                }
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Económico Unidad')}
                value={newOutboundForm.vehicleEconomicNumber || ''}
                onChange={(val) =>
                  setNewOutboundForm({ ...newOutboundForm, vehicleEconomicNumber: val })
                }
                placeholder="T-101"
              />
              <VortexInput
                type="number"
                label="ID Orden de Trabajo (OT)"
                value={newOutboundForm.workOrderId ? String(newOutboundForm.workOrderId) : ''}
                onChange={(val) =>
                  setNewOutboundForm({
                    ...newOutboundForm,
                    workOrderId: val ? Number(val) : undefined,
                  })
                }
              />
            </div>

            <div className="border-t pt-3">
              <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase mb-2">Partida a Despachar</h4>
              <div className="grid grid-cols-2 gap-3">
                <VortexInput
                  label="Código SKU"
                  required
                  value={newOutboundForm.items[0]?.productCode || ''}
                  onChange={(val) => {
                    const items = [...newOutboundForm.items];
                    items[0].productCode = val.toUpperCase();
                    setNewOutboundForm({ ...newOutboundForm, items });
                  }}
                />
                <VortexInput
                  type="number"
                  label="Cantidad a Despachar"
                  required
                  value={String(newOutboundForm.items[0]?.quantityDispatched || 1)}
                  onChange={(val) => {
                    const items = [...newOutboundForm.items];
                    items[0].quantityDispatched = Number(val);
                    setNewOutboundForm({ ...newOutboundForm, items });
                  }}
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateOutboundModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
