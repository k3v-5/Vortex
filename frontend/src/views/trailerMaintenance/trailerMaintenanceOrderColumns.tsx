import { ReeferTelemetryLogDto } from '../../types/modular-engine';
import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';

export const getTelemetryColumns = (): VortexDataTableColumn<ReeferTelemetryLogDto>[] => [
  {
    header: 'Fecha / Hora (UTC)',
    render: (log: ReeferTelemetryLogDto) => (
      <span className="font-mono text-xs">{new Date(log.readingTimestampUtc).toLocaleString()}</span>
    ),
  },
  {
    header: 'Equipo',
    render: (log: ReeferTelemetryLogDto) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] text-xs">{log.equipmentCode}</span>
    ),
  },
  {
    header: 'Temp Actual',
    render: (log: ReeferTelemetryLogDto) => (
      <span
        className={`font-bold font-mono text-xs ${
          log.isTemperatureDeviationExceeded ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticCryoText)]'
        }`}
      >
        {log.currentTemperatureCelsius.toFixed(1)} °C
      </span>
    ),
  },
  {
    header: 'Set-Point',
    render: (log: ReeferTelemetryLogDto) => (
      <span className="text-[var(--vtx-textSecondary)] font-mono text-xs">
        {log.setPointTemperatureCelsius.toFixed(1)} °C
      </span>
    ),
  },
  {
    header: 'Suministro / Retorno',
    render: (log: ReeferTelemetryLogDto) => (
      <span className="text-[var(--vtx-textMuted)] text-xs">
        {log.supplyAirTemperatureCelsius.toFixed(1)}° / {log.returnAirTemperatureCelsius.toFixed(1)}°
      </span>
    ),
  },
  {
    header: 'Modo',
    render: (log: ReeferTelemetryLogDto) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] text-[10px] font-semibold">
        {log.operatingMode}
      </span>
    ),
  },
  {
    header: 'Horas Motor',
    render: (log: ReeferTelemetryLogDto) => <span className="text-xs">{log.engineHoursTotal} hrs</span>,
  },
  {
    header: 'Diésel',
    render: (log: ReeferTelemetryLogDto) => <span className="text-xs">{log.fuelLevelPercent}%</span>,
  },
  {
    header: 'Alarma / Desviación',
    render: (log: ReeferTelemetryLogDto) => (
      log.isTemperatureDeviationExceeded ? (
        <VortexStatusBadge status="danger">DESVIACIÓN EXCEDIDA</VortexStatusBadge>
      ) : (
        <VortexStatusBadge status="success">NORMAL</VortexStatusBadge>
      )
    ),
  },
];
