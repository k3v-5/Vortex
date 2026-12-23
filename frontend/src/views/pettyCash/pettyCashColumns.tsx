import {
  FileText,
  Receipt,
  FileCheck2,
  Scale,
  Check,
  X,
  CheckCircle2,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTableColumn,
} from '../../components/vortex';
import { PettyCashTransactionResponseDto } from '../../types/modular-engine';

export const formatCurrency = (amount: number): string => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(amount);
};

export const getTransactionColumns = (
  onSelectDetail: (tx: PettyCashTransactionResponseDto) => void,
  onOpenEvidences: (txId: number) => void,
  onOpenVerifyProof: (tx: PettyCashTransactionResponseDto) => void,
  onOpenReview: (tx: PettyCashTransactionResponseDto) => void,
  onAuthorizeTransaction: (txId: number, action: 'AUTORIZAR' | 'RECHAZAR') => void
): VortexDataTableColumn<PettyCashTransactionResponseDto>[] => [
  {
    header: 'Folio / Fecha',
    accessor: (tx) => (
      <div>
        <div className="font-mono text-[var(--vtx-textPrimary)] font-medium">{tx.transactionFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">
          {new Date(tx.transactionDateUtc).toLocaleDateString('es-MX')}
        </div>
      </div>
    ),
  },
  {
    header: 'Tipo Movimiento',
    accessor: (tx) => (
      <span className={`px-2 py-0.5 rounded-md font-semibold text-[10px] ${
        tx.transactionType === 'VALE_PROVISIONAL'
          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          : tx.transactionType === 'GASTO_COMPROBADO'
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
      }`}>
        {tx.transactionType.replace('_', ' ')}
      </span>
    ),
  },
  {
    header: 'Beneficiario / Proveedor',
    accessor: (tx) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{tx.beneficiaryName}</div>
        {tx.supplierName && (
          <div className="text-[11px] text-[var(--vtx-textMuted)]">
            {tx.supplierName} ({tx.supplierRfc || 'N/A'})
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Concepto & Aplicación',
    accessor: (tx) => (
      <div className="max-w-xs">
        <div className="truncate font-medium text-[var(--vtx-textPrimary)]">{tx.conceptDescription}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] flex items-center gap-1">
          <span>{tx.expenseCategoryName || 'Gasto General'}</span>
          {tx.unitEconomicNumber && (
            <span className="font-mono bg-[var(--vtx-bgSubtle)] px-1 rounded text-[var(--vtx-textSecondary)]">
              {tx.unitEconomicNumber}
            </span>
          )}
        </div>
      </div>
    ),
  },
  {
    header: 'CFDI SAT / UUID',
    accessor: (tx) => (
      tx.cfdiUuid ? (
        <div className="flex items-center gap-1 text-[var(--vtx-semanticOkText)] font-mono text-[11px]">
          <CheckCircle2 className="w-3.5 h-3.5 flex-shrink-0" />
          <span className="truncate max-w-[120px]" title={tx.cfdiUuid}>
            {tx.cfdiUuid.substring(0, 8)}...
          </span>
        </div>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-[11px] italic">Sin CFDI</span>
      )
    ),
  },
  {
    header: 'Subtotal / IVA',
    align: 'right',
    accessor: (tx) => (
      <div>
        <div>{formatCurrency(tx.subtotal)}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">IVA: {formatCurrency(tx.taxAmount)}</div>
      </div>
    ),
  },
  {
    header: 'Total Importe',
    align: 'right',
    accessor: (tx) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">
        {formatCurrency(tx.totalAmount)}
      </span>
    ),
  },
  {
    header: 'Estado',
    align: 'center',
    accessor: (tx) => (
      <span className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${
        tx.status === 'AUTORIZADO'
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          : tx.status === 'COMPROBADO'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : tx.status === 'PENDIENTE_COMPROBAR'
          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          : tx.status === 'EN_REPOSICION'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
      }`}>
        {tx.status.replace('_', ' ')}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    accessor: (tx) => (
      <div className="flex items-center justify-center gap-1">
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onSelectDetail(tx)}
          title="Ver Detalle Completo"
        >
          <FileText className="w-3.5 h-3.5" />
        </VortexButton>
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onOpenEvidences(tx.id)}
          title="Expediente de Evidencias Digitales"
        >
          <Receipt className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
        </VortexButton>
        {tx.status === 'PENDIENTE_COMPROBAR' && (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onOpenVerifyProof(tx)}
            title="Comprobar con Factura CFDI SAT"
          >
            <FileCheck2 className="w-3.5 h-3.5" />
          </VortexButton>
        )}
        {tx.status === 'COMPROBADO' && (
          <>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => onOpenReview(tx)}
              title="Dictamen de Contraloría"
            >
              <Scale className="w-3.5 h-3.5" />
            </VortexButton>
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onAuthorizeTransaction(tx.id, 'AUTORIZAR')}
              title="Autorizar Gasto"
            >
              <Check className="w-3.5 h-3.5" />
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => onAuthorizeTransaction(tx.id, 'RECHAZAR')}
              title="Rechazar Comprobante"
            >
              <X className="w-3.5 h-3.5" />
            </VortexButton>
          </>
        )}
      </div>
    ),
  },
];
