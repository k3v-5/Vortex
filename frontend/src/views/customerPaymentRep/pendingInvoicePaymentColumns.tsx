import { VortexDataTableColumn, VortexInput } from '../../components/vortex';
import { PendingInvoiceForPaymentDto } from '../../types/modular-engine';

export function getPendingInvoicePaymentColumns(
  appliedAmounts: Record<number, number>,
  handleAmountChange: (facturaId: number, val: string) => void
): VortexDataTableColumn<PendingInvoiceForPaymentDto>[] {
  return [
    {
      id: 'factura',
      header: 'Factura',
      render: (inv: PendingInvoiceForPaymentDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCryoText)]">
          {inv.serie}-{inv.folio}
        </span>
      ),
    },
    {
      id: 'fechaEmision',
      header: 'Fecha',
      render: (inv: PendingInvoiceForPaymentDto) => (
        <span className="text-[var(--vtx-textMuted)]">
          {new Date(inv.fechaEmision).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'totalFactura',
      header: 'Total Factura',
      align: 'right',
      render: (inv: PendingInvoiceForPaymentDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${inv.totalFactura.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'saldoInsoluto',
      header: 'Saldo Insoluto',
      align: 'right',
      render: (inv: PendingInvoiceForPaymentDto) => (
        <span className="font-bold text-[var(--vtx-semanticWarnText)]">
          ${inv.saldoInsoluto.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'montoAplicar',
      header: 'Monto a Aplicar ($)',
      align: 'right',
      width: '140px',
      render: (inv: PendingInvoiceForPaymentDto) => (
        <VortexInput
          type="number"
          step="0.01"
          max={inv.saldoInsoluto}
          value={appliedAmounts[inv.facturaId] !== undefined ? String(appliedAmounts[inv.facturaId]) : ''}
          onChange={(val) => handleAmountChange(inv.facturaId, val)}
          placeholder="0.00"
          className="text-right font-semibold"
        />
      ),
    },
  ];
}
