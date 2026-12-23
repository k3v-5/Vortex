import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  TripCostMatrixDto,
  TripClosureTypeDto,
  TripHistoricalAuditLogDto,
} from '../../types/modular-engine';

interface MatricesColumnsProps {
  onDeleteMatrix: (id: number) => void;
}

export function getMatricesColumns({
  onDeleteMatrix,
}: MatricesColumnsProps): VortexDataTableColumn<TripCostMatrixDto>[] {
  return [
    {
      header: 'Configuración',
      render: (m) => <span className="font-bold text-[var(--vtx-textPrimary)]">{m.vehicleConfiguration}</span>,
    },
    {
      header: 'Categoría Operador',
      render: (m) => <span className="font-medium text-[var(--vtx-textSecondary)]">{m.operatorCategory}</span>,
    },
    {
      header: 'Tarifa Cargado / Km',
      align: 'right',
      render: (m) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${m.loadedRatePerKm.toFixed(2)} {m.currency}
        </span>
      ),
    },
    {
      header: 'Tarifa Vacío / Km',
      align: 'right',
      render: (m) => <span className="text-[var(--vtx-textSecondary)]">${m.emptyRatePerKm.toFixed(2)} {m.currency}</span>,
    },
    {
      header: 'Full Cargado / Km',
      align: 'right',
      render: (m) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          ${m.loadedRateFullPerKm.toFixed(2)} {m.currency}
        </span>
      ),
    },
    {
      header: 'Full Vacío / Km',
      align: 'right',
      render: (m) => <span className="text-[var(--vtx-textSecondary)]">${m.emptyRateFullPerKm.toFixed(2)} {m.currency}</span>,
    },
    {
      header: 'Rango Km',
      align: 'right',
      render: (m) => <span className="text-[var(--vtx-textSecondary)]">{m.minKm} - {m.maxKm} km</span>,
    },
    {
      header: 'Tarifa Local Flat',
      align: 'right',
      render: (m) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${m.localTripFlatRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (m) => (
        <VortexButton
          size="xs"
          variant="danger"
          onClick={() => onDeleteMatrix(m.id)}
        >
          Eliminar
        </VortexButton>
      ),
    },
  ];
}

export function getClosureTypesColumns(): VortexDataTableColumn<TripClosureTypeDto>[] {
  return [
    {
      header: 'Código',
      render: (c) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{c.code}</span>,
    },
    {
      header: 'Nombre',
      render: (c) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.name}</span>,
    },
    {
      header: 'Descripción',
      render: (c) => <span className="text-[var(--vtx-textSecondary)]">{c.description}</span>,
    },
    {
      header: 'Requiere Aprobación Supervisor',
      align: 'center',
      render: (c) => (
        c.requiresSupervisorApproval ? (
          <span className="px-2 py-0.5 rounded text-[11px] font-medium bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
            Sí Requerida
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">No</span>
        )
      ),
    },
    {
      header: 'Deduce Bono Operativo',
      align: 'center',
      render: (c) => (
        c.deductsOperatingBonus ? (
          <span className="px-2 py-0.5 rounded text-[11px] font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
            Aplica Deducción
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Sin Deducción</span>
        )
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="ACTIVE" labelOverride="Activo" />,
    },
  ];
}

export function getHistoricalLogsColumns(): VortexDataTableColumn<TripHistoricalAuditLogDto>[] {
  return [
    {
      header: 'Fecha UTC',
      render: (log) => <span className="text-[var(--vtx-textMuted)] whitespace-nowrap">{new Date(log.eventTimestampUtc).toLocaleString('es-MX')}</span>,
    },
    {
      header: 'Folio Viaje',
      render: (log) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.tripFolio}</span>,
    },
    {
      header: 'Evento',
      render: (log) => <span className="font-medium text-[var(--vtx-semanticCryoText)]">{log.eventType}</span>,
    },
    {
      header: 'Transición Estado',
      render: (log) => (
        <span>
          <span className="text-[var(--vtx-textMuted)]">{log.previousStatus}</span> → <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.newStatus}</span>
        </span>
      ),
    },
    {
      header: 'Descripción',
      render: (log) => <span className="text-[var(--vtx-textSecondary)] max-w-xs truncate block">{log.description}</span>,
    },
    {
      header: 'Usuario',
      render: (log) => <span className="font-medium text-[var(--vtx-textSecondary)]">{log.triggeredByUser}</span>,
    },
    {
      header: 'Folio de Control',
      render: (log) => (
        <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] max-w-xs truncate block" title={log.actionHashSha256}>
          {log.actionHashSha256.substring(0, 16)}...
        </span>
      ),
    },
  ];
}
