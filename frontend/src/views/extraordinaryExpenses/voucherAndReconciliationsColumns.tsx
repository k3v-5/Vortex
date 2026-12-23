import type {
  ManeuverVoucherDto,
  ManeuverInvoiceReconciliationDto,
} from './types';
import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';

export const getVoucherStatusBadge = (status: number) => {
  switch (status) {
    case 1:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">Emitido</span>;
    case 2:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">Autorizado Ops</span>;
    case 3:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">Conciliado CXP</span>;
    case 4:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">Cancelado</span>;
    default:
      return <span className="px-2.5 py-0.5 text-xs font-semibold rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">Desconocido</span>;
  }
};

export const getVouchersColumns = (
  onAuthorizeVoucher: (voucherId: number, approved: boolean) => void
): VortexDataTableColumn<ManeuverVoucherDto>[] => [
  {
    header: 'Folio Vale',
    key: 'folio',
    render: (vmn) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{vmn.folio}</span>,
  },
  {
    header: 'Fecha',
    key: 'voucherDateUtc',
    render: (vmn) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(vmn.voucherDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Proveedor de Maniobras',
    key: 'vendorName',
    render: (vmn) => <span className="font-medium text-[var(--vtx-textPrimary)]">{vmn.vendorName}</span>,
  },
  {
    header: 'Unidad / Viaje',
    key: 'unitTrip',
    render: (vmn) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{vmn.tractorUnitCode}</div>
        <div>{vmn.tripFolio || 'Sin viaje'}</div>
      </div>
    ),
  },
  {
    header: 'Operador',
    key: 'driverFullName',
    render: (vmn) => <span className="text-[var(--vtx-textSecondary)]">{vmn.driverFullName}</span>,
  },
  {
    header: 'Importe',
    key: 'amount',
    align: 'right',
    render: (vmn) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${vmn.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    align: 'center',
    render: (vmn) => getVoucherStatusBadge(vmn.status),
  },
  {
    header: 'Patio Base',
    key: 'baseLocationCode',
    render: (vmn) => <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{vmn.baseLocationCode}</span>,
  },
  {
    header: 'Acciones',
    key: 'actions',
    align: 'center',
    render: (vmn) => (
      <>
        {vmn.status === 1 && (
          <div className="flex items-center justify-center gap-1">
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onAuthorizeVoucher(vmn.id, true)}
            >
              Autorizar
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => onAuthorizeVoucher(vmn.id, false)}
            >
              Cancelar
            </VortexButton>
          </div>
        )}
        {vmn.status === 2 && (
          <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold">Listo para conciliar</span>
        )}
        {vmn.status === 3 && (
          <span className="text-xs text-[var(--vtx-textMuted)]">Conciliado</span>
        )}
      </>
    ),
  },
];

export const getReconciliationsColumns = (): VortexDataTableColumn<ManeuverInvoiceReconciliationDto>[] => [
  {
    header: 'Factura CFDI',
    key: 'invoiceFolio',
    render: (rec) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{rec.invoiceFolio}</span>,
  },
  {
    header: 'UUID Fiscal',
    key: 'invoiceFiscalUuid',
    render: (rec) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)] truncate max-w-xs block">{rec.invoiceFiscalUuid || 'Sin UUID'}</span>,
  },
  {
    header: 'Proveedor',
    key: 'vendorName',
    render: (rec) => <span className="font-medium text-[var(--vtx-textPrimary)]">{rec.vendorName}</span>,
  },
  {
    header: 'Vale Maniobra',
    key: 'maneuverVoucherFolio',
    render: (rec) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{rec.maneuverVoucherFolio}</span>,
  },
  {
    header: 'Monto Factura',
    key: 'invoiceTotalAmount',
    align: 'right',
    render: (rec) => <span className="font-semibold text-[var(--vtx-textPrimary)]">${rec.invoiceTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Monto Vale',
    key: 'voucherAmount',
    align: 'right',
    render: (rec) => <span className="text-[var(--vtx-textSecondary)]">${rec.voucherAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Varianza',
    key: 'varianceAmount',
    align: 'right',
    render: (rec) => (
      <span className={`font-bold ${rec.varianceAmount > 0 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        ${rec.varianceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    align: 'center',
    render: () => <VortexStatusBadge status="CONCILIADO" />,
  },
  {
    header: 'Conciliado Por',
    key: 'reconciledByUser',
    render: (rec) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div>{rec.reconciledByUser}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{new Date(rec.reconciliationDateUtc).toLocaleDateString('es-MX')}</div>
      </div>
    ),
  },
];
