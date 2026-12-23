import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CapitalizableAssetDto,
  IngestTelemetryPositionPayload,
  CalculateAssetDepreciationPayload,
} from '../../types/modular-engine';

interface FixedAssetsTrackingTelemetryAndDepreciationModalsProps {
  showTelemetryModal: boolean;
  setShowTelemetryModal: (show: boolean) => void;
  telemetryForm: IngestTelemetryPositionPayload;
  setTelemetryForm: React.Dispatch<
    React.SetStateAction<IngestTelemetryPositionPayload>
  >;
  handleSaveTelemetry: (e: React.FormEvent) => void;
  assets: CapitalizableAssetDto[];

  showDepreciationModal: boolean;
  setShowDepreciationModal: (show: boolean) => void;
  depreciationForm: CalculateAssetDepreciationPayload;
  setDepreciationForm: React.Dispatch<
    React.SetStateAction<CalculateAssetDepreciationPayload>
  >;
  handleCalculateDepreciation: (e: React.FormEvent) => void;
}

export function FixedAssetsTrackingTelemetryAndDepreciationModals({
  showTelemetryModal,
  setShowTelemetryModal,
  telemetryForm,
  setTelemetryForm,
  handleSaveTelemetry,
  assets,
  showDepreciationModal,
  setShowDepreciationModal,
  depreciationForm,
  setDepreciationForm,
  handleCalculateDepreciation,
}: FixedAssetsTrackingTelemetryAndDepreciationModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showTelemetryModal}
        onClose={() => setShowTelemetryModal(false)}
        title="Simulador de Ingesta Telemática GPS"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleSaveTelemetry} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Activo Móvil
            </label>
            <VortexSelect
              value={telemetryForm.assetId}
              onChange={(val) =>
                setTelemetryForm({ ...telemetryForm, assetId: Number(val) })
              }
              options={assets.map((a) => ({
                value: a.id,
                label: `${a.economicNumber} - ${a.brand} ${a.model}`,
              }))}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Latitud GPS')}
              </label>
              <VortexInput
                type="number"
                step="0.0001"
                value={telemetryForm.latitude}
                onChange={(val) =>
                  setTelemetryForm({
                    ...telemetryForm,
                    latitude: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Longitud GPS')}
              </label>
              <VortexInput
                type="number"
                step="0.0001"
                value={telemetryForm.longitude}
                onChange={(val) =>
                  setTelemetryForm({
                    ...telemetryForm,
                    longitude: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Velocidad (km/h)
              </label>
              <VortexInput
                type="number"
                value={telemetryForm.speedKmh}
                onChange={(val) =>
                  setTelemetryForm({
                    ...telemetryForm,
                    speedKmh: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Proveedor GPS
              </label>
              <VortexSelect
                value={telemetryForm.telematicsProvider}
                onChange={(val) =>
                  setTelemetryForm({
                    ...telemetryForm,
                    telematicsProvider: val,
                  })
                }
                options={[
                  { value: 'TTK', label: 'TTK ThermoKing' },
                  { value: 'SAMSARA', label: 'Samsara IoT' },
                  { value: 'ORBCOMM', label: 'Orbcomm Satelital' },
                ]}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Carretera / Ubicación Aproximada
            </label>
            <VortexInput
              value={telemetryForm.lastStreetOrHighway}
              onChange={(val) =>
                setTelemetryForm({
                  ...telemetryForm,
                  lastStreetOrHighway: val,
                })
              }
            />
          </div>

          <div className="flex gap-4 pt-2">
            <VortexCheckbox
              label="Simular Botón de Pánico"
              checked={telemetryForm.panicButtonPressed}
              onChange={(checked) =>
                setTelemetryForm({
                  ...telemetryForm,
                  panicButtonPressed: checked,
                })
              }
              className="text-[var(--vtx-semanticCritText)] font-semibold"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant="secondary"
              onClick={() => setShowTelemetryModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Enviar Telemetría
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDepreciationModal}
        onClose={() => setShowDepreciationModal(false)}
        title={t('Calcular Periodo de Depreciación')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleCalculateDepreciation} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Activo')}
            </label>
            <VortexSelect
              value={depreciationForm.assetId}
              onChange={(val) =>
                setDepreciationForm({
                  ...depreciationForm,
                  assetId: Number(val),
                })
              }
              options={assets.map((a) => ({
                value: a.id,
                label: `${a.economicNumber} - ${a.brand} ${a.model}`,
              }))}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Año Fiscal')}
              </label>
              <VortexInput
                type="number"
                value={depreciationForm.fiscalYear}
                onChange={(val) =>
                  setDepreciationForm({
                    ...depreciationForm,
                    fiscalYear: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Mes Fiscal (1-12)
              </label>
              <VortexInput
                type="number"
                min={1}
                max={12}
                value={depreciationForm.fiscalMonth}
                onChange={(val) =>
                  setDepreciationForm({
                    ...depreciationForm,
                    fiscalMonth: Number(val),
                  })
                }
                className="font-mono"
                required
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton
              variant="secondary"
              onClick={() => setShowDepreciationModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Ejecutar Cálculo
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
}
