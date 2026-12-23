import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { Package } from 'lucide-react';
import type { useFirstMilePickupState } from './useFirstMilePickupState';
import type { useFirstMilePickupOperations } from './useFirstMilePickupOperations';
import { getModalPackagesColumns } from './firstMilePickupColumns';

export interface FirstMilePickupCreateOrderModalProps {
  state: ReturnType<typeof useFirstMilePickupState>;
  ops: ReturnType<typeof useFirstMilePickupOperations>;
}

export const FirstMilePickupCreateOrderModal: React.FC<FirstMilePickupCreateOrderModalProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    showNewOrderModal,
    setShowNewOrderModal,
    newOrderFolio,
    setNewOrderFolio,
    newCustomerRfc,
    setNewCustomerRfc,
    newCustomerName,
    setNewCustomerName,
    newOriginAddress,
    setNewOriginAddress,
    newContactPerson,
    setNewContactPerson,
    newContactPhone,
    setNewContactPhone,
    newScheduledDate,
    setNewScheduledDate,
    newDriverName,
    setNewDriverName,
    newTractorPlate,
    setNewTractorPlate,
    newAgreedAmount,
    setNewAgreedAmount,
    newGeneralNotes,
    setNewGeneralNotes,
    newPkgTracking,
    setNewPkgTracking,
    newPkgDesc,
    setNewPkgDesc,
    newPkgGrossWeight,
    setNewPkgGrossWeight,
    newPkgLength,
    setNewPkgLength,
    newPkgWidth,
    setNewPkgWidth,
    newPkgHeight,
    setNewPkgHeight,
    newPackagesList,
  } = state;

  const {
    handleCreateOrder,
    handleAddPackageToNewOrder,
    handleRemovePackageFromNewOrder,
  } = ops;

  const modalPackagesColumns = getModalPackagesColumns(handleRemovePackageFromNewOrder);

  if (!showNewOrderModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowNewOrderModal(false)}
      title="Registrar Orden de Recolección de Primera Milla"
      maxWidthClass="max-w-3xl"
    >
      <form onSubmit={handleCreateOrder} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexInput
            label="Folio Recolección"
            required
            value={newOrderFolio}
            onChange={(val) => setNewOrderFolio(val)}
          />
          <VortexInput
            label={t('RFC Cliente')}
            required
            value={newCustomerRfc}
            onChange={(val) => setNewCustomerRfc(val.toUpperCase())}
          />
          <VortexInput
            label={t('Razón Social Cliente')}
            required
            value={newCustomerName}
            onChange={(val) => setNewCustomerName(val)}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <VortexInput
            label="Domicilio Origen Recolección"
            required
            value={newOriginAddress}
            onChange={(val) => setNewOriginAddress(val)}
          />
          <div className="grid grid-cols-2 gap-2">
            <VortexInput
              label="Contacto en Sitio"
              required
              placeholder="Persona"
              value={newContactPerson}
              onChange={(val) => setNewContactPerson(val)}
            />
            <VortexInput
              label={t('Teléfono')}
              required
              placeholder={t('Teléfono')}
              value={newContactPhone}
              onChange={(val) => setNewContactPhone(val)}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexInput
            type="date"
            label={t('Fecha Programada')}
            required
            value={newScheduledDate}
            onChange={(val) => setNewScheduledDate(val)}
          />
          <VortexInput
            label={t('Operador Asignado')}
            value={newDriverName}
            onChange={(val) => setNewDriverName(val)}
          />
          <VortexInput
            label="Unidad / Tractor"
            value={newTractorPlate}
            onChange={(val) => setNewTractorPlate(val)}
          />
        </div>

        <div className="border border-[var(--vtx-borderDefault)] rounded-xl p-4 bg-[var(--vtx-bgSurface)] space-y-3">
          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
            <Package className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" /> Bultos y Guías Amparadas
          </h4>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-2 text-xs">
            <VortexInput
              label="Tracking / Guía"
              value={newPkgTracking}
              onChange={(val) => setNewPkgTracking(val)}
            />
            <div className="md:col-span-2">
              <VortexInput
                label="Descripción de la Carga"
                placeholder={t('Ej. Pallet de refacciones')}
                value={newPkgDesc}
                onChange={(val) => setNewPkgDesc(val)}
              />
            </div>
            <VortexInput
              type="number"
              label="Peso Bruto (kg)"
              value={String(newPkgGrossWeight)}
              onChange={(val) => setNewPkgGrossWeight(Number(val))}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-2 text-xs">
            <VortexInput
              type="number"
              label="Largo (cm)"
              value={String(newPkgLength)}
              onChange={(val) => setNewPkgLength(Number(val))}
            />
            <VortexInput
              type="number"
              label="Ancho (cm)"
              value={String(newPkgWidth)}
              onChange={(val) => setNewPkgWidth(Number(val))}
            />
            <VortexInput
              type="number"
              label="Alto (cm)"
              value={String(newPkgHeight)}
              onChange={(val) => setNewPkgHeight(Number(val))}
            />
            <div className="flex items-end">
              <VortexButton
                type="button"
                variant="primary"
                size="sm"
                className="w-full"
                onClick={handleAddPackageToNewOrder}
              >
                + Agregar Bulto
              </VortexButton>
            </div>
          </div>

          <div className="mt-2">
            <VortexDataTable
              columns={modalPackagesColumns}
              data={newPackagesList}
              emptyMessage="Sin bultos agregados."
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <VortexInput
            type="number"
            label="Importe Convenido (MXN)"
            value={String(newAgreedAmount)}
            onChange={(val) => setNewAgreedAmount(Number(val))}
          />
          <VortexInput
            label="Instrucciones Especiales"
            value={newGeneralNotes}
            onChange={(val) => setNewGeneralNotes(val)}
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            type="button"
            variant="secondary"
            onClick={() => setShowNewOrderModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
          >
            Confirmar y Programar Recolección
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
