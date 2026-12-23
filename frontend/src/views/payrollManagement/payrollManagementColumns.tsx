import { Eye } from 'lucide-react';
import { VortexDataTableColumn, VortexButton } from '../../components/vortex';
import { PayrollEnginePeriodDto, PayrollEngineReceiptDto } from '../../types/modular-engine';

export function getPeriodColumns(
  selectedPeriodId: number | null,
  onAuthorize: (periodId: number) => void,
  onViewReceipts: (periodId: number) => void
): VortexDataTableColumn<PayrollEnginePeriodDto>[] {
  return [
    {
      header: 'Código',
      accessor: (p: PayrollEnginePeriodDto) => (
        <div className="flex items-center gap-2 font-semibold text-[var(--vtx-textPrimary)]">
          {p.periodCode}
          {selectedPeriodId === p.id && <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticOkText)]" />}
        </div>
      ),
    },
    { header: 'Tipo', accessor: 'periodType', className: 'text-[var(--vtx-textSecondary)]' },
    {
      header: 'Fechas Inicio / Fin',
      accessor: (p: PayrollEnginePeriodDto) =>
        `${new Date(p.startDateUtc).toLocaleDateString('es-MX')} al ${new Date(p.endDateUtc).toLocaleDateString(
          'es-MX'
        )}`,
      className: 'text-xs text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Fecha Pago',
      accessor: (p: PayrollEnginePeriodDto) => new Date(p.paymentDateUtc).toLocaleDateString('es-MX'),
      className: 'text-xs text-[var(--vtx-textMuted)]',
    },
    {
      header: 'Colaboradores',
      align: 'center',
      accessor: 'totalEmployeesCount',
      className: 'font-bold text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Neto Dispersado',
      align: 'right',
      accessor: (p: PayrollEnginePeriodDto) =>
        `$${p.totalNetDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-mono font-semibold text-[var(--vtx-semanticOkText)]',
    },
    {
      header: 'Estado',
      align: 'center',
      accessor: (p: PayrollEnginePeriodDto) => {
        const style =
          p.status === 'Autorizado'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
            : p.status === 'Dispersado'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
            : p.status === 'Calculado'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border-[var(--vtx-borderStrong)]';
        return <span className={`px-2.5 py-1 text-xs rounded-full font-medium border ${style}`}>{p.status}</span>;
      },
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (p: PayrollEnginePeriodDto) => (
        <div className="flex items-center justify-center gap-2" onClick={(e) => e?.stopPropagation()}>
          {p.status !== 'Autorizado' && p.status !== 'Dispersado' && (
            <VortexButton variant="primary" size="xs" onClick={() => onAuthorize(p.id)}>
              Autorizar
            </VortexButton>
          )}
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewReceipts(p.id)}
            title="Ver Recibos"
            icon={Eye}
          />
        </div>
      ),
    },
  ];
}

export function getReceiptColumns(
  onViewDetail: (r: PayrollEngineReceiptDto) => void,
  onStamp: (receiptId: number) => void
): VortexDataTableColumn<PayrollEngineReceiptDto>[] {
  return [
    {
      header: 'Folio Recibo',
      accessor: 'receiptFolio',
      className: 'font-mono font-medium text-[var(--vtx-textPrimary)]',
    },
    {
      header: 'Colaborador / Puesto',
      accessor: (r: PayrollEngineReceiptDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{r.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {r.jobPosition} ({r.employeeNumber})
          </div>
        </div>
      ),
    },
    {
      header: 'RFC / CURP',
      accessor: (r: PayrollEngineReceiptDto) => (
        <div className="font-mono text-xs">
          <div className="text-[var(--vtx-textPrimary)]">{r.employeeRfc}</div>
          <div className="text-[var(--vtx-textMuted)]">{r.employeeCurp}</div>
        </div>
      ),
    },
    {
      header: 'Percepciones',
      align: 'right',
      accessor: (r: PayrollEngineReceiptDto) =>
        `$${r.totalGrossPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-mono text-[var(--vtx-semanticOkText)]',
    },
    {
      header: 'Deducciones',
      align: 'right',
      accessor: (r: PayrollEngineReceiptDto) =>
        `$${r.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-mono text-[var(--vtx-semanticCritText)]',
    },
    {
      header: 'Neto a Pagar',
      align: 'right',
      accessor: (r: PayrollEngineReceiptDto) =>
        `$${r.netSalaryToPay.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
      className: 'font-mono font-bold text-[var(--vtx-semanticCryoText)]',
    },
    {
      header: 'Estado CFDI',
      align: 'center',
      accessor: (r: PayrollEngineReceiptDto) => (
        <span
          className={`px-2 py-0.5 text-xs rounded-full font-medium border ${
            r.status === 'Timbrado'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {r.status}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (r: PayrollEngineReceiptDto) => (
        <div className="flex items-center justify-center gap-2">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewDetail(r)}
            title="Ver Detalle y Acuse SAT"
            icon={Eye}
          />
          {r.status !== 'Timbrado' && (
            <VortexButton variant="primary" size="xs" onClick={() => onStamp(r.id)}>
              Timbrar SAT
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}
