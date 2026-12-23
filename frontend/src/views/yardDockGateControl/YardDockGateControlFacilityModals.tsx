import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import { YardDockGateControlState } from './useYardDockGateControlState';

interface Props {
  state: YardDockGateControlState;
  operations: {
    handleCreateLocation: (e: React.FormEvent) => Promise<void>;
    handleConfigureBay: (e: React.FormEvent) => Promise<void>;
    handleRegisterGateAccess: (e: React.FormEvent) => Promise<void>;
    handleCreateManeuver: (e: React.FormEvent) => Promise<void>;
  };
}

export const YardDockGateControlFacilityModals: React.FC<Props> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showLocationModal,
    setShowLocationModal,
    locationForm,
    setLocationForm,
    showBayModal,
    setShowBayModal,
    bayForm,
    setBayForm,
    showGateModal,
    setShowGateModal,
    gateMovementType,
    gateForm,
    setGateForm,
    showManeuverModal,
    setShowManeuverModal,
    maneuverForm,
    setManeuverForm
  } = state;

  return (
    <>
      <VortexModal
        isOpen={showLocationModal}
        onClose={() => setShowLocationModal(false)}
        title={t('Alta de Terminal o Patio Operativo')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleCreateLocation} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Terminal"
              required
              placeholder="ej. YARD-MTY"
              value={locationForm.code}
              onChange={(val) => setLocationForm({ ...locationForm, code: val })}
            />
            <VortexInput
              label={t('Nombre Comercial')}
              required
              placeholder="ej. Terminal Monterrey Norte"
              value={locationForm.name}
              onChange={(val) => setLocationForm({ ...locationForm, name: val })}
            />
          </div>

          <VortexInput
            label="Dirección Completa"
            required
            placeholder={t('Calle, número, colonia o parque industrial')}
            value={locationForm.address}
            onChange={(val) => setLocationForm({ ...locationForm, address: val })}
          />

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Ciudad')}
              required
              value={locationForm.city}
              onChange={(val) => setLocationForm({ ...locationForm, city: val })}
            />
            <VortexInput
              label={t('Estado')}
              required
              value={locationForm.state}
              onChange={(val) => setLocationForm({ ...locationForm, state: val })}
            />
            <VortexInput
              label={t('Capacidad Cajones')}
              type="number"
              required
              min={1}
              value={locationForm.totalCapacity}
              onChange={(val) => setLocationForm({ ...locationForm, totalCapacity: Number(val) })}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowLocationModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Guardar Patio</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showBayModal}
        onClose={() => setShowBayModal(false)}
        title={t('Configurar Nuevo Andén / Rampa en Patio')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={operations.handleConfigureBay} className="space-y-4">
          <VortexInput
            label="Identificador / Número Andén"
            required
            placeholder="ej. ANDEN-01 o RAMPA-05"
            value={bayForm.bayNumber}
            onChange={(val) => setBayForm({ ...bayForm, bayNumber: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Sección o Zona"
              placeholder="ej. ZONA_NORTE"
              value={bayForm.section}
              onChange={(val) => setBayForm({ ...bayForm, section: val })}
            />
            <VortexSelect
              label="Tipo de Instalación"
              value={bayForm.dockType}
              onChange={(val) => setBayForm({ ...bayForm, dockType: Number(val) })}
              options={[
                { value: 0, label: 'Rampa Hidráulica' },
                { value: 1, label: 'Muelle Alto' },
                { value: 2, label: 'Andén de Descarga' },
                { value: 3, label: 'Cajón Estacionamiento' },
                { value: 4, label: 'Bahía Transfer' },
              ]}
            />
          </div>

          <VortexTextarea
            label="Notas Operativas"
            rows={2}
            value={bayForm.notes || ''}
            onChange={(val) => setBayForm({ ...bayForm, notes: val })}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowBayModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Guardar Andén</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showGateModal}
        onClose={() => setShowGateModal(false)}
        title={gateMovementType === 0 ? "Registro de Entrada a Caseta" : "Registro de Salida de Caseta"}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={operations.handleRegisterGateAccess} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="No. Económico Tracto"
              required
              placeholder="ej. TR-501"
              value={gateForm.unitEconomicNumber}
              onChange={(val) => setGateForm({ ...gateForm, unitEconomicNumber: val })}
              className="font-bold"
            />
            <VortexInput
              label="Placas Tractocamión"
              placeholder="ej. 88-AA-1B"
              value={gateForm.unitPlate || ''}
              onChange={(val) => setGateForm({ ...gateForm, unitPlate: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Remolque 1"
              placeholder="ej. REM-101"
              value={gateForm.trailer1Number || ''}
              onChange={(val) => setGateForm({ ...gateForm, trailer1Number: val })}
            />
            <VortexInput
              label="Remolque 2"
              placeholder="ej. REM-102 (Full)"
              value={gateForm.trailer2Number || ''}
              onChange={(val) => setGateForm({ ...gateForm, trailer2Number: val })}
            />
            <VortexInput
              label="Dolly"
              placeholder="ej. DOL-01"
              value={gateForm.dollyNumber || ''}
              onChange={(val) => setGateForm({ ...gateForm, dollyNumber: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Nombre Operador')}
              required
              placeholder="Nombre completo del conductor"
              value={gateForm.operatorName}
              onChange={(val) => setGateForm({ ...gateForm, operatorName: val })}
            />
            <VortexInput
              label="Vigilante en Caseta"
              required
              value={gateForm.guardName}
              onChange={(val) => setGateForm({ ...gateForm, guardName: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Odómetro (KM)"
              type="number"
              min={0}
              required
              value={gateForm.odometerKm}
              onChange={(val) => setGateForm({ ...gateForm, odometerKm: Number(val) })}
            />
            <VortexInput
              label="Nivel Diésel (%)"
              type="number"
              min={0}
              max={100}
              required
              value={gateForm.fuelLevelPercentage}
              onChange={(val) => setGateForm({ ...gateForm, fuelLevelPercentage: Number(val) })}
            />
            <VortexInput
              label={t('Folio Viaje')}
              placeholder="ej. VIAJE-2026-001"
              value={gateForm.tripFolio || ''}
              onChange={(val) => setGateForm({ ...gateForm, tripFolio: val })}
            />
          </div>

          <VortexTextarea
            label="Inspección de Estado Físico"
            rows={2}
            placeholder={t('Estado de la cabina, carrocería, llantas y notas de caseta...')}
            value={gateForm.physicalConditionNotes || ''}
            onChange={(val) => setGateForm({ ...gateForm, physicalConditionNotes: val })}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowGateModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>
              {gateMovementType === 0 ? "Autorizar Entrada" : "Autorizar Salida"}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showManeuverModal}
        onClose={() => setShowManeuverModal(false)}
        title={t('Asignación de Maniobra Interna en Patio')}
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={operations.handleCreateManeuver} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Unidad Tracto')}
              required
              placeholder="ej. TR-905"
              value={maneuverForm.unitEconomicNumber}
              onChange={(val) => setManeuverForm({ ...maneuverForm, unitEconomicNumber: val })}
              className="font-bold"
            />
            <VortexInput
              label={t('Remolque')}
              placeholder="ej. REM-505"
              value={maneuverForm.trailerNumber || ''}
              onChange={(val) => setManeuverForm({ ...maneuverForm, trailerNumber: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Tipo de Maniobra"
              value={maneuverForm.maneuverType}
              onChange={(val) => setManeuverForm({ ...maneuverForm, maneuverType: val })}
              options={[
                { value: 'ACOMODO', label: 'Acomodo en Cajón' },
                { value: 'DESENGANCHE', label: 'Desenganche de Remolque' },
                { value: 'EN_RAMPA_CARGA', label: 'Alineación en Rampa Carga' },
                { value: 'EN_RAMPA_DESCARGA', label: 'Alineación en Rampa Descarga' },
                { value: 'TRASVASE', label: 'Trasvase Intermodal' },
                { value: 'REUBICACION', label: 'Reubicación de Patio' },
              ]}
            />
            <VortexInput
              label={t('Costo Estimado ($)')}
              type="number"
              min={0}
              value={maneuverForm.costAmount}
              onChange={(val) => setManeuverForm({ ...maneuverForm, costAmount: Number(val) })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Cuadrilla Asignada"
              value={maneuverForm.assignedCrewTeamName || ''}
              onChange={(val) => setManeuverForm({ ...maneuverForm, assignedCrewTeamName: val })}
            />
            <VortexInput
              label="Operador Maniobrista"
              value={maneuverForm.maneuverOperatorName || ''}
              onChange={(val) => setManeuverForm({ ...maneuverForm, maneuverOperatorName: val })}
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowManeuverModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Programar Maniobra</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
