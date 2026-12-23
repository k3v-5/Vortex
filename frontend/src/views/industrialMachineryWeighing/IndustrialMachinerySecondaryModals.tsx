import React from 'react';
import { Ship, Trash2, ShieldAlert } from 'lucide-react';
import { VortexButton, VortexValidatedInput, VortexModal, useVortexI18n } from '../../components/vortex';
import type { FerryFormState, LandfillFormState, CofeprisFormState } from './types';

interface IndustrialMachinerySecondaryModalsProps {
  isNewFerryModalOpen: boolean;
  onCloseFerryModal: () => void;
  ferryForm: FerryFormState;
  setFerryForm: React.Dispatch<React.SetStateAction<FerryFormState>>;
  handleRegisterFerry: () => Promise<void>;

  isNewLandfillModalOpen: boolean;
  onCloseLandfillModal: () => void;
  landfillForm: LandfillFormState;
  setLandfillForm: React.Dispatch<React.SetStateAction<LandfillFormState>>;
  handleRegisterLandfill: () => Promise<void>;

  isCofeprisModalOpen: boolean;
  onCloseCofeprisModal: () => void;
  cofeprisForm: CofeprisFormState;
  setCofeprisForm: React.Dispatch<React.SetStateAction<CofeprisFormState>>;
  handleSetCofepris: () => Promise<void>;
}

export const IndustrialMachinerySecondaryModals: React.FC<IndustrialMachinerySecondaryModalsProps> = ({
  isNewFerryModalOpen,
  onCloseFerryModal,
  ferryForm,
  setFerryForm,
  handleRegisterFerry,

  isNewLandfillModalOpen,
  onCloseLandfillModal,
  landfillForm,
  setLandfillForm,
  handleRegisterLandfill,

  isCofeprisModalOpen,
  onCloseCofeprisModal,
  cofeprisForm,
  setCofeprisForm,
  handleSetCofepris,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewFerryModalOpen}
        onClose={onCloseFerryModal}
        title="Registrar Reservación de Ferri"
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio Cruce"
              value={ferryForm.crossingFolio}
              onChange={(val: string) => setFerryForm((prev) => ({ ...prev, crossingFolio: val }))}
              placeholder="Ej. FRY-9901"
            />
            <VortexValidatedInput
              label="Línea Naviera"
              value={ferryForm.ferryShippingLine}
              onChange={(val: string) => setFerryForm((prev) => ({ ...prev, ferryShippingLine: val }))}
              placeholder="BAJA_FERRIES"
            />
          </div>
          <VortexValidatedInput
            label="Ruta Marítima"
            value={ferryForm.routePath}
            onChange={(val: string) => setFerryForm((prev) => ({ ...prev, routePath: val }))}
            placeholder="TOPOLOBAMPO - LA PAZ"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Placas Tractor')}
              value={ferryForm.tractorPlates}
              onChange={(val: string) => setFerryForm((prev) => ({ ...prev, tractorPlates: val }))}
              placeholder="99-AA-1B"
            />
            <VortexValidatedInput
              label="Tarifa Cruce ($)"
              value={ferryForm.crossingFareAmount}
              onChange={(val: string) => setFerryForm((prev) => ({ ...prev, crossingFareAmount: val }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={onCloseFerryModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleRegisterFerry} icon={Ship}>
              Confirmar Cruce
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewLandfillModalOpen}
        onClose={onCloseLandfillModal}
        title="Padrón de Vehículo para Relleno Sanitario"
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('No. Económico')}
              value={landfillForm.economicNumber}
              onChange={(val: string) => setLandfillForm((prev) => ({ ...prev, economicNumber: val }))}
              placeholder="REL-01"
            />
            <VortexValidatedInput
              label={t('Placas')}
              value={landfillForm.vehiclePlates}
              onChange={(val: string) => setLandfillForm((prev) => ({ ...prev, vehiclePlates: val }))}
              placeholder="88-CC-2D"
            />
          </div>
          <VortexValidatedInput
            label="Permiso SEMARNAT"
            value={landfillForm.environmentalPermitNumber}
            onChange={(val: string) => setLandfillForm((prev) => ({ ...prev, environmentalPermitNumber: val }))}
            placeholder="SEMARNAT-REL-2024-NL"
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={onCloseLandfillModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleRegisterLandfill} icon={Trash2}>
              Guardar Unidad
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isCofeprisModalOpen}
        onClose={onCloseCofeprisModal}
        title={t('Auditar Perfil Regulatorio COFEPRIS')}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Orden de Servicio ID"
              value={cofeprisForm.shippingOrderId}
              onChange={(val: string) => setCofeprisForm((prev) => ({ ...prev, shippingOrderId: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Sector COFEPRIS"
              value={cofeprisForm.sectorCofeprisCode}
              onChange={(val: string) => setCofeprisForm((prev) => ({ ...prev, sectorCofeprisCode: val }))}
              placeholder={t('01 Medicamentos')}
            />
          </div>
          <VortexValidatedInput
            label="Ingrediente Activo / Químico"
            value={cofeprisForm.activeIngredientName}
            onChange={(val: string) => setCofeprisForm((prev) => ({ ...prev, activeIngredientName: val }))}
            placeholder="Nombre formal del ingrediente"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Temp. Objetivo (°C)"
              value={cofeprisForm.targetTemperatureCelsius}
              onChange={(val: string) => setCofeprisForm((prev) => ({ ...prev, targetTemperatureCelsius: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Tolerancia Máx. (°C)"
              value={cofeprisForm.maxTemperatureToleranceCelsius}
              onChange={(val: string) => setCofeprisForm((prev) => ({ ...prev, maxTemperatureToleranceCelsius: val }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={onCloseCofeprisModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleSetCofepris} icon={ShieldAlert}>
              Validar Perfil Sanitario
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
