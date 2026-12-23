import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  BulkFuelStorageTankDto,
  FuelDispensaryPumpDto,
  CreateFuelDispensaryPumpRequest,
  CalibrateDispensaryPumpRequest,
  CreateYardFuelDispensationRequest,
} from '../../types/modular-engine';

interface BulkFuelStoragePumpAndDispensationModalsProps {
  loading: boolean;
  tanks: BulkFuelStorageTankDto[];
  pumps: FuelDispensaryPumpDto[];
  showCalibratePumpModal: boolean;
  setShowCalibratePumpModal: (open: boolean) => void;
  selectedPump: FuelDispensaryPumpDto | null;
  calibrationForm: CalibrateDispensaryPumpRequest;
  setCalibrationForm: React.Dispatch<React.SetStateAction<CalibrateDispensaryPumpRequest>>;
  handleCalibratePump: (e?: React.FormEvent) => Promise<void>;
  showCreatePumpModal: boolean;
  setShowCreatePumpModal: (open: boolean) => void;
  pumpForm: CreateFuelDispensaryPumpRequest;
  setPumpForm: React.Dispatch<React.SetStateAction<CreateFuelDispensaryPumpRequest>>;
  handleCreatePump: (e?: React.FormEvent) => Promise<void>;
  showCreateDispensationModal: boolean;
  setShowCreateDispensationModal: (open: boolean) => void;
  dispensationForm: CreateYardFuelDispensationRequest;
  setDispensationForm: React.Dispatch<React.SetStateAction<CreateYardFuelDispensationRequest>>;
  handleCreateDispensation: (e?: React.FormEvent) => Promise<void>;
}

