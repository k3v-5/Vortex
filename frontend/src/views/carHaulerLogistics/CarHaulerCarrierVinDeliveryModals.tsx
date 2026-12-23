import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import { VehicleVinMasterDto, VinDeliveryPreManifestDto } from '../../types/modular-engine';
import {
  CarrierFormState,
  VinFormState,
  ChangeDealerState
} from './types';

interface CarHaulerCarrierVinDeliveryModalsProps {
  showCarrierModal: boolean;
  setShowCarrierModal: (show: boolean) => void;
  carrierForm: CarrierFormState;
  setCarrierForm: React.Dispatch<React.SetStateAction<CarrierFormState>>;
  handleCreateCarrier: (e?: React.FormEvent) => Promise<void>;

  showVinModal: boolean;
  setShowVinModal: (show: boolean) => void;
  vinForm: VinFormState;
  setVinForm: React.Dispatch<React.SetStateAction<VinFormState>>;
  handleCreateVin: (e?: React.FormEvent) => Promise<void>;

  showChangeDealerModal: boolean;
  setShowChangeDealerModal: (show: boolean) => void;
  selectedVinForAction: VehicleVinMasterDto | null;
  changeDealerState: ChangeDealerState;
  setChangeDealerState: React.Dispatch<React.SetStateAction<ChangeDealerState>>;
  handleUpdateDealer: () => Promise<void>;

  showCompleteDeliveryModal: boolean;
  setShowCompleteDeliveryModal: (show: boolean) => void;
  selectedManifestForAction: VinDeliveryPreManifestDto | null;
  podContact: string;
  setPodContact: (contact: string) => void;
  handleCompleteDelivery: () => Promise<void>;
}

