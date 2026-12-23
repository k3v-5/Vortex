import { CheckCircle2 } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  FleetTireInspectionLogDto,
  FleetTireRetreadOrderDto,
} from '../../types/modular-engine';

export function getSemaphoreBadge(status: string) {
  switch (status) {
    case 'VERDE_OPTIMO':
      return <VortexStatusBadge status="ACTIVE" labelOverride="Óptimo (>=8mm)" />;
    case 'AMARILLO_PREVENCION':
      return <VortexStatusBadge status="PENDING" labelOverride="Preventivo (4-7.9mm)" />;
    case 'ROJO_CAMBIO_URGENTE':
      return <VortexStatusBadge status="BLOCKED" labelOverride="Crítico Físico-Mecánica (<4mm)" />;
    default:
      return <VortexStatusBadge status="DRAFT" labelOverride={status} />;
  }
}

export function createFleetTireInspectionColumns(): VortexDataTableColumn<FleetTireInspectionLogDto>[] {
  return [
    {
      id: 'inspectionFolio',
      header: 'Folio Inspección',
      render: (i) => <span className="font-mono text-xs font-semibold text-vtx-primary">{i.inspectionFolio}</span>,
    },
    {
      id: 'inspectionDateUtc',
      header: 'Fecha',
      render: (i) => (
        <span className="text-xs text-vtx-text-secondary">
          {new Date(i.inspectionDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (i) => <span className="font-medium text-vtx-text-primary">{i.tireCode}</span>,
    },
    {
      id: 'unitPosition',
      header: 'Unidad / Posición',
      render: (i) => (
        <div>
          <span className="font-semibold text-vtx-text-primary">{i.unitEconomicNumber || 'N/A'}</span>
          <span className="text-xs text-vtx-text-muted ml-1">({i.wheelPosition || 'Almacén'})</span>
        </div>
      ),
    },
    {
      id: 'treadDepths',
      header: 'Ext / Cen / Int (mm)',
      align: 'right',
      render: (i) => (
        <span className="font-mono text-xs">
          {i.outerTreadDepthMm.toFixed(1)} / {i.centerTreadDepthMm.toFixed(1)} / {i.innerTreadDepthMm.toFixed(1)}
        </span>
      ),
    },
    {
      id: 'averageTreadDepthMm',
      header: 'Promedio',
      align: 'right',
      render: (i) => <span className="font-mono font-bold">{i.averageTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'semaphoreStatus',
      header: 'Semáforo Físico-Mecánica',
      align: 'center',
      render: (i) => getSemaphoreBadge(i.semaphoreStatus),
    },
    {
      id: 'measuredPressurePsi',
      header: 'Presión (PSI)',
      align: 'right',
      render: (i) => <span className="font-mono">{i.measuredPressurePsi.toFixed(0)} PSI</span>,
    },
    {
      id: 'actionTaken',
      header: 'Dictamen / Acción',
      render: (i) => (
        <div className="text-xs">
          <span className="font-medium text-vtx-text-primary">{i.actionTaken}</span>
          {i.hasSidewallCutOrBulge && (
            <div className="text-[var(--vtx-semanticCritText)] font-semibold text-[10px]">Corte/Abolladura en costado</div>
          )}
        </div>
      ),
    },
    {
      id: 'inspectorWorkerName',
      header: 'Inspector',
      render: (i) => <span className="text-xs text-vtx-text-secondary">{i.inspectorWorkerName}</span>,
    },
  ];
}

export interface FleetTireRetreadColumnsProps {
  onReceiveRetread: (order: FleetTireRetreadOrderDto) => void;
}

export function createFleetTireRetreadColumns({
  onReceiveRetread,
}: FleetTireRetreadColumnsProps): VortexDataTableColumn<FleetTireRetreadOrderDto>[] {
  return [
    {
      id: 'retreadFolio',
      header: 'Folio Orden',
      render: (r) => <span className="font-mono font-semibold text-vtx-primary">{r.retreadFolio}</span>,
    },
    {
      id: 'tireCode',
      header: 'Neumático',
      render: (r) => <span className="font-medium text-vtx-text-primary">{r.tireCode}</span>,
    },
    {
      id: 'vendorProviderName',
      header: 'Planta Renovadora',
      render: (r) => <span className="font-medium">{r.vendorProviderName}</span>,
    },
    {
      id: 'casingTrackingToken',
      header: 'Token Casco',
      render: (r) => <span className="font-mono text-xs">{r.casingTrackingToken}</span>,
    },
    {
      id: 'repairType',
      header: 'Banda / Reparación',
      render: (r) => (
        <div className="text-xs">
          <div className="font-semibold">{r.treadPatternModel}</div>
          <div className="text-vtx-text-muted">{r.repairType}</div>
        </div>
      ),
    },
    {
      id: 'retreadCostMxn',
      header: 'Costo (MXN)',
      align: 'right',
      render: (r) => <span className="font-mono font-medium">${r.retreadCostMxn.toLocaleString()}</span>,
    },
    {
      id: 'sentDateUtc',
      header: 'Fecha Envío',
      render: (r) => (
        <span className="text-xs text-vtx-text-secondary">
          {new Date(r.sentDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (r) => (
        <VortexStatusBadge
          status={
            r.status === 'RECIBIDO_CONFORME'
              ? 'ACTIVE'
              : r.status === 'EN_PROCESO'
              ? 'PENDING'
              : 'BLOCKED'
          }
          labelOverride={r.status}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (r) =>
        r.status === 'EN_PROCESO' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            icon={CheckCircle2}
            onClick={() => onReceiveRetread(r)}
          >
            Recibir
          </VortexButton>
        ) : null,
    },
  ];
}
