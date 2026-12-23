import { ShieldCheck } from 'lucide-react';
import {
  GateAccessLogDto,
  DockDemurrageDto,
  SecuritySealInspectionDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn
} from '../../components/vortex';

export interface YardDockGateControlColumnCallbacks {
  onOpenSealModal: (log: GateAccessLogDto) => void;
  onOpenAuditSealModal: (seal: SecuritySealInspectionDto) => void;
}

export function createGateColumns(callbacks: YardDockGateControlColumnCallbacks): VortexDataTableColumn<GateAccessLogDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio / Fecha',
      render: (log) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{log.folio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {new Date(log.accessTimestampUtc).toLocaleString()}
          </div>
        </div>
      )
    },
    {
      key: 'movement',
      header: 'Movimiento',
      render: (log) => (
        <VortexStatusBadge
          status={log.movementType === 'ENTRADA' ? 'APROBADO' : 'INFORMACION'}
        />
      )
    },
    {
      key: 'unit',
      header: 'Tracto / Placas',
      render: (log) => (
        <div className="font-mono font-medium">
          {log.unitEconomicNumber}
          <span className="text-xs text-[var(--vtx-textMuted)] ml-1">({log.unitPlate || 'S/P'})</span>
        </div>
      )
    },
    {
      key: 'trailers',
      header: 'Remolques / Dolly',
      render: (log) => (
        <div className="text-xs font-mono">
          {log.trailer1Number ? <div>R1: {log.trailer1Number}</div> : null}
          {log.trailer2Number ? <div>R2: {log.trailer2Number}</div> : null}
          {log.dollyNumber ? <div>DOL: {log.dollyNumber}</div> : null}
          {!log.trailer1Number && !log.trailer2Number && <span className="text-[var(--vtx-textMuted)]">Tracto Solo</span>}
        </div>
      )
    },
    {
      key: 'operator',
      header: 'Operador / Vigilante',
      render: (log) => (
        <div>
          <div className="font-medium">{log.operatorName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Caseta: {log.guardName}</div>
        </div>
      )
    },
    {
      key: 'fuel',
      header: 'Odómetro / Diésel',
      render: (log) => (
        <div>
          <div className="font-mono text-xs">{log.odometerKm.toLocaleString()} KM</div>
          <div className="text-xs font-semibold text-[var(--vtx-accentPrimary)]">
            {log.fuelLevelPercentage}% Diésel
          </div>
        </div>
      )
    },
    {
      key: 'seals',
      header: 'Sellos',
      render: (log) => (
        <span className="inline-flex items-center gap-1 text-xs px-2 py-0.5 rounded-full bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
          <ShieldCheck className="w-3.5 h-3.5 text-[var(--vtx-accentPrimary)]" />
          {log.sealInspectionsCount} inspecciones
        </span>
      )
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (log) => (
        <VortexButton
          variant="secondary"
          icon={ShieldCheck}
          onClick={() => callbacks.onOpenSealModal(log)}
        >
          Sello
        </VortexButton>
      )
    }
  ];
}

export const demurrageColumns: VortexDataTableColumn<DockDemurrageDto>[] = [
  {
    key: 'bay',
    header: 'Andén',
    render: (dem) => <span className="font-bold">{dem.bayNumber}</span>
  },
  {
    key: 'unit',
    header: 'Unidad / Remolque',
    render: (dem) => (
      <div className="font-mono">
        <div>{dem.unitEconomicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{dem.trailerNumber}</div>
      </div>
    )
  },
  {
    key: 'arrival',
    header: 'Llegada / Salida',
    render: (dem) => (
      <div className="text-xs">
        <div>{new Date(dem.arrivalAtDockUtc).toLocaleTimeString()}</div>
        {dem.departureFromDockUtc && (
          <div className="text-[var(--vtx-textMuted)]">
            Salida: {new Date(dem.departureFromDockUtc).toLocaleTimeString()}
          </div>
        )}
      </div>
    )
  },
  {
    key: 'freeMinutes',
    header: 'Minutos Libres',
    render: (dem) => <span className="font-mono text-xs">{dem.allowedFreeMinutes} mins</span>
  },
  {
    key: 'totalMinutes',
    header: 'Estancia / Exceso',
    render: (dem) => (
      <div>
        <div className="font-semibold">{dem.totalMinutesAtDock} mins</div>
        {dem.excessDemurrageMinutes > 0 && (
          <div className="text-xs text-[var(--vtx-semanticCritText)] font-bold">
            +{dem.excessDemurrageMinutes} mins exceso
          </div>
        )}
      </div>
    )
  },
  {
    key: 'semaphore',
    header: 'Semáforo',
    render: (dem) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-bold ${
          dem.colorSemaphore === 'ROJO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            : dem.colorSemaphore === 'AMARILLO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
            : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
        }`}
      >
        {dem.colorSemaphore}
      </span>
    )
  },
  {
    key: 'charge',
    header: 'Cargo Demora',
    align: 'right',
    render: (dem) => (
      <span className="font-mono font-bold text-sm text-[var(--vtx-accentPrimary)]">
        ${dem.customerChargeAmount.toFixed(2)}
      </span>
    )
  }
];

export * from './yardDockGateControlInspectionColumns';
