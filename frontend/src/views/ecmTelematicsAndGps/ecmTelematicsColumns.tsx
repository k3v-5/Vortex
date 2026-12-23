import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  EcmDownloadAuditRecordDto,
  EcmCriticalEngineEventDto,
} from '../../types/modular-engine';

interface DownloadAndEventColumnActionsProps {
  onOpenReview: (d: EcmDownloadAuditRecordDto) => void;
  onOpenCostAuth: (d: EcmDownloadAuditRecordDto) => void;
  onOpenResolveEvent: (e: EcmCriticalEngineEventDto) => void;
}

export function getDownloadColumns(
  onOpenReview: DownloadAndEventColumnActionsProps['onOpenReview'],
  onOpenCostAuth: DownloadAndEventColumnActionsProps['onOpenCostAuth']
): VortexDataTableColumn<EcmDownloadAuditRecordDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Descarga',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{d.downloadFolio}</span>,
    },
    {
      id: 'unitDriver',
      header: 'Unidad / Operador',
      render: (d) => (
        <div>
          <p className="font-semibold text-[var(--vtx-textPrimary)]">{d.unitEconomicNumber}</p>
          <p className="text-xs text-[var(--vtx-textMuted)]">{d.driverFullName}</p>
        </div>
      ),
    },
    {
      id: 'engine',
      header: 'Motor',
      align: 'center',
      render: (d) => <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">{d.engineBrand}</span>,
    },
    {
      id: 'ecmOdo',
      header: 'Odóm. ECM',
      align: 'right',
      render: (d) => <span className="font-mono text-[var(--vtx-textSecondary)]">{d.ecmOdometrosKm.toLocaleString()} km</span>,
    },
    {
      id: 'gpsOdo',
      header: 'Odóm. GPS',
      align: 'right',
      render: (d) => <span className="font-mono text-[var(--vtx-textSecondary)]">{d.gpsOdometrosKm.toLocaleString()} km</span>,
    },
    {
      id: 'deviation',
      header: 'Desviación %',
      align: 'right',
      render: (d) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-bold ${
            d.odometerDeviationPercentage > d.allowedTolerancePercentage
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
          }`}
        >
          {d.odometerDeviationPercentage.toFixed(2)}%
        </span>
      ),
    },
    {
      id: 'efficiency',
      header: 'Rendimiento (Km/L)',
      align: 'right',
      render: (d) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{d.fuelEfficiencyKmPerLiter.toFixed(2)} km/l</span>,
    },
    {
      id: 'deduction',
      header: 'Deducción Operador',
      align: 'right',
      render: (d) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)] font-mono">
          ${d.deductionAmountToDriver.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus Auditoría',
      align: 'center',
      render: (d) => <VortexStatusBadge status={d.auditStatus} />,
    },
    {
      id: 'cost',
      header: 'Viático Extracción',
      align: 'center',
      render: (d) => (
        <div className="flex flex-col items-center">
          <span className="text-xs font-semibold text-[var(--vtx-textPrimary)]">
            ${d.extractionCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span
            className={`text-[10px] font-bold ${
              d.extractionCostStatus === 'Authorized'
                ? 'text-[var(--vtx-semanticOkText)]'
                : d.extractionCostStatus === 'PendingAuth'
                ? 'text-[var(--vtx-semanticWarnText)]'
                : 'text-[var(--vtx-textMuted)]'
            }`}
          >
            {d.extractionCostStatus}
          </span>
        </div>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (d) => (
        <div className="flex items-center justify-center gap-1">
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => onOpenReview(d)}
          >
            Dictamen
          </VortexButton>
          {d.extractionCostStatus === 'PendingAuth' && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => onOpenCostAuth(d)}
            >
              Viático
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getEventColumns(
  onOpenResolveEvent: DownloadAndEventColumnActionsProps['onOpenResolveEvent']
): VortexDataTableColumn<EcmCriticalEngineEventDto>[] {
  return [
    {
      id: 'timestamp',
      header: 'Fecha y Hora',
      render: (e) => <span className="text-[var(--vtx-textMuted)] font-mono text-xs">{new Date(e.eventTimestampUtc).toLocaleString()}</span>,
    },
    {
      id: 'unitDriver',
      header: 'Unidad / Chofer',
      render: (e) => (
        <div>
          <p className="font-semibold text-[var(--vtx-textPrimary)]">{e.unitEconomicNumber}</p>
          <p className="text-xs text-[var(--vtx-textMuted)]">{e.driverFullName}</p>
        </div>
      ),
    },
    {
      id: 'type',
      header: 'Tipo de Evento',
      render: (e) => <span className="font-medium text-[var(--vtx-textPrimary)]">{e.eventType}</span>,
    },
    {
      id: 'metric',
      header: 'Valor / Límite',
      align: 'right',
      render: (e) => (
        <span className="font-mono">
          <span className="font-bold text-[var(--vtx-textPrimary)]">{e.metricValue} {e.metricUnit}</span>{' '}
          <span className="text-xs text-[var(--vtx-textMuted)]">(Máx: {e.thresholdLimit} {e.metricUnit})</span>
        </span>
      ),
    },
    {
      id: 'severity',
      header: 'Severidad',
      align: 'center',
      render: (e) => (
        <span
          className={`px-2.5 py-0.5 rounded-full text-xs font-bold ${
            e.severity === 'Critical'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
              : e.severity === 'High'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
              : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
          }`}
        >
          {e.severity}
        </span>
      ),
    },
    {
      id: 'geo',
      header: 'Referencia Geográfica',
      render: (e) => <span className="text-[var(--vtx-textSecondary)] text-xs">{e.geographicReference}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (e) => e.isResolved ? (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          Resuelto
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
          Pendiente
        </span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (e) => !e.isResolved ? (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => onOpenResolveEvent(e)}
        >
          Resolver
        </VortexButton>
      ) : null,
    },
  ];
}
