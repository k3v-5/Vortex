import { VortexDataTableColumn } from '../../components/vortex';
import {
  NonFiscalPayrollTreasuryDisbursementDto,
  NonFiscalPayrollAccountPayableDto,
  DepartmentPayrollSummaryDto,
  CostCenterPayrollSummaryDto,
} from '../../types/modular-engine';

export function getDisbursementColumns(): VortexDataTableColumn<NonFiscalPayrollTreasuryDisbursementDto>[] {
  return [
    { header: 'Folio', accessor: 'folio', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Periodo', accessor: 'periodCode', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Fecha Dispersión',
      accessor: (d: NonFiscalPayrollTreasuryDisbursementDto) => new Date(d.disbursementDate).toLocaleDateString(),
      className: 'text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Monto Total',
      align: 'right',
      accessor: (d: NonFiscalPayrollTreasuryDisbursementDto) => `$${d.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-bold text-[var(--vtx-textPrimary)] font-mono',
    },
    { header: 'Cuenta Bancaria', accessor: 'bankAccountNumber', className: 'text-[var(--vtx-textSecondary)] font-mono' },
    { header: 'Método', accessor: 'paymentMethod', className: 'text-[var(--vtx-textMuted)]' },
    { header: 'Dispersado Por', accessor: 'disbursedBy', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (d: NonFiscalPayrollTreasuryDisbursementDto) => (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          {d.disbursementStatus}
        </span>
      ),
    },
  ];
}

export function getAccountsPayableColumns(): VortexDataTableColumn<NonFiscalPayrollAccountPayableDto>[] {
  return [
    { header: 'Folio CXP', accessor: 'folio', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Beneficiario', accessor: 'beneficiaryName', className: 'text-[var(--vtx-textSecondary)]' },
    { header: 'Cuenta Contable', accessor: 'accountingAccountCode', className: 'font-mono text-[var(--vtx-textMuted)]' },
    { header: 'Concepto', accessor: 'concept', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Total Importe',
      align: 'right',
      accessor: (ap: NonFiscalPayrollAccountPayableDto) => `$${ap.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-bold text-[var(--vtx-textPrimary)] font-mono',
    },
    {
      header: 'Vencimiento',
      accessor: (ap: NonFiscalPayrollAccountPayableDto) => new Date(ap.dueDate).toLocaleDateString(),
      className: 'text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Estatus',
      align: 'center',
      accessor: (ap: NonFiscalPayrollAccountPayableDto) => (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          {ap.status}
        </span>
      ),
    },
  ];
}

export function getDeptSummaryColumns(): VortexDataTableColumn<DepartmentPayrollSummaryDto>[] {
  return [
    { header: 'Departamento', accessor: 'departmentName', className: 'font-semibold text-[var(--vtx-textPrimary)]' },
    { header: 'Headcount', align: 'center', accessor: 'totalEmployees', className: 'font-mono text-[var(--vtx-textSecondary)]' },
    {
      header: 'Percepciones',
      align: 'right',
      accessor: (dept: DepartmentPayrollSummaryDto) => `$${dept.totalPerceptions.toLocaleString('es-MX')}`,
      className: 'text-[var(--vtx-semanticOkText)] font-medium font-mono',
    },
    {
      header: 'Deducciones',
      align: 'right',
      accessor: (dept: DepartmentPayrollSummaryDto) => `$${dept.totalDeductions.toLocaleString('es-MX')}`,
      className: 'text-[var(--vtx-semanticCritText)] font-medium font-mono',
    },
    {
      header: 'Neto Dispersado',
      align: 'right',
      accessor: (dept: DepartmentPayrollSummaryDto) => `$${dept.netPayable.toLocaleString('es-MX')}`,
      className: 'font-bold text-[var(--vtx-textPrimary)] font-mono',
    },
  ];
}

export function getCostCenterColumns(): VortexDataTableColumn<CostCenterPayrollSummaryDto>[] {
  return [
    { header: 'Centro Costo', accessor: 'costCenterCode', className: 'font-bold text-[var(--vtx-textPrimary)] font-mono' },
    { header: 'Nombre', accessor: 'costCenterName', className: 'text-[var(--vtx-textSecondary)]' },
    { header: 'Personal', align: 'center', accessor: 'totalEmployees', className: 'font-mono text-[var(--vtx-textSecondary)]' },
    {
      header: 'Mano Obra Directa',
      align: 'right',
      accessor: (cc: CostCenterPayrollSummaryDto) => `$${cc.directLaborAmount.toLocaleString('es-MX')}`,
      className: 'font-medium font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      header: 'Costo Total',
      align: 'right',
      accessor: (cc: CostCenterPayrollSummaryDto) => `$${cc.totalCost.toLocaleString('es-MX')}`,
      className: 'font-bold font-mono text-[var(--vtx-semanticCryoText)]',
    },
  ];
}
