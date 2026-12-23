import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  FuelDispensationReconciliationDto,
  ManeuverYardVoucherDto,
  FuelCardVoucherAuditLogDto,
} from '../../types/modular-engine';
import type { FuelCardAndDieselVoucherOperations } from './useFuelCardAndDieselVoucherOperations';

export const getReconciliationColumns = (): VortexDataTableColumn<FuelDispensationReconciliationDto>[] => [
  {
    key: 'folio',
    header: 'Folio Conciliación',
    render: (r: FuelDispensationReconciliationDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.folio}</span>
        <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(r.createdAtUtc).toLocaleDateString('es-MX')}</div>
      </div>
    ),
  },
  {
    key: 'voucherUuid',
    header: 'Vale / CFDI UUID',
    render: (r: FuelDispensationReconciliationDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-semanticWarnText)]">{r.voucherFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{r.fuelInvoiceUuid}</div>
      </div>
    ),
  },
  {
    key: 'vendor',
    header: 'Proveedor / Gasolinera',
    render: (r: FuelDispensationReconciliationDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{r.vendorName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">RFC: {r.vendorRfc}</div>
      </div>
    ),
  },
  {
    key: 'invoicedLiters',
    header: 'Litros Facturados',
    align: 'right',
    render: (r: FuelDispensationReconciliationDto) => (
      <span className="font-medium">{r.invoicedLiters.toLocaleString('es-MX')} L</span>
    ),
  },
  {
    key: 'variance',
    header: 'Varianza Litros',
    align: 'right',
    render: (r: FuelDispensationReconciliationDto) => (
      <span className={`font-semibold ${r.volumeVarianceLiters > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        {r.volumeVarianceLiters > 0 ? `+${r.volumeVarianceLiters.toFixed(2)} L` : `${r.volumeVarianceLiters.toFixed(2)} L`}
      </span>
    ),
  },
  {
    key: 'total',
    header: 'Monto Factura',
    align: 'right',
    render: (r: FuelDispensationReconciliationDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${r.invoicedTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (r: FuelDispensationReconciliationDto) => <VortexStatusBadge status={r.reconciliationStatus} />,
  },
];

export const getManeuverColumns = (
  ops: FuelCardAndDieselVoucherOperations
): VortexDataTableColumn<ManeuverYardVoucherDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (m: ManeuverYardVoucherDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{m.folio}</span>
        <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(m.voucherDateUtc).toLocaleDateString('es-MX')}</div>
      </div>
    ),
  },
  {
    key: 'crew',
    header: 'Ubicación / Cuadrilla',
    render: (m: ManeuverYardVoucherDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{m.crewLeaderName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{m.yardOrStationLocation}</div>
      </div>
    ),
  },
  {
    key: 'category',
    header: 'Categoría',
    render: (m: ManeuverYardVoucherDto) => (
      <span className="px-2 py-0.5 text-xs font-medium rounded-md bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
        {m.maneuverCategory}
      </span>
    ),
  },
  {
    key: 'description',
    header: 'Concepto',
    render: (m: ManeuverYardVoucherDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)] max-w-xs truncate block" title={m.description}>
        {m.description}
      </span>
    ),
  },
  {
    key: 'rate',
    header: 'Tarifa + IVA',
    align: 'right',
    render: (m: ManeuverYardVoucherDto) => (
      <span className="text-xs">${m.rateAmount.toFixed(2)} + ${m.taxAmount.toFixed(2)}</span>
    ),
  },
  {
    key: 'total',
    header: 'Total a Pagar',
    align: 'right',
    render: (m: ManeuverYardVoucherDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${m.totalPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (m: ManeuverYardVoucherDto) => <VortexStatusBadge status={m.status} />,
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (m: ManeuverYardVoucherDto) =>
      m.status === 'EMITIDO' ? (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => ops.handleAuthorizeManeuver(m.id)}
        >
          Autorizar
        </VortexButton>
      ) : null,
  },
];

export const getAuditColumns = (): VortexDataTableColumn<FuelCardVoucherAuditLogDto>[] => [
  {
    key: 'date',
    header: 'Fecha Evento',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="text-[var(--vtx-textMuted)] font-mono text-xs">
        {new Date(a.eventTimestampUtc).toLocaleString('es-MX')}
      </span>
    ),
  },
  {
    key: 'entity',
    header: 'Entidad / Folio',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        <span className="font-sans text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] mr-1.5">
          {a.entityType}
        </span>
        {a.folio}
      </span>
    ),
  },
  {
    key: 'action',
    header: 'Acción',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="font-sans font-medium text-[var(--vtx-semanticWarnText)]">{a.actionType}</span>
    ),
  },
  {
    key: 'user',
    header: 'Usuario',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="font-sans text-[var(--vtx-textSecondary)]">{a.performedByUser}</span>
    ),
  },
  {
    key: 'digest',
    header: 'Sello Criptográfico',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)] truncate max-w-xs block" title={a.securityVerificationDigest}>
        {a.securityVerificationDigest}
      </span>
    ),
  },
  {
    key: 'details',
    header: 'Detalles',
    render: (a: FuelCardVoucherAuditLogDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)] max-w-xs truncate block" title={a.detailsJson}>
        {a.detailsJson}
      </span>
    ),
  },
];
