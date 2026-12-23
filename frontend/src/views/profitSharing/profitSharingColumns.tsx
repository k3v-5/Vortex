import { Eye, CheckCircle2, ShieldCheck, XCircle } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  type VortexDataGridColumn,
} from '../../components/vortex';
import type { ProfitSharingReceiptDto } from '../../types/modular-engine';

export interface ProfitSharingColumnActions {
  onViewDetail: (receipt: ProfitSharingReceiptDto) => void;
  onAuthorize: (receipt: ProfitSharingReceiptDto) => void;
  onStamp: (receiptId: number) => void;
  onCancel: (receiptId: number) => void;
}

export const getReceiptColumns = (
  actions: ProfitSharingColumnActions
): VortexDataGridColumn<ProfitSharingReceiptDto>[] => [
  {
    key: 'folioNumber',
    header: 'Folio Recibo',
    render: (row) => (
      <div className="flex items-center gap-1.5 font-mono text-xs font-semibold text-[color:var(--vtx-textPrimary)]">
        <span>{row.folioNumber}</span>
        <VortexCopyChip value={row.folioNumber} />
      </div>
    ),
  },
  {
    key: 'employee',
    header: 'Trabajador',
    render: (row) => (
      <div>
        <div className="text-xs font-semibold text-[color:var(--vtx-textPrimary)]">{row.employeeFullName}</div>
        <div className="text-[11px] text-[color:var(--vtx-textMuted)] font-mono">{row.employeeNumber} &bull; {row.jobPosition}</div>
      </div>
    ),
  },
  {
    key: 'daysWorkedInYear',
    header: 'Días / Salario',
    render: (row) => (
      <div className="text-right">
        <div className="text-xs font-medium text-[color:var(--vtx-textPrimary)]">{row.daysWorkedInYear} días</div>
        <div className="text-[11px] text-[color:var(--vtx-textMuted)]">${row.dailyWage.toLocaleString('es-MX', { minimumFractionDigits: 2 })}/día</div>
      </div>
    ),
  },
  {
    key: 'grossPtuPayable',
    header: 'PTU Bruta',
    render: (row) => (
      <div className="text-right">
        <div className="text-xs font-semibold text-[color:var(--vtx-textPrimary)]">
          ${row.grossPtuPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        {row.wasCapApplied && (
          <span className="text-[10px] text-[var(--vtx-semanticWarnText)] font-medium">Tope LFT Aplicado</span>
        )}
      </div>
    ),
  },
  {
    key: 'withheldIncomeTax',
    header: 'Retención ISR',
    render: (row) => (
      <div className="text-right text-xs font-mono text-[var(--vtx-semanticCritText)]">
        -${row.withheldIncomeTax.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </div>
    ),
  },
  {
    key: 'netPtuToPay',
    header: 'Neto a Pagar',
    render: (row) => (
      <div className="text-right font-bold text-xs text-[var(--vtx-semanticOkText)] font-mono">
        ${row.netPtuToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (row) => <VortexStatusBadge status={row.status} />,
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (row) => (
      <div className="flex items-center gap-1.5 justify-end">
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => actions.onViewDetail(row)}
        >
          <Eye className="w-3.5 h-3.5 text-[color:var(--vtx-textPrimary)]" />
        </VortexButton>
        {row.status === 'CALCULATED' && (
          <VortexButton
            variant="cryo"
            size="sm"
            onClick={() => actions.onAuthorize(row)}
          >
            <CheckCircle2 className="w-3.5 h-3.5" />
          </VortexButton>
        )}
        {row.status === 'DISPERSED' && (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => actions.onStamp(row.id)}
          >
            <ShieldCheck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
          </VortexButton>
        )}
        {row.status !== 'CANCELLED' && row.status !== 'STAMPED' && (
          <VortexButton
            variant="danger"
            size="sm"
            onClick={() => actions.onCancel(row.id)}
          >
            <XCircle className="w-3.5 h-3.5" />
          </VortexButton>
        )}
      </div>
    ),
  },
];
