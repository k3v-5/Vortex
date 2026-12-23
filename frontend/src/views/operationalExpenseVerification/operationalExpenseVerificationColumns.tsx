import {
  VortexCopyChip,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataGridColumn, VortexThemeTokens } from '../../components/vortex';
import type {
  ExpenseToVerifyVoucherDto,
  VerifiedExpenseReceiptDto,
} from '../../types/modular-engine';

export const buildVoucherColumns = (
  tokens: VortexThemeTokens
): VortexDataGridColumn<ExpenseToVerifyVoucherDto>[] => [
  {
    key: 'voucherFolio',
    header: 'Folio Vale',
    sortable: true,
    render: (row) => <VortexCopyChip value={row.voucherFolio} tokens={tokens} />,
  },
  {
    key: 'employeeName',
    header: 'Operador / Trabajador',
    sortable: true,
    render: (row) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>
          {row.employeeName}
        </div>
        <div className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          {row.employeeCode} · {row.driverClassificationB1}
        </div>
      </div>
    ),
  },
  {
    key: 'expenseCategory',
    header: 'Categoría / Modalidad',
    sortable: true,
    render: (row) => <VortexStatusBadge status={row.expenseCategory} tokens={tokens} size="sm" />,
  },
  {
    key: 'assignmentOrderFolio',
    header: 'Viaje / Unidad',
    render: (row) => (
      <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
        {row.assignmentOrderFolio || 'SIN_VIAJE'} · {row.unitEcoNumber || 'N/A'}
      </span>
    ),
  },
  {
    key: 'advancedAmount',
    header: 'Anticipo',
    align: 'right',
    sortable: true,
    render: (row) => (
      <span className="font-mono font-bold tabular-nums" style={{ color: tokens.textPrimary }}>
        ${row.advancedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {row.currencyCodeB1}
      </span>
    ),
  },
  {
    key: 'verifiedAmount',
    header: 'Comprobado',
    align: 'right',
    sortable: true,
    render: (row) => (
      <span className="font-mono font-semibold tabular-nums" style={{ color: tokens.semanticOkText }}>
        ${row.verifiedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'pendingBalanceAmount',
    header: 'Saldo por Comprobar',
    align: 'right',
    sortable: true,
    render: (row) => (
      <span
        className="font-mono font-bold tabular-nums"
        style={{
          color: row.pendingBalanceAmount > 0 ? tokens.semanticWarnText : tokens.semanticOkText,
        }}
      >
        ${row.pendingBalanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.status} tokens={tokens} size="sm" />,
  },
];

export const buildReceiptColumns = (
  tokens: VortexThemeTokens
): VortexDataGridColumn<VerifiedExpenseReceiptDto>[] => [
  {
    key: 'receiptFolio',
    header: 'Folio Comprobante',
    sortable: true,
    render: (row) => <VortexCopyChip value={row.receiptFolio} tokens={tokens} />,
  },
  {
    key: 'voucherFolio',
    header: 'Vale Origen',
    render: (row) => (
      <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
        {row.voucherFolio}
      </span>
    ),
  },
  {
    key: 'vendorName',
    header: 'Emisor / RFC',
    render: (row) => (
      <div>
        <div className="font-semibold" style={{ color: tokens.textPrimary }}>
          {row.vendorName}
        </div>
        <div className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          {row.vendorRfc} · {row.documentType} ({row.documentFolio})
        </div>
      </div>
    ),
  },
  {
    key: 'cfdiUuid',
    header: 'UUID SAT CFDI 4.0',
    render: (row) =>
      row.cfdiUuid ? (
        <VortexCopyChip value={row.cfdiUuid} tokens={tokens} />
      ) : (
        <span className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          SIN_UUID
        </span>
      ),
  },
  {
    key: 'matchedKeywordCategory',
    header: 'Clasificación Automática KW',
    align: 'center',
    render: (row) =>
      row.generatedByAutoKeyword && row.matchedKeywordCategory ? (
        <VortexStatusBadge status={row.matchedKeywordCategory} tokens={tokens} size="sm" />
      ) : (
        <span className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          MANUAL
        </span>
      ),
  },
  {
    key: 'netVerifiedAmount',
    header: 'Neto Verificado',
    align: 'right',
    sortable: true,
    render: (row) => (
      <span className="font-mono font-bold tabular-nums" style={{ color: tokens.textPrimary }}>
        ${row.netVerifiedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Dictamen Contable',
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.status} tokens={tokens} size="sm" />,
  },
];
