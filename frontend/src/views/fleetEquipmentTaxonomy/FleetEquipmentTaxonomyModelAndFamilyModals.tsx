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

export interface FleetEquipmentTaxonomyModelAndFamilyModalsProps {
  state: FleetEquipmentTaxonomyState;
  operations: FleetEquipmentTaxonomyOperations;
}

export const FleetEquipmentTaxonomyModelAndFamilyModals: React.FC<
  FleetEquipmentTaxonomyModelAndFamilyModalsProps
> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.showModModal}
        onClose={() => state.setShowModModal(false)}
        title="Registrar Modelo Vehicular / Remolque"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={operations.handleCreateVehicleModel} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label={t('Marca')}
              value={state.modForm.brandId}
              onChange={(val) => state.setModForm({ ...state.modForm, brandId: parseInt(val) })}
              options={state.brands.map((b) => ({
                value: b.id,
                label: `${b.name} (${b.code})`,
              }))}
            />
            <VortexSelect
              label={t('Categoría')}
              value={state.modForm.vehicleCategory}
              onChange={(val) => state.setModForm({ ...state.modForm, vehicleCategory: val })}
              options={[
                { value: 'TRACTOCAMION', label: 'Tractocamión' },
                { value: 'REMOLQUE_CAJA_SECA', label: 'Semirremolque Caja Seca' },
                { value: 'REMOLQUE_REFRIGERADO', label: 'Semirremolque Refrigerado' },
                { value: 'PLATAFORMA', label: 'Plataforma' },
                { value: 'DOLLY', label: 'Dolly Convertidor' },
                { value: 'TORTON', label: 'TORTON / Rígido 3 Ejes' },
              ]}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Modelo"
              required
              value={state.modForm.modelCode}
              onChange={(val) => state.setModForm({ ...state.modForm, modelCode: val.toUpperCase() })}
              placeholder="ej. T680-NEXTGEN, CASCADIA-126"
            />
            <VortexInput
              label={t('Nombre Comercial')}
              required
              value={state.modForm.commercialName}
              onChange={(val) => state.setModForm({ ...state.modForm, commercialName: val })}
              placeholder="ej. Kenworth T680 NextGen Sleeper 76"
            />
          </div>
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Motor Estándar"
              required
              value={state.modForm.defaultEngine}
              onChange={(val) => state.setModForm({ ...state.modForm, defaultEngine: val })}
              placeholder="PACCAR MX-13 / Detroit DD15"
            />
            <VortexInput
              label="Configuración Ejes"
              required
              value={state.modForm.axleConfiguration}
              onChange={(val) => state.setModForm({ ...state.modForm, axleConfiguration: val.toUpperCase() })}
              placeholder={t('6X4, 4X2, 2 Ejes')}
            />
            <VortexInput
              label="PBV Diseño (kg)"
              type="number"
              required
              value={state.modForm.grossVehicleWeightRatingKg}
              onChange={(val) => state.setModForm({ ...state.modForm, grossVehicleWeightRatingKg: parseFloat(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Vida Útil Estimada (km)"
              type="number"
              required
              value={state.modForm.expectedLifespanKm}
              onChange={(val) => state.setModForm({ ...state.modForm, expectedLifespanKm: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Intervalo Mtto Preventivo (km)"
              type="number"
              required
              value={state.modForm.defaultPreventiveMaintenanceKm}
              onChange={(val) => state.setModForm({ ...state.modForm, defaultPreventiveMaintenanceKm: parseInt(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowModModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Modelo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.showFModal}
        onClose={() => state.setShowFModal(false)}
        title="Registrar Familia de Refacciones / Insumos"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleCreateProductFamily} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Familia"
              required
              value={state.fForm.code}
              onChange={(val) => state.setFForm({ ...state.fForm, code: val.toUpperCase() })}
              placeholder="FAM-MOTOR, FAM-FRENOS"
            />
            <VortexSelect
              label="Grupo Clasificación"
              value={state.fForm.classificationGroup}
              onChange={(val) => state.setFForm({ ...state.fForm, classificationGroup: val })}
              options={[
                { value: 'MOTOR', label: 'Motor & Tren Motriz' },
                { value: 'FRENOS', label: 'Frenos & Sistema Neumático' },
                { value: 'SUSPENSION', label: 'Suspensión & Ejes' },
                { value: 'LLANTAS', label: 'Llantas & Ruedas' },
                { value: 'ELECTRICO', label: 'Sistema Eléctrico' },
                { value: 'LUBRICANTES_QUIMICOS', label: 'Lubricantes & Químicos' },
                { value: 'CARROCERIA', label: 'Carrocería & Cabina' },
              ]}
            />
          </div>
          <VortexInput
            label={t('Nombre Descriptivo')}
            required
            value={state.fForm.name}
            onChange={(val) => state.setFForm({ ...state.fForm, name: val })}
            placeholder={t('Descripción técnica del grupo de refacciones')}
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Cuenta Contable')}
              required
              value={state.fForm.accountingAccountCode}
              onChange={(val) => state.setFForm({ ...state.fForm, accountingAccountCode: val })}
              placeholder="5.1.03.01"
            />
            <VortexInput
              label="Centro de Costos"
              required
              value={state.fForm.defaultCostCenter}
              onChange={(val) => state.setFForm({ ...state.fForm, defaultCostCenter: val.toUpperCase() })}
              placeholder="CC-TALLER-MEC"
            />
          </div>
          <div className="pt-2">
            <VortexCheckbox
              checked={state.fForm.requiresBatchOrSerialNumber}
              onChange={(chk) => state.setFForm({ ...state.fForm, requiresBatchOrSerialNumber: chk })}
              label="Exigir trazabilidad obligatoria por lote o número de serie"
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowFModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Familia
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
