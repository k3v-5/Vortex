import { FileCheck } from 'lucide-react';
import {
  DirectDepositRequestDto,
  RouteExpenseReimbursementDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

export function getDepositColumns(
  handleAuthorizeDeposit: (id: number) => void,
  handleDisperseDeposit: (id: number) => void
): VortexDataTableColumn<DirectDepositRequestDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (item) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.folio}</span>
          <div className="text-xs text-[var(--vtx-textMuted)] font-normal">
            {new Date(item.requestDateUtc).toLocaleDateString('es-MX')}
          </div>
        </div>
      ),
    },
    {
      id: 'beneficiary',
      header: 'Beneficiario / Categoría',
      render: (item) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.beneficiaryName}</div>
          <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
            {item.beneficiaryCategory}
          </span>
        </div>
      ),
    },
    {
      id: 'bank',
      header: 'Banco / Cuenta / CLABE',
      render: (item) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)]">{item.beneficiaryBankName}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">
            {item.beneficiaryClabe || item.beneficiaryAccountNumber || 'Sin cuenta'}
          </div>
        </div>
      ),
    },
    {
      id: 'amount',
      header: 'Importe',
      align: 'right',
      render: (item) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${item.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {item.currency}
        </span>
      ),
    },
    {
      id: 'concept',
      header: 'Concepto',
      render: (item) => (
        <span className="max-w-xs truncate block" title={item.concept}>
          {item.concept}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      align: 'center',
      render: (item) => <VortexStatusBadge status={item.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (item) => (
        <div className="flex items-center justify-center gap-1">
          {item.status === 'SOLICITADO' && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => handleAuthorizeDeposit(item.id)}
            >
              Autorizar
            </VortexButton>
          )}
          {item.status === 'AUTORIZADO' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => handleDisperseDeposit(item.id)}
            >
              Dispersar SPEI
            </VortexButton>
          )}
          {item.status === 'DISPERSADO' && (
            <span className="text-xs text-[var(--vtx-textMuted)] font-mono" title={item.bankReference}>
              {item.bankReference}
            </span>
          )}
        </div>
      ),
    },
  ];
}

export function getReimbursementColumns(
  handleReviewReimbursement: (id: number, approved: boolean, amount: number) => void
): VortexDataTableColumn<RouteExpenseReimbursementDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (item) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.folio}</span>
          <div className="text-xs text-[var(--vtx-textMuted)] font-normal">
            {new Date(item.expenseDateUtc).toLocaleDateString('es-MX')}
          </div>
        </div>
      ),
    },
    {
      id: 'operator',
      header: 'Operador / Viaje',
      render: (item) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{item.operatorName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            Viaje: {item.waybillFolio || 'N/A'} (Unidad: {item.unitCode || 'N/A'})
          </div>
        </div>
      ),
    },
    {
      id: 'category',
      header: 'Categoría / Detalle',
      render: (item) => (
        <div>
          <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
            {item.reimbursementCategory}
          </span>
          <div className="text-xs text-[var(--vtx-textMuted)] mt-1 truncate max-w-xs">{item.description}</div>
        </div>
      ),
    },
    {
      id: 'claimedAmount',
      header: 'Monto Reclamado',
      align: 'right',
      render: (item) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${item.claimedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'approvedAmount',
      header: 'Monto Aprobado',
      align: 'right',
      render: (item) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${item.approvedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'fiscal',
      header: 'CFDI 4.0 / UUID',
      align: 'center',
      render: (item) =>
        item.hasFiscalInvoice ? (
          <div className="flex flex-col items-center">
            <span className="flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)] font-semibold">
              <FileCheck className="w-3.5 h-3.5" /> Fiscalizado
            </span>
            <span className="text-[10px] font-mono text-[var(--vtx-textMuted)] truncate max-w-[120px]" title={item.fiscalUuid}>
              {item.fiscalUuid?.slice(0, 13)}...
            </span>
          </div>
        ) : (
          <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
            Nota Simple
          </span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (item) => <VortexStatusBadge status={item.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (item) => (
        <div className="flex items-center justify-center gap-1">
          {item.status === 'SOLICITADO' && (
            <>
              <VortexButton
                variant="success"
                size="xs"
                onClick={() => handleReviewReimbursement(item.id, true, item.claimedAmount)}
              >
                Aprobar
              </VortexButton>
              <VortexButton
                variant="danger"
                size="xs"
                onClick={() => handleReviewReimbursement(item.id, false, 0)}
              >
                Rechazar
              </VortexButton>
            </>
          )}
          {item.status === 'APROBADO' && (
            <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">Aprobado</span>
          )}
        </div>
      ),
    },
  ];
}
