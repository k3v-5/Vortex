import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type { ShippingOrderSpecializedState } from './useShippingOrderSpecializedState';

export interface ShippingOrderSpecializedStopsModalProps {
  state: ShippingOrderSpecializedState;
  onAddStop: () => Promise<void>;
}

export const ShippingOrderSpecializedStopsModal: React.FC<ShippingOrderSpecializedStopsModalProps> = ({
  state,
  onAddStop,
}) => {
  const { t } = useVortexI18n();
  const {
    isAddStopOpen,
    setIsAddStopOpen,
    stopFacility,
    setStopFacility,
    stopAddress,
    setStopAddress,
    stopPostalCode,
    setStopPostalCode,
    stopCity,
    setStopCity,
    stopState,
    setStopState,
    stopContact,
    setStopContact,
    stopPhone,
    setStopPhone,
    stopNotes,
    setStopNotes,
    loading,
  } = state;

  return (
    <VortexModal
      isOpen={isAddStopOpen}
      onClose={() => setIsAddStopOpen(false)}
      title="Registrar Nueva Parada de Recolección (Pickup Intermedio)"
    >
      <div style={{ display: 'flex', flexDirection: 'column', gap: 14, padding: '8px 0' }}>
        <VortexInput
          label="Instalación o Centro de Distribución *"
          value={stopFacility}
          onChange={(val) => setStopFacility(val)}
          placeholder={t('Ej. CEDIS Cuautitlán Izcalli Nave 4')}
        />

        <VortexInput
          label="Dirección Completa *"
          value={stopAddress}
          onChange={(val) => setStopAddress(val)}
          placeholder="Av. Transformación No. 400, Parque Industrial O'Donnell"
        />

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12 }}>
          <VortexInput
            label="Código Postal *"
            value={stopPostalCode}
            onChange={(val) => setStopPostalCode(val)}
            placeholder="54720"
          />
          <VortexInput
            label="Ciudad *"
            value={stopCity}
            onChange={(val) => setStopCity(val)}
            placeholder="Cuautitlán"
          />
          <VortexInput
            label="Estado *"
            value={stopState}
            onChange={(val) => setStopState(val)}
            placeholder={t('Estado de México')}
          />
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
          <VortexInput
            label="Persona de Contacto"
            value={stopContact}
            onChange={(val) => setStopContact(val)}
            placeholder="Ing. Laura Méndez"
          />
          <VortexInput
            label="Teléfono de Contacto"
            value={stopPhone}
            onChange={(val) => setStopPhone(val)}
            placeholder="55-8890-1234"
          />
        </div>

        <VortexTextarea
          label="Instrucciones / Notas de Carga"
          rows={2}
          value={stopNotes}
          onChange={(val) => setStopNotes(val)}
          placeholder="Presentar identificación oficial, casco y botas con casquillo dieléctrico en caseta 2."
        />

        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
          <VortexButton variant="secondary" size="md" onClick={() => setIsAddStopOpen(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="md"
            onClick={onAddStop}
            loading={loading} disabled={loading || !stopFacility || !stopAddress}
          >
            Registrar Parada
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
