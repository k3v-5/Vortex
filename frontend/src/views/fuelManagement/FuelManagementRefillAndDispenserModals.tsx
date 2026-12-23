import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  FuelStorageTankDto,
  CreateYardTankRefillRequest,
  DispenseFuelTransactionRequest,
} from '../../types/modular-engine';

interface FuelManagementRefillAndDispenserModalsProps {
  showRefillModal: boolean;
  onCloseRefillModal: () => void;
  refillForm: CreateYardTankRefillRequest;
  onRefillFormChange: (form: CreateYardTankRefillRequest) => void;
  onCreateRefill: (e: React.FormEvent) => void;
  tanks: FuelStorageTankDto[];

  showDispenseModal: boolean;
  onCloseDispenseModal: () => void;
  dispenseForm: DispenseFuelTransactionRequest;
  onDispenseFormChange: (form: DispenseFuelTransactionRequest) => void;
  onDispense: (e: React.FormEvent) => void;
}

export const FuelManagementRefillAndDispenserModals: React.FC<FuelManagementRefillAndDispenserModalsProps> = ({
  showRefillModal,
  onCloseRefillModal,
  refillForm,
  onRefillFormChange,
  onCreateRefill,
  tanks,
  showDispenseModal,
  onCloseDispenseModal,
  dispenseForm,
  onDispenseFormChange,
  onDispense,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showRefillModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseRefillModal}
          title="Registrar Descarga de Pipa a Tanque"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onCreateRefill} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Tanque Destino</label>
                <VortexSelect
                  value={String(refillForm.tankId)}
                  onChange={(val) => onRefillFormChange({ ...refillForm, tankId: parseInt(val) || 1 })}
                  options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} - ${t.tankName}` }))}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Factura / Remisión</label>
                <VortexInput
                  required
                  value={refillForm.invoiceFolio}
                  onChange={(val) => onRefillFormChange({ ...refillForm, invoiceFolio: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Placas Pipa</label>
                <VortexInput
                  required
                  value={refillForm.deliveryPipaPlate}
                  onChange={(val) => onRefillFormChange({ ...refillForm, deliveryPipaPlate: val })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Litros Factura</label>
                <VortexInput
                  type="number"
                  required
                  value={String(refillForm.litersInvoiced)}
                  onChange={(val) => onRefillFormChange({ ...refillForm, litersInvoiced: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Lectura Sonda Antes (L)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(refillForm.litersBeforeRefill)}
                  onChange={(val) => onRefillFormChange({ ...refillForm, litersBeforeRefill: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Lectura Sonda Después (L)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(refillForm.litersAfterRefill)}
                  onChange={(val) => onRefillFormChange({ ...refillForm, litersAfterRefill: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseRefillModal}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Descarga
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDispenseModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseDispenseModal}
          title={vt('Despacho en Dispensador de Patio')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onDispense} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Tanque Origen</label>
              <VortexSelect
                value={String(dispenseForm.tankId)}
                onChange={(val) => onDispenseFormChange({ ...dispenseForm, tankId: parseInt(val) || 1 })}
                options={tanks.map((t) => ({
                  value: String(t.id),
                  label: `${t.tankCode} (${t.currentVolumeLiters.toLocaleString()} L disp.)`,
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{vt('No. Económico')}</label>
                <VortexInput
                  required
                  value={dispenseForm.economicNumber}
                  onChange={(val) => onDispenseFormChange({ ...dispenseForm, economicNumber: val })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Litros a Despachar</label>
                <VortexInput
                  type="number"
                  required
                  value={String(dispenseForm.litersDispensed)}
                  onChange={(val) => onDispenseFormChange({ ...dispenseForm, litersDispensed: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Odómetro Tablero (km)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(dispenseForm.odometerKm)}
                  onChange={(val) => onDispenseFormChange({ ...dispenseForm, odometerKm: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Odómetro ECM CAN Bus</label>
                <VortexInput
                  type="number"
                  required
                  value={String(dispenseForm.ecmOdometerKm)}
                  onChange={(val) => onDispenseFormChange({ ...dispenseForm, ecmOdometerKm: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseDispenseModal}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Dispensar y Calcular
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
