import {
  VortexStatusBadge,
  VortexCopyChip,
  VortexButton,
} from '../../components/vortex';
import { PayrollRunReceiptDto } from '../../types/modular-engine';
import { FileCheck2 } from 'lucide-react';

export function getReceiptsColumns(handleStampReceipt: (receiptId: number) => void) {
  return [
    {
      key: 'employee',
      header: 'Num / Colaborador',
      render: (r: PayrollRunReceiptDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{r.employeeNumber} | NSS: {r.nss}</div>
        </div>
      ),
    },
    {
      key: 'position',
      header: 'Puesto / Depto',
      render: (r: PayrollRunReceiptDto) => (
        <div>
          <div>{r.jobPosition}</div>
          <div className="text-[var(--vtx-textMuted)]">{r.department}</div>
        </div>
      ),
    },
    {
      key: 'sbc',
      header: 'SBC Integrado',
      render: (r: PayrollRunReceiptDto) => <span className="font-mono">${r.integratedDailySalary.toFixed(2)}</span>,
    },
    {
      key: 'perceptions',
      header: 'Percepciones',
      render: (r: PayrollRunReceiptDto) => <span className="font-mono font-medium">${r.grossPerceptionsTotal.toFixed(2)}</span>,
    },
    {
      key: 'deductions',
      header: 'Deducciones',
      render: (r: PayrollRunReceiptDto) => <span className="font-mono text-[var(--vtx-semanticWarnText)]">${r.totalDeductions.toFixed(2)}</span>,
    },
    {
      key: 'net',
      header: 'Neto',
      render: (r: PayrollRunReceiptDto) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${r.netPayableAmount.toFixed(2)}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (r: PayrollRunReceiptDto) => (
        <VortexStatusBadge
          status={r.status === 'Timbrado' ? 'OK' : 'INFO'}
          labelOverride={r.status}
        />
      ),
    },
    {
      key: 'sat',
      header: 'Timbrado SAT',
      render: (r: PayrollRunReceiptDto) =>
        r.cfdiUuid ? (
          <VortexCopyChip value={r.cfdiUuid} label={r.cfdiUuid.substring(0, 8) + '...'} />
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Sin timbrar</span>
        ),
    },
    {
      key: 'actions',
      header: 'Acción',
      align: 'right' as const,
      render: (r: PayrollRunReceiptDto) =>
        r.status !== 'Timbrado' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => handleStampReceipt(r.id)}
            icon={FileCheck2}
          >
            Timbrar
          </VortexButton>
        ) : null,
    },
  ];
}
