import { Lock } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  TravelExpenseAdvanceDto,
  TravelExpenseStatus,
  ExpenseDocumentType,
  VerificationStatus,
  DisbursementMethod,
} from '../../types/modular-engine';

export interface DisbursementRow {
  id: number;
  disbursementFolio: string;
  advanceFolio: string;
  employeeName: string;
  paymentMethod: DisbursementMethod;
  bankKey?: string;
  bankAccountNumber?: string;
  disbursedAmount: number;
  transactionReference: string;
  disbursementDateUtc: string;
  disbursedBy: string;
}

export interface VoucherRow {
  id: number;
  advanceFolio: string;
  expenseConceptName: string;
  expenseConceptCode: string;
  documentType: ExpenseDocumentType;
  vendorName?: string;
  vendorRfc?: string;
  fiscalUuid?: string;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  isDeductible: boolean;
  nonDeductibleReason?: string;
  operationalVerificationStatus: VerificationStatus;
  accountingVerificationStatus: VerificationStatus;
}

export interface TravelExpensesColumnHandlers {
  onOpenAuthorizeModal: (adv: TravelExpenseAdvanceDto) => void;
  onOpenDisburseModal: (adv: TravelExpenseAdvanceDto) => void;
  onOpenVoucherModal: (adv: TravelExpenseAdvanceDto) => void;
  onOpenLiquidateModal: (adv: TravelExpenseAdvanceDto) => void;
}

export const getStatusBadge = (status: TravelExpenseStatus) => {
  switch (status) {
    case TravelExpenseStatus.Solicitado:
      return <VortexStatusBadge status="warning">Solicitado</VortexStatusBadge>;
    case TravelExpenseStatus.Autorizado:
      return <VortexStatusBadge status="info">Autorizado</VortexStatusBadge>;
    case TravelExpenseStatus.Dispersado:
      return <VortexStatusBadge status="neutral">Dispersado</VortexStatusBadge>;
    case TravelExpenseStatus.EnComprobacion:
      return <VortexStatusBadge status="info">En Comprobación</VortexStatusBadge>;
    case TravelExpenseStatus.Comprobado:
      return <VortexStatusBadge status="success">Comprobado</VortexStatusBadge>;
    case TravelExpenseStatus.Liquidado:
      return <VortexStatusBadge status="success">Liquidado</VortexStatusBadge>;
    case TravelExpenseStatus.Cancelado:
      return <VortexStatusBadge status="danger">Cancelado</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">Borrador</VortexStatusBadge>;
  }
};

export const getAdvancesColumns = (
  handlers: TravelExpensesColumnHandlers
): VortexDataTableColumn<TravelExpenseAdvanceDto>[] => [
  {
    header: 'Folio',
    render: (adv) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{adv.folio}</span>
    ),
  },
  {
    header: 'Operador / Empleado',
    render: (adv) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{adv.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">No. {adv.employeeNumber}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Asignación',
    render: (adv) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)] font-medium">{adv.vehicleUnitCode || 'N/A'}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{adv.tripAssignmentFolio || 'Sin viaje'}</div>
      </div>
    ),
  },
  {
    header: 'Ruta Origen → Destino',
    render: (adv) => (
      <div className="text-xs">
        <div className="font-medium text-[var(--vtx-textPrimary)]">{adv.originCity || 'N/D'}</div>
        <div className="text-[var(--vtx-textMuted)]">↓ {adv.destinationCity || 'N/D'} ({adv.estimatedTripDays} días)</div>
      </div>
    ),
  },
  {
    header: 'Solicitado',
    align: 'right',
    render: (adv) => (
      <span className="font-medium text-[var(--vtx-textSecondary)]">
        ${adv.requestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Autorizado',
    align: 'right',
    render: (adv) => (
      <span className="font-bold text-[var(--vtx-semanticCryoText)]">
        ${adv.authorizedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Dispersado',
    align: 'right',
    render: (adv) => (
      <span className="font-medium text-[var(--vtx-semanticCryoText)]">
        ${adv.disbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Comprobado',
    align: 'right',
    render: (adv) => (
      <span className="font-medium text-[var(--vtx-semanticOkText)]">
        ${adv.totalVoucherExpenses.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (adv) => getStatusBadge(adv.status),
  },
  {
    header: 'Doble Firma',
    align: 'center',
    render: (adv) =>
      adv.requiresDualAuthorization ? (
        <span className="inline-flex items-center gap-1 px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          <Lock className="w-3 h-3" />
          Requerida
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Simple</span>
      ),
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (adv) => (
      <div className="flex items-center justify-center gap-1.5">
        {adv.status === TravelExpenseStatus.Solicitado && (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => handlers.onOpenAuthorizeModal(adv)}
          >
            Autorizar
          </VortexButton>
        )}

        {adv.status === TravelExpenseStatus.Autorizado && (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => handlers.onOpenDisburseModal(adv)}
          >
            Dispersar
          </VortexButton>
        )}

        {(adv.status === TravelExpenseStatus.Dispersado || adv.status === TravelExpenseStatus.EnComprobacion) && (
          <>
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => handlers.onOpenVoucherModal(adv)}
            >
              + Gasto
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handlers.onOpenLiquidateModal(adv)}
            >
              Liquidar
            </VortexButton>
          </>
        )}
      </div>
    ),
  },
];

export const getDisbursementsColumns = (): VortexDataTableColumn<DisbursementRow>[] => [
  {
    header: 'Folio Dispersión',
    render: (disp) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{disp.disbursementFolio}</span>
    ),
  },
  {
    header: 'Anticipo',
    render: (disp) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">{disp.advanceFolio}</span>
    ),
  },
  {
    header: 'Operador',
    render: (disp) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{disp.employeeName}</span>
    ),
  },
  {
    header: 'Método de Pago',
    render: (disp) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-semibold text-[var(--vtx-textSecondary)] text-xs">
        {disp.paymentMethod === DisbursementMethod.SpeiTransfer ? 'SPEI Electrónico' : 'Tarjeta Corporativa'}
      </span>
    ),
  },
  {
    header: 'Banco / Cuenta',
    render: (disp) => (
      <div className="text-xs">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{disp.bankKey || 'BBVA'}</div>
        <div className="text-[var(--vtx-textMuted)] font-mono">{disp.bankAccountNumber || '012345678901234567'}</div>
      </div>
    ),
  },
  {
    header: 'Monto Dispersado',
    align: 'right',
    render: (disp) => (
      <span className="font-bold text-[var(--vtx-semanticCryoText)]">
        ${disp.disbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Referencia SPEI',
    render: (disp) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{disp.transactionReference}</span>
    ),
  },
  {
    header: 'Fecha Dispersión',
    render: (disp) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(disp.disbursementDateUtc).toLocaleString('es-MX')}</span>
    ),
  },
  {
    header: 'Dispersado Por',
    render: (disp) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{disp.disbursedBy}</span>
    ),
  },
];

