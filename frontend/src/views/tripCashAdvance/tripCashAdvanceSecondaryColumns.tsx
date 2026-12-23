import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  TeamDriverAdvanceSettlementDto,
  RouteFixedCashAdvancePolicyDto,
  CashAdvanceAuditLogDto,
} from '../../types/modular-engine';
import { TripCashAdvanceColumnsHandlers } from './tripCashAdvanceColumns';

export function getTeamColumns(
  handlers: TripCashAdvanceColumnsHandlers
): VortexDataTableColumn<TeamDriverAdvanceSettlementDto>[] {
  return [
    {
      header: 'Folio / Viaje',
      render: (t) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{t.settlementNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{t.tripFolio}</div>
        </div>
      ),
    },
    {
      header: 'Operador 1 (Titular)',
      render: (t) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{t.primaryDriverName}</div>
          <div className="text-xs text-[var(--vtx-semanticCryoText)] font-medium">
            Cobro: ${t.primaryDriverDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({t.primaryDriverSplitPercentage}%)
          </div>
        </div>
      ),
    },
    {
      header: 'Operador 2 (Relevo)',
      render: (t) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{t.secondaryDriverName}</div>
          <div className="text-xs text-[var(--vtx-semanticCritText)] font-medium">
            Cobro: ${t.secondaryDriverDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({t.secondaryDriverSplitPercentage}%)
          </div>
        </div>
      ),
    },
    {
      header: 'Monto Total',
      align: 'right',
      render: (t) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${t.totalAdvanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (t) => (
        <VortexStatusBadge status={t.status === 'APLICADO' ? 'active' : 'warning'}>
          {t.status}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (t) => (
        t.status === 'PENDIENTE' ? (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => handlers.onApplyTeamSettlement(t.id)}
          >
            Aplicar a Liquidación
          </VortexButton>
        ) : null
      ),
    },
  ];
}

export function getPoliciesColumns(): VortexDataTableColumn<RouteFixedCashAdvancePolicyDto>[] {
  return [
    {
      header: 'Código Política',
      render: (p) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{p.policyCode}</span>,
    },
    {
      header: 'Ruta / Tramo',
      render: (p) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{p.routeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{p.originCity} → {p.destinationCity}</div>
        </div>
      ),
    },
    {
      header: 'Vehículo / Carga',
      render: (p) => (
        <div className="text-xs">
          <div className="font-medium text-[var(--vtx-textSecondary)]">{p.vehicleTypeName}</div>
          <div className="text-[var(--vtx-textMuted)]">{p.cargoType}</div>
        </div>
      ),
    },
    {
      header: 'Anticipo Fijo',
      align: 'right',
      render: (p) => (
        <span className="font-bold text-[var(--vtx-semanticCryoText)]">
          ${p.fixedAdvanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {p.currency}
        </span>
      ),
    },
    {
      header: 'Tope Máximo',
      align: 'right',
      render: (p) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${p.maxAdvanceAllowed.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {p.currency}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (p) => (
        <VortexStatusBadge status={p.isActive ? 'active' : 'inactive'}>
          {p.isActive ? 'ACTIVO' : 'INACTIVO'}
        </VortexStatusBadge>
      ),
    },
  ];
}

export function getAuditLogsColumns(): VortexDataTableColumn<CashAdvanceAuditLogDto>[] {
  return [
    {
      header: 'Fecha / Hora',
      render: (log) => (
        <span className="text-xs text-[var(--vtx-textMuted)] font-mono">
          {new Date(log.performedAtUtc).toLocaleString()}
        </span>
      ),
    },
    {
      header: 'Acción',
      render: (log) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.action}</span>,
    },
    {
      header: 'Entidad / ID',
      render: (log) => (
        <div className="text-xs">
          <span className="text-[var(--vtx-textSecondary)] font-medium">{log.entityName}</span>
          <span className="text-[var(--vtx-textMuted)] ml-1">#{log.entityId}</span>
        </div>
      ),
    },
    {
      header: 'Usuario',
      render: (log) => <span className="text-xs text-[var(--vtx-semanticCryoText)] font-medium">{log.performedBy}</span>,
    },
    {
      header: 'Detalle',
      render: (log) => <span className="text-xs text-[var(--vtx-textSecondary)]">{log.details}</span>,
    },
  ];
}
