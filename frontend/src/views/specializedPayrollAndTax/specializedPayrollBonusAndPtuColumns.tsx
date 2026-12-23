import {
  YearEndBonusCalculationDto,
  PtuProfitSharingCalculationDto
} from '../../types/modular-engine';
import { VortexDataTableColumn, VortexButton, VortexStatusBadge } from '../../components/vortex';

export function getBonusColumns(
  onOpenAdjust: (record: YearEndBonusCalculationDto) => void
): VortexDataTableColumn<YearEndBonusCalculationDto>[] {
  return [
    {
      id: 'employeeFullName',
      header: 'Empleado',
      accessor: (b: YearEndBonusCalculationDto) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{b.employeeFullName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{b.employeeNumber}</div>
        </div>
      ),
    },
    {
      id: 'department',
      header: 'Depto / Puesto',
      accessor: (b: YearEndBonusCalculationDto) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)]">{b.department}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{b.jobPosition}</div>
        </div>
      ),
    },
    {
      id: 'dailySalary',
      header: 'Salario Diario',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">${b.dailySalary.toFixed(2)}</span>
      ),
    },
    {
      id: 'daysWorkedInYear',
      header: 'Días Trab.',
      align: 'center',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono">{b.daysWorkedInYear}</span>
      ),
    },
    {
      id: 'proportionalBonusDays',
      header: 'Días Prop.',
      align: 'center',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">{b.proportionalBonusDays}</span>
      ),
    },
    {
      id: 'grossBonusAmountFiscal',
      header: 'Bruto Fiscal',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">${b.grossBonusAmountFiscal.toFixed(2)}</span>
      ),
    },
    {
      id: 'withheldIsrAmount',
      header: 'ISR Retenido',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono text-[var(--vtx-semanticCritText)]">-${b.withheldIsrAmount.toFixed(2)}</span>
      ),
    },
    {
      id: 'netFiscalBonusPayable',
      header: 'Neto Fiscal',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textPrimary)]">${b.netFiscalBonusPayable.toFixed(2)}</span>
      ),
    },
    {
      id: 'nonFiscalBonusAmount',
      header: 'Bono No Fiscal',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono text-[var(--vtx-semanticCryoText)]">+${b.nonFiscalBonusAmount.toFixed(2)}</span>
      ),
    },
    {
      id: 'totalNetBonusPayable',
      header: 'Neto Total',
      align: 'right',
      accessor: (b: YearEndBonusCalculationDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${b.totalNetBonusPayable.toFixed(2)}</span>
      ),
    },
    {
      id: 'paymentStatus',
      header: 'Estatus',
      align: 'center',
      accessor: (b: YearEndBonusCalculationDto) => (
        <VortexStatusBadge
          status={
            b.paymentStatus === 'DISPERSADO' || b.paymentStatus === 'TIMBRADO'
              ? 'ACTIVE'
              : 'WARNING'
          }
        >
          {b.paymentStatus}
        </VortexStatusBadge>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      accessor: (b: YearEndBonusCalculationDto) => (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onOpenAdjust(b)}
        >
          Ajustar
        </VortexButton>
      ),
    },
  ];
}

export function getPtuColumns(
  onOpenAdjust: (record: PtuProfitSharingCalculationDto) => void
): VortexDataTableColumn<PtuProfitSharingCalculationDto>[] {
  return [
    {
      id: 'employeeFullName',
      header: 'Empleado',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{p.employeeFullName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{p.employeeNumber}</div>
        </div>
      ),
    },
    {
      id: 'department',
      header: 'Depto',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{p.department}</span>
      ),
    },
    {
      id: 'daysWorkedInFiscalYear',
      header: 'Días Trab.',
      align: 'center',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono">{p.daysWorkedInFiscalYear}</span>
      ),
    },
    {
      id: 'annualAccruedSalary',
      header: 'Salario Devengado',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono">${p.annualAccruedSalary.toFixed(2)}</span>
      ),
    },
    {
      id: 'rawPtuAmount',
      header: 'PTU Bruto',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">${p.rawPtuAmount.toFixed(2)}</span>
      ),
    },
    {
      id: 'threeMonthsSalaryCap',
      header: 'Tope 3 Meses',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">${p.threeMonthsSalaryCap.toFixed(2)}</span>
      ),
    },
    {
      id: 'threeYearsPtuAverageCap',
      header: 'Tope Prom. 3 Años',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">${p.threeYearsPtuAverageCap.toFixed(2)}</span>
      ),
    },
    {
      id: 'finalCappedPtuAmount',
      header: 'PTU Final Aplicado',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">${p.finalCappedPtuAmount.toFixed(2)}</span>
      ),
    },
    {
      id: 'withheldIsrAmount',
      header: 'ISR Retenido',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono text-[var(--vtx-semanticCritText)]">-${p.withheldIsrAmount.toFixed(2)}</span>
      ),
    },
    {
      id: 'netPtuPayable',
      header: 'Neto a Pagar',
      align: 'right',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${p.netPtuPayable.toFixed(2)}</span>
      ),
    },
    {
      id: 'paymentStatus',
      header: 'Estatus',
      align: 'center',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <VortexStatusBadge
          status={
            p.paymentStatus === 'DISPERSADO' || p.paymentStatus === 'TIMBRADO'
              ? 'ACTIVE'
              : 'WARNING'
          }
        >
          {p.paymentStatus}
        </VortexStatusBadge>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      accessor: (p: PtuProfitSharingCalculationDto) => (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onOpenAdjust(p)}
        >
          Ajustar
        </VortexButton>
      ),
    },
  ];
}
