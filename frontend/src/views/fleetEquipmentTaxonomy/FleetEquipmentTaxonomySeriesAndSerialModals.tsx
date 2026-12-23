import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { FleetEquipmentTaxonomyState } from './useFleetEquipmentTaxonomyState';
import { FleetEquipmentTaxonomyOperations } from './useFleetEquipmentTaxonomyOperations';

export interface FleetEquipmentTaxonomySeriesAndSerialModalsProps {
  state: FleetEquipmentTaxonomyState;
  operations: FleetEquipmentTaxonomyOperations;
}

export const FleetEquipmentTaxonomySeriesAndSerialModals: React.FC<
  FleetEquipmentTaxonomySeriesAndSerialModalsProps
> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={state.showSModal}
        onClose={() => state.setShowSModal(false)}
        title="Registrar Serie de Producción"
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={operations.handleCreateSeries} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Modelo Vehicular"
              value={state.sForm.vehicleModelId}
              onChange={(val) => state.setSForm({ ...state.sForm, vehicleModelId: parseInt(val) })}
              options={state.models.map((mod) => ({
                value: mod.id,
                label: `${mod.commercialName} (${mod.modelCode})`,
              }))}
            />
            <VortexInput
              label="Año Producción"
              type="number"
              required
              value={state.sForm.productionYear}
              onChange={(val) => state.setSForm({ ...state.sForm, productionYear: parseInt(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Serie"
              required
              value={state.sForm.seriesCode}
              onChange={(val) => state.setSForm({ ...state.sForm, seriesCode: val.toUpperCase() })}
              placeholder="SER-KW-2025-A"
            />
            <VortexInput
              label="Prefijo Chasis (WMI)"
              required
              value={state.sForm.chassisPrefix}
              onChange={(val) => state.setSForm({ ...state.sForm, chassisPrefix: val.toUpperCase() })}
              placeholder="ej. 3AK, 1FU, 4V4"
            />
          </div>
          <VortexInput
            label="Configuración Tren Motriz"
            required
            value={state.sForm.powertrainConfiguration}
            onChange={(val) => state.setSForm({ ...state.sForm, powertrainConfiguration: val })}
            placeholder={t('Motor + Transmisión + Ejes y Relación Diferencial')}
          />
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Precio Lista (MXN)"
              type="number"
              required
              value={state.sForm.listPriceMxn}
              onChange={(val) => state.setSForm({ ...state.sForm, listPriceMxn: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Garantía Base (Meses)"
              type="number"
              required
              value={state.sForm.baseWarrantyMonths}
              onChange={(val) => state.setSForm({ ...state.sForm, baseWarrantyMonths: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Garantía Base (Km)"
              type="number"
              required
              value={state.sForm.baseWarrantyKm}
              onChange={(val) => state.setSForm({ ...state.sForm, baseWarrantyKm: parseInt(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowSModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Serie
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={state.showSnModal}
        onClose={() => state.setShowSnModal(false)}
        title="Registrar Trazabilidad de Número de Serie"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleRegisterSerialNumber} className="space-y-4">
          <VortexSelect
            label="Serie de Chasis"
            value={state.snForm.seriesId}
            onChange={(val) => state.setSnForm({ ...state.snForm, seriesId: parseInt(val) })}
            options={state.series.map((s) => ({
              value: s.id,
              label: `${s.seriesCode} - ${s.modelCommercialName} (${s.productionYear})`,
            }))}
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Número de Serie')}
              required
              value={state.snForm.serialNumber}
              onChange={(val) => state.setSnForm({ ...state.snForm, serialNumber: val.toUpperCase() })}
              placeholder="Número troquelado o código único"
            />
            <VortexSelect
              label="Tipo Componente"
              value={state.snForm.componentType}
              onChange={(val) => state.setSnForm({ ...state.snForm, componentType: val })}
              options={[
                { value: 'CHASIS', label: 'Chasis Vehicular' },
                { value: 'MOTOR', label: 'Motor Diésel' },
                { value: 'TRANSMISION', label: 'Transmisión' },
                { value: 'DIFERENCIAL', label: 'Diferencial / Eje Tracción' },
                { value: 'TURBOCARGADOR', label: 'Turbocargador' },
                { value: 'ECM', label: 'Módulo Electrónico (ECM)' },
              ]}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Unidad Asignada (Económico)"
              value={state.snForm.currentVehicleUnitNumber || ''}
              onChange={(val) => state.setSnForm({ ...state.snForm, currentVehicleUnitNumber: val.toUpperCase() })}
              placeholder="ej. T-101 (opcional si está en stock)"
            />
            <VortexInput
              label="VIN Unidad"
              value={state.snForm.currentVehicleVin || ''}
              onChange={(val) => state.setSnForm({ ...state.snForm, currentVehicleVin: val.toUpperCase() })}
              placeholder={t('17 dígitos ISO 3779')}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" size="sm" onClick={() => state.setShowSnModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Registrar Serie
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
