import React from 'react';
import {
  CreateTerminalYardFacilityRequest,
  CreateTerminalYardParkingSpotRequest,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';

export interface TerminalYardControlFacilityModalsProps {
  showFacilityModal: boolean;
  onCloseFacilityModal: () => void;
  facilityForm: CreateTerminalYardFacilityRequest;
  setFacilityForm: React.Dispatch<React.SetStateAction<CreateTerminalYardFacilityRequest>>;
  handleCreateFacility: (e: React.FormEvent) => void;
  showSpotModal: boolean;
  onCloseSpotModal: () => void;
  spotForm: CreateTerminalYardParkingSpotRequest;
  setSpotForm: React.Dispatch<React.SetStateAction<CreateTerminalYardParkingSpotRequest>>;
  handleCreateSpot: (e: React.FormEvent) => void;
  loading: boolean;
}

export const TerminalYardControlFacilityModals: React.FC<TerminalYardControlFacilityModalsProps> = ({
  showFacilityModal,
  onCloseFacilityModal,
  facilityForm,
  setFacilityForm,
  handleCreateFacility,
  showSpotModal,
  onCloseSpotModal,
  spotForm,
  setSpotForm,
  handleCreateSpot,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showFacilityModal}
        onClose={onCloseFacilityModal}
        title="Registrar Nuevo Patio o Terminal Logística"
      >
        <form onSubmit={handleCreateFacility} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Código de Patio
              </label>
              <VortexInput
                value={facilityForm.code}
                onChange={(val) => setFacilityForm({ ...facilityForm, code: val.toUpperCase() })}
                placeholder="PAT-VER-02"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Nombre de la Instalación
              </label>
              <VortexInput
                value={facilityForm.name}
                onChange={(val) => setFacilityForm({ ...facilityForm, name: val })}
                placeholder="Terminal Intermodal Veracruz"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Dirección / Ubicación
            </label>
            <VortexInput
              value={facilityForm.locationAddress}
              onChange={(val) => setFacilityForm({ ...facilityForm, locationAddress: val })}
              placeholder="Av. Portuaria Km 12.5, Recinto Fiscal"
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Capacidad de Cajones
              </label>
              <VortexInput
                type="number"
                value={facilityForm.totalSpotsCapacity.toString()}
                onChange={(val) => setFacilityForm({ ...facilityForm, totalSpotsCapacity: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Horario de Operación
              </label>
              <VortexInput
                value={facilityForm.operatingHours}
                onChange={(val) => setFacilityForm({ ...facilityForm, operatingHours: val })}
                placeholder="24/7"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Jefe / Responsable
              </label>
              <VortexInput
                value={facilityForm.managerContact}
                onChange={(val) => setFacilityForm({ ...facilityForm, managerContact: val })}
                placeholder="Ing. Carlos Mendoza"
              />
            </div>
          </div>

          <div className="flex items-center gap-6 pt-2">
            <VortexCheckbox
              label="Es Patio de Consolidación"
              checked={facilityForm.isGroupingYard}
              onChange={(checked) => setFacilityForm({ ...facilityForm, isGroupingYard: checked })}
            />

            <VortexCheckbox
              label="Visible en App de Operadores"
              checked={facilityForm.showInDriverApp}
              onChange={(checked) => setFacilityForm({ ...facilityForm, showInDriverApp: checked })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseFacilityModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading}>
              Crear Patio
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showSpotModal}
        onClose={onCloseSpotModal}
        title={t('Configurar Nuevo Cajón o Bahía de Patio')}
      >
        <form onSubmit={handleCreateSpot} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Nombre / Código de Bahía
              </label>
              <VortexInput
                value={spotForm.spotName}
                onChange={(val) => setSpotForm({ ...spotForm, spotName: val.toUpperCase() })}
                placeholder="B-05"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Zona o Bloque
              </label>
              <VortexInput
                value={spotForm.blockZone}
                onChange={(val) => setSpotForm({ ...spotForm, blockZone: val.toUpperCase() })}
                placeholder="ZONA-NORTE"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Número Secuencial
              </label>
              <VortexInput
                type="number"
                value={spotForm.spotNumber.toString()}
                onChange={(val) => setSpotForm({ ...spotForm, spotNumber: Number(val) })}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Tipo de Bahía
              </label>
              <VortexSelect
                value={spotForm.spotType}
                onChange={(val) => setSpotForm({ ...spotForm, spotType: val as any })}
                options={[
                  { value: 'GeneralParking', label: 'Estacionamiento General' },
                  { value: 'TractorOnly', label: 'Solo Tractos' },
                  { value: 'TrailerOnly', label: 'Solo Remolques' },
                  { value: 'ContainerChassis', label: 'Chasis Contenedor' },
                  { value: 'Bobtail', label: 'Bobtail / Pernocta' },
                  { value: 'StagingDock', label: 'Rampa de Andén' },
                  { value: 'MaintenanceBay', label: 'Bahía de Taller' },
                  { value: 'WashBay', label: 'Bahía de Lavado' },
                ]}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={onCloseSpotModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit" loading={loading}>
              Guardar Bahía
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
