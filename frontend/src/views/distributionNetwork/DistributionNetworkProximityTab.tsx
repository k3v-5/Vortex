import React from 'react';
import {
  MapPin,
  Navigation,
  ShieldAlert,
  CheckCircle,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  DistributionCenterDto,
  ProximityValidationRequest,
  ProximityValidationResult,
} from '../../types/modular-engine';

interface DistributionNetworkProximityTabProps {
  centers: DistributionCenterDto[];
  proximityRequest: ProximityValidationRequest;
  setProximityRequest: React.Dispatch<React.SetStateAction<ProximityValidationRequest>>;
  proximityResult: ProximityValidationResult | null;
  validatingProximity: boolean;
  onValidateProximity: (e: React.FormEvent) => void;
}

export const DistributionNetworkProximityTab: React.FC<DistributionNetworkProximityTabProps> = ({
  centers,
  proximityRequest,
  setProximityRequest,
  proximityResult,
  validatingProximity,
  onValidateProximity,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Motor de Validación Geográfica y Arribo en Geocerca')}
      subtitle="Simulación y verificación de coordenadas de entrega vs radio autorizado del distribuidor"
    >
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <form onSubmit={onValidateProximity} className="space-y-4">
          <VortexSelect
            label="Centro de Distribución Objetivo"
            value={String(proximityRequest.distributionCenterId)}
            onChange={(val) =>
              setProximityRequest({
                ...proximityRequest,
                distributionCenterId: Number(val),
              })
            }
            options={centers.map((c) => ({
              value: String(c.id),
              label: `${c.code} - ${c.commercialName} (${c.zone})`,
            }))}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Latitud de Entrega GPS"
              type="number"
              step="0.000001"
              value={proximityRequest.deliveryLatitude}
              onChange={(val) =>
                setProximityRequest({
                  ...proximityRequest,
                  deliveryLatitude: Number(val),
                })
              }
              required
            />
            <VortexInput
              label="Longitud de Entrega GPS"
              type="number"
              step="0.000001"
              value={proximityRequest.deliveryLongitude}
              onChange={(val) =>
                setProximityRequest({
                  ...proximityRequest,
                  deliveryLongitude: Number(val),
                })
              }
              required
            />
          </div>

          <VortexButton
            type="submit"
            variant="primary"
            icon={Navigation}
            loading={validatingProximity} disabled={validatingProximity}
          >
            {validatingProximity ? 'Calculando Geodésica...' : 'Validar Proximidad & Geocerca'}
          </VortexButton>
        </form>

        <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 flex flex-col justify-center">
          {proximityResult ? (
            <div className="space-y-4">
              <div className="flex items-center gap-3">
                {proximityResult.isWithinGeofence ? (
                  <div className="p-3 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-xl">
                    <CheckCircle className="w-8 h-8" />
                  </div>
                ) : (
                  <div className="p-3 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] rounded-xl">
                    <ShieldAlert className="w-8 h-8" />
                  </div>
                )}
                <div>
                  <h4 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                    {proximityResult.facilityName}
                  </h4>
                  <p className="text-sm text-[var(--vtx-textSecondary)]">{proximityResult.message}</p>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-4 pt-3 border-t border-[var(--vtx-borderStrong)] text-sm">
                <div>
                  <span className="text-xs text-[var(--vtx-textMuted)] block">Distancia Calculada:</span>
                  <span className="text-lg font-bold text-[var(--vtx-semanticCryoText)] font-mono">
                    {Math.round(proximityResult.distanceMeters)} m
                  </span>
                </div>
                <div>
                  <span className="text-xs text-[var(--vtx-textMuted)] block">Tolerancia Permitida:</span>
                  <span className="text-lg font-bold text-[var(--vtx-textPrimary)] font-mono">
                    {Math.round(proximityResult.allowedToleranceMeters)} m
                  </span>
                </div>
              </div>
            </div>
          ) : (
            <div className="text-center text-[var(--vtx-textMuted)] py-6">
              <MapPin className="w-10 h-10 mx-auto mb-2 text-[var(--vtx-textMuted)]" />
              <p className="text-sm">
                Ingrese coordenadas de descarga y presione Validar para calcular la distancia
                geodésica respecto al punto de arribo configurado.
              </p>
            </div>
          )}
        </div>
      </div>
    </VortexBlockShell>
  );
};
