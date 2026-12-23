import {
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type {
  UserAutomaticReportScheduleDto,
  MonthlyCollectionCutoffDto,
  GenericReportExecutionDto,
} from './imssIdseAndUserSecurityTypes';

export function getReportScheduleColumns() {
  return [
    {
      key: 'reportTitle',
      header: 'Reporte',
      render: (s: UserAutomaticReportScheduleDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{s.reportTitle}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">{s.reportKey}</div>
        </div>
      ),
    },
    {
      key: 'cronExpression',
      header: 'Expresión Cron / Frecuencia',
      render: (s: UserAutomaticReportScheduleDto) => (
        <div className="text-xs">
          <div className="font-mono text-[var(--vtx-semanticCryoText)]">{s.cronExpression}</div>
          <div className="text-[var(--vtx-textMuted)]">{s.cronDescription}</div>
        </div>
      ),
    },
    {
      key: 'outputFormat',
      header: 'Formato',
      render: (s: UserAutomaticReportScheduleDto) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {s.outputFormat}
        </span>
      ),
    },
    {
      key: 'recipientEmails',
      header: 'Destinatarios',
      render: (s: UserAutomaticReportScheduleDto) => (
        <span className="text-xs text-[var(--vtx-textMuted)] max-w-xs truncate block">{s.recipientEmails}</span>
      ),
    },
    {
      key: 'nextRunAtUtc',
      header: 'Próxima Ejecución',
      render: (s: UserAutomaticReportScheduleDto) => (
        <span className="text-xs font-medium text-[var(--vtx-textPrimary)]">
          {s.nextRunAtUtc ? new Date(s.nextRunAtUtc).toLocaleString() : 'Pendiente'}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      render: (s: UserAutomaticReportScheduleDto) => (
        <VortexStatusBadge status={s.isActive ? 'success' : 'neutral'} labelOverride={s.isActive ? 'ACTIVO' : 'PAUSADO'} />
      ),
    },
  ];
}

export function getCollectionCutoffColumns() {
  return [
    {
      key: 'executiveName',
      header: 'Ejecutivo de Cuentas',
      render: (c: MonthlyCollectionCutoffDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.executiveName}</span>
      ),
    },
    {
      key: 'period',
      header: 'Periodo',
      render: (c: MonthlyCollectionCutoffDto) => <span className="text-xs font-mono">{c.period}</span>,
    },
    {
      key: 'totalAssignedInvoices',
      header: 'Facturas Asignadas',
      align: 'center' as const,
      render: (c: MonthlyCollectionCutoffDto) => <span className="font-medium">{c.totalAssignedInvoices}</span>,
    },
    {
      key: 'totalAmountReceivable',
      header: 'Monto Exigible ($)',
      align: 'right' as const,
      render: (c: MonthlyCollectionCutoffDto) => <span className="font-medium">${c.totalAmountReceivable.toLocaleString()}</span>,
    },
    {
      key: 'collectedAmount',
      header: 'Cobrado ($)',
      align: 'right' as const,
      render: (c: MonthlyCollectionCutoffDto) => (
        <span className="font-medium text-[var(--vtx-semanticOkText)]">
          ${c.collectedAmount.toLocaleString()}
        </span>
      ),
    },
    {
      key: 'outstandingBalance',
      header: 'Saldo Pendiente ($)',
      align: 'right' as const,
      render: (c: MonthlyCollectionCutoffDto) => (
        <span className="font-medium text-[var(--vtx-semanticCritText)]">
          ${c.outstandingBalance.toLocaleString()}
        </span>
      ),
    },
    {
      key: 'collectionEfficiencyRate',
      header: 'Eficacia Cobranza',
      align: 'center' as const,
      render: (c: MonthlyCollectionCutoffDto) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          {c.collectionEfficiencyRate.toFixed(1)}%
        </span>
      ),
    },
  ];
}

export function getReportLogColumns() {
  return [
    {
      key: 'reportKey',
      header: 'Clave',
      render: (log: GenericReportExecutionDto) => <span className="font-mono text-xs">{log.reportKey}</span>,
    },
    {
      key: 'reportName',
      header: 'Nombre del Reporte',
      render: (log: GenericReportExecutionDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{log.reportName}</span>
      ),
    },
    {
      key: 'executedBy',
      header: 'Ejecutado Por',
      render: (log: GenericReportExecutionDto) => <span className="text-xs">{log.executedBy}</span>,
    },
    {
      key: 'executedAtUtc',
      header: 'Fecha y Hora',
      render: (log: GenericReportExecutionDto) => (
        <span className="text-xs">{new Date(log.executedAtUtc).toLocaleString()}</span>
      ),
    },
    {
      key: 'outputFormat',
      header: 'Formato',
      render: (log: GenericReportExecutionDto) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {log.outputFormat}
        </span>
      ),
    },
    {
      key: 'documentSha256Hash',
      header: 'Huella Control',
      render: (log: GenericReportExecutionDto) => (
        <VortexCopyChip value={log.documentSha256Hash} label={log.documentSha256Hash.substring(0, 8) + '...'} />
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      render: (log: GenericReportExecutionDto) => (
        <VortexStatusBadge status="success" labelOverride={log.status} />
      ),
    },
  ];
}
