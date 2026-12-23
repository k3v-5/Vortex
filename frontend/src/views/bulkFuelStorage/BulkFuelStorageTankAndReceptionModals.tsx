import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  BulkFuelStorageTankDto,
  CreateBulkFuelStorageTankRequest,
  CreateBulkFuelReceptionRequest,
} from '../../types/modular-engine';

interface BulkFuelStorageTankAndReceptionModalsProps {
  loading: boolean;
  tanks: BulkFuelStorageTankDto[];
  showCreateTankModal: boolean;
  setShowCreateTankModal: (open: boolean) => void;
  tankForm: CreateBulkFuelStorageTankRequest;
  setTankForm: React.Dispatch<React.SetStateAction<CreateBulkFuelStorageTankRequest>>;
  handleCreateTank: (e?: React.FormEvent) => Promise<void>;
  showSyncProbeModal: boolean;
  setShowSyncProbeModal: (open: boolean) => void;
  selectedTank: BulkFuelStorageTankDto | null;
  probeForm: { probeVolumeLiters: number; waterLevelMm: number; temperatureCelsius: number };
  setProbeForm: React.Dispatch<React.SetStateAction<{ probeVolumeLiters: number; waterLevelMm: number; temperatureCelsius: number }>>;
  handleSyncProbe: (e?: React.FormEvent) => Promise<void>;
  showCreateReceptionModal: boolean;
  setShowCreateReceptionModal: (open: boolean) => void;
  receptionForm: CreateBulkFuelReceptionRequest;
  setReceptionForm: React.Dispatch<React.SetStateAction<CreateBulkFuelReceptionRequest>>;
  handleCreateReception: (e?: React.FormEvent) => Promise<void>;
}

