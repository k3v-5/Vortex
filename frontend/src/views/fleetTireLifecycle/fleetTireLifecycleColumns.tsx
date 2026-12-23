import { Truck, RotateCcw, Trash2, ArrowDownCircle } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  FleetTireMasterDto,
  FleetTireAssignmentDto,
  FleetTireScrapRecordDto,
} from '../../types/modular-engine';

export interface FleetTireLifecycleColumnsProps {
  onMount: (tire: FleetTireMasterDto) => void;
  onRetread: (tire: FleetTireMasterDto) => void;
  onScrap: (tire: FleetTireMasterDto) => void;
  onDismount: (assignment: FleetTireAssignmentDto) => void;
}

export function createFleetTireInventoryColumns({
  onMount,
  onRetread,
  onScrap,
}: Pick<FleetTireLifecycleColumnsProps, 'onMount' | 'onRetread' | 'onScrap'>): VortexDataTableColumn<FleetTireMasterDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Código',
      render: (t) => <span className="font-semibold text-vtx-primary">{t.tireCode}</span>,
    },
    {
      id: 'serialNumber',
      header: 'Serie / DOT',
      render: (t) => (
        <div>
          <div className="font-mono text-xs">{t.serialNumber}</div>
          <div className="text-xs text-vtx-text-muted">DOT: {t.dotCode}</div>
        </div>
      ),
    },
    {
      id: 'brand',
      header: 'Marca y Modelo',
      render: (t) => (
        <div>
          <div className="font-medium text-vtx-text-primary">{t.brand}</div>
          <div className="text-xs text-vtx-text-secondary">{t.model}</div>
        </div>
      ),
    },
    {
      id: 'size',
      header: 'Medida / Eje',
      render: (t) => (
        <div>
          <div className="text-xs">{t.size}</div>
          <div className="text-xs text-vtx-text-muted">{t.recommendedAxleType}</div>
        </div>
      ),
    },
    {
      id: 'currentTreadDepthMm',
      header: 'Milimetraje (mm)',
      align: 'right',
      render: (t) => (
        <span
          className={`font-mono font-medium ${
            t.currentTreadDepthMm < 4
              ? 'text-[var(--vtx-semanticCritText)] font-bold'
              : t.currentTreadDepthMm < 8
              ? 'text-[var(--vtx-semanticWarnText)]'
              : 'text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {t.currentTreadDepthMm.toFixed(1)} mm
        </span>
      ),
    },
    {
      id: 'retreadLifeCount',
      header: 'Ciclos Renovado',
      align: 'center',
      render: (t) => (
        <span className="px-2 py-0.5 text-xs rounded-full bg-vtx-bg border border-vtx-border">
          R-{t.retreadLifeCount}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (t) => (
        <VortexStatusBadge
          status={
            t.status === 'EN_UNIDAD'
              ? 'ACTIVE'
              : t.status === 'NUEVA' || t.status === 'RENOVADA'
              ? 'CONFIRMED'
              : t.status === 'EN_ALMACEN'
              ? 'PENDING'
              : t.status === 'DESECHO'
              ? 'BLOCKED'
              : 'DRAFT'
          }
          labelOverride={t.status}
        />
      ),
    },
    {
      id: 'assignment',
      header: 'Ubicación / Asignación',
      render: (t) =>
        t.status === 'EN_UNIDAD' ? (
          <div>
            <span className="font-semibold text-vtx-text-primary">
              Unidad: {t.currentUnitEconomicNumber}
            </span>
            <div className="text-xs text-vtx-text-muted">Posición: {t.currentWheelPosition}</div>
          </div>
        ) : (
          <span className="text-xs text-vtx-text-secondary">{t.warehouseLocation}</span>
        ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (t) => (
        <div className="flex items-center justify-center gap-1">
          {t.status === 'EN_ALMACEN' || t.status === 'NUEVA' || t.status === 'RENOVADA' ? (
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Truck}
              onClick={() => onMount(t)}
            >
              Montar
            </VortexButton>
          ) : null}

          {t.status !== 'DESECHO' && t.status !== 'EN_UNIDAD' ? (
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RotateCcw}
              onClick={() => onRetread(t)}
            >
              Renovar
            </VortexButton>
          ) : null}

          {t.status !== 'DESECHO' && t.status !== 'EN_UNIDAD' ? (
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Trash2}
              onClick={() => onScrap(t)}
            >
              Desecho
            </VortexButton>
          ) : null}
        </div>
      ),
    },
  ];
}

export function createFleetTireMountedColumns({
  onDismount,
}: Pick<FleetTireLifecycleColumnsProps, 'onDismount'>): VortexDataTableColumn<FleetTireAssignmentDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (a) => <span className="font-semibold text-vtx-primary">{a.tireCode}</span>,
    },
    {
      id: 'unitEconomicNumber',
      header: 'Unidad',
      render: (a) => <span className="font-medium text-vtx-text-primary">{a.unitEconomicNumber}</span>,
    },
    {
      id: 'unitType',
      header: 'Tipo Unidad',
      render: (a) => <span className="text-xs">{a.unitType}</span>,
    },
    {
      id: 'wheelPosition',
      header: 'Posición Eje',
      align: 'center',
      render: (a) => (
        <span className="px-2 py-1 rounded bg-vtx-bg border border-vtx-border font-mono font-semibold text-vtx-text-primary">
          {a.wheelPosition}
        </span>
      ),
    },
    {
      id: 'mountDateUtc',
      header: 'Fecha Montaje',
      render: (a) => (
        <span className="text-xs text-vtx-text-secondary">
          {new Date(a.mountDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      id: 'mountOdometerKm',
      header: 'Odómetro Montaje',
      align: 'right',
      render: (a) => <span className="font-mono">{a.mountOdometerKm.toLocaleString()} km</span>,
    },
    {
      id: 'mountTreadDepthMm',
      header: 'Profundidad Montaje',
      align: 'right',
      render: (a) => <span className="font-mono">{a.mountTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'mountedByWorkerName',
      header: 'Mecánico Responsable',
      render: (a) => <span className="text-xs text-vtx-text-secondary">{a.mountedByWorkerName}</span>,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (a) => (
        <VortexButton
          variant="secondary"
          size="sm"
          icon={ArrowDownCircle}
          onClick={() => onDismount(a)}
        >
          Desmontar
        </VortexButton>
      ),
    },
  ];
}

export function createFleetTireScrapColumns(): VortexDataTableColumn<FleetTireScrapRecordDto>[] {
  return [
    {
      id: 'scrapFolio',
      header: 'Folio Desecho',
      render: (s) => <span className="font-mono font-semibold text-vtx-primary">{s.scrapFolio}</span>,
    },
    {
      id: 'scrapDateUtc',
      header: 'Fecha',
      render: (s) => (
        <span className="text-xs text-vtx-text-secondary">
          {new Date(s.scrapDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (s) => <span className="font-medium text-vtx-text-primary">{s.tireCode}</span>,
    },
    {
      id: 'technicalScrapReason',
      header: 'Motivo Técnico Dictaminado',
      render: (s) => <span className="font-medium text-vtx-text-secondary">{s.technicalScrapReason}</span>,
    },
    {
      id: 'finalTreadDepthMm',
      header: 'Profundidad Final',
      align: 'right',
      render: (s) => <span className="font-mono">{s.finalTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'lifetimeAccumulatedKm',
      header: 'Km Totales Vida',
      align: 'right',
      render: (s) => <span className="font-mono font-bold">{s.lifetimeAccumulatedKm.toLocaleString()} km</span>,
    },
    {
      id: 'totalLifecyclesCompleted',
      header: 'Ciclos Completados',
      align: 'center',
      render: (s) => <span className="font-mono">{s.totalLifecyclesCompleted}</span>,
    },
    {
      id: 'scrapSalvageValueMxn',
      header: 'Valor Rescate (MXN)',
      align: 'right',
      render: (s) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
          ${s.scrapSalvageValueMxn.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'certifiedInspectorName',
      header: 'Perito Dictaminador',
      render: (s) => <span className="text-xs text-vtx-text-secondary">{s.certifiedInspectorName}</span>,
    },
  ];
}
