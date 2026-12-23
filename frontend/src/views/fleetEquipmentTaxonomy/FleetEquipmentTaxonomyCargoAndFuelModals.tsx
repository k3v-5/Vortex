import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { FleetEquipmentTaxonomyState } from './useFleetEquipmentTaxonomyState';
import { FleetEquipmentTaxonomyOperations } from './useFleetEquipmentTaxonomyOperations';

export interface FleetEquipmentTaxonomyCargoAndFuelModalsProps {
  state: FleetEquipmentTaxonomyState;
  operations: FleetEquipmentTaxonomyOperations;
}

export const FleetEquipmentTaxonomyCargoAndFuelModals: React.FC<
  FleetEquipmentTaxonomyCargoAndFuelModalsProps
> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.showCargoModal}
        onClose={() => state.setShowCargoModal(false)}
        title="Registrar Clasificación de Tipo de Carga"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleCreateCargoType} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Carga"
              required
              value={state.cargoForm.code}
              onChange={(val) => state.setCargoForm({ ...state.cargoForm, code: val.toUpperCase() })}
              placeholder="ej. CARGA-SECA, HAZMAT"
            />
            <VortexInput
              label="Clave SAT ProdServ"
              required
              value={state.cargoForm.satClaveProdServDefault}
              onChange={(val) => state.setCargoForm({ ...state.cargoForm, satClaveProdServDefault: val })}
              placeholder="78101802"
            />
          </div>
          <VortexInput
            label="Nombre / Tipo de Carga"
            required
            value={state.cargoForm.name}
            onChange={(val) => state.setCargoForm({ ...state.cargoForm, name: val })}
            placeholder={t('Descripción de la mercancía transportada')}
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Factor Riesgo Seguro"
              type="number"
              step="0.05"
              required
              value={state.cargoForm.insuranceRiskFactor}
              onChange={(val) =>
                state.setCargoForm({
                  ...state.cargoForm,
                  insuranceRiskFactor: parseFloat(val) || 0,
                })
              }
            />
            <div className="flex flex-col justify-center gap-2 pt-2">
              <VortexCheckbox
                checked={state.cargoForm.requiresHazmatEndorsement}
                onChange={(chk) =>
                  state.setCargoForm({ ...state.cargoForm, requiresHazmatEndorsement: chk })
                }
                label="Material Peligroso (HAZMAT)"
              />
              <VortexCheckbox
                checked={state.cargoForm.requiresTemperatureControl}
                onChange={(chk) =>
                  state.setCargoForm({ ...state.cargoForm, requiresTemperatureControl: chk })
                }
                label="Temperatura Controlada"
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowCargoModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Tipo de Carga
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.showFuelModal}
        onClose={() => state.setShowFuelModal(false)}
        title="Registrar Meta de Rendimiento por Año/Modelo"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={operations.handleCreateFuelTarget} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Modelo Vehicular"
              value={state.fuelForm.vehicleModelId}
              onChange={(val) => state.setFuelForm({ ...state.fuelForm, vehicleModelId: parseInt(val) })}
              options={state.models.map((mod) => ({
                value: mod.id,
                label: `${mod.commercialName} (${mod.modelCode})`,
              }))}
            />
            <VortexInput
              label="Año Modelo"
              type="number"
              required
              value={state.fuelForm.modelYear}
              onChange={(val) => state.setFuelForm({ ...state.fuelForm, modelYear: parseInt(val) || 0 })}
            />
          </div>
          <VortexInput
            label="Familia / Especificación Motor"
            required
            value={state.fuelForm.engineFamily}
            onChange={(val) => state.setFuelForm({ ...state.fuelForm, engineFamily: val })}
            placeholder="ej. PACCAR MX-13 455HP Euro VI"
          />
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Meta Cargado (km/L)"
              type="number"
              step="0.01"
              required
              value={state.fuelForm.loadedKmLiterTarget}
              onChange={(val) =>
                state.setFuelForm({ ...state.fuelForm, loadedKmLiterTarget: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              label="Meta Vacío (km/L)"
              type="number"
              step="0.01"
              required
              value={state.fuelForm.emptyKmLiterTarget}
              onChange={(val) =>
                state.setFuelForm({ ...state.fuelForm, emptyKmLiterTarget: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              label="Línea Base Combinada"
              type="number"
              step="0.01"
              required
              value={state.fuelForm.combinedBaselineKmLiter}
              onChange={(val) =>
                state.setFuelForm({ ...state.fuelForm, combinedBaselineKmLiter: parseFloat(val) || 0 })
              }
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Tarifa Cobro/Km (MXN)"
              type="number"
              step="0.10"
              required
              value={state.fuelForm.tariffPerKmChargeMxn}
              onChange={(val) =>
                state.setFuelForm({ ...state.fuelForm, tariffPerKmChargeMxn: parseFloat(val) || 0 })
              }
            />
            <VortexInput
              label="Umbral Bono Ahorro (km/L)"
              type="number"
              step="0.01"
              required
              value={state.fuelForm.fuelBonusThresholdKmLiter}
              onChange={(val) =>
                state.setFuelForm({
                  ...state.fuelForm,
                  fuelBonusThresholdKmLiter: parseFloat(val) || 0,
                })
              }
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowFuelModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Meta
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
