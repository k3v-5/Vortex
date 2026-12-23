import { Truck, ShieldAlert, CheckCircle } from 'lucide-react';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  EcmTelematicsIngestionDto,
  WorkshopMaintenanceIncidentDto,
  PredictiveUnitServiceProjectionDto,
} from '../../types/modular-engine';

export const telematicsColumns: VortexDataTableColumn<EcmTelematicsIngestionDto>[] = [
  {
    header: 'Unidad',
    accessor: 'unitEconomicNumber',
    render: (t) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        <Truck className="h-4 w-4 text-[var(--vtx-textMuted)]" />
        {t.unitEconomicNumber}
      </span>
    ),
  },
  {
    header: 'Fecha/Hora Ingesta',
    accessor: (t) => new Date(t.ingestionTimestampUtc).toLocaleString(),
  },
  {
    header: 'Odómetro ECM',
    align: 'right',
    render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.odometerKm.toLocaleString()} km</span>,
  },
  {
    header: 'Horas Motor',
    align: 'right',
    render: (t) => <span>{t.engineHours.toLocaleString()} hrs</span>,
  },
  {
    header: 'Rendimiento',
    align: 'center',
    render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.instantFuelEconomyKmPerLiter.toFixed(2)} km/l</span>,
  },
  {
    header: 'Nivel Urea DEF',
    align: 'center',
    render: (t) => (
      <div className="flex items-center justify-center gap-2">
        <div className="w-16 bg-[var(--vtx-bgSubtle)] rounded-full h-2.5">
          <div
            className={`h-2.5 rounded-full ${
              t.defLevelPercentage <= 10
                ? 'bg-[var(--vtx-semanticCritText)]'
                : t.defLevelPercentage <= 25
                ? 'bg-[var(--vtx-semanticWarnText)]'
                : 'bg-[var(--vtx-semanticOkText)]'
            }`}
            style={{ width: `${Math.min(100, t.defLevelPercentage)}%` }}
          />
        </div>
        <span className="text-xs font-semibold">{t.defLevelPercentage.toFixed(0)}%</span>
      </div>
    ),
  },
  {
    header: 'Temp / Presión',
    align: 'center',
    render: (t) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        <span>{t.engineCoolantTempCelsius}°C</span> | <span>{t.engineOilPressurePsi} PSI</span>
      </span>
    ),
  },
  {
    header: 'DTCs Activos',
    align: 'center',
    render: (t) =>
      t.activeDtcCount > 0 ? (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          {t.activeDtcCount} DTC
        </span>
      ) : (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          0 DTC
        </span>
      ),
  },
  {
    header: 'Proveedor',
    align: 'center',
    accessor: 'telematicsProvider',
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (t) => (
      <span
        className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
          t.status === 'NORMAL' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}
      >
        {t.status}
      </span>
    ),
  },
];

export function createIncidentColumns(
  onResolve: (incident: WorkshopMaintenanceIncidentDto) => void
): VortexDataTableColumn<WorkshopMaintenanceIncidentDto>[] {
  return [
    {
      header: 'Folio',
      accessor: 'incidentFolio',
      render: (inc) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{inc.incidentFolio}</span>,
    },
    {
      header: 'Unidad',
      accessor: 'unitEconomicNumber',
      render: (inc) => (
        <span className="font-medium text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
          <Truck className="h-4 w-4 text-[var(--vtx-textMuted)]" />
          {inc.unitEconomicNumber}
        </span>
      ),
    },
    {
      header: 'Conductor',
      accessor: (inc) => inc.operatorName || 'No asignado',
    },
    {
      header: 'Código / Sistema',
      render: (inc) => (
        <div>
          <span className="font-bold text-[var(--vtx-textPrimary)] block">{inc.spnFmiCode || 'N/A'}</span>
          <span className="text-xs text-[var(--vtx-textMuted)]">{inc.systemCategory}</span>
        </div>
      ),
    },
    {
      header: 'Severidad',
      align: 'center',
      render: (inc) => (
        <span
          className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-bold ${
            inc.severityLevel === 'CRITICA'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : inc.severityLevel === 'ALTA'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          }`}
        >
          {inc.severityLevel}
        </span>
      ),
    },
    {
      header: 'Bloqueo Despacho',
      align: 'center',
      render: (inc) =>
        inc.blockDispatch ? (
          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            <ShieldAlert className="h-3.5 w-3.5" /> BLOQUEADA
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            <CheckCircle className="h-3.5 w-3.5" /> OPERATIVA
          </span>
        ),
    },
    {
      header: 'Taller Asignado',
      render: (inc) => <span>{inc.workshopName || 'En Ruta'}</span>,
    },
    {
      header: 'Costo Estimado',
      align: 'right',
      render: (inc) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${(inc.estimatedTotalCost ?? (inc.estimatedLaborCost + inc.estimatedPartsCost + inc.estimatedTowingCost)).toFixed(2)} MXN
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (inc) => (
        <span
          className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
            inc.status === 'RESUELTO'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : inc.status === 'EN_TALLER'
              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {inc.status}
        </span>
      ),
    },
    {
      header: 'Acción',
      align: 'center',
      render: (inc) =>
        inc.status !== 'RESUELTO' ? (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onResolve(inc)}
          >
            Resolver / Liberar
          </VortexButton>
        ) : null,
    },
  ];
}

export const projectionColumns: VortexDataTableColumn<PredictiveUnitServiceProjectionDto>[] = [
  {
    header: 'Unidad',
    accessor: 'unitEconomicNumber',
    render: (p) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        <Truck className="h-4 w-4 text-[var(--vtx-textMuted)]" />
        {p.unitEconomicNumber}
      </span>
    ),
  },
  {
    header: 'Odómetro Actual',
    align: 'right',
    render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.currentOdometerKm.toLocaleString()} km</span>,
  },
  {
    header: 'Último Servicio',
    align: 'right',
    render: (p) => <span className="text-[var(--vtx-textSecondary)]">{p.lastServiceOdometerKm.toLocaleString()} km</span>,
  },
  {
    header: 'Próximo Límite',
    align: 'right',
    render: (p) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.nextServiceKm.toLocaleString()} km</span>,
  },
  {
    header: 'Km Restantes',
    align: 'right',
    render: (p) => (
      <span
        className={`font-bold ${
          p.kmRemaining < 0
            ? 'text-[var(--vtx-semanticCritText)]'
            : p.kmRemaining <= 2500
            ? 'text-[var(--vtx-semanticWarnText)]'
            : 'text-[var(--vtx-semanticOkText)]'
        }`}
      >
        {p.kmRemaining.toLocaleString()} km
      </span>
    ),
  },
  {
    header: 'Plan Asignado',
    align: 'center',
    render: (p) => <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{p.planCode} ({p.serviceType})</span>,
  },
  {
    header: 'Diagnóstico Predictivo',
    align: 'center',
    render: (p) => (
      <span
        className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-bold ${
          p.status === 'VENCIDO_FUERA_SERVICIO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : p.status === 'VENCIDO_EN_GRACIA'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : p.status === 'PROXIMO_A_VENCER'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
        }`}
      >
        {p.status}
      </span>
    ),
  },
];
