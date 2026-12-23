import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  AccountsReceivableInvoiceDto,
  BillingFrequencyRuleDto,
  AgingBucketRange,
} from '../../types/modular-engine';

export const getBucketBadge = (bucket: AgingBucketRange) => {
  switch (bucket) {
    case 'Corriente0a15':
    case 'Corriente16a30':
      return <VortexStatusBadge status="OK" labelOverride={`Al Corriente (${bucket})`} />;
    case 'Vencido1a30':
      return <VortexStatusBadge status="WARN" labelOverride="Vencido 1-30d" />;
    case 'Vencido31a60':
      return <VortexStatusBadge status="WARN" labelOverride="Vencido 31-60d" />;
    case 'Vencido61a90':
      return <VortexStatusBadge status="CRIT" labelOverride="Vencido 61-90d" />;
    case 'VencidoMasDe90':
    case 'IncobrableLitigio':
      return <VortexStatusBadge status="CRIT" labelOverride="Crítico (>90d)" />;
    default:
      return <VortexStatusBadge status="INFO" labelOverride={bucket} />;
  }
};

export function getInvoicesColumns(
  tokens: any,
  onReconcile: (inv: AccountsReceivableInvoiceDto) => void,
  onAddenda: (inv: AccountsReceivableInvoiceDto) => void
): VortexDataTableColumn<AccountsReceivableInvoiceDto>[] {
  return [
    {
      header: 'Folio Factura',
      render: (inv) => (
        <div>
          <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>{inv.invoiceFolio}</span>
          {inv.isCreditBlocked && (
            <span className="block text-[10px] font-bold" style={{ color: tokens.semanticCritText }}>🚫 Crédito Bloqueado</span>
          )}
        </div>
      ),
    },
    {
      header: 'Cliente',
      render: (inv) => (
        <div>
          <span className="font-semibold">{inv.customerName}</span>
          <span className="block text-[10px]" style={{ color: tokens.textMuted }}>{inv.customerCode}</span>
        </div>
      ),
    },
    {
      header: 'POD / Orden',
      render: (inv) => (
        <div>
          <span className="font-mono">{inv.podFolio || 'N/A'}</span>
          <span className="block text-[10px]" style={{ color: tokens.textMuted }}>{inv.assignmentOrderFolio}</span>
        </div>
      ),
    },
    {
      header: 'Vencimiento',
      render: (inv) => (
        <div>
          <span>{new Date(inv.dueDateUtc).toLocaleDateString('es-MX')}</span>
          {inv.overdueDaysCount > 0 && (
            <span className="block text-[10px] font-bold" style={{ color: tokens.semanticCritText }}>{inv.overdueDaysCount} días vencida</span>
          )}
        </div>
      ),
    },
    {
      header: 'Importe Total',
      align: 'right',
      render: (inv) => (
        <span className="font-mono font-bold">
          ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Saldo Insoluto',
      align: 'right',
      render: (inv) => (
        <span className="font-mono font-black" style={{ color: tokens.semanticCritText }}>
          ${inv.outstandingBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Cubeta Aging',
      align: 'center',
      render: (inv) => getBucketBadge(inv.agingBucket),
    },
    {
      header: 'Addenda',
      align: 'center',
      render: (inv) => (
        inv.hasRetailAddenda ? (
          <VortexStatusBadge status="CRYO" labelOverride={inv.addendaType || 'Retail'} />
        ) : (
          <span className="text-[10px]" style={{ color: tokens.textMuted }}>Sin Addenda</span>
        )
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (inv) => (
        <div className="flex gap-1.5 justify-center">
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onReconcile(inv)}
          >
            Cobrar
          </VortexButton>
          <VortexButton
            size="xs"
            variant="ghost"
            onClick={() => onAddenda(inv)}
          >
            Addenda
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getBillingRulesColumns(tokens: any): VortexDataTableColumn<BillingFrequencyRuleDto>[] {
  return [
    {
      header: 'Cliente',
      render: (r) => (
        <div>
          <span className="font-semibold">{r.customerName}</span>
          <span className="block text-[10px] font-mono" style={{ color: tokens.textMuted }}>{r.customerCode}</span>
        </div>
      ),
    },
    {
      header: 'Frecuencia',
      render: (r) => <VortexStatusBadge status="CRYO" labelOverride={r.frequency} />,
    },
    {
      header: 'Día de Corte',
      align: 'center',
      render: (r) => <span className="font-mono font-bold">Día {r.consolidationCutoffDay}</span>,
    },
    {
      header: 'Addenda Automática',
      align: 'center',
      render: (r) => (
        r.generateMassiveAddendas ? (
          <span className="font-bold" style={{ color: tokens.semanticOkText }}>Sí ({r.preferredAddendaType})</span>
        ) : (
          <span style={{ color: tokens.textMuted }}>No</span>
        )
      ),
    },
    {
      header: 'Requiere POD Físico',
      align: 'center',
      render: (r) => (
        r.requiresPodPhysicalRelease ? (
          <VortexStatusBadge status="WARN" labelOverride="Obligatorio" />
        ) : (
          <span style={{ color: tokens.textMuted }}>Opcional</span>
        )
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: () => <VortexStatusBadge status="OK" labelOverride="Activa" />,
    },
  ];
}
