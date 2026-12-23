import { CustomerPaymentApplicationItem } from '../../types/modular-engine';

interface CustomerPaymentColumnParams {
  tokens: any;
}

export const getCustomerPaymentColumns = ({ tokens }: CustomerPaymentColumnParams) => [
  {
    key: 'folio',
    header: 'Folio / Fecha',
    render: (app: CustomerPaymentApplicationItem) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.accentPrimary }}>
          {app.applicationFolio}
        </div>
        <div className="text-[11px]" style={{ color: tokens.textSecondary }}>
          {new Date(app.paymentDateUtc).toLocaleDateString()}
        </div>
      </div>
    ),
  },
  {
    key: 'customer',
    header: 'Cliente / Factura',
    render: (app: CustomerPaymentApplicationItem) => (
      <div>
        <div className="font-medium" style={{ color: tokens.textPrimary }}>
          {app.customerName}
        </div>
        <div className="text-[11px] font-mono" style={{ color: tokens.textSecondary }}>
          Factura: {app.invoiceFolio}
        </div>
      </div>
    ),
  },
  {
    key: 'previousBalance',
    header: 'Saldo Anterior',
    align: 'right' as const,
    render: (app: CustomerPaymentApplicationItem) => (
      <span style={{ color: tokens.textSecondary }}>
        ${app.previousBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'amountApplied',
    header: 'Importe Aplicado',
    align: 'right' as const,
    render: (app: CustomerPaymentApplicationItem) => (
      <span className="font-bold" style={{ color: tokens.semanticOkText }}>
        ${app.amountApplied.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'remainingBalance',
    header: 'Saldo Restante',
    align: 'right' as const,
    render: (app: CustomerPaymentApplicationItem) => (
      <span className="font-medium" style={{ color: tokens.textPrimary }}>
        ${app.remainingBalance.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'installment',
    header: 'Parcialidad',
    align: 'center' as const,
    render: (app: CustomerPaymentApplicationItem) => (
      <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
        #{app.installmentNumber}
      </span>
    ),
  },
  {
    key: 'reference',
    header: 'Referencia',
    align: 'center' as const,
    render: (app: CustomerPaymentApplicationItem) => (
      <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
        {app.referenceOrTrackingKey || '-'}
      </span>
    ),
  },
];
