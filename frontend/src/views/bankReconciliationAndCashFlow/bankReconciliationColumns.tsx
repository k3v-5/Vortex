import { Eye, Zap, Lock, TrendingUp, TrendingDown } from 'lucide-react';
import {
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  BankReconciliationRecordItem,
  BankStatementItem,
} from '../../types/modular-engine';

export { createWeeklyBreakdownColumns, createForecastColumns } from './cashFlowForecastColumns';

export function createRecordColumns(
  tokens: any,
  onDetail: (rec: BankReconciliationRecordItem) => void,
  onAutoMatch: (id: number) => void,
  onClose: (rec: BankReconciliationRecordItem) => void
) {
  return [
    {
      key: 'folio',
      header: 'Folio',
      render: (rec: BankReconciliationRecordItem) => (
        <span className="font-mono font-semibold" style={{ color: tokens.accentPrimary }}>
          {rec.folio}
        </span>
      ),
    },
    {
      key: 'bankAccountAlias',
      header: 'Cuenta Bancaria',
      render: (rec: BankReconciliationRecordItem) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>{rec.bankAccountAlias}</div>
          <div className="text-[10px]" style={{ color: tokens.textSecondary }}>Cuenta N.° {rec.bankAccountId}</div>
        </div>
      ),
    },
    {
      key: 'period',
      header: 'Periodo',
      render: (rec: BankReconciliationRecordItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>
          {rec.periodYear}-{String(rec.periodMonth).padStart(2, '0')}
        </span>
      ),
    },
    {
      key: 'finalStatementBalance',
      header: 'Saldo Final Banco',
      align: 'right' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          ${rec.finalStatementBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'finalBookBalance',
      header: 'Saldo Final Libros',
      align: 'right' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          ${rec.finalBookBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'differenceAmount',
      header: 'Diferencia',
      align: 'right' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <span
          className="font-mono font-bold"
          style={{
            color: rec.differenceAmount === 0 ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          ${rec.differenceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'reconciledItemsCount',
      header: 'Partidas Conciliadas',
      align: 'center' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <span
          className="px-2 py-0.5 rounded font-medium text-[11px]"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
          }}
        >
          {rec.reconciledItemsCount} / {rec.totalStatementItemsCount}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <VortexStatusBadge
          status={rec.status}
          size="sm"
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (rec: BankReconciliationRecordItem) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Eye}
            onClick={() => onDetail(rec)}
            tooltip="Ver Detalle y Partidas"
          />
          {rec.status === 'ABIERTO' && (
            <>
              <VortexButton
                variant="secondary"
                size="xs"
                icon={Zap}
                onClick={() => onAutoMatch(rec.id)}
                tooltip="Auto-Conciliar Algorítmicamente"
              >
                Auto-Match
              </VortexButton>
              <VortexButton
                variant="primary"
                size="xs"
                icon={Lock}
                onClick={() => onClose(rec)}
                disabled={rec.differenceAmount !== 0}
                tooltip={rec.differenceAmount !== 0 ? 'Diferencia debe ser $0.00 para cerrar' : 'Cerrar Expediente'}
              >
                Cerrar
              </VortexButton>
            </>
          )}
        </div>
      ),
    },
  ];
}

export function createStatementColumns(
  tokens: any,
  onManualMatch: (item: BankStatementItem) => void,
  hasRecords: boolean
) {
  return [
    {
      key: 'operationDateUtc',
      header: 'Fecha Operación',
      render: (item: BankStatementItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {item.operationDateUtc.substring(0, 10)}
        </span>
      ),
    },
    {
      key: 'movementType',
      header: 'Tipo',
      render: (item: BankStatementItem) => (
        <span
          className="inline-flex items-center gap-1 font-semibold text-[11px] px-2 py-0.5 rounded-[4px]"
          style={{
            backgroundColor: item.movementType === 'ABONO' ? tokens.semanticOkBg : tokens.semanticCritBg,
            color: item.movementType === 'ABONO' ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          {item.movementType === 'ABONO' ? (
            <TrendingUp className="w-3 h-3" />
          ) : (
            <TrendingDown className="w-3 h-3" />
          )}
          {item.movementType}
        </span>
      ),
    },
    {
      key: 'bankReference',
      header: 'Referencia Bancaria',
      render: (item: BankStatementItem) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          {item.bankReference || '-'}
        </span>
      ),
    },
    {
      key: 'speiTrackingKey',
      header: 'Rastreo SPEI / Cheque',
      render: (item: BankStatementItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.accentPrimary }}>
          {item.speiTrackingKey || item.checkNumber || '-'}
        </span>
      ),
    },
    {
      key: 'concept',
      header: 'Descripción / Contraparte',
      render: (item: BankStatementItem) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>{item.concept}</div>
          {item.counterpartyName && (
            <div className="text-[10px]" style={{ color: tokens.textSecondary }}>{item.counterpartyName}</div>
          )}
        </div>
      ),
    },
    {
      key: 'amount',
      header: 'Monto',
      align: 'right' as const,
      render: (item: BankStatementItem) => (
        <span
          className="font-mono font-bold whitespace-nowrap"
          style={{
            color: item.movementType === 'ABONO' ? tokens.semanticOkText : tokens.textPrimary,
          }}
        >
          ${item.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center' as const,
      render: (item: BankStatementItem) => (
        <VortexStatusBadge
          status={item.status}
          size="sm"
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (item: BankStatementItem) => (
        item.status === 'PENDIENTE' && hasRecords ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onManualMatch(item)}
          >
            Conciliar Manualmente
          </VortexButton>
        ) : null
      ),
    },
  ];
}
