import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  TowingEquipmentDto,
  CreateTowingEquipmentRequest,
  CreateDollyCouplingRequest,
  TowingEquipmentType,
  ReeferBrandType,
} from '../../types/modular-engine';

interface TrailerMaintenanceEquipmentModalsProps {
  showCreateEquipmentModal: boolean;
  showCouplingModal: boolean;
  equipments: TowingEquipmentDto[];
  loading: boolean;
  newEquipmentForm: CreateTowingEquipmentRequest;
  newCouplingForm: CreateDollyCouplingRequest;
  onCloseCreateEquipment: () => void;
  onCloseCoupling: () => void;
  onChangeEquipmentForm: (form: CreateTowingEquipmentRequest) => void;
  onChangeCouplingForm: (form: CreateDollyCouplingRequest) => void;
  onSubmitCreateEquipment: (e: React.FormEvent) => void;
  onSubmitCoupleDolly: (e: React.FormEvent) => void;
}

export const TrailerMaintenanceEquipmentModals: React.FC<TrailerMaintenanceEquipmentModalsProps> = ({
  showCreateEquipmentModal,
  showCouplingModal,
  equipments,
  loading,
  newEquipmentForm,
  newCouplingForm,
  onCloseCreateEquipment,
  onCloseCoupling,
  onChangeEquipmentForm,
  onChangeCouplingForm,
  onSubmitCreateEquipment,
  onSubmitCoupleDolly,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showCreateEquipmentModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateEquipment}
          title={<>Alta de Remolque / Equipo de Arrastre</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={onSubmitCreateEquipment} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">No. Económico *</label>
                <VortexInput
                  required
                  value={newEquipmentForm.equipmentCode}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, equipmentCode: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Tipo de Equipo *</label>
                <VortexSelect
                  value={newEquipmentForm.equipmentType}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, equipmentType: val as TowingEquipmentType })}
                  options={[
                    { value: 'DryVan53', label: "Caja Seca 53'" },
                    { value: 'ReeferVan53', label: "Caja Refrigerada 53'" },
                    { value: 'Flatbed', label: 'Plataforma' },
                    { value: 'DollyTandemAxle', label: 'Dolly Tándem (2 Ejes)' },
                    { value: 'DollySingleAxle', label: 'Dolly 1 Eje' },
                    { value: 'Tanker', label: 'Tanque' },
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">{vt('Marca *')}</label>
                <VortexInput
                  required
                  value={newEquipmentForm.brand}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, brand: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Año Modelo *</label>
                <VortexInput
                  required
                  value={newEquipmentForm.modelYear}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, modelYear: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Placas Federales *</label>
                <VortexInput
                  required
                  value={newEquipmentForm.licensePlate}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, licensePlate: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Número de Serie (VIN) *</label>
                <VortexInput
                  required
                  value={newEquipmentForm.serialNumber}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, serialNumber: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Ejes / Llantas</label>
                <VortexInput
                  type="number"
                  value={String(newEquipmentForm.axleCount)}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, axleCount: Number(val) })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Patio Ubicación</label>
                <VortexInput
                  value={newEquipmentForm.currentLocationYard}
                  onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, currentLocationYard: val })}
                />
              </div>
            </div>

            <div className="pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexCheckbox
                label="¿Cuenta con Unidad de Refrigeración (Termógrafo)?"
                checked={newEquipmentForm.hasReeferUnit}
                onChange={(checked) => onChangeEquipmentForm({ ...newEquipmentForm, hasReeferUnit: checked })}
              />
            </div>

            {newEquipmentForm.hasReeferUnit && (
              <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl grid grid-cols-2 gap-3">
                <div>
                  <label className="text-[var(--vtx-textMuted)] block mb-1">Marca Termógrafo</label>
                  <VortexSelect
                    value={newEquipmentForm.reeferBrand}
                    onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, reeferBrand: val as ReeferBrandType })}
                    options={[
                      { value: 'Carrier', label: 'Carrier Transicold' },
                      { value: 'ThermoKing', label: 'Thermo King' },
                    ]}
                  />
                </div>
                <div>
                  <label className="text-[var(--vtx-textMuted)] block mb-1">Modelo Termógrafo</label>
                  <VortexInput
                    value={newEquipmentForm.reeferModel}
                    onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, reeferModel: val })}
                    placeholder="Vector 8500 / Precedent S-600"
                  />
                </div>
                <div>
                  <label className="text-[var(--vtx-textMuted)] block mb-1">Horas Motor Iniciales</label>
                  <VortexInput
                    type="number"
                    value={String(newEquipmentForm.reeferEngineHours)}
                    onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, reeferEngineHours: Number(val) })}
                  />
                </div>
                <div>
                  <label className="text-[var(--vtx-textMuted)] block mb-1">Set-Point °C Objetivo</label>
                  <VortexInput
                    type="number"
                    step="0.1"
                    value={String(newEquipmentForm.targetSetPointTemperatureCelsius)}
                    onChange={(val) => onChangeEquipmentForm({ ...newEquipmentForm, targetSetPointTemperatureCelsius: Number(val) })}
                  />
                </div>
              </div>
            )}

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseCreateEquipment}>
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" size="sm" loading={loading} disabled={loading}>
                {loading ? 'Guardando...' : 'Registrar Equipo'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCouplingModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCoupling}
          title={<>Acoplamiento de Dolly (Configuración Full)</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitCoupleDolly} className="space-y-4 text-xs">
            <div className="space-y-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Dolly a Acoplar *</label>
                <VortexSelect
                  value={String(newCouplingForm.dollyId)}
                  onChange={(val) => onChangeCouplingForm({ ...newCouplingForm, dollyId: Number(val) })}
                  options={[
                    { value: '0', label: '-- Seleccione Dolly --' },
                    ...equipments
                      .filter((e) => e.equipmentType.includes('Dolly'))
                      .map((d) => ({
                        value: String(d.id),
                        label: `${d.equipmentCode} - ${d.brand} (${d.currentLocationYard})`,
                      })),
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Remolque Delantero (Lead 1) *</label>
                <VortexSelect
                  value={String(newCouplingForm.leadTrailerId)}
                  onChange={(val) => onChangeCouplingForm({ ...newCouplingForm, leadTrailerId: Number(val) })}
                  options={[
                    { value: '0', label: '-- Seleccione Remolque Delantero --' },
                    ...equipments
                      .filter((e) => !e.equipmentType.includes('Dolly'))
                      .map((t) => ({
                        value: String(t.id),
                        label: `${t.equipmentCode} (${t.equipmentType})`,
                      })),
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Remolque Trasero (Trailing 2) *</label>
                <VortexSelect
                  value={String(newCouplingForm.trailingTrailerId)}
                  onChange={(val) => onChangeCouplingForm({ ...newCouplingForm, trailingTrailerId: Number(val) })}
                  options={[
                    { value: '0', label: '-- Seleccione Remolque Trasero --' },
                    ...equipments
                      .filter((e) => !e.equipmentType.includes('Dolly'))
                      .map((t) => ({
                        value: String(t.id),
                        label: `${t.equipmentCode} (${t.equipmentType})`,
                      })),
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Patio de Acoplamiento</label>
                <VortexInput
                  value={newCouplingForm.yardLocation}
                  onChange={(val) => onChangeCouplingForm({ ...newCouplingForm, yardLocation: val })}
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-2 text-[var(--vtx-textSecondary)]">
              <span className="font-bold text-[var(--vtx-textPrimary)] block">Checklist de Acople NOM-035-SCT</span>
              <VortexCheckbox
                label="Candado y perno de quinta rueda verificado"
                checked={newCouplingForm.fifthWheelPinLockVerified}
                onChange={(checked) => onChangeCouplingForm({ ...newCouplingForm, fifthWheelPinLockVerified: checked })}
              />
              <VortexCheckbox
                label="Cadenas de seguridad cruzadas y ancladas"
                checked={newCouplingForm.safetyChainsInspectionPassed}
                onChange={(checked) => onChangeCouplingForm({ ...newCouplingForm, safetyChainsInspectionPassed: checked })}
              />
              <VortexCheckbox
                label="Líneas de aire conectadas sin fugas (servicio y emergencia)"
                checked={newCouplingForm.airBrakeHoseInspectionPassed}
                onChange={(checked) => onChangeCouplingForm({ ...newCouplingForm, airBrakeHoseInspectionPassed: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseCoupling}>
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading || newCouplingForm.dollyId === 0 || newCouplingForm.leadTrailerId === 0}
              >
                Acoplar Full
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
