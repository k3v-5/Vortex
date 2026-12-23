import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import { ShieldCheck, FileText, BadgeDollarSign, Car } from 'lucide-react';
import type {
  SavingsAndLoansLoanDto,
  OperatorEconomicSupportDto,
  SupplierCommercialAgreementDto,
} from './savingsAndLoansTypes';

interface LoanActionHandlers {
  onAuthorize: (loan: SavingsAndLoansLoanDto) => void;
  onOpenPayments: (loan: SavingsAndLoansLoanDto) => void;
  onOpenRegisterPayment: (loan: SavingsAndLoansLoanDto) => void;
}

export function getLoanColumns(
  tokens: any,
  handlers: LoanActionHandlers
): VortexDataTableColumn<SavingsAndLoansLoanDto>[] {
  return [
    {
      id: 'loanFolio',
      header: 'Folio',
      accessor: 'loanFolio',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">
          {loan.loanFolio}
        </span>
      ),
    },
    {
      id: 'workerFullName',
      header: 'Trabajador Solicitante',
      accessor: 'workerFullName',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {loan.workerFullName}
        </span>
      ),
    },
    {
      id: 'principalAmount',
      header: 'Monto Solicitado',
      accessor: 'principalAmount',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          ${loan.principalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'interestRatePercent',
      header: 'Tasa Interés',
      accessor: 'interestRatePercent',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)]">
          {loan.interestRatePercent}%
        </span>
      ),
      className: 'text-center',
    },
    {
      id: 'totalAmountToPay',
      header: 'Total a Pagar',
      accessor: 'totalAmountToPay',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${loan.totalAmountToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'biweeklyDeductionAmount',
      header: 'Descuento Qnal',
      accessor: 'biweeklyDeductionAmount',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCritText)]">
          ${loan.biweeklyDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'numberOfInstallments',
      header: 'Plazo (Qnas)',
      accessor: 'numberOfInstallments',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {loan.numberOfInstallments}
        </span>
      ),
      className: 'text-center',
    },
    {
      id: 'currentBalance',
      header: 'Saldo Insoluto',
      accessor: 'currentBalance',
      render: (loan: SavingsAndLoansLoanDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${loan.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (loan: SavingsAndLoansLoanDto) => (
        <VortexStatusBadge status={loan.status} />
      ),
      className: 'text-center',
    },
    {
      id: 'actions',
      header: 'Acciones',
      render: (loan: SavingsAndLoansLoanDto) => (
        <div className="flex items-center justify-center gap-1.5">
          {loan.status === 'SOLICITADO' && (
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={() => handlers.onAuthorize(loan)}
              title="Autorizar o Rechazar Préstamo"
            >
              <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
            </VortexButton>
          )}

          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => handlers.onOpenPayments(loan)}
            title="Ver Amortizaciones"
          >
            <FileText className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          </VortexButton>

          {loan.status === 'AUTORIZADO' && loan.currentBalance > 0 && (
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={() => handlers.onOpenRegisterPayment(loan)}
              title="Registrar Abono"
            >
              <BadgeDollarSign className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
            </VortexButton>
          )}
        </div>
      ),
      className: 'text-center',
    },
  ];
}

export function getSupportColumns(tokens: any): VortexDataTableColumn<OperatorEconomicSupportDto>[] {
  return [
    {
      id: 'supportCode',
      header: 'Código',
      accessor: 'supportCode',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">
          {support.supportCode}
        </span>
      ),
    },
    {
      id: 'workerFullName',
      header: 'Operador / Trabajador',
      accessor: 'workerFullName',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {support.workerFullName}
        </span>
      ),
    },
    {
      id: 'supportType',
      header: 'Tipo de Apoyo',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="text-xs font-semibold uppercase" style={{ color: tokens.textSecondary }}>
          {support.supportType.replace('_', ' ')}
        </span>
      ),
    },
    {
      id: 'totalAmountApproved',
      header: 'Monto Aprobado',
      accessor: 'totalAmountApproved',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>
          ${support.totalAmountApproved.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'monthlyRecoveryAmount',
      header: 'Recuperación Mensual',
      accessor: 'monthlyRecoveryAmount',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="text-xs" style={{ color: tokens.textSecondary }}>
          ${support.monthlyRecoveryAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'recoveredAmount',
      header: 'Recuperado',
      accessor: 'recoveredAmount',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="text-xs font-semibold text-[var(--vtx-semanticOkText)]">
          ${support.recoveredAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'balanceDue',
      header: 'Saldo Restante',
      accessor: 'balanceDue',
      render: (support: OperatorEconomicSupportDto) => (
        <span className="font-semibold text-[var(--vtx-semanticWarnText)]">
          ${support.balanceDue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'isNonRefundable',
      header: 'Fondo Perdido',
      render: (support: OperatorEconomicSupportDto) => (
        <span className={`text-xs px-2 py-0.5 rounded-full font-semibold ${support.isNonRefundable ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'}`}>
          {support.isNonRefundable ? 'SÍ (No Reembolsable)' : 'NO (Recuperable)'}
        </span>
      ),
      className: 'text-center',
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (support: OperatorEconomicSupportDto) => (
        <VortexStatusBadge status={support.status === 'APROBADO' ? 'ACTIVO' : 'PENDIENTE'} />
      ),
      className: 'text-center',
    },
  ];
}

export function getAgreementColumns(
  tokens: any,
  onOpenAgreementRates: (agr: SupplierCommercialAgreementDto) => void
): VortexDataTableColumn<SupplierCommercialAgreementDto>[] {
  return [
    {
      id: 'agreementCode',
      header: 'Código',
      accessor: 'agreementCode',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">
          {agr.agreementCode}
        </span>
      ),
    },
    {
      id: 'supplierName',
      header: 'Proveedor Comercial',
      accessor: 'supplierName',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {agr.supplierName}
        </span>
      ),
    },
    {
      id: 'category',
      header: 'Categoría de Servicio',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="text-xs uppercase" style={{ color: tokens.textSecondary }}>
          {agr.category.replace('_', ' ')}
        </span>
      ),
    },
    {
      id: 'validity',
      header: 'Vigencia',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {agr.startDate.slice(0, 10)} al {agr.endDate.slice(0, 10)}
        </span>
      ),
    },
    {
      id: 'discountPercent',
      header: 'Descuento',
      accessor: 'discountPercent',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          {agr.discountPercent}%
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'creditDays',
      header: 'Días Crédito',
      accessor: 'creditDays',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="text-xs" style={{ color: tokens.textPrimary }}>
          {agr.creditDays} días
        </span>
      ),
      className: 'text-center',
    },
    {
      id: 'currency',
      header: 'Moneda',
      accessor: 'currency',
      render: (agr: SupplierCommercialAgreementDto) => (
        <span className="font-mono text-xs font-semibold" style={{ color: tokens.textSecondary }}>
          {agr.currency}
        </span>
      ),
      className: 'text-center',
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (agr: SupplierCommercialAgreementDto) => (
        <VortexStatusBadge status={agr.status === 'VIGENTE' ? 'ACTIVO' : 'INACTIVO'} />
      ),
      className: 'text-center',
    },
    {
      id: 'actions',
      header: 'Tarifas Vehículo',
      render: (agr: SupplierCommercialAgreementDto) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onOpenAgreementRates(agr)}
        >
          <Car className="w-3.5 h-3.5 mr-1" />
          Configurar Tarifas
        </VortexButton>
      ),
      className: 'text-center',
    },
  ];
}
