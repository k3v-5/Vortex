import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexDataTable,
  VortexButton,
} from '../../components/vortex';
import {
  TelemetryTabType,
  FleetLiveSummary,
  VehiclePositionFixItem,
  GeofenceItem,
  TelemetryAlertEventItem,
} from './types';
import {
  getVehicleColumns,
  getGeofenceColumns,
  getAlertColumns,
} from './telemetryColumns';
import { TelemetryCanBusCard } from './TelemetryCanBusCard';

interface TelemetryTabsContentProps {
  activeTab: TelemetryTabType;
  loading: boolean;
  liveSummary: FleetLiveSummary | null;
  geofences: GeofenceItem[];
  alerts: TelemetryAlertEventItem[];
  selectedUnit: VehiclePositionFixItem | null;
  onSelectUnit: (unit: VehiclePositionFixItem) => void;
  onOpenGeofenceModal: () => void;
  onSimulatePulse: (deltaSpeed: number, triggerPanic?: boolean) => void;
  onAcknowledgeAlert: (alertId: number) => void;
}

export const TelemetryTabsContent: React.FC<TelemetryTabsContentProps> = ({
  activeTab,
  loading,
  liveSummary,
  geofences,
  alerts,
  selectedUnit,
  onSelectUnit,
  onOpenGeofenceModal,
  onSimulatePulse,
  onAcknowledgeAlert,
}) => {
  if (activeTab === 'monitor') {
    return (
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm">
            <div className="flex items-center justify-between mb-3">
              <div>
                <h3 className="font-bold text-[var(--vtx-textPrimary)]">
                  Unidades en Línea y Posicionamiento AVL
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Transmisión automática cada 30 segundos · Sensores de ignición y velocidad
                </p>
              </div>
            </div>

            <VortexDataTable<VehiclePositionFixItem>
              data={liveSummary?.units || []}
              rowKey={u => u.unitId}
              columns={getVehicleColumns(onSelectUnit)}
            />
          </div>
        </div>

        <div className="space-y-6">
          <TelemetryCanBusCard
            selectedUnit={selectedUnit}
            loading={loading}
            onSimulatePulse={onSimulatePulse}
          />
        </div>
      </div>
    );
  }

  if (activeTab === 'geocercas') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
              Geocercas y Puntos de Control Logístico
            </h3>
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Límites territoriales, control de velocidad por zona y detección de entradas/salidas.
            </p>
          </div>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={onOpenGeofenceModal}
          >
            Nueva Geocerca
          </VortexButton>
        </div>

        <VortexDataTable<GeofenceItem>
          data={geofences}
          rowKey={geo => geo.id}
          columns={getGeofenceColumns()}
        />
      </div>
    );
  }

  if (activeTab === 'alertas') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
              Bitácora de Incidentes y Alertas de Telemetría
            </h3>
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Registro histórico y auditoría de eventos de seguridad vehicular y excepciones operativas.
            </p>
          </div>
        </div>

        <VortexDataTable<TelemetryAlertEventItem>
          data={alerts}
          rowKey={alert => alert.id}
          columns={getAlertColumns(onAcknowledgeAlert)}
        />
      </div>
    );
  }

  return null;
};
