import {
  Fuel,
  BatteryCharging,
  CheckCircle,
  AlertTriangle,
} from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import {
  VehiclePositionFixItem,
  GeofenceItem,
  TelemetryAlertEventItem,
} from './types';

export const getVehicleColumns = (
  onSelectUnit: (unit: VehiclePositionFixItem) => void
) => [
  {
    key: 'unitEconomicNumber',
    header: 'Unidad',
    render: (unit: VehiclePositionFixItem) => (
      <div
        className="cursor-pointer"
        onClick={() => onSelectUnit(unit)}
      >
        <div className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <span>{unit.unitEconomicNumber}</span>
          {unit.panicButtonPressed && (
            <span className="bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] text-[10px] px-1.5 py-0.5 rounded font-bold animate-pulse">
              SOS
            </span>
          )}
        </div>
        <span className="text-xs text-[var(--vtx-textMuted)]">{unit.providerName}</span>
      </div>
    ),
  },
  {
    key: 'speed',
    header: 'Velocidad',
    render: (unit: VehiclePositionFixItem) => (
      <span
        className={`font-mono font-bold cursor-pointer ${
          unit.speedKmH > 95
            ? 'text-[var(--vtx-semanticCritText)]'
            : unit.speedKmH > 0
            ? 'text-[var(--vtx-semanticOkText)]'
            : 'text-[var(--vtx-textMuted)]'
        }`}
        onClick={() => onSelectUnit(unit)}
      >
        {unit.speedKmH.toFixed(1)} km/h
      </span>
    ),
  },
  {
    key: 'locationDescription',
    header: 'Ubicación / Tramo',
    render: (unit: VehiclePositionFixItem) => (
      <span
        className="cursor-pointer max-w-xs truncate block text-xs"
        title={unit.locationDescription}
        onClick={() => onSelectUnit(unit)}
      >
        {unit.locationDescription || 'Corredor Carretero'}
      </span>
    ),
  },
  {
    key: 'fuel',
    header: 'Combustible',
    render: (unit: VehiclePositionFixItem) => (
      <div
        className="flex items-center gap-2 cursor-pointer text-xs"
        onClick={() => onSelectUnit(unit)}
      >
        <Fuel className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
        <span>{unit.engineMetrics ? `${unit.engineMetrics.fuelLevelPercent.toFixed(0)}%` : '--'}</span>
      </div>
    ),
  },
  {
    key: 'battery',
    header: 'Batería',
    render: (unit: VehiclePositionFixItem) => (
      <div
        className="flex items-center gap-2 cursor-pointer text-xs"
        onClick={() => onSelectUnit(unit)}
      >
        <BatteryCharging
          className={`w-3.5 h-3.5 ${
            (unit.engineMetrics?.batteryVoltage ?? 12.5) < 11.5 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'
          }`}
        />
        <span>{unit.engineMetrics ? `${unit.engineMetrics.batteryVoltage.toFixed(1)}V` : '--'}</span>
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (unit: VehiclePositionFixItem) => (
      <div className="cursor-pointer" onClick={() => onSelectUnit(unit)}>
        {unit.isMoving ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            En Ruta
          </span>
        ) : (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSubtle)]">
            Detenida
          </span>
        )}
      </div>
    ),
  },
];

