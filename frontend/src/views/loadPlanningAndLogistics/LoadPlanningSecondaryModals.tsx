import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateCarHaulerMadrinaYardItemRequest,
  CreateVehicleVinTrackingItemRequest,
  CreateCargoRiggingEquipmentAssignmentRequest,
  CreateCargoTypeClassificationRequest,
} from '../../types/modular-engine';

interface LoadPlanningSecondaryModalsProps {
  showHaulerModal: boolean;
  setShowHaulerModal: (show: boolean) => void;
  haulerForm: CreateCarHaulerMadrinaYardItemRequest;
  setHaulerForm: (form: CreateCarHaulerMadrinaYardItemRequest) => void;
  handleCreateHauler: (e: React.FormEvent) => Promise<void>;

  showVinModal: boolean;
  setShowVinModal: (show: boolean) => void;
  vinForm: CreateVehicleVinTrackingItemRequest;
  setVinForm: (form: CreateVehicleVinTrackingItemRequest) => void;
  handleRegisterVin: (e: React.FormEvent) => Promise<void>;

  showRiggingModal: boolean;
  setShowRiggingModal: (show: boolean) => void;
  riggingForm: CreateCargoRiggingEquipmentAssignmentRequest;
  setRiggingForm: (form: CreateCargoRiggingEquipmentAssignmentRequest) => void;
  handleCreateRigging: (e: React.FormEvent) => Promise<void>;

  showCargoModal: boolean;
  setShowCargoModal: (show: boolean) => void;
  cargoForm: CreateCargoTypeClassificationRequest;
  setCargoForm: (form: CreateCargoTypeClassificationRequest) => void;
  handleCreateCargo: (e: React.FormEvent) => Promise<void>;
}

