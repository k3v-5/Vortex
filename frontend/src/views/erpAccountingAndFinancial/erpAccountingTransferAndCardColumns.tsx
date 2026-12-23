import {
  InterAccountFundTransferDto,
  FinancialBillingCutoffDto,
  LogisticsAgingBalanceItemDto,
  CorporateExpenseCardDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

export const transfersColumns: VortexDataTableColumn<InterAccountFundTransferDto>[] = [
  {
    header: 'Folio Transferencia',
    key: 'transferFolio',
    render: (t) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{t.transferFolio}</span>,
  },
  {
    header: 'Cuenta Origen',
    key: 'sourceAccountNumber',
    render: (t) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.sourceAccountNumber}</span>,
  },
  {
    header: 'Cuenta Destino',
    key: 'destinationAccountNumber',
    render: (t) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.destinationAccountNumber}</span>,
  },
  {
    header: 'Importe MXN',
    key: 'transferAmountMxn',
    align: 'right',
    render: (t) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${t.transferAmountMxn.toLocaleString()}</span>,
  },
  {
    header: 'Referencia Bancaria',
    key: 'bankingReference',
    render: (t) => <span className="font-mono text-xs">{t.bankingReference}</span>,
  },
  {
    header: 'Autorizado Por',
    key: 'authorizationUser',
    render: (t) => <span className="text-xs">{t.authorizationUser}</span>,
  },
  {
    header: 'Estatus',
    key: 'status',
    align: 'center',
    render: (t) => <VortexStatusBadge status={t.status} />,
  },
];

export const cutoffsColumns: VortexDataTableColumn<FinancialBillingCutoffDto>[] = [
  {
    header: 'Folio Corte',
    key: 'cutoffFolio',
    render: (c) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{c.cutoffFolio}</span>,
  },
  {
    header: 'Tipo',
    key: 'cutoffType',
    render: (c) => <span className="text-xs">{c.cutoffType}</span>,
  },
  {
    header: 'Fecha',
    key: 'cutoffDateUtc',
    render: (c) => <span className="text-xs">{new Date(c.cutoffDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Órdenes / Viajes',
    key: 'totalOrdersCount',
    align: 'center',
    render: (c) => <span className="font-mono">{c.totalOrdersCount}</span>,
  },
  {
    header: 'Facturado MXN',
    key: 'totalBilledMxn',
    align: 'right',
    render: (c) => <span className="font-mono font-medium">${c.totalBilledMxn.toLocaleString()}</span>,
  },
  {
    header: 'Cobrado MXN',
    key: 'totalCollectedMxn',
    align: 'right',
    render: (c) => <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">${c.totalCollectedMxn.toLocaleString()}</span>,
  },
  {
    header: 'Saldo Pendiente',
    key: 'pendingBalanceMxn',
    align: 'right',
    render: (c) => <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">${c.pendingBalanceMxn.toLocaleString()}</span>,
  },
  {
    header: 'Estatus',
    key: 'status',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.status} />,
  },
];

export const agingBalancesColumns: VortexDataTableColumn<LogisticsAgingBalanceItemDto>[] = [
  {
    header: 'Cliente',
    key: 'clientName',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.clientName}</span>,
  },
  {
    header: 'Factura',
    key: 'invoiceFolio',
    render: (item) => <span className="font-mono text-xs">{item.invoiceFolio}</span>,
  },
  {
    header: 'Vencimiento',
    key: 'dueDateUtc',
    render: (item) => <span className="text-xs">{new Date(item.dueDateUtc).toLocaleDateString()}</span>,
  },
  {
    header: 'Importe Facturado',
    key: 'totalAmountMxn',
    align: 'right',
    render: (item) => <span className="font-mono">${item.totalAmountMxn.toLocaleString()}</span>,
  },
  {
    header: 'Saldo Actual',
    key: 'currentBalanceMxn',
    align: 'right',
    render: (item) => <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">${item.currentBalanceMxn.toLocaleString()}</span>,
  },
  {
    header: 'Días Vencidos',
    key: 'daysOverdue',
    align: 'center',
    render: (item) => <span className="font-mono font-semibold">{item.daysOverdue}</span>,
  },
  {
    header: 'Rango Antigüedad',
    key: 'agingBucket',
    align: 'center',
    render: (item) => (
      <span className={`px-2 py-0.5 rounded text-xs font-semibold ${item.daysOverdue > 60 ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : item.daysOverdue > 30 ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'}`}>
        {item.agingBucket}
      </span>
    ),
  },
];

export function getExpenseCardsColumns(
  onAssignCard: (card: CorporateExpenseCardDto) => void
): VortexDataTableColumn<CorporateExpenseCardDto>[] {
  return [
    {
      header: 'Número Tarjeta',
      key: 'cardNumberMasked',
      render: (card) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{card.cardNumberMasked}</span>,
    },
    {
      header: 'Emisor / Proveedor',
      key: 'bankOrVendorName',
      render: (card) => <span className="text-[var(--vtx-textPrimary)] font-medium">{card.bankOrVendorName}</span>,
    },
    {
      header: 'Tipo Tarjeta',
      key: 'cardType',
      render: (card) => <span className="text-xs">{card.cardType}</span>,
    },
    {
      header: 'Límite Crédito',
      key: 'creditLimitMxn',
      align: 'right',
      render: (card) => <span className="font-mono font-medium">${card.creditLimitMxn.toLocaleString()}</span>,
    },
    {
      header: 'Saldo Utilizado',
      key: 'currentBalanceMxn',
      align: 'right',
      render: (card) => <span className="font-mono font-medium text-[var(--vtx-semanticWarnText)]">${card.currentBalanceMxn.toLocaleString()}</span>,
    },
    {
      header: 'Operador / Empleado Asignado',
      key: 'assignedEmployeeName',
      render: (card) => (
        <span className="text-sm text-[var(--vtx-textPrimary)]">
          {card.assignedEmployeeName || <span className="text-[var(--vtx-textMuted)] italic">Sin Asignar</span>}
        </span>
      ),
    },
    {
      header: 'Estatus',
      key: 'status',
      align: 'center',
      render: (card) => <VortexStatusBadge status={card.status} />,
    },
    {
      header: 'Acción',
      key: 'actions',
      align: 'right',
      render: (card) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onAssignCard(card)}
        >
          Asignar
        </VortexButton>
      ),
    },
  ];
}
