import {
  type VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  SeveranceTreasuryDisbursementDto,
  SeveranceDepartmentSummaryDto,
  SeverancePayrollListReportDto,
  SeveranceSettlementConceptItemDto,
  SeveranceEmployerObligationItemDto,
} from '../../types/modular-engine';

export function getDisbursementColumns(tokens: any): VortexDataTableColumn<SeveranceTreasuryDisbursementDto>[] {
  return [
    {
      header: 'Folio Dispersión',
      id: 'folio',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>{d.disbursementFolio}</span>
      ),
    },
    {
      header: 'Finiquito',
      id: 'settlement',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>{d.settlementFolio}</span>
      ),
    },
    {
      header: 'Trabajador',
      id: 'employee',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span style={{ color: tokens.textPrimary }}>{d.employeeFullName}</span>
      ),
    },
    {
      header: 'Método / Banco Origen',
      id: 'bank',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>{d.paymentMethod}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{d.bankAccountSource}</div>
        </div>
      ),
    },
    {
      header: 'CLABE Destino',
      id: 'clabe',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>{d.employeeDestinationClabe}</span>
      ),
    },
    {
      header: 'Clave Rastreo SPEI',
      id: 'tracking',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>{d.speiTrackingKey}</span>
      ),
    },
    {
      header: 'Monto Dispersado',
      id: 'amount',
      align: 'right',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${d.amountDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (d: SeveranceTreasuryDisbursementDto) => (
        <VortexStatusBadge status={d.status === 'Completado' || d.status === 'Disbursed' ? 'COMPLETADO' : 'PENDIENTE'} />
      ),
    },
  ];
}

export function getDeptSummaryColumns(tokens: any): VortexDataTableColumn<SeveranceDepartmentSummaryDto>[] {
  return [
    {
      header: 'Departamento',
      id: 'dept',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>{ds.departmentName}</span>
      ),
    },
    {
      header: 'Casos Finiquitados',
      id: 'cases',
      align: 'center',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span className="font-semibold" style={{ color: tokens.textPrimary }}>{ds.totalEmployeesSettled}</span>
      ),
    },
    {
      header: 'Percepciones Proporcionales',
      id: 'perceptions',
      align: 'right',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span style={{ color: tokens.textPrimary }}>${ds.totalPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Indemnizaciones LFT',
      id: 'indemnities',
      align: 'right',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span className="font-medium text-[var(--vtx-semanticCritText)]">${ds.totalIndemnities.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Deducciones Totales',
      id: 'deductions',
      align: 'right',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">-${ds.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Neto Dispersado',
      id: 'net',
      align: 'right',
      render: (ds: SeveranceDepartmentSummaryDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">${ds.netDisbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
  ];
}

export function getPayrollListColumns(tokens: any): VortexDataTableColumn<SeverancePayrollListReportDto>[] {
  return [
    {
      header: 'Folio',
      id: 'folio',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>{p.folio}</span>
      ),
    },
    {
      header: 'Trabajador',
      id: 'employee',
      render: (p: SeverancePayrollListReportDto) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>{p.employeeFullName}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{p.employeeCode}</div>
        </div>
      ),
    },
    {
      header: 'Departamento',
      id: 'dept',
      render: (p: SeverancePayrollListReportDto) => (
        <span style={{ color: tokens.textPrimary }}>{p.departmentName}</span>
      ),
    },
    {
      header: 'Perc. Ordinarias',
      id: 'ordinary',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span style={{ color: tokens.textPrimary }}>${p.ordinaryPerceptionsAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Indemnizaciones',
      id: 'indemnity',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">${p.indemnityPerceptionsAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Total Percepciones',
      id: 'totalPerc',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>${p.totalPerceptionsAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'ISR Ordinario',
      id: 'isrOrd',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">-${p.ordinaryIsrRetained.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'ISR Art. 95/96',
      id: 'isrSev',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">-${p.severanceIsrRetained.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Total a Pagar',
      id: 'totalPay',
      align: 'right',
      render: (p: SeverancePayrollListReportDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">${p.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Timbrado',
      id: 'stamped',
      align: 'center',
      render: (p: SeverancePayrollListReportDto) => (
        p.isStampedCfdi ? (
          <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">✓ Timbrado</span>
        ) : (
          <span className="text-xs" style={{ color: tokens.textSecondary }}>Pendiente</span>
        )
      ),
    },
  ];
}

export function getConceptItemColumns(tokens: any): VortexDataTableColumn<SeveranceSettlementConceptItemDto>[] {
  return [
    {
      header: 'Código',
      id: 'code',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{ci.conceptCode}</span>
      ),
    },
    {
      header: 'Concepto',
      id: 'name',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span style={{ color: tokens.textPrimary }}>{ci.conceptName}</span>
      ),
    },
    {
      header: 'Tipo',
      id: 'type',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span style={{ color: tokens.textSecondary }}>{ci.conceptType}</span>
      ),
    },
    {
      header: 'Días/Uds',
      id: 'units',
      align: 'right',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span style={{ color: tokens.textPrimary }}>{ci.unitsOrDays}</span>
      ),
    },
    {
      header: 'Gravado',
      id: 'taxable',
      align: 'right',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span style={{ color: tokens.textPrimary }}>${ci.taxableAmount.toFixed(2)}</span>
      ),
    },
    {
      header: 'Exento',
      id: 'exempt',
      align: 'right',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span style={{ color: tokens.textPrimary }}>${ci.exemptAmount.toFixed(2)}</span>
      ),
    },
    {
      header: 'Monto Total',
      id: 'total',
      align: 'right',
      render: (ci: SeveranceSettlementConceptItemDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>${ci.amount.toFixed(2)}</span>
      ),
    },
  ];
}

export function getObligationColumns(tokens: any): VortexDataTableColumn<SeveranceEmployerObligationItemDto>[] {
  return [
    {
      header: 'Código',
      id: 'code',
      render: (ob: SeveranceEmployerObligationItemDto) => (
        <span className="font-mono" style={{ color: tokens.textPrimary }}>{ob.obligationCode}</span>
      ),
    },
    {
      header: 'Obligación Patronal',
      id: 'name',
      render: (ob: SeveranceEmployerObligationItemDto) => (
        <span style={{ color: tokens.textPrimary }}>{ob.obligationName}</span>
      ),
    },
    {
      header: 'Base ($)',
      id: 'base',
      align: 'right',
      render: (ob: SeveranceEmployerObligationItemDto) => (
        <span style={{ color: tokens.textPrimary }}>${ob.baseAmount.toFixed(2)}</span>
      ),
    },
    {
      header: 'Tasa (%)',
      id: 'rate',
      align: 'right',
      render: (ob: SeveranceEmployerObligationItemDto) => (
        <span style={{ color: tokens.textPrimary }}>{ob.contributionPercentage.toFixed(2)}%</span>
      ),
    },
    {
      header: 'Costo Patronal ($)',
      id: 'cost',
      align: 'right',
      render: (ob: SeveranceEmployerObligationItemDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>${ob.totalAmount.toFixed(2)}</span>
      ),
    },
  ];
}
