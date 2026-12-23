import {
  OperatorSchoolReceiptDto,
  CargoLashingReceiptDto,
  FleetGroupDeductionDto,
  ExtraordinaryReceiptDto,
} from '../../types/modular-engine';
import {
  VortexStatusBadge,
  VortexButton,
  type VortexDataTableColumn,
} from '../../components/vortex';

export const cadetReceiptsColumns: VortexDataTableColumn<OperatorSchoolReceiptDto>[] = [
  {
    id: 'operatorEmployeeNumber',
    header: 'No. Cadete',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{r.operatorEmployeeNumber}</span>
    ),
  },
  {
    id: 'operatorName',
    header: 'Nombre Alumno',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{r.operatorName}</span>
    ),
  },
  {
    id: 'daysAttended',
    header: 'Días Asistidos',
    align: 'center',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono">{r.daysAttended} / 6 días</span>
    ),
  },
  {
    id: 'simulatorScore',
    header: 'Simulador (Score)',
    align: 'center',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span
        className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          r.simulatorEvaluationScore >= 80
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
        }`}
      >
        {r.simulatorEvaluationScore} pts
      </span>
    ),
  },
  {
    id: 'dailyRate',
    header: 'Beca Diaria',
    align: 'right',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">${r.dailyRate.toFixed(2)}</span>
    ),
  },
  {
    id: 'attendanceBonus',
    header: 'Bono Asistencia',
    align: 'right',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticWarnText)]">${r.attendanceBonus.toFixed(2)}</span>
    ),
  },
  {
    id: 'grossPerceptions',
    header: 'Percepciones',
    align: 'right',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">${r.grossPerceptions.toFixed(2)}</span>
    ),
  },
  {
    id: 'totalDeductions',
    header: 'Deducciones',
    align: 'right',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">${r.totalDeductions.toFixed(2)}</span>
    ),
  },
  {
    id: 'netPayment',
    header: 'Neto a Dispersar',
    align: 'right',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <span className="font-mono font-black text-[var(--vtx-textPrimary)] text-sm">${r.netPayment.toFixed(2)}</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: (r: OperatorSchoolReceiptDto) => (
      <VortexStatusBadge status={r.status === 'AUTHORIZED' ? 'ACTIVE' : 'WARNING'}>
        {r.status}
      </VortexStatusBadge>
    ),
  },
];

export const lashingReceiptsColumns: VortexDataTableColumn<CargoLashingReceiptDto>[] = [
  {
    id: 'employeeNumber',
    header: 'No. Amarrador',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{r.employeeNumber}</span>
    ),
  },
  {
    id: 'workerName',
    header: 'Nombre',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{r.workerName}</span>
    ),
  },
  {
    id: 'dayShiftsCompleted',
    header: 'Turnos Diurnos',
    align: 'center',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono">{r.dayShiftsCompleted}</span>
    ),
  },
  {
    id: 'nightShiftsCompleted',
    header: 'Turnos Nocturnos',
    align: 'center',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono">{r.nightShiftsCompleted}</span>
    ),
  },
  {
    id: 'hazmatLashingsCompleted',
    header: 'Trincado HazMat',
    align: 'center',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticWarnText)] font-bold">{r.hazmatLashingsCompleted}</span>
    ),
  },
  {
    id: 'guaranteedMinimumAdjustment',
    header: 'Ajuste Garantía Semanal',
    align: 'right',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">${r.guaranteedMinimumAdjustment.toFixed(2)}</span>
    ),
  },
  {
    id: 'grossPerceptions',
    header: 'Percepciones',
    align: 'right',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">${r.grossPerceptions.toFixed(2)}</span>
    ),
  },
  {
    id: 'totalDeductions',
    header: 'Cuota Sindical',
    align: 'right',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">${r.totalDeductions.toFixed(2)}</span>
    ),
  },
  {
    id: 'netPayment',
    header: 'Neto a Dispersar',
    align: 'right',
    accessor: (r: CargoLashingReceiptDto) => (
      <span className="font-mono font-black text-[var(--vtx-textPrimary)] text-sm">${r.netPayment.toFixed(2)}</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: (r: CargoLashingReceiptDto) => (
      <VortexStatusBadge status={r.status === 'AUTHORIZED' ? 'ACTIVE' : 'WARNING'}>
        {r.status}
      </VortexStatusBadge>
    ),
  },
];

export const fleetDeductionsColumns: VortexDataTableColumn<FleetGroupDeductionDto>[] = [
  {
    id: 'deductionCode',
    header: 'Clave Deducción',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{d.deductionCode}</span>
    ),
  },
  {
    id: 'deductionName',
    header: 'Concepto',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{d.deductionName}</span>
    ),
  },
  {
    id: 'targetGroup',
    header: 'Grupo Objetivo',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="text-[var(--vtx-textMuted)]">{d.targetGroup}</span>
    ),
  },
  {
    id: 'deductionType',
    header: 'Tipo Descuento',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="text-[var(--vtx-textMuted)]">{d.deductionType}</span>
    ),
  },
  {
    id: 'amountOrPercentage',
    header: 'Importe / %',
    align: 'right',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">
        {d.deductionType === 'FIXED_AMOUNT'
          ? `$${d.amountOrPercentage.toFixed(2)}`
          : `${d.amountOrPercentage.toFixed(2)}%`}
      </span>
    ),
  },
  {
    id: 'frequency',
    header: 'Frecuencia',
    align: 'center',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">{d.frequency}</span>
    ),
  },
  {
    id: 'accountingAccountCode',
    header: 'Cuenta Contable',
    align: 'center',
    accessor: (d: FleetGroupDeductionDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">{d.accountingAccountCode}</span>
    ),
  },
];

export const createExtraordinaryReceiptsColumns = (
  onAuthorize: (receiptId: number) => void
): VortexDataTableColumn<ExtraordinaryReceiptDto>[] => [
  {
    id: 'receiptFolio',
    header: 'Folio Recibo',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{r.receiptFolio}</span>
    ),
  },
  {
    id: 'employeeName',
    header: 'Empleado',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="text-[var(--vtx-textPrimary)] font-medium">{r.employeeName}</span>
    ),
  },
  {
    id: 'receiptType',
    header: 'Tipo Recibo',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="text-[var(--vtx-textMuted)] text-[11px]">{r.receiptType}</span>
    ),
  },
  {
    id: 'reasonDescription',
    header: 'Motivo / Justificación',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="text-[var(--vtx-textSecondary)] max-w-xs truncate block">{r.reasonDescription}</span>
    ),
  },
  {
    id: 'totalPerceptions',
    header: 'Percepciones',
    align: 'right',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">${r.totalPerceptions.toFixed(2)}</span>
    ),
  },
  {
    id: 'totalDeductions',
    header: 'Deducciones',
    align: 'right',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">${r.totalDeductions.toFixed(2)}</span>
    ),
  },
  {
    id: 'netAmount',
    header: 'Neto a Pagar',
    align: 'right',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="font-mono font-black text-[var(--vtx-textPrimary)] text-sm">${r.netAmount.toFixed(2)}</span>
    ),
  },
  {
    id: 'cfdiUuid',
    header: 'Folio Fiscal UUID',
    align: 'center',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <span className="font-mono text-[10px] text-[var(--vtx-textMuted)]">
        {r.cfdiUuid ? `${r.cfdiUuid.substring(0, 8)}...` : '-'}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: (r: ExtraordinaryReceiptDto) => (
      <VortexStatusBadge status={r.status === 'AUTHORIZED' ? 'ACTIVE' : 'WARNING'}>
        {r.status}
      </VortexStatusBadge>
    ),
  },
  {
    id: 'actions',
    header: 'Acción',
    align: 'center',
    accessor: (r: ExtraordinaryReceiptDto) =>
      r.status === 'PENDING_AUTHORIZATION' ? (
        <VortexButton
          size="sm"
          variant="primary"
          onClick={() => onAuthorize(r.id)}
        >
          Autorizar
        </VortexButton>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-[11px]">Procesado</span>
      ),
  },
];
