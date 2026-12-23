import { Receipt, CreditCard } from 'lucide-react';
import { VortexStatusBadge, VortexThemeTokens } from '../../components/vortex';
import {
  VendorInvoiceItem,
  VendorPaymentScheduleItem,
} from '../../types/modular-engine';

export function createInvoiceColumns(
  tokens: VortexThemeTokens,
  t: (key: string, defaultVal?: string) => string
) {
  return [
    {
      key: 'invoiceNumber',
      header: t('accountsPayable.col.invoice', 'Factura / UUID'),
      render: (inv: VendorInvoiceItem) => (
        <div className="font-medium">
          <div className="flex items-center gap-1.5" style={{ color: tokens.textPrimary }}>
            <Receipt className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
            <span>{inv.invoiceNumber}</span>
          </div>
          <div className="text-[11px] font-mono truncate max-w-[180px]" style={{ color: tokens.textSecondary }}>
            {inv.uuid}
          </div>
          {inv.contraReciboFolio && (
            <span
              className="text-[10px] px-1.5 py-0.2 rounded font-mono mt-1 inline-block"
              style={{
                backgroundColor: tokens.bgElevated,
                color: tokens.accentPrimary,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              CR: {inv.contraReciboFolio}
            </span>
          )}
        </div>
      ),
    },
    {
      key: 'vendorLegalName',
      header: t('accountsPayable.col.vendor', 'Proveedor / RFC'),
      render: (inv: VendorInvoiceItem) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>{inv.vendorLegalName}</div>
          <div className="text-[11px] font-mono" style={{ color: tokens.textSecondary }}>{inv.vendorRfc}</div>
          <div className="text-[10px]" style={{ color: tokens.textSecondary }}>{inv.expenseCategory}</div>
        </div>
      ),
    },
    {
      key: 'subtotal',
      header: t('accountsPayable.col.subtotal', 'Subtotal / Retenciones'),
      render: (inv: VendorInvoiceItem) => (
        <div className="text-[11px]">
          <div style={{ color: tokens.textPrimary }}>
            Subtotal: ${inv.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div style={{ color: tokens.textSecondary }}>
            IVA (16%): ${inv.vatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          {inv.vatRetentionAmount > 0 && (
            <div style={{ color: tokens.semanticWarnText }} className="font-medium">
              - 4% Ret. IVA: ${inv.vatRetentionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </div>
          )}
          {inv.incomeTaxRetentionAmount > 0 && (
            <div style={{ color: tokens.semanticCritText }} className="font-medium">
              - 1.25% Ret. ISR: ${inv.incomeTaxRetentionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </div>
          )}
        </div>
      ),
    },
    {
      key: 'totalAmount',
      header: t('accountsPayable.col.total', 'Total Neto'),
      align: 'right' as const,
      render: (inv: VendorInvoiceItem) => (
        <div>
          <div className="font-bold text-sm" style={{ color: tokens.textPrimary }}>
            ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div className="text-[11px]" style={{ color: tokens.textSecondary }}>
            Saldo: ${inv.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
        </div>
      ),
    },
    {
      key: 'isThreeWayMatched',
      header: t('accountsPayable.col.threeWay', 'Cotejo 3-Way'),
      render: (inv: VendorInvoiceItem) => (
        <div>
          <VortexStatusBadge
            status={inv.isThreeWayMatched ? 'ACTIVE' : 'WARNING'}
            labelOverride={inv.isThreeWayMatched ? 'Conciliado' : 'Discrepancia'}
            size="sm"
          />
          <div className="text-[10px] truncate max-w-[130px] mt-0.5" style={{ color: tokens.textSecondary }} title={inv.matchingNotes}>
            {inv.matchingNotes}
          </div>
        </div>
      ),
    },
    {
      key: 'isSatCompliant',
      header: t('accountsPayable.col.sat32d', 'Opinión SAT 32-D'),
      render: (inv: VendorInvoiceItem) => (
        <VortexStatusBadge
          status={inv.isSatCompliant ? 'ACTIVE' : 'INACTIVE'}
          labelOverride={inv.isSatCompliant ? '32-D Positiva' : 'Opinión Negativa'}
          size="sm"
        />
      ),
    },
    {
      key: 'status',
      header: t('common.status', 'Estatus'),
      align: 'center' as const,
      render: (inv: VendorInvoiceItem) => (
        <VortexStatusBadge
          status={inv.status}
          size="sm"
        />
      ),
    },
    {
      key: 'dueDateUtc',
      header: t('accountsPayable.col.dueDate', 'Fecha Vencimiento'),
      render: (inv: VendorInvoiceItem) => (
        <div className="font-mono text-[11px]" style={{ color: tokens.textPrimary }}>
          {new Date(inv.dueDateUtc).toLocaleDateString()}
          <div className="text-[10px]" style={{ color: tokens.textSecondary }}>
            {inv.creditDays} {t('accountsPayable.creditDays', 'días de crédito')}
          </div>
        </div>
      ),
    },
  ];
}

export function createScheduleColumns(
  tokens: VortexThemeTokens,
  t: (key: string, defaultVal?: string) => string
) {
  return [
    {
      key: 'batchFolio',
      header: t('accountsPayable.col.batchFolio', 'Folio de Lote'),
      render: (sch: VendorPaymentScheduleItem) => (
        <div className="font-mono font-medium" style={{ color: tokens.accentPrimary }}>
          {sch.batchFolio}
          <div className="text-[10px] font-sans" style={{ color: tokens.textSecondary }}>
            Auth: {sch.authorizedBy}
          </div>
        </div>
      ),
    },
    {
      key: 'bankAccountAlias',
      header: t('accountsPayable.col.bankAccount', 'Cuenta Bancaria'),
      render: (sch: VendorPaymentScheduleItem) => (
        <div className="font-medium flex items-center gap-1.5" style={{ color: tokens.textPrimary }}>
          <CreditCard className="w-3.5 h-3.5" style={{ color: tokens.textSecondary }} />
          {sch.bankAccountAlias}
        </div>
      ),
    },
    {
      key: 'scheduledDateUtc',
      header: t('accountsPayable.col.disbursementDate', 'Fecha Dispersión'),
      render: (sch: VendorPaymentScheduleItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {new Date(sch.scheduledDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'totalVendorsCount',
      header: t('accountsPayable.col.vendorsInvoices', 'Proveedores / Facturas'),
      align: 'center' as const,
      render: (sch: VendorPaymentScheduleItem) => (
        <span
          className="px-2 py-0.5 rounded font-medium text-[11px]"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
          }}
        >
          {sch.totalVendorsCount} prov. / {sch.totalInvoicesCount} fact.
        </span>
      ),
    },
    {
      key: 'totalDisbursementAmountMxn',
      header: t('accountsPayable.col.totalDisbursement', 'Dispersión Total'),
      align: 'right' as const,
      render: (sch: VendorPaymentScheduleItem) => (
        <span className="font-bold text-sm" style={{ color: tokens.textPrimary }}>
          ${sch.totalDisbursementAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      ),
    },
    {
      key: 'status',
      header: t('common.status', 'Estatus'),
      align: 'center' as const,
      render: (sch: VendorPaymentScheduleItem) => (
        <VortexStatusBadge
          status={sch.status}
          size="sm"
        />
      ),
    },
    {
      key: 'bankSpeiBatchReference',
      header: t('accountsPayable.col.speiRef', 'Referencia SPEI'),
      render: (sch: VendorPaymentScheduleItem) => (
        <span className="font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
          {sch.bankSpeiBatchReference || 'PENDIENTE_TRANSMISION'}
        </span>
      ),
    },
  ];
}
