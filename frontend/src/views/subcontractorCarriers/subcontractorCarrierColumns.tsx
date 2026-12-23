import {
  SubcontractorCarrierDto,
  SubcontractorTripAgreementDto,
  SubcontractorTripAdvanceDto,
} from '../../types/modular-engine';
import {
  type VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import { formatCurrency } from './types';

export const createCarrierColumns = (
  onSelectBank: (id: number) => void,
  onAssignVehicle: (id: number) => void
): VortexDataTableColumn<SubcontractorCarrierDto>[] => [
  {
    id: 'code',
    header: 'Código',
    accessor: (c: SubcontractorCarrierDto) => (
      <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{c.code}</span>
    ),
  },
  {
    id: 'legalName',
    header: 'Razón Social',
    accessor: (c: SubcontractorCarrierDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.legalName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.tradeName}</div>
      </div>
    ),
  },
  {
    id: 'rfc',
    header: 'RFC SAT',
    accessor: (c: SubcontractorCarrierDto) => (
      <span className="font-mono text-xs">{c.rfc}</span>
    ),
  },
  {
    id: 'sctPermit',
    header: 'Permiso SCT',
    accessor: (c: SubcontractorCarrierDto) => (
      <span className="inline-block px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded text-xs">
        {c.sctPermitType || 'TPAF01'}: {c.sctPermitNumber || 'S/N'}
      </span>
    ),
  },
  {
    id: 'allowsAdvances',
    header: 'Anticipos',
    align: 'center',
    accessor: (c: SubcontractorCarrierDto) => (
      <span
        className={
          c.allowsAdvances
            ? 'text-[var(--vtx-semanticOkText)] font-semibold text-xs'
            : 'text-[var(--vtx-semanticCritText)] font-semibold text-xs'
        }
      >
        {c.allowsAdvances ? 'Sí' : 'No'}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: () => (
      <VortexStatusBadge status="ACTIVE">Activo</VortexStatusBadge>
    ),
  },
  {
    id: 'bankAccounts',
    header: 'Cuentas Bancarias',
    align: 'center',
    accessor: (c: SubcontractorCarrierDto) => (
      <VortexButton
        size="xs"
        variant="ghost"
        onClick={() => onSelectBank(c.id)}
      >
        Ver Cuentas ({c.bankAccountsCount})
      </VortexButton>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    accessor: (c: SubcontractorCarrierDto) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onAssignVehicle(c.id)}
      >
        Asignar Unidad
      </VortexButton>
    ),
  },
];

export const createAgreementColumns = (
  onSelectAgreementForAdvances: (id: number) => void,
  onReconcile: (agreement: SubcontractorTripAgreementDto) => void
): VortexDataTableColumn<SubcontractorTripAgreementDto>[] => [
  {
    id: 'orderFolio',
    header: 'Folio Pedido',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{a.orderFolio}</span>
    ),
  },
  {
    id: 'carrierName',
    header: 'Permisionario',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{a.carrierName}</div>
        <div className="text-xs font-mono text-[var(--vtx-textMuted)]">{a.carrierRfc}</div>
      </div>
    ),
  },
  {
    id: 'routeDescription',
    header: 'Ruta',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{a.routeDescription}</span>
    ),
  },
  {
    id: 'freightSubtotal',
    header: 'Subtotal',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs">{formatCurrency(a.freightSubtotal)}</span>
    ),
  },
  {
    id: 'vatAmount',
    header: 'IVA (16%)',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{formatCurrency(a.vatAmount)}</span>
    ),
  },
  {
    id: 'vatRetentionAmount',
    header: 'Ret. 4% IVA',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticCritText)] font-semibold">
        -{formatCurrency(a.vatRetentionAmount)}
      </span>
    ),
  },
  {
    id: 'totalAgreedAmount',
    header: 'Total Convenio',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">
        {formatCurrency(a.totalAgreedAmount)}
      </span>
    ),
  },
  {
    id: 'advancesPaidAmount',
    header: 'Anticipos',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)]">
        {formatCurrency(a.advancesPaidAmount)}
      </span>
    ),
  },
  {
    id: 'pendingBalanceAmount',
    header: 'Saldo Pend.',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCritText)]">
        {formatCurrency(a.pendingBalanceAmount)}
      </span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <div className="flex items-center justify-center gap-1">
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onSelectAgreementForAdvances(a.id)}
        >
          Anticipos
        </VortexButton>
        <VortexButton
          size="xs"
          variant="primary"
          onClick={() => onReconcile(a)}
        >
          Conciliar
        </VortexButton>
      </div>
    ),
  },
];