export const LoadPlanningSecondaryModals: React.FC<LoadPlanningSecondaryModalsProps> = ({
  showHaulerModal,
  setShowHaulerModal,
  haulerForm,
  setHaulerForm,
  handleCreateHauler,
  showVinModal,
  setShowVinModal,
  vinForm,
  setVinForm,
  handleRegisterVin,
  showRiggingModal,
  setShowRiggingModal,
  riggingForm,
  setRiggingForm,
  handleCreateRigging,
  showCargoModal,
  setShowCargoModal,
  cargoForm,
  setCargoForm,
  handleCreateCargo,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showHaulerModal}
        onClose={() => setShowHaulerModal(false)}
        title={t('Dar de Alta Madrina Portavehículos')}
      >
        <form onSubmit={handleCreateHauler} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Número Económico"
              required
              value={haulerForm.madrinaNumber}
              onChange={(val) => setHaulerForm({ ...haulerForm, madrinaNumber: val })}
              placeholder="MAD-105"
            />
            <VortexInput
              label={t('Placas')}
              value={haulerForm.licensePlate}
              onChange={(val) => setHaulerForm({ ...haulerForm, licensePlate: val })}
              placeholder="12-AA-9B"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Capacidad (Slots)"
              type="number"
              min={1}
              max={15}
              required
              value={haulerForm.vehicleCapacity}
              onChange={(val) => setHaulerForm({ ...haulerForm, vehicleCapacity: parseInt(val) || 10 })}
            />
            <VortexInput
              label="Patio de Ubicación"
              required
              value={haulerForm.currentYardLocation}
              onChange={(val) => setHaulerForm({ ...haulerForm, currentYardLocation: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowHaulerModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Madrina
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showVinModal}
        onClose={() => setShowVinModal(false)}
        title="Registrar Vehículo / Número de Serie (VIN)"
      >
        <form onSubmit={handleRegisterVin} className="space-y-4">
          <VortexInput
            label="Número VIN (17 Dígitos)"
            maxLength={17}
            required
            value={vinForm.vinNumber}
            onChange={(val) => setVinForm({ ...vinForm, vinNumber: val.toUpperCase() })}
            placeholder="1G1YC2D45J5100001"
          />

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <VortexInput
              label={t('Marca')}
              required
              value={vinForm.brand}
              onChange={(val) => setVinForm({ ...vinForm, brand: val })}
              placeholder="Chevrolet"
            />
            <VortexInput
              label={t('Modelo')}
              required
              value={vinForm.model}
              onChange={(val) => setVinForm({ ...vinForm, model: val })}
              placeholder="Silverado 1500"
            />
            <VortexInput
              label="Color"
              value={vinForm.color}
              onChange={(val) => setVinForm({ ...vinForm, color: val })}
              placeholder={t('Blanco Perla')}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Madrina Asignada (Opcional)"
              value={vinForm.assignedCarHaulerNumber}
              onChange={(val) => setVinForm({ ...vinForm, assignedCarHaulerNumber: val })}
              placeholder="MAD-88"
            />
            <VortexInput
              label="Posición en Piso (Deck Slot)"
              type="number"
              min={1}
              max={15}
              value={vinForm.positionDeckIndex}
              onChange={(val) => setVinForm({ ...vinForm, positionDeckIndex: parseInt(val) || 1 })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowVinModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar VIN
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showRiggingModal}
        onClose={() => setShowRiggingModal(false)}
        title={t('Asignación de Equipo de Amarre y Rigging')}
      >
        <form onSubmit={handleCreateRigging} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Folio Asignación"
              required
              value={riggingForm.assignmentFolio}
              onChange={(val) => setRiggingForm({ ...riggingForm, assignmentFolio: val })}
              placeholder="RIG-2026-001"
            />
            <VortexSelect
              label={t('Tipo de Equipo')}
              value={riggingForm.equipmentType}
              onChange={(val) => setRiggingForm({ ...riggingForm, equipmentType: val })}
              options={[
                { value: 'BandaTensora', label: 'Banda Tensora con Matraca' },
                { value: 'CadenaSeguridad', label: 'Cadena de Seguridad Grado 70' },
                { value: 'Malacate', label: 'Malacate de Tensión' },
                { value: 'Esquinero', label: 'Esquinero Protector' },
                { value: 'LonaProtectora', label: 'Lona Protectora Térmica' },
              ]}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <VortexInput
              label="Cantidad de Piezas"
              type="number"
              min={1}
              required
              value={riggingForm.quantity}
              onChange={(val) => setRiggingForm({ ...riggingForm, quantity: parseInt(val) || 1 })}
            />
            <VortexInput
              label="Unidad / Madrina"
              required
              value={riggingForm.assignedTractorOrTrailerNumber}
              onChange={(val) => setRiggingForm({ ...riggingForm, assignedTractorOrTrailerNumber: val })}
              placeholder="MAD-88"
            />
            <VortexInput
              label="Operador Responsable"
              required
              value={riggingForm.assignedOperatorName}
              onChange={(val) => setRiggingForm({ ...riggingForm, assignedOperatorName: val })}
              placeholder="Juan Pérez"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowRiggingModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Asignar Equipo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCargoModal}
        onClose={() => setShowCargoModal(false)}
        title={t('Crear Clasificación de Tipo de Carga')}
      >
        <form onSubmit={handleCreateCargo} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Código de Carga"
              required
              value={cargoForm.cargoCode}
              onChange={(val) => setCargoForm({ ...cargoForm, cargoCode: val.toUpperCase() })}
              placeholder="AUTO-SUV"
            />
            <VortexInput
              label={t('Nombre Descriptivo')}
              required
              value={cargoForm.name}
              onChange={(val) => setCargoForm({ ...cargoForm, name: val })}
              placeholder={t('Camionetas SUV y Pickups Medianas')}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexSelect
              label={t('Categoría')}
              value={cargoForm.category}
              onChange={(val) => setCargoForm({ ...cargoForm, category: val })}
              options={[
                { value: 'Automotriz', label: 'Automotriz (Vehículos ligeros / pesados)' },
                { value: 'MaquinariaPesada', label: 'Maquinaria Pesada / Industrial' },
                { value: 'Acero', label: 'Rollos y Estructuras de Acero' },
                { value: 'CargaSeca', label: 'Carga Seca General' },
                { value: 'Refrigerada', label: 'Refrigerada / Perecederos' },
              ]}
            />
            <VortexInput
              label="Peso Máximo Autorizado (Kg)"
              type="number"
              min={100}
              required
              value={cargoForm.maxAllowableWeightKg}
              onChange={(val) => setCargoForm({ ...cargoForm, maxAllowableWeightKg: parseFloat(val) || 25000 })}
            />
          </div>

          <div className="pt-2">
            <VortexCheckbox
              label="Requiere permiso especial de amarre y rigging de carga"
              checked={cargoForm.requiresSpecialRiggingPermit}
              onChange={(checked) => setCargoForm({ ...cargoForm, requiresSpecialRiggingPermit: checked })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowCargoModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Clasificación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