export const BulkFuelStorageTankAndReceptionModals: React.FC<BulkFuelStorageTankAndReceptionModalsProps> = ({
  loading,
  tanks,
  showCreateTankModal,
  setShowCreateTankModal,
  tankForm,
  setTankForm,
  handleCreateTank,
  showSyncProbeModal,
  setShowSyncProbeModal,
  selectedTank,
  probeForm,
  setProbeForm,
  handleSyncProbe,
  showCreateReceptionModal,
  setShowCreateReceptionModal,
  receptionForm,
  setReceptionForm,
  handleCreateReception,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showCreateTankModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTankModal(false)}
          title="Registrar Tanque de Patio"
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateTankModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleCreateTank()}
                loading={loading}
              >
                Guardar Tanque
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Tanque"
                value={tankForm.tankCode}
                onChange={(val) => setTankForm({ ...tankForm, tankCode: val })}
                required
              />
              <VortexSelect
                label="Tipo Combustible"
                value={tankForm.fuelType}
                onChange={(val) => setTankForm({ ...tankForm, fuelType: val })}
                options={[
                  { value: 'Diesel UBA', label: 'Diésel UBA (Ultra Bajo Azufre)' },
                  { value: 'Diesel Regular', label: 'Diésel Regular' },
                  { value: 'Gasolina Regular', label: 'Gasolina Regular 87' },
                ]}
              />
            </div>
            <VortexInput
              label={vt('Nombre Descriptivo')}
              value={tankForm.tankName}
              onChange={(val) => setTankForm({ ...tankForm, tankName: val })}
              required
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={vt('Ubicación / Patio')}
                value={tankForm.yardLocation}
                onChange={(val) => setTankForm({ ...tankForm, yardLocation: val })}
                required
              />
              <VortexInput
                label="Capacidad Nominal (L)"
                type="number"
                value={String(tankForm.nominalCapacityLiters ?? '')}
                onChange={(val) => setTankForm({ ...tankForm, nominalCapacityLiters: Number(val) })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Volumen Inicial (L)"
                type="number"
                value={String(tankForm.currentVolumeLiters ?? '')}
                onChange={(val) => setTankForm({ ...tankForm, currentVolumeLiters: Number(val) })}
              />
              <VortexInput
                label="Umbral Nivel Crítico (L)"
                type="number"
                value={String(tankForm.criticalLowLevelThresholdLiters ?? '')}
                onChange={(val) => setTankForm({ ...tankForm, criticalLowLevelThresholdLiters: Number(val) })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Modelo Sonda Veeder-Root"
                value={tankForm.telemetryProbeModel}
                onChange={(val) => setTankForm({ ...tankForm, telemetryProbeModel: val })}
              />
              <VortexInput
                label="Folio Certificado Aforo"
                value={tankForm.aforoCertificateFolio}
                onChange={(val) => setTankForm({ ...tankForm, aforoCertificateFolio: val })}
              />
            </div>
          </div>
        </VortexModal>
      )}

      {showSyncProbeModal && selectedTank && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSyncProbeModal(false)}
          title="Sincronizar Lectura Sonda TLS"
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowSyncProbeModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleSyncProbe()}
                loading={loading}
              >
                Sincronizar Lectura
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="text-xs text-[color:var(--vtx-textMuted)]">
              Tanque: <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedTank.tankCode} ({selectedTank.tankName})</span>
            </div>
            <VortexInput
              label="Volumen Bruto Detectado por Sonda (L)"
              type="number"
              value={String(probeForm.probeVolumeLiters ?? '')}
              onChange={(val) => setProbeForm({ ...probeForm, probeVolumeLiters: Number(val) })}
              required
            />
            <div className="grid grid-cols-2 gap-3">
              <div>
                <VortexInput
                  label="Agua de Fondo (mm)"
                  type="number"
                  value={String(probeForm.waterLevelMm ?? '')}
                  onChange={(val) => setProbeForm({ ...probeForm, waterLevelMm: Number(val) })}
                  required
                />
              </div>
              <div>
                <VortexInput
                  label="Temperatura (°C)"
                  type="number"
                  value={String(probeForm.temperatureCelsius ?? '')}
                  onChange={(val) => setProbeForm({ ...probeForm, temperatureCelsius: Number(val) })}
                  required
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}

      {showCreateReceptionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateReceptionModal(false)}
          title={vt('Recepción y Descarga de Pipa en Patio')}
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateReceptionModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleCreateReception()}
                loading={loading}
              >
                Confirmar Descarga & Sellar
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tanque Destino"
                value={String(receptionForm.storageTankId)}
                onChange={(val) => setReceptionForm({ ...receptionForm, storageTankId: Number(val) })}
                options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} - ${t.tankName}` }))}
                required
              />
              <VortexInput
                label={vt('Proveedor')}
                value={receptionForm.vendorName}
                onChange={(val) => setReceptionForm({ ...receptionForm, vendorName: val })}
                required
              />
            </div>
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={vt('RFC Proveedor')}
                value={receptionForm.vendorRfc}
                onChange={(val) => setReceptionForm({ ...receptionForm, vendorRfc: val })}
              />
              <VortexInput
                label="Folio Remisión"
                value={receptionForm.remisionFolio}
                onChange={(val) => setReceptionForm({ ...receptionForm, remisionFolio: val })}
              />
              <VortexInput
                label="Litros Facturados Remisión"
                type="number"
                value={String(receptionForm.invoicedLiters ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, invoicedLiters: Number(val) })}
                required
              />
            </div>
            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Placas Tracto Pipa"
                value={receptionForm.carrierTruckPlates}
                onChange={(val) => setReceptionForm({ ...receptionForm, carrierTruckPlates: val })}
              />
              <VortexInput
                label="No. Económico Pipa"
                value={receptionForm.pipaEconomicNumber}
                onChange={(val) => setReceptionForm({ ...receptionForm, pipaEconomicNumber: val })}
              />
              <VortexInput
                label="Nombre Chofer Pipa"
                value={receptionForm.pipaDriverName}
                onChange={(val) => setReceptionForm({ ...receptionForm, pipaDriverName: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3 bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
              <VortexInput
                label="Peso Bruto Báscula (kg)"
                type="number"
                value={String(receptionForm.grossWeightKg ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, grossWeightKg: Number(val) })}
              />
              <VortexInput
                label="Tara Báscula Vacío (kg)"
                type="number"
                value={String(receptionForm.tareWeightKg ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, tareWeightKg: Number(val) })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3 bg-[color:var(--vtx-bgElevated)] p-3 rounded-lg border border-[color:var(--vtx-borderDefault)]">
              <VortexInput
                label="Sonda Veeder-Root ANTES (L)"
                type="number"
                value={String(receptionForm.probeVolumeBeforeDischargeLiters ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, probeVolumeBeforeDischargeLiters: Number(val) })}
                required
              />
              <VortexInput
                label="Sonda Veeder-Root DESPUÉS (L)"
                type="number"
                value={String(receptionForm.probeVolumeAfterDischargeLiters ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, probeVolumeAfterDischargeLiters: Number(val) })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Temperatura Descarga (°C)"
                type="number"
                value={String(receptionForm.dischargeTemperatureCelsius ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, dischargeTemperatureCelsius: Number(val) })}
              />
              <VortexInput
                label="Prueba de Agua Kolor Kut (mm)"
                type="number"
                value={String(receptionForm.measuredWaterMm ?? '')}
                onChange={(val) => setReceptionForm({ ...receptionForm, measuredWaterMm: Number(val) })}
              />
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