export const createAdvanceColumns = (
  onAuthorize: (id: number) => void
): VortexDataTableColumn<SubcontractorTripAdvanceDto>[] => [
  {
    id: 'id',
    header: 'ID Anticipo',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">#{adv.id}</span>
    ),
  },
  {
    id: 'orderFolio',
    header: 'Pedido',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="font-medium text-[var(--vtx-semanticCryoText)] font-mono">{adv.orderFolio}</span>
    ),
  },
  {
    id: 'concept',
    header: 'Concepto',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{adv.concept}</span>
    ),
  },
  {
    id: 'disbursementMethod',
    header: 'Método Dispersión',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] rounded font-mono text-[var(--vtx-textSecondary)] text-xs">
        {adv.disbursementMethod} ({adv.bankReference})
      </span>
    ),
  },
  {
    id: 'amount',
    header: 'Importe',
    align: 'right',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="font-bold font-mono text-[var(--vtx-semanticWarnText)] text-xs">
        {formatCurrency(adv.amount)}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <VortexStatusBadge status={adv.status === 2 ? 'ACTIVE' : 'WARNING'}>
        {adv.status === 2 ? 'Autorizado / Dispersado' : 'Solicitado'}
      </VortexStatusBadge>
    ),
  },
  {
    id: 'authorizedByUser',
    header: 'Autorizado Por',
    align: 'center',
    accessor: (adv: SubcontractorTripAdvanceDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">{adv.authorizedByUser || 'Pendiente'}</span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    accessor: (adv: SubcontractorTripAdvanceDto) =>
      adv.status === 1 ? (
        <VortexButton
          size="xs"
          variant="primary"
          onClick={() => onAuthorize(adv.id)}
        >
          Autorizar SPEI
        </VortexButton>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Completado</span>
      ),
  },
];

export const reconciliationColumns: VortexDataTableColumn<SubcontractorTripAgreementDto>[] = [
  {
    id: 'orderFolio',
    header: 'Pedido',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{a.orderFolio}</span>
    ),
  },
  {
    id: 'carrierName',
    header: 'Permisionario',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{a.carrierName}</span>
    ),
  },
  {
    id: 'totalAgreedAmount',
    header: 'Monto Convenido',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs font-semibold text-[var(--vtx-textPrimary)]">
        {formatCurrency(a.totalAgreedAmount)}
      </span>
    ),
  },
  {
    id: 'providerInvoiceUuid',
    header: 'UUID SAT Factura',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
        {a.providerInvoiceUuid || 'Sin factura asignada'}
      </span>
    ),
  },
  {
    id: 'providerInvoiceAmount',
    header: 'Monto Facturado',
    align: 'right',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="font-mono text-xs">
        {a.providerInvoiceAmount ? formatCurrency(a.providerInvoiceAmount) : '-'}
      </span>
    ),
  },
  {
    id: 'reconciliationStatus',
    header: 'Estatus Conciliación',
    align: 'center',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <VortexStatusBadge status={a.isReconciled ? 'ACTIVE' : 'NEUTRAL'}>
        {a.isReconciled ? 'Conciliado SAT' : 'Pendiente Factura'}
      </VortexStatusBadge>
    ),
  },
  {
    id: 'reconciledAtUtc',
    header: 'Fecha Conciliado',
    align: 'center',
    accessor: (a: SubcontractorTripAgreementDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {a.reconciledAtUtc ? new Date(a.reconciledAtUtc).toLocaleDateString('es-MX') : '-'}
      </span>
    ),
  },
];
