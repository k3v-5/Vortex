import { Download } from 'lucide-react';
import {
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  ElectronicSatXmlBatchDto,
} from './types';

export const getAccountColumns = () => [
  { key: 'accountNumber', label: 'Cuenta Contable', width: 160 },
  { key: 'accountName', label: 'Nombre de la Cuenta' },
  {
    key: 'accountType',
    label: 'Tipo',
    width: 140,
    render: (row: ElectronicAccountDto) => (
      <VortexStatusBadge
        status={row.accountType === 'ACTIVO' ? 'success' : row.accountType === 'PASIVO' ? 'warning' : 'neutral'}
        labelOverride={row.accountType}
      />
    ),
  },
  { key: 'nature', label: 'Naturaleza', width: 110, align: 'center' as const },
  { key: 'satGroupingCode', label: 'Código SAT', width: 120, align: 'center' as const },
  {
    key: 'isAffectable',
    label: 'Afectable',
    width: 110,
    align: 'center' as const,
    render: (row: ElectronicAccountDto) => (
      <span className={`text-xs font-semibold px-2 py-0.5 rounded ${row.isAffectable ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'}`}>
        {row.isAffectable ? 'SÍ' : 'NO (Mayor)'}
      </span>
    ),
  },
  {
    key: 'currentBalance',
    label: 'Saldo Actual',
    width: 160,
    align: 'right' as const,
    render: (row: ElectronicAccountDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        ${Number(row.currentBalance).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })} {row.currency}
      </span>
    ),
  },
];

export const getVoucherColumns = (onViewDetail: (voucher: ElectronicJournalVoucherDto) => void) => [
  {
    key: 'folio',
    label: 'Folio',
    width: 130,
    render: (row: ElectronicJournalVoucherDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-accentPrimary)]">
        {row.series}-{String(row.folio).padStart(5, '0')}
      </span>
    ),
  },
  {
    key: 'voucherType',
    label: 'Tipo',
    width: 110,
    render: (row: ElectronicJournalVoucherDto) => (
      <VortexStatusBadge
        status={row.voucherType === 'INGRESOS' ? 'success' : row.voucherType === 'EGRESOS' ? 'warning' : 'neutral'}
        labelOverride={row.voucherType}
      />
    ),
  },
  {
    key: 'voucherDateUtc',
    label: 'Fecha',
    width: 110,
    render: (row: ElectronicJournalVoucherDto) => new Date(row.voucherDateUtc).toLocaleDateString('es-MX'),
  },
  { key: 'concept', label: 'Concepto General' },
  {
    key: 'totalDebits',
    label: 'Cargos (Debe)',
    width: 130,
    align: 'right' as const,
    render: (row: ElectronicJournalVoucherDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        ${Number(row.totalDebits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'totalCredits',
    label: 'Abonos (Haber)',
    width: 130,
    align: 'right' as const,
    render: (row: ElectronicJournalVoucherDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        ${Number(row.totalCredits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'isBalanced',
    label: 'Cuadre',
    width: 110,
    align: 'center' as const,
    render: (row: ElectronicJournalVoucherDto) => (
      row.isBalanced ? (
        <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">CUADRADA</span>
      ) : (
        <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">DESCUADRADA</span>
      )
    ),
  },
  {
    key: 'actions',
    label: 'Detalle',
    width: 110,
    align: 'center' as const,
    render: (row: ElectronicJournalVoucherDto) => (
      <VortexButton
        variant="ghost"
        onClick={() => onViewDetail(row)}
      >
        Ver Asientos
      </VortexButton>
    ),
  },
];

export const getTrialBalanceColumns = () => [
  { key: 'accountNumber', label: 'Cuenta', width: 140 },
  { key: 'accountName', label: 'Descripción' },
  { key: 'satGroupingCode', label: 'Agrupador SAT', width: 130, align: 'center' as const },
  {
    key: 'initialBalance',
    label: 'Saldo Inicial',
    width: 140,
    align: 'right' as const,
    render: (row: any) => (
      <span className="font-mono text-xs">
        ${Number(row.initialBalance).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'totalDebits',
    label: 'Debe (Cargos)',
    width: 140,
    align: 'right' as const,
    render: (row: any) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticOkText)] font-medium">
        ${Number(row.totalDebits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'totalCredits',
    label: 'Haber (Abonos)',
    width: 140,
    align: 'right' as const,
    render: (row: any) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)] font-medium">
        ${Number(row.totalCredits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'finalBalance',
    label: 'Saldo Final',
    width: 150,
    align: 'right' as const,
    render: (row: any) => (
      <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)]">
        ${Number(row.finalBalance).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const getSatXmlColumns = (onDownload: (content: string, fileName: string) => void) => [
  { key: 'xmlType', label: 'Tipo de Archivo', width: 220 },
  { key: 'periodNumber', label: 'Mes / Periodo', width: 120, align: 'center' as const, render: (row: ElectronicSatXmlBatchDto) => `Mes ${row.periodNumber}` },
  { key: 'rfc', label: 'RFC Emisor', width: 140 },
  { key: 'totalAccountsOrVouchers', label: 'Cuentas / Pólizas', width: 140, align: 'center' as const },
  {
    key: 'totalDebits',
    label: 'Total Cargos',
    width: 140,
    align: 'right' as const,
    render: (row: ElectronicSatXmlBatchDto) => `$${Number(row.totalDebits).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'generatedAtUtc',
    label: 'Fecha Generación',
    width: 160,
    render: (row: ElectronicSatXmlBatchDto) => new Date(row.generatedAtUtc).toLocaleString('es-MX'),
  },
  {
    key: 'download',
    label: 'Descargar',
    width: 120,
    align: 'center' as const,
    render: (row: ElectronicSatXmlBatchDto) => (
      <VortexButton
        variant="ghost"
        onClick={() => onDownload(row.generatedXmlContent, `${row.xmlType}_${row.rfc}_${row.fiscalYear}_${row.periodNumber}.xml`)}
      >
        <Download className="h-3.5 w-3.5 mr-1" />
        XML
      </VortexButton>
    ),
  },
];