export const BulkFuelStoragePumpAndDispensationModals: React.FC<BulkFuelStoragePumpAndDispensationModalsProps> = ({
  loading,
  tanks,
  pumps,
  showCalibratePumpModal,
  setShowCalibratePumpModal,
  selectedPump,
  calibrationForm,
  setCalibrationForm,
  handleCalibratePump,
  showCreatePumpModal,
  setShowCreatePumpModal,
  pumpForm,
  setPumpForm,
  handleCreatePump,
  showCreateDispensationModal,
  setShowCreateDispensationModal,
  dispensationForm,
  setDispensationForm,
  handleCreateDispensation,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showCalibratePumpModal && selectedPump && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCalibratePumpModal(false)}
          title={vt('Calibración NOM-005 UVA')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCalibratePumpModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                size="sm"
                onClick={() => handleCalibratePump()}
                loading={loading}
              >
                Certificar & Colocar Precinto
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Dispensario: <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedPump.dispensaryCode}</span>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={vt('Totalizador Mecánico')}
                type="number"
                value={String(calibrationForm.mechanicalTotalizerReading ?? '')}
                onChange={(val) => setCalibrationForm({ ...calibrationForm, mechanicalTotalizerReading: Number(val) })}
                required
              />
              <VortexInput
                label={vt('Totalizador Electrónico')}
                type="number"
                value={String(calibrationForm.electronicTotalizerReading ?? '')}
                onChange={(val) => setCalibrationForm({ ...calibrationForm, electronicTotalizerReading: Number(val) })}
                required
              />
            </div>
            <div>
              <VortexInput
                label="Error Medido en Matraz 20L (%)"
                type="number"
                value={String(calibrationForm.proverMeasuredErrorPercentage ?? '')}
                onChange={(val) => setCalibrationForm({ ...calibrationForm, proverMeasuredErrorPercentage: Number(val) })}
                required
              />
              <span className="text-[10px] text-[color:var(--vtx-textMuted)]">{vt('Tolerancia NOM-005: máx ±0.20%')}</span>
            </div>
            <VortexInput
              label="Folio Dictamen de Calibración UVA"
              value={calibrationForm.calibrationCertificateFolio}
              onChange={(val) => setCalibrationForm({ ...calibrationForm, calibrationCertificateFolio: val })}
              required
            />
            <VortexInput
              label="Nuevo Precinto de Plomo Folio"
              value={calibrationForm.newLeadSealFolio}
              onChange={(val) => setCalibrationForm({ ...calibrationForm, newLeadSealFolio: val })}
              required
            />
            <VortexInput
              label="Técnico Verificador / Acreditado"
              value={calibrationForm.verifierTechnicianName}
              onChange={(val) => setCalibrationForm({ ...calibrationForm, verifierTechnicianName: val })}
              required
            />
          </div>
        </VortexModal>
      )}

      {showCreatePumpModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePumpModal(false)}
          title="Nuevo Dispensario / Bomba"
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreatePumpModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleCreatePump()}
                loading={loading}
              >
                Guardar Dispensario
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <VortexSelect
              label="Tanque Asociado"
              value={String(pumpForm.storageTankId)}
              onChange={(val) => setPumpForm({ ...pumpForm, storageTankId: Number(val) })}
              options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} - ${t.tankName}` }))}
              required
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Dispensario"
                value={pumpForm.dispensaryCode}
                onChange={(val) => setPumpForm({ ...pumpForm, dispensaryCode: val })}
                required
              />
              <VortexInput
                label="Caudal (L/min)"
                type="number"
                value={String(pumpForm.flowRateLitersPerMinute ?? '')}
                onChange={(val) => setPumpForm({ ...pumpForm, flowRateLitersPerMinute: Number(val) })}
              />
            </div>
            <VortexInput
              label="Nombre / Bahía"
              value={pumpForm.dispensaryName}
              onChange={(val) => setPumpForm({ ...pumpForm, dispensaryName: val })}
              required
            />
            <VortexInput
              label="Marca / Modelo"
              value={pumpForm.brandModel}
              onChange={(val) => setPumpForm({ ...pumpForm, brandModel: val })}
            />
          </div>
        </VortexModal>
      )}

      {showCreateDispensationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateDispensationModal(false)}
          title={vt('Despacho de Autoconsumo a Unidad')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateDispensationModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleCreateDispensation()}
                loading={loading}
              >
                
                {vt('Despachar Combustible')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tanque Patio"
                value={String(dispensationForm.storageTankId)}
                onChange={(val) => setDispensationForm({ ...dispensationForm, storageTankId: Number(val) })}
                options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} (${t.currentVolumeLiters.toLocaleString()} L)` }))}
                required
              />
              <VortexSelect
                label="Dispensario / Bomba"
                value={String(dispensationForm.dispensaryPumpId)}
                onChange={(val) => setDispensationForm({ ...dispensationForm, dispensaryPumpId: Number(val) })}
                options={pumps.map((p) => ({ value: String(p.id), label: p.dispensaryCode }))}
                required
              />
            </div>
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="No. Económico Tracto"
                value={dispensationForm.tractorCode}
                onChange={(val) => setDispensationForm({ ...dispensationForm, tractorCode: val })}
                required
              />
              <VortexInput
                label="Placas Tracto"
                value={dispensationForm.tractorLicensePlate}
                onChange={(val) => setDispensationForm({ ...dispensationForm, tractorLicensePlate: val })}
              />
              <VortexInput
                label="Litros a Despachar"
                type="number"
                value={String(dispensationForm.litersToDispense ?? '')}
                onChange={(val) => setDispensationForm({ ...dispensationForm, litersToDispense: Number(val) })}
                required
              />
            </div>
            <VortexInput
              label={vt('Nombre del Operador')}
              value={dispensationForm.operatorName}
              onChange={(val) => setDispensationForm({ ...dispensationForm, operatorName: val })}
              required
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={vt('Odómetro Actual (km)')}
                type="number"
                value={String(dispensationForm.odometerKm ?? '')}
                onChange={(val) => setDispensationForm({ ...dispensationForm, odometerKm: Number(val) })}
                required
              />
              <VortexInput
                label="Horómetro Motor"
                type="number"
                value={String(dispensationForm.engineHours ?? '')}
                onChange={(val) => setDispensationForm({ ...dispensationForm, engineHours: Number(val) })}
              />
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
