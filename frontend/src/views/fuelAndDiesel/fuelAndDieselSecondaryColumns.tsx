import {
  VortexCheckbox,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  FuelVoucherChargeReconciliationDto,
  FuelLayoutImportBatchDto,
  FuelChargeDto,
} from '../../types/modular-engine';
import type { FuelAndDieselState } from './useFuelAndDieselState';
import {
  getReconciliationStatusBadge,
  getChargeStatusBadge,
  getProviderName,
} from './fuelAndDieselColumns';

export const getReconciliationColumns = (): VortexDataTableColumn<FuelVoucherChargeReconciliationDto>[] => [
  {
    header: 'Folio Conciliación',
    accessor: (r) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)] font-mono">{r.reconciliationFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(r.evaluatedAtUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    header: 'Vale Emitido',
    accessor: (r) => (
      <div>
        <div className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{r.fuelVoucherFolio}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">${r.voucherAmount.toFixed(2)}</div>
      </div>
    ),
  },
  {
    header: 'Carga Estación',
    accessor: (r) => (
      <div>
        <div className="font-semibold text-[var(--vtx-semanticWarnText)] font-mono">{r.fuelChargeFolio}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">${r.chargedAmount.toFixed(2)}</div>
      </div>
    ),
  },
  {
    header: 'L. Vale vs Carga',
    accessor: (r) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {r.voucherLiters} L / {r.chargedLiters} L
      </span>
    ),
  },
  {
    header: 'Varianza Litros',
    accessor: (r) => (
      <span className={`font-bold ${r.literVariance > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        {r.literVariance > 0 ? `+${r.literVariance.toFixed(1)}` : r.literVariance.toFixed(1)} L
      </span>
    ),
  },
  {
    header: 'Varianza Importe',
    accessor: (r) => (
      <span className={`font-bold ${r.amountVariance > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        ${r.amountVariance.toFixed(2)}
      </span>
    ),
  },
  {
    header: 'Cargo Operador',
    accessor: (r) => (
      <VortexStatusBadge status={r.chargeToDriver ? 'crit' : 'ok'}>
        {r.chargeToDriver ? `Sí: $${r.amountChargedToDriver.toFixed(2)}` : 'No'}
      </VortexStatusBadge>
    ),
  },
  {
    header: 'Estatus',
    accessor: (r) => getReconciliationStatusBadge(r.status),
  },
  {
    header: 'Auditor',
    accessor: (r) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div>{r.evaluatedBy}</div>
        {r.discrepancyReason && <div className="text-[var(--vtx-textMuted)] italic truncate max-w-xs">{r.discrepancyReason}</div>}
      </div>
    ),
  },
];

export const getLayoutsColumns = (): VortexDataTableColumn<FuelLayoutImportBatchDto>[] => [
  {
    header: 'Lote',
    accessor: (b) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)] font-mono">{b.batchFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(b.processedAtUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    header: 'Proveedor',
    accessor: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{getProviderName(b.providerType)}</span>,
  },
  {
    header: 'Archivo Origen',
    accessor: (b) => <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">{b.originalFileName}</span>,
  },
  {
    header: 'Registros',
    accessor: (b) => <span className="font-bold text-[var(--vtx-textPrimary)]">{b.totalRecords}</span>,
  },
  {
    header: 'Litros Totales',
    accessor: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.totalLiters.toLocaleString()} L</span>,
  },
  {
    header: 'Monto Total',
    accessor: (b) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${b.totalAmount.toFixed(2)}</span>,
  },
  {
    header: 'Conciliados vs Pendientes',
    accessor: (b) => (
      <div className="text-xs text-center">
        <span className="text-[var(--vtx-semanticOkText)] font-bold">{b.matchedRecords}</span>
        <span className="text-[var(--vtx-textMuted)]"> / </span>
        <span className="text-[var(--vtx-semanticWarnText)] font-bold">{b.unmatchedRecords}</span>
      </div>
    ),
  },
  {
    header: 'Estatus',
    accessor: (b) => (
      <VortexStatusBadge status={b.status === 'PROCESADO' || b.status === '1' ? 'ok' : 'warn'}>
        {b.status}
      </VortexStatusBadge>
    ),
  },
  {
    header: 'Procesado Por',
    accessor: (b) => <span className="text-xs text-[var(--vtx-textSecondary)]">{b.processedBy}</span>,
  },
];

export const getDispersionColumns = (
  state: FuelAndDieselState
): VortexDataTableColumn<FuelChargeDto>[] => [
  {
    header: 'Selección',
    accessor: (c) => {
      const isEligible = c.status === 2 || c.status === 3;
      const isSelected = state.selectedChargesForDispersion.includes(c.id);
      return (
        <VortexCheckbox
          checked={isSelected}
          disabled={!isEligible}
          onChange={(checked) => {
            if (checked) {
              state.setSelectedChargesForDispersion([...state.selectedChargesForDispersion, c.id]);
            } else {
              state.setSelectedChargesForDispersion(
                state.selectedChargesForDispersion.filter((id) => id !== c.id)
              );
            }
          }}
        />
      );
    },
  },
  {
    header: 'Folio Carga',
    accessor: (c) => (
      <div className="font-semibold text-[var(--vtx-textPrimary)] font-mono">
        {c.folio}
        <div className="text-xs text-[var(--vtx-textMuted)] font-sans">Ticket: {c.ticketNumber}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    accessor: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.unitCode}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{c.driverFullName}</div>
      </div>
    ),
  },
  {
    header: 'Viaje',
    accessor: (c) => (
      <span className="text-xs font-mono text-[var(--vtx-semanticCryoText)]">{c.tripFolio || 'VIAJE-2026-00401'}</span>
    ),
  },
  {
    header: 'Litros',
    accessor: (c) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">{c.litersCharged.toLocaleString()} L</span>
    ),
  },
  {
    header: 'Monto Total',
    accessor: (c) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">${c.totalAmount.toFixed(2)}</span>
    ),
  },
  {
    header: 'Estatus',
    accessor: (c) => getChargeStatusBadge(c.status),
  },
  {
    header: 'Dispersión',
    accessor: (c) =>
      c.status === 4 ? (
        <span className="text-[var(--vtx-semanticCryoText)] font-mono font-semibold text-xs">{c.settlementFolio}</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] italic text-xs">No dispersado</span>
      ),
  },
];
