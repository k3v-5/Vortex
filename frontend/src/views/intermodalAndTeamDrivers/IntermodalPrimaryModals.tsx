import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateOrUpdateContainerPayload,
  CreateOrUpdateForeignUnitPayload,
  RegisterForeignBoxMovementPayload,
  ForeignUnitInterchangeDto,
} from './types';

interface IntermodalPrimaryModalsProps {
  showContainerModal: boolean;
  setShowContainerModal: (show: boolean) => void;
  containerForm: CreateOrUpdateContainerPayload;
  setContainerForm: React.Dispatch<React.SetStateAction<CreateOrUpdateContainerPayload>>;
  handleContainerSubmit: (e: React.FormEvent) => Promise<void>;

  showForeignUnitModal: boolean;
  setShowForeignUnitModal: (show: boolean) => void;
  foreignUnitForm: CreateOrUpdateForeignUnitPayload;
  setForeignUnitForm: React.Dispatch<React.SetStateAction<CreateOrUpdateForeignUnitPayload>>;
  handleForeignUnitSubmit: (e: React.FormEvent) => Promise<void>;

  showMovementModal: boolean;
  setShowMovementModal: (show: boolean) => void;
  movementForm: RegisterForeignBoxMovementPayload;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterForeignBoxMovementPayload>>;
  handleMovementSubmit: (e: React.FormEvent) => Promise<void>;
  foreignUnits: ForeignUnitInterchangeDto[];
}