export const getVouchersColumns = (): VortexDataTableColumn<VoucherRow>[] => [
  {
    header: 'Anticipo',
    render: (v) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{v.advanceFolio}</span>
    ),
  },
  {
    header: 'Concepto Gasto',
    render: (v) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{v.expenseConceptName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{v.expenseConceptCode}</div>
      </div>
    ),
  },
  {
    header: 'Tipo Docto',
    render: (v) => (
      <span className="text-xs">
        {v.documentType === ExpenseDocumentType.CfdiFactura ? (
          <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-semibold">CFDI 4.0</span>
        ) : (
          <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] font-semibold">Ticket/Recibo</span>
        )}
      </span>
    ),
  },
  {
    header: 'Proveedor / RFC',
    render: (v) => (
      <div className="text-xs">
        <div className="font-medium text-[var(--vtx-textPrimary)]">{v.vendorName || 'Sin proveedor'}</div>
        <div className="font-mono text-[var(--vtx-textMuted)]">{v.vendorRfc || 'N/A'}</div>
      </div>
    ),
  },
  {
    header: 'UUID Fiscal SAT',
    render: (v) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)] truncate max-w-xs block">
        {v.fiscalUuid || 'Sin UUID'}
      </span>
    ),
  },
  {
    header: 'Subtotal',
    align: 'right',
    render: (v) => (
      <span className="font-medium text-[var(--vtx-textSecondary)]">
        ${v.subtotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'IVA',
    align: 'right',
    render: (v) => (
      <span className="font-medium text-[var(--vtx-textMuted)]">
        ${v.taxAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Total',
    align: 'right',
    render: (v) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">
        ${v.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Deducible',
    align: 'center',
    render: (v) =>
      v.isDeductible ? (
        <VortexStatusBadge status="success">Deducible</VortexStatusBadge>
      ) : (
        <VortexStatusBadge status="danger">No Deducible</VortexStatusBadge>
      ),
  },
  {
    header: 'V°B° Operativo',
    align: 'center',
    render: (v) => (
      <span className="text-xs">
        {v.operationalVerificationStatus === VerificationStatus.Aprobado ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold">✓ Aprobado</span>
        ) : (
          <span className="text-[var(--vtx-semanticWarnText)]">Pendiente</span>
        )}
      </span>
    ),
  },
  {
    header: 'V°B° Fiscal',
    align: 'center',
    render: (v) => (
      <span className="text-xs">
        {v.accountingVerificationStatus === VerificationStatus.Aprobado ? (
          <span className="text-[var(--vtx-semanticCritText)] font-semibold">✓ Fiscal SAT</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Por auditar</span>
        )}
      </span>
    ),
  },
];
