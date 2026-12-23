import {
  EmployeeFonacotCreditDto,
  FonacotLayoutBatchImportDto,
  StatePayrollTaxRateConfigurationDto
} from '../../types/modular-engine';
import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';

export const fonacotColumns: VortexDataTableColumn<EmployeeFonacotCreditDto>[] = [
  {
    id: 'employeeFullName',
    header: 'Empleado',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{f.employeeFullName}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{f.employeeNumber}</div>
      </div>
    ),
  },
  {
    id: 'creditNumber',
    header: 'No. Crédito FONACOT',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{f.creditNumber}</span>
    ),
  },
  {
    id: 'totalCreditAmount',
    header: 'Monto Total',
    align: 'right',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono">${f.totalCreditAmount.toFixed(2)}</span>
    ),
  },
  {
    id: 'outstandingBalance',
    header: 'Saldo Insoluto',
    align: 'right',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono text-[var(--vtx-semanticWarnText)]">${f.outstandingBalance.toFixed(2)}</span>
    ),
  },
  {
    id: 'monthlyRetentionAmount',
    header: 'Retención Mensual',
    align: 'right',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${f.monthlyRetentionAmount.toFixed(2)}</span>
    ),
  },
  {
    id: 'periodRetentionAmount',
    header: 'Por Periodo',
    align: 'right',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">${f.periodRetentionAmount.toFixed(2)}</span>
    ),
  },
  {
    id: 'progress',
    header: 'Avance Plazo',
    align: 'center',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <span className="font-mono">{f.monthsPaid} / {f.totalTermsMonths} meses</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    accessor: (f: EmployeeFonacotCreditDto) => (
      <VortexStatusBadge status={f.status === 'ACTIVO' ? 'ACTIVE' : 'NEUTRAL'}>
        {f.status}
      </VortexStatusBadge>
    ),
  },
];

export const fonacotLayoutColumns: VortexDataTableColumn<FonacotLayoutBatchImportDto>[] = [
  {
    id: 'batchFolio',
    header: 'Folio Lote',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{l.batchFolio}</span>
    ),
  },
  {
    id: 'period',
    header: 'Periodo (Mes/Año)',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono">{l.month.toString().padStart(2, '0')}/{l.year}</span>
    ),
  },
  {
    id: 'fileName',
    header: 'Archivo Origen',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="text-[var(--vtx-textMuted)]">{l.fileName}</span>
    ),
  },
  {
    id: 'totalCreditsCount',
    header: 'Créditos',
    align: 'center',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono">{l.totalCreditsCount}</span>
    ),
  },
  {
    id: 'totalBilledByFonacot',
    header: 'Facturado FONACOT',
    align: 'right',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono">${l.totalBilledByFonacot.toFixed(2)}</span>
    ),
  },
  {
    id: 'totalWithheldByPayroll',
    header: 'Retenido Nómina',
    align: 'right',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">${l.totalWithheldByPayroll.toFixed(2)}</span>
    ),
  },
  {
    id: 'discrepancyAmount',
    header: 'Discrepancia',
    align: 'right',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">${l.discrepancyAmount.toFixed(2)}</span>
    ),
  },
  {
    id: 'discrepancyStatus',
    header: 'Dictamen',
    align: 'center',
    accessor: (l: FonacotLayoutBatchImportDto) => (
      <VortexStatusBadge status={l.discrepancyStatus === 'CUADRADO' ? 'ACTIVE' : 'WARNING'}>
        {l.discrepancyStatus}
      </VortexStatusBadge>
    ),
  },
];

export const stateTaxColumns: VortexDataTableColumn<StatePayrollTaxRateConfigurationDto>[] = [
  {
    id: 'stateName',
    header: 'Estado',
    accessor: (s: StatePayrollTaxRateConfigurationDto) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{s.stateName}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{s.stateCode}</div>
      </div>
    ),
  },
  {
    id: 'taxRatePercentage',
    header: 'Tasa ISN',
    align: 'center',
    accessor: (s: StatePayrollTaxRateConfigurationDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{s.taxRatePercentage}%</span>
    ),
  },
  {
    id: 'monthlyEstimatedBase',
    header: 'Base Salarial Est.',
    align: 'right',
    accessor: (s: StatePayrollTaxRateConfigurationDto) => (
      <span className="font-mono">${s.monthlyEstimatedBase.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    id: 'monthlyTaxPayable',
    header: 'Impuesto Mensual',
    align: 'right',
    accessor: (s: StatePayrollTaxRateConfigurationDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${s.monthlyTaxPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    id: 'appliesToBonuses',
    header: 'Aplica Aguinaldos',
    align: 'center',
    accessor: (s: StatePayrollTaxRateConfigurationDto) => (
      <span className={`font-semibold ${s.appliesToBonuses ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}`}>
        {s.appliesToBonuses ? 'SÍ' : 'NO'}
      </span>
    ),
  },
];
