import { VortexStatusBadge } from '../../components/vortex';
import {
  PayrollImssVariabilityRecordDto,
  PayrollSuaInfonavitConfrontaDto,
} from '../../types/modular-engine';

export const variabilityColumns = [
  {
    key: 'employee',
    header: 'Num / Colaborador',
    render: (v: PayrollImssVariabilityRecordDto) => (
      <div className="font-semibold text-[var(--vtx-textPrimary)]">
        {v.employeeName}
        <div className="text-xs text-[var(--vtx-textMuted)]">{v.employeeNumber}</div>
      </div>
    ),
  },
  {
    key: 'nss',
    header: 'NSS',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono">{v.nss}</span>,
  },
  {
    key: 'fixedSbc',
    header: 'SBC Fijo Actual',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono">${v.fixedSbc.toFixed(2)}</span>,
  },
  {
    key: 'variables',
    header: 'Total Variables Bimestre',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono">${v.variablePerceptionsTotal.toFixed(2)}</span>,
  },
  {
    key: 'daysWorked',
    header: 'Días Laborados',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono">{v.daysWorkedInBiMonth} días</span>,
  },
  {
    key: 'average',
    header: 'Promedio Diario Variable',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono font-medium">${v.averageDailyVariableAmount.toFixed(2)}</span>,
  },
  {
    key: 'calculatedSbc',
    header: 'Nuevo SBC Calculado',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono">${v.calculatedTotalSbc.toFixed(2)}</span>,
  },
  {
    key: 'cappedSbc',
    header: 'SBC Topado (25 UMA)',
    render: (v: PayrollImssVariabilityRecordDto) => <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">${v.cappedSbcApplied.toFixed(2)}</span>,
  },
  {
    key: 'idseStatus',
    header: 'Estatus IDSE',
    render: (v: PayrollImssVariabilityRecordDto) => (
      <VortexStatusBadge
        status={v.isNotifiedToImssIdse ? 'OK' : 'SLA_WARN'}
        labelOverride={v.isNotifiedToImssIdse ? 'Transmitido IDSE' : 'Pendiente IDSE'}
      />
    ),
  },
];

export const confrontaColumns = [
  {
    key: 'employee',
    header: 'Colaborador / NSS',
    render: (c: PayrollSuaInfonavitConfrontaDto) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{c.employeeName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">NSS: {c.nss}</div>
      </div>
    ),
  },
  {
    key: 'creditNumber',
    header: 'No. Crédito Infonavit',
    render: (c: PayrollSuaInfonavitConfrontaDto) => <span className="font-mono">{c.infonavitCreditNumber || 'N/A'}</span>,
  },
  {
    key: 'internalPayroll',
    header: 'Nómina Interna',
    render: (c: PayrollSuaInfonavitConfrontaDto) => <span className="font-mono">${c.internalPayrollAmount.toFixed(2)}</span>,
  },
  {
    key: 'suaEmitted',
    header: 'Emisión SUA',
    render: (c: PayrollSuaInfonavitConfrontaDto) => <span className="font-mono">${c.suaEmittedAmount.toFixed(2)}</span>,
  },
  {
    key: 'imssCedula',
    header: 'Cédula IMSS',
    render: (c: PayrollSuaInfonavitConfrontaDto) => <span className="font-mono">${c.imssCedulaAmount.toFixed(2)}</span>,
  },
  {
    key: 'infonavitEba',
    header: 'Infonavit EBA',
    render: (c: PayrollSuaInfonavitConfrontaDto) => <span className="font-mono">${c.infonavitEbaAmount.toFixed(2)}</span>,
  },
  {
    key: 'netDiff',
    header: 'Diferencia Neta',
    render: (c: PayrollSuaInfonavitConfrontaDto) => (
      <span
        className={`font-mono font-bold ${
          c.netDifferenceAmount !== 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'
        }`}
      >
        ${c.netDifferenceAmount.toFixed(2)}
      </span>
    ),
  },
  {
    key: 'diffType',
    header: 'Tipo Discrepancia',
    render: (c: PayrollSuaInfonavitConfrontaDto) => (
      <VortexStatusBadge
        status={c.differenceType === 'Coincidente' ? 'OK' : 'SLA_WARN'}
        labelOverride={c.differenceType}
      />
    ),
  },
  {
    key: 'resolution',
    header: 'Resolución',
    render: (c: PayrollSuaInfonavitConfrontaDto) => (
      <VortexStatusBadge
        status={c.isResolved ? 'OK' : 'INFO'}
        labelOverride={c.isResolved ? 'Resuelto' : 'Pendiente'}
      />
    ),
  },
];
