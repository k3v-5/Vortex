import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { WarehouseStoreType } from '../../types/modular-engine';
import { WarehouseInventoryState } from './useWarehouseInventoryState';

interface WarehouseInventoryStoreModalsProps {
  state: WarehouseInventoryState;
  handleCreateStore: (e: React.FormEvent) => Promise<void>;
  handleCreateStockItem: (e: React.FormEvent) => Promise<void>;
}

export const WarehouseInventoryStoreModals: React.FC<WarehouseInventoryStoreModalsProps> = ({
  state,
  handleCreateStore,
  handleCreateStockItem,
}) => {
  const { t } = useVortexI18n();
  const {
    stores,
    showCreateStoreModal,
    setShowCreateStoreModal,
    showCreateStockModal,
    setShowCreateStockModal,
    newStoreForm,
    setNewStoreForm,
    newStockForm,
    setNewStockForm,
  } = state;

  return (
    <>
      {showCreateStoreModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateStoreModal(false)}
          title="Registrar Nuevo Almacén / Bodega"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateStore} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Código')}
                required
                value={newStoreForm.code}
                onChange={(val) => setNewStoreForm({ ...newStoreForm, code: val.toUpperCase() })}
                placeholder="ALM-GPE-01"
              />
              <VortexSelect
                label="Tipo de Almacén"
                value={newStoreForm.warehouseType}
                onChange={(val) =>
                  setNewStoreForm({ ...newStoreForm, warehouseType: val as WarehouseStoreType })
                }
                options={[
                  { value: 'General', label: 'General' },
                  { value: 'WorkshopSpareParts', label: 'Taller / Refacciones' },
                  { value: 'DieselFuelTank', label: 'Diesel / Combustible' },
                  { value: 'UreaAdBlue', label: 'Urea / AdBlue' },
                  { value: 'TiresAndRims', label: 'Llantas & Rines' },
                  { value: 'InTransitTransfer', label: 'Traspaso En Tránsito' },
                  { value: 'ConsignmentSupplier', label: 'Consignación Proveedor' },
                  { value: 'ScrapAndObsolete', label: 'Scrap & Obsoletos' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre del Almacén"
              required
              value={newStoreForm.name}
              onChange={(val) => setNewStoreForm({ ...newStoreForm, name: val })}
              placeholder={t('Bodega Central Guadalupe Refacciones')}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Ciudad')}
                value={newStoreForm.city}
                onChange={(val) => setNewStoreForm({ ...newStoreForm, city: val })}
              />
              <VortexInput
                label={t('Estado')}
                value={newStoreForm.state}
                onChange={(val) => setNewStoreForm({ ...newStoreForm, state: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Responsable / Almacenista"
                value={newStoreForm.managerName}
                onChange={(val) => setNewStoreForm({ ...newStoreForm, managerName: val })}
              />
              <VortexInput
                type="number"
                label="Capacidad (m³)"
                value={String(newStoreForm.storageCapacityM3)}
                onChange={(val) => setNewStoreForm({ ...newStoreForm, storageCapacityM3: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateStoreModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Almacén
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateStockModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateStockModal(false)}
          title={t('Alta de Artículo en Almacén')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateStockItem} className="space-y-4">
            <VortexSelect
              label={t('Almacén Destino')}
              value={String(newStockForm.warehouseStoreId)}
              onChange={(val) => setNewStockForm({ ...newStockForm, warehouseStoreId: Number(val) })}
              options={stores.map((s) => ({
                value: String(s.id),
                label: `${s.code} - ${s.name}`,
              }))}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Producto / SKU"
                required
                value={newStockForm.productCode}
                onChange={(val) => setNewStockForm({ ...newStockForm, productCode: val.toUpperCase() })}
                placeholder="FIL-ACE-01"
              />
              <VortexInput
                label="UDM (PZA, JGO, LTS)"
                required
                value={newStockForm.unitOfMeasure}
                onChange={(val) => setNewStockForm({ ...newStockForm, unitOfMeasure: val.toUpperCase() })}
              />
            </div>

            <VortexInput
              label={t('Descripción')}
              required
              value={newStockForm.description}
              onChange={(val) => setNewStockForm({ ...newStockForm, description: val })}
              placeholder={t('Filtro Aceite Motor Cummins X15')}
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                type="number"
                label="Stock Inicial"
                value={String(newStockForm.initialStock)}
                onChange={(val) => setNewStockForm({ ...newStockForm, initialStock: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Punto Reorden"
                value={String(newStockForm.reorderPoint)}
                onChange={(val) => setNewStockForm({ ...newStockForm, reorderPoint: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Costo Unitario ($)"
                value={String(newStockForm.unitCost)}
                onChange={(val) => setNewStockForm({ ...newStockForm, unitCost: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Pasillo"
                value={newStockForm.aisle}
                onChange={(val) => setNewStockForm({ ...newStockForm, aisle: val })}
              />
              <VortexInput
                label="Rack"
                value={newStockForm.rack}
                onChange={(val) => setNewStockForm({ ...newStockForm, rack: val })}
              />
              <VortexInput
                label="Ubicación / Bin"
                value={newStockForm.binLocation}
                onChange={(val) => setNewStockForm({ ...newStockForm, binLocation: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateStockModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Artículo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