export const getGeofenceColumns = () => [
  {
    key: 'geofenceCode',
    header: 'Código',
    render: (geo: GeofenceItem) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        {geo.geofenceCode}
      </span>
    ),
  },
  {
    key: 'name',
    header: 'Nombre de Geocerca',
    render: (geo: GeofenceItem) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        {geo.name}
      </span>
    ),
  },
  {
    key: 'category',
    header: 'Categoría',
    render: (geo: GeofenceItem) => (
      <span className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-medium ${
        geo.category === 'ZONA_RIESGO'
          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] font-bold'
          : geo.category === 'PATIO_PROPIO'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
      }`}>
        {geo.category}
      </span>
    ),
  },
  {
    key: 'coordinates',
    header: 'Coordenadas Centro',
    render: (geo: GeofenceItem) => (
      <span className="font-mono text-xs">
        {geo.centerLatitude.toFixed(4)}, {geo.centerLongitude.toFixed(4)}
      </span>
    ),
  },
  {
    key: 'radiusMeters',
    header: 'Radio',
    render: (geo: GeofenceItem) => <span className="font-mono">{geo.radiusMeters} m</span>,
  },
  {
    key: 'speedLimitKmH',
    header: 'Límite de Velocidad',
    render: (geo: GeofenceItem) => (
      <span className="font-mono font-semibold">
        {geo.speedLimitKmH ? `${geo.speedLimitKmH} km/h` : 'N/D'}
      </span>
    ),
  },
  {
    key: 'alerts',
    header: 'Alertas',
    render: (geo: GeofenceItem) => (
      <div className="text-xs">
        {geo.alertOnEntry && <span className="text-[var(--vtx-semanticOkText)] font-semibold mr-2">✓ Entrada</span>}
        {geo.alertOnExit && <span className="text-[var(--vtx-semanticCryoText)] font-semibold">✓ Salida</span>}
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    render: () => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        ACTIVA
      </span>
    ),
  },
];

export const getAlertColumns = (onAcknowledgeAlert: (alertId: number) => void) => [
  {
    key: 'severity',
    header: 'Severidad',
    render: (alert: TelemetryAlertEventItem) => (
      <span className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-bold ${
        alert.severity === 'CRITICA'
          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
          : alert.severity === 'ADVERTENCIA'
          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
      }`}>
        {alert.severity}
      </span>
    ),
  },
  {
    key: 'alertType',
    header: 'Tipo de Incidente',
    render: (alert: TelemetryAlertEventItem) => (
      <span className="font-bold font-mono text-xs text-[var(--vtx-textPrimary)]">
        {alert.alertType}
      </span>
    ),
  },
  {
    key: 'unitEconomicNumber',
    header: 'Unidad',
    render: (alert: TelemetryAlertEventItem) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        {alert.unitEconomicNumber}
      </span>
    ),
  },
  {
    key: 'speedKmH',
    header: 'Velocidad',
    render: (alert: TelemetryAlertEventItem) => (
      <span className="font-mono font-semibold">
        {alert.speedKmH.toFixed(1)} km/h
      </span>
    ),
  },
  {
    key: 'message',
    header: 'Mensaje Detallado',
    render: (alert: TelemetryAlertEventItem) => (
      <div className="max-w-sm">
        <p className="text-[var(--vtx-textPrimary)]">{alert.message}</p>
        {alert.geofenceName && (
          <span className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold">
            Geocerca: {alert.geofenceName}
          </span>
        )}
      </div>
    ),
  },
  {
    key: 'timestampUtc',
    header: 'Fecha / Hora',
    render: (alert: TelemetryAlertEventItem) => (
      <span className="text-xs font-mono text-[var(--vtx-textMuted)]">
        {new Date(alert.timestampUtc).toLocaleString()}
      </span>
    ),
  },
  {
    key: 'resolution',
    header: 'Resolución',
    render: (alert: TelemetryAlertEventItem) =>
      alert.isAcknowledged ? (
        <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)] font-semibold">
          <CheckCircle className="w-3.5 h-3.5" /> Confirmada por {alert.acknowledgedBy}
        </span>
      ) : (
        <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticCritText)] font-bold animate-pulse">
          <AlertTriangle className="w-3.5 h-3.5" /> PENDIENTE
        </span>
      ),
  },
  {
    key: 'action',
    header: 'Acción',
    render: (alert: TelemetryAlertEventItem) =>
      !alert.isAcknowledged ? (
        <VortexButton
          variant="primary"
          size="xs"
          onClick={() => onAcknowledgeAlert(alert.id)}
        >
          Confirmar
        </VortexButton>
      ) : null,
  },
];