export const CarHaulerCarrierVinDeliveryModals: React.FC<CarHaulerCarrierVinDeliveryModalsProps> = ({
  showCarrierModal,
  setShowCarrierModal,
  carrierForm,
  setCarrierForm,
  handleCreateCarrier,
  showVinModal,
  setShowVinModal,
  vinForm,
  setVinForm,
  handleCreateVin,
  showChangeDealerModal,
  setShowChangeDealerModal,
  selectedVinForAction,
  changeDealerState,
  setChangeDealerState,
  handleUpdateDealer,
  showCompleteDeliveryModal,
  setShowCompleteDeliveryModal,
  selectedManifestForAction,
  podContact,
  setPodContact,
  handleCompleteDelivery
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showChangeDealerModal && selectedVinForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowChangeDealerModal(false)}
          title="Reasignar Distribuidor de Entrega"
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowChangeDealerModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={handleUpdateDealer}
              >
                Confirmar Reasignación
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <p className="text-xs text-[var(--vtx-textMuted)] mb-2">
              VIN: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedVinForAction.vin}</span>
            </p>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Concesionario"
                type="number"
                min={1}
                value={String(changeDealerState.dealershipId)}
                onChange={(val) =>
                  setChangeDealerState((prev) => ({ ...prev, dealershipId: Number(val) || 0 }))
                }
              />
              <VortexInput
                label="Código Concesionario"
                value={changeDealerState.dealershipCode}
                onChange={(val) =>
                  setChangeDealerState((prev) => ({ ...prev, dealershipCode: val }))
                }
              />
            </div>

            <VortexInput
              label="Nuevo Concesionario Destino"
              value={changeDealerState.dealershipName}
              onChange={(val) =>
                setChangeDealerState((prev) => ({ ...prev, dealershipName: val }))
              }
            />

            <VortexInput
              label="Dirección"
              value={changeDealerState.dealershipAddress}
              onChange={(val) =>
                setChangeDealerState((prev) => ({ ...prev, dealershipAddress: val }))
              }
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Ciudad')}
                value={changeDealerState.dealershipCity}
                onChange={(val) =>
                  setChangeDealerState((prev) => ({ ...prev, dealershipCity: val }))
                }
              />
              <VortexInput
                label={t('Estado')}
                value={changeDealerState.dealershipState}
                onChange={(val) =>
                  setChangeDealerState((prev) => ({ ...prev, dealershipState: val }))
                }
              />
            </div>

            <VortexTextarea
              label="Motivo del Cambio de Destino"
              rows={3}
              value={changeDealerState.reason}
              onChange={(val) =>
                setChangeDealerState((prev) => ({ ...prev, reason: val }))
              }
            />
          </div>
        </VortexModal>
      )}

      {showCompleteDeliveryModal && selectedManifestForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCompleteDeliveryModal(false)}
          title={t('Comprobante de Entrega Concesionario (POD)')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCompleteDeliveryModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={handleCompleteDelivery}
              >
                Firmar & Completar Entrega POD
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <p className="text-xs text-[var(--vtx-textMuted)] mb-2">
              Pre-Bitácora:{' '}
              <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                {selectedManifestForAction.preManifestFolio}
              </span>
            </p>

            <VortexInput
              label="Nombre y Cargo de quien Recibe en Agencia"
              value={podContact}
              onChange={(val) => setPodContact(val)}
            />

            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-[var(--vtx-semanticOkText)]">
              Se generará un sello criptográfico Control de conformidad con el protocolo corporativo de seguridad.
            </div>
          </div>
        </VortexModal>
      )}

      {showVinModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowVinModal(false)}
          title={t('Alta de Vehículo Terminado (VIN)')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowVinModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={() => handleCreateVin()}
              >
                Guardar VIN
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Número de Serie (VIN - 17 caracteres)"
              maxLength={17}
              value={vinForm.vin || ''}
              onChange={(val) => setVinForm((prev) => ({ ...prev, vin: val.toUpperCase() }))}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Armadora (OEM)"
                value={vinForm.oemManufacturer || ''}
                onChange={(val) => setVinForm((prev) => ({ ...prev, oemManufacturer: val }))}
                required
              />
              <VortexInput
                label={t('Modelo')}
                value={vinForm.vehicleModel || ''}
                onChange={(val) => setVinForm((prev) => ({ ...prev, vehicleModel: val }))}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Color"
                value={vinForm.colorDescription || ''}
                onChange={(val) => setVinForm((prev) => ({ ...prev, colorDescription: val }))}
              />
              <VortexSelect
                label="Tipo Carrocería"
                value={vinForm.bodyType || 'Sedan'}
                onChange={(val) => setVinForm((prev) => ({ ...prev, bodyType: val }))}
                options={[
                  { value: 'Sedan', label: 'Sedan' },
                  { value: 'Suv', label: 'SUV' },
                  { value: 'Pickup', label: 'Pickup' },
                  { value: 'Hatchback', label: 'Hatchback' }
                ]}
              />
              <VortexInput
                label="Peso (kg)"
                type="number"
                value={String(vinForm.weightKg || 0)}
                onChange={(val) => setVinForm((prev) => ({ ...prev, weightKg: Number(val) }))}
              />
            </div>

            <VortexInput
              label="Concesionario / Agencia Destino"
              value={vinForm.destinationDealershipName || ''}
              onChange={(val) => setVinForm((prev) => ({ ...prev, destinationDealershipName: val }))}
              required
            />
          </div>
        </VortexModal>
      )}

      {showCarrierModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCarrierModal(false)}
          title={t('Alta de Madrina Nodriza')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCarrierModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                onClick={() => handleCreateCarrier()}
              >
                Guardar Madrina
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Económico')}
                value={carrierForm.economicNumber || ''}
                onChange={(val) => setCarrierForm((prev) => ({ ...prev, economicNumber: val }))}
                required
              />
              <VortexInput
                label={t('Placas')}
                value={carrierForm.plateNumber || ''}
                onChange={(val) => setCarrierForm((prev) => ({ ...prev, plateNumber: val }))}
                required
              />
            </div>

            <VortexInput
              label="Modelo / Fabricante"
              value={carrierForm.carrierModel || ''}
              onChange={(val) => setCarrierForm((prev) => ({ ...prev, carrierModel: val }))}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Capacidad Total')}
                type="number"
                value={String(carrierForm.maxCapacityUnits || 0)}
                onChange={(val) => setCarrierForm((prev) => ({ ...prev, maxCapacityUnits: Number(val) }))}
              />
              <VortexInput
                label="Piso Superior"
                type="number"
                value={String(carrierForm.upperDeckCapacity || 0)}
                onChange={(val) => setCarrierForm((prev) => ({ ...prev, upperDeckCapacity: Number(val) }))}
              />
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
