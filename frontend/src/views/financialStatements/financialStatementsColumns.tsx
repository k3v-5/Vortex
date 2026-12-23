import { CheckCircle2, Lock, ArrowRightLeft } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataGridColumn,
} from '../../components/vortex';
import {
  AccountingPeriodControlDto,
  CompanyAccountingParameterDto,
} from './types';

export const getTrialColumns = (): VortexDataGridColumn<any>[] => [
  { key: 'accountCode', header: 'Cuenta Contable', sortable: true, width: 130 },
  { key: 'accountName', header: 'Nombre de Cuenta', sortable: true },
  {
    key: 'satGroupingCode',
    header: 'Código SAT',
    sortable: true,
    width: 120,
    render: (item) => <VortexStatusBadge status="INFO" labelOverride={item.satGroupingCode} />,
  },
  {
    key: 'nature',
    header: 'Naturaleza',
    sortable: true,
    width: 110,
    render: (item) => (
      <span
        className="text-xs font-semibold px-2 py-0.5 rounded border"
        style={{
          backgroundColor: item.nature === 'DEUDORA' ? 'var(--vtx-semanticCryoBg)' : 'var(--vtx-semanticOkBg)',
          color: item.nature === 'DEUDORA' ? 'var(--vtx-semanticCryoText)' : 'var(--vtx-semanticOkText)',
          borderColor: item.nature === 'DEUDORA' ? 'var(--vtx-semanticCryoBorder)' : 'var(--vtx-semanticOkBorder)',
        }}
      >
        {item.nature}
      </span>
    ),
  },
  {
    key: 'initialBalanceMxn',
    header: 'Saldo Inicial',
    align: 'right',
    render: (item) => `$${item.initialBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'debitMxn',
    header: 'Cargos',
    align: 'right',
    render: (item) => `$${item.debitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'creditMxn',
    header: 'Abonos',
    align: 'right',
    render: (item) => `$${item.creditMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'finalBalanceMxn',
    header: 'Saldo Final',
    align: 'right',
    render: (item) => (
      <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">
        ${item.finalBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const getPeriodsColumns = (
  onClosePeriod: (period: AccountingPeriodControlDto) => void
): VortexDataGridColumn<AccountingPeriodControlDto>[] => [
  { key: 'fiscalMonth', header: 'Mes', width: 70, align: 'center' },
  { key: 'monthName', header: 'Periodo', sortable: true, width: 130 },
  {
    key: 'status',
    header: 'Estatus',
    width: 120,
    render: (p) => (
      <VortexStatusBadge
        status={p.status === 'Cerrado' ? 'SUCCESS' : 'WARNING'}
        labelOverride={p.status}
      />
    ),
  },
  {
    key: 'totalDebitsMxn',
    header: 'Total Cargos',
    align: 'right',
    render: (p) => `$${p.totalDebitsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'totalCreditsMxn',
    header: 'Total Abonos',
    align: 'right',
    render: (p) => `$${p.totalCreditsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'netIncomeMxn',
    header: 'Resultado Neto',
    align: 'right',
    render: (p) => (
      <span className="font-bold text-[color:var(--vtx-semanticOkText)]">
        ${p.netIncomeMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  { key: 'closedByUser', header: 'Cerró / Modificó', render: (p) => p.closedByUser || '—' },
  {
    key: 'actions',
    header: 'Acción',
    align: 'center',
    width: 130,
    render: (p) =>
      p.status === 'Abierto' ? (
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onClosePeriod(p)}
        >
          <Lock className="w-3.5 h-3.5 mr-1 text-[color:var(--vtx-semanticWarnText)]" />
          Cerrar Mes
        </VortexButton>
      ) : (
        <span className="text-xs text-[color:var(--vtx-textMuted)] flex items-center justify-center">
          <CheckCircle2 className="w-3.5 h-3.5 mr-1 text-[color:var(--vtx-semanticOkText)]" /> Auditado
        </span>
      ),
  },
];

export const getParamsColumns = (
  onEditParam: (param: CompanyAccountingParameterDto) => void
): VortexDataGridColumn<CompanyAccountingParameterDto>[] => [
  {
    key: 'grouping',
    header: 'Agrupación',
    width: 140,
    render: (param) => <VortexStatusBadge status="INFO" labelOverride={param.grouping} />,
  },
  { key: 'parameterKey', header: 'Clave Parámetro', sortable: true, width: 230 },
  {
    key: 'parameterValue',
    header: 'Valor Asignado',
    sortable: true,
    render: (param) => (
      <span className="font-mono text-xs font-semibold text-[color:var(--vtx-semanticCryoText)] px-2 py-0.5 rounded bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)]">
        {param.parameterValue}
      </span>
    ),
  },
  { key: 'description', header: 'Descripción de Regla Contable' },
  {
    key: 'status',
    header: 'Estatus',
    width: 100,
    render: (param) => (
      <VortexStatusBadge status={param.status === 'ACTIVO' ? 'SUCCESS' : 'DEFAULT'} labelOverride={param.status} />
    ),
  },
  {
    key: 'actions',
    header: 'Editar',
    width: 100,
    align: 'center',
    render: (param) => (
      <VortexButton
        variant="ghost"
        size="sm"
        onClick={() => onEditParam(param)}
      >
        Ajustar
      </VortexButton>
    ),
  },
];

export const getAuxiliaryColumns = (
  onTransfer: (item: any) => void
): VortexDataGridColumn<any>[] => [
  {
    key: 'journalEntryFolio',
    header: 'Póliza',
    width: 160,
    render: (item) => <VortexCopyChip value={item.journalEntryFolio} label={item.journalEntryFolio} />,
  },
  {
    key: 'journalEntryType',
    header: 'Tipo',
    width: 90,
    align: 'center',
    render: (item) => <VortexStatusBadge status="DEFAULT" labelOverride={item.journalEntryType} />,
  },
  {
    key: 'entryDateUtc',
    header: 'Fecha',
    width: 110,
    render: (item) => new Date(item.entryDateUtc).toLocaleDateString('es-MX'),
  },
  { key: 'accountCode', header: 'Cuenta', width: 110, sortable: true },
  { key: 'accountName', header: 'Nombre Cuenta', sortable: true },
  { key: 'concept', header: 'Concepto Contable' },
  {
    key: 'debitMxn',
    header: 'Cargo',
    align: 'right',
    render: (item) => `$${item.debitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'creditMxn',
    header: 'Abono',
    align: 'right',
    render: (item) => `$${item.creditMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'actions',
    header: 'Traspaso',
    width: 110,
    align: 'center',
    render: (item) => (
      <VortexButton
        variant="ghost"
        size="sm"
        onClick={() => onTransfer(item)}
      >
        <ArrowRightLeft className="w-3.5 h-3.5 mr-1 text-[color:var(--vtx-semanticCryoText)]" /> Reclasificar
      </VortexButton>
    ),
  },
];