export const IntermodalPrimaryModals: React.FC<IntermodalPrimaryModalsProps> = ({
  showContainerModal,
  setShowContainerModal,
  containerForm,
  setContainerForm,
  handleContainerSubmit,
  showForeignUnitModal,
  setShowForeignUnitModal,
  foreignUnitForm,
  setForeignUnitForm,
  handleForeignUnitSubmit,
  showMovementModal,
  setShowMovementModal,
  movementForm,
  setMovementForm,
  handleMovementSubmit,
  foreignUnits,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showContainerModal}
        onClose={() => setShowContainerModal(false)}
        title="Registrar Nuevo Contenedor Intermodal"
      >
        <form onSubmit={handleContainerSubmit} className="space-y-4">
          <VortexInput
            label="Número de Contenedor (4 letras + 7 dígitos)"
            required
            placeholder="ej. MSCU1234567"
            value={containerForm.containerNumber}
            onChange={(val) => setContainerForm({ ...containerForm, containerNumber: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Tipo y Tamaño"
              value={containerForm.sizeType}
              onChange={(val) => setContainerForm({ ...containerForm, sizeType: String(val) })}
              options={[
                { value: 'DRY_20FT', label: 'Dry 20ft' },
                { value: 'DRY_40FT', label: 'Dry 40ft' },
                { value: 'DRY_40HC', label: 'Dry 40 High Cube' },
                { value: 'DRY_53FT', label: 'Dry 53ft Intermodal' },
                { value: 'REEFER_40FT', label: 'Reefer 40ft' },
                { value: 'TANK_ISO_20FT', label: 'Iso Tank 20ft' },
              ]}
            />
            <VortexInput
              label="Línea Naviera"
              required
              placeholder="ej. Maersk, MSC, CMA CGM"
              value={containerForm.shippingLine}
              onChange={(val) => setContainerForm({ ...containerForm, shippingLine: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Tara (kg)"
              required
              value={String(containerForm.tareWeightKg)}
              onChange={(val) =>
                setContainerForm({ ...containerForm, tareWeightKg: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              type="number"
              label="Carga Máxima (kg)"
              required
              value={String(containerForm.maxPayloadKg)}
              onChange={(val) =>
                setContainerForm({ ...containerForm, maxPayloadKg: parseFloat(val) || 0 })
              }
            />
          </div>

          <VortexInput
            label={t('Ubicación / Patio')}
            required
            value={containerForm.currentLocationOrHub}
            onChange={(val) => setContainerForm({ ...containerForm, currentLocationOrHub: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Pedimento Aduanal"
              placeholder="24-47-..."
              value={containerForm.customsDeclarationNumber || ''}
              onChange={(val) =>
                setContainerForm({ ...containerForm, customsDeclarationNumber: val })
              }
            />
            <VortexInput
              label="Número de Sello"
              placeholder="SL-..."
              value={containerForm.sealNumber || ''}
              onChange={(val) => setContainerForm({ ...containerForm, sealNumber: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowContainerModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Contenedor
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showForeignUnitModal}
        onClose={() => setShowForeignUnitModal(false)}
        title="Registrar Unidad / Caja Extranjera (US/CAN)"
      >
        <form onSubmit={handleForeignUnitSubmit} className="space-y-4">
          <VortexInput
            label="Número Económico de la Caja"
            required
            placeholder="ej. SWFT-531024"
            value={foreignUnitForm.unitEconomicNumber}
            onChange={(val) => setForeignUnitForm({ ...foreignUnitForm, unitEconomicNumber: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Línea de Transporte Propietaria"
              required
              placeholder="ej. Swift, Schneider, Werner"
              value={foreignUnitForm.foreignCarrierLine}
              onChange={(val) => setForeignUnitForm({ ...foreignUnitForm, foreignCarrierLine: val })}
            />
            <VortexSelect
              label="Tipo de Unidad"
              value={foreignUnitForm.unitType}
              onChange={(val) => setForeignUnitForm({ ...foreignUnitForm, unitType: String(val) })}
              options={[
                { value: 'DRY_VAN_53', label: 'Caja Seca 53ft' },
                { value: 'REEFER_53', label: 'Reefer Refrigerado 53ft' },
                { value: 'FLATBED', label: 'Plataforma Flatbed' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Placas Extranjeras"
              required
              placeholder="TX-12345"
              value={foreignUnitForm.foreignPlateNumber}
              onChange={(val) => setForeignUnitForm({ ...foreignUnitForm, foreignPlateNumber: val })}
            />
            <VortexInput
              label="Estado de Emisión"
              required
              placeholder="TX, CA, ON"
              value={foreignUnitForm.plateState}
              onChange={(val) => setForeignUnitForm({ ...foreignUnitForm, plateState: val })}
            />
          </div>

          <div className="pt-2">
            <VortexCheckbox
              checked={foreignUnitForm.hasGpsTracking}
              onChange={(checked) =>
                setForeignUnitForm({ ...foreignUnitForm, hasGpsTracking: checked })
              }
              label="Cuenta con Rastreo GPS activo integrado"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowForeignUnitModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Unidad Extranjera
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMovementModal}
        onClose={() => setShowMovementModal(false)}
        title="Registrar Movimiento / Cruce de Caja Extranjera"
      >
        <form onSubmit={handleMovementSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label={t('Tipo de Movimiento')}
              value={movementForm.movementType}
              onChange={(val) => setMovementForm({ ...movementForm, movementType: String(val) })}
              options={[
                { value: 'COLOCACION', label: 'Colocación' },
                { value: 'RECOLECCION', label: 'Recolección' },
                { value: 'CRUCE', label: 'Cruce Binacional' },
                { value: 'INTERCAMBIO_BODEGA', label: 'Intercambio en Bodega' },
                { value: 'DEVOLUCION_VACIO', label: 'Devolución Vacío' },
              ]}
            />
            <VortexSelect
              label="Caja Extranjera"
              value={String(movementForm.foreignUnitId)}
              onChange={(val) => {
                const uid = parseInt(String(val)) || 0;
                const fu = foreignUnits.find((u) => u.id === uid);
                setMovementForm({
                  ...movementForm,
                  foreignUnitId: uid,
                  boxEconomicNumber: fu?.unitEconomicNumber || '',
                  foreignCarrierLine: fu?.foreignCarrierLine || '',
                });
              }}
              options={foreignUnits.map((u) => ({
                value: String(u.id),
                label: `${u.unitEconomicNumber} (${u.foreignCarrierLine})`,
              }))}
            />
          </div>

          <VortexInput
            label="Cliente / Destino"
            required
            value={movementForm.customerName}
            onChange={(val) => setMovementForm({ ...movementForm, customerName: val })}
          />

          <VortexInput
            label="Bodega / Patio de Entrega"
            required
            value={movementForm.destinationWarehouse}
            onChange={(val) => setMovementForm({ ...movementForm, destinationWarehouse: val })}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              type="number"
              label="Costo Movimiento MXN"
              value={String(movementForm.movementCostMxn)}
              onChange={(val) =>
                setMovementForm({ ...movementForm, movementCostMxn: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              type="number"
              label="Costo Movimiento USD"
              value={String(movementForm.movementCostUsd)}
              onChange={(val) =>
                setMovementForm({ ...movementForm, movementCostUsd: parseFloat(val) || 0 })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowMovementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Movimiento')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
