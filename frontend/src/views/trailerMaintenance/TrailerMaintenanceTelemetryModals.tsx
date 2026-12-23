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
  RecordReeferTelemetryRequest,
  CreateEquipmentInspectionRequest,
  InspectionTypeCategory,
} from '../../types/modular-engine';

interface TrailerMaintenanceTelemetryModalsProps {
  showTelemetryModal: boolean;
  showInspectionModal: boolean;
  selectedEquipment: TowingEquipmentDto | null;
  loading: boolean;
  newTelemetryForm: RecordReeferTelemetryRequest;
  newInspectionForm: CreateEquipmentInspectionRequest;
  onCloseTelemetry: () => void;
  onCloseInspection: () => void;
  onChangeTelemetryForm: (form: RecordReeferTelemetryRequest) => void;
  onChangeInspectionForm: (form: CreateEquipmentInspectionRequest) => void;
  onSubmitTelemetry: (e: React.FormEvent) => void;
  onSubmitInspection: (e: React.FormEvent) => void;
}

export const TrailerMaintenanceTelemetryModals: React.FC<TrailerMaintenanceTelemetryModalsProps> = ({
  showTelemetryModal,
  showInspectionModal,
  selectedEquipment,
  loading,
  newTelemetryForm,
  newInspectionForm,
  onCloseTelemetry,
  onCloseInspection,
  onChangeTelemetryForm,
  onChangeInspectionForm,
  onSubmitTelemetry,
  onSubmitInspection,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showTelemetryModal && selectedEquipment && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTelemetry}
          title={<>Telemetría de Frío ({selectedEquipment.equipmentCode})</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitTelemetry} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Temperatura Sensor °C *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newTelemetryForm.currentTemperatureCelsius)}
                  onChange={(val) => onChangeTelemetryForm({ ...newTelemetryForm, currentTemperatureCelsius: Number(val) })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Set-Point °C *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newTelemetryForm.setPointTemperatureCelsius)}
                  onChange={(val) => onChangeTelemetryForm({ ...newTelemetryForm, setPointTemperatureCelsius: Number(val) })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Modo de Operación</label>
                <VortexSelect
                  value={newTelemetryForm.operatingMode}
                  onChange={(val) => onChangeTelemetryForm({ ...newTelemetryForm, operatingMode: val })}
                  options={[
                    { value: 'Cooling', label: 'Cooling (Enfriamiento)' },
                    { value: 'Heating', label: 'Heating (Calefacción)' },
                    { value: 'Defrost', label: 'Defrost (Descongelamiento)' },
                    { value: 'Standby', label: 'Standby (Espera)' },
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Nivel Diésel %</label>
                <VortexInput
                  type="number"
                  value={String(newTelemetryForm.fuelLevelPercent)}
                  onChange={(val) => onChangeTelemetryForm({ ...newTelemetryForm, fuelLevelPercent: Number(val) })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseTelemetry}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="secondary" size="sm" loading={loading} disabled={loading}>
                Emitir Lectura
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showInspectionModal && selectedEquipment && (
        <VortexModal
          isOpen={true}
          onClose={onCloseInspection}
          title={<>Inspección de Seguridad - {selectedEquipment.equipmentCode}</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitInspection} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Tipo de Inspección</label>
                <VortexSelect
                  value={newInspectionForm.inspectionType}
                  onChange={(val) => onChangeInspectionForm({ ...newInspectionForm, inspectionType: val as InspectionTypeCategory })}
                  options={[
                    { value: 'PreTripYardExit', label: 'Pre-Viaje (Salida Patio)' },
                    { value: 'PostTripYardEntry', label: 'Post-Viaje (Retorno Patio)' },
                    { value: 'CtpatSecurity17Point', label: 'Seguridad 17 Puntos Seguridad' },
                    { value: 'AnnualNom035Sct', label: 'Anual Físico-Mecánica NOM-035' },
                  ]}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Profundidad Dibujo (mm) *</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(newInspectionForm.minTreadDepthMeasuredMm)}
                  onChange={(val) => onChangeInspectionForm({ ...newInspectionForm, minTreadDepthMeasuredMm: Number(val) })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Nombre del Inspector *</label>
                <VortexInput
                  required
                  value={newInspectionForm.inspectorName}
                  onChange={(val) => onChangeInspectionForm({ ...newInspectionForm, inspectorName: val })}
                />
              </div>
              <div>
                <label className="text-[var(--vtx-textMuted)] block mb-1">Patio de Inspección</label>
                <VortexInput
                  value={newInspectionForm.yardLocation}
                  onChange={(val) => onChangeInspectionForm({ ...newInspectionForm, yardLocation: val })}
                />
              </div>
            </div>

            <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-2 text-[var(--vtx-textSecondary)]">
              <span className="font-bold text-[var(--vtx-textPrimary)] block">Puntos Críticos de Seguridad</span>
              <div className="grid grid-cols-2 gap-2">
                <VortexCheckbox
                  label="Neumáticos sin cortes"
                  checked={newInspectionForm.tiresConditionOk}
                  onChange={(checked) => onChangeInspectionForm({ ...newInspectionForm, tiresConditionOk: checked })}
                />
                <VortexCheckbox
                  label="Frenos de aire OK"
                  checked={newInspectionForm.brakesConditionOk}
                  onChange={(checked) => onChangeInspectionForm({ ...newInspectionForm, brakesConditionOk: checked })}
                />
                <VortexCheckbox
                  label="Luces reglamentarias OK"
                  checked={newInspectionForm.lightsElectricalOk}
                  onChange={(checked) => onChangeInspectionForm({ ...newInspectionForm, lightsElectricalOk: checked })}
                />
                <VortexCheckbox
                  label="17 Puntos Seguridad Aprobado"
                  checked={newInspectionForm.ctpat17PointSecurityPassed}
                  onChange={(checked) => onChangeInspectionForm({ ...newInspectionForm, ctpat17PointSecurityPassed: checked })}
                />
              </div>
            </div>

            <div>
              <label className="text-[var(--vtx-textMuted)] block mb-1">{t('Observaciones')}</label>
              <VortexInput
                value={newInspectionForm.remarks}
                onChange={(val) => onChangeInspectionForm({ ...newInspectionForm, remarks: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton type="button" variant="secondary" size="sm" onClick={onCloseInspection}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="success" size="sm" loading={loading} disabled={loading}>
                Firmar y Registrar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
