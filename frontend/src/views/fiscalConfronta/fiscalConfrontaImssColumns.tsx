import {
  ImssConfrontaBatchDto,
  ImssConfrontaDiscrepancyDto,
  ImssDeterminationCedulaDto,
  AnnualTaxAdjustmentRecordDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import { CreditCard } from 'lucide-react';

export const getBatchesColumns = (): VortexDataTableColumn<ImssConfrontaBatchDto>[] => [
  {
    header: 'Folio',
    key: 'batchFolio',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>,
  },
  {
    header: 'Periodo',
    key: 'period',
    render: (b) => <span>{b.fiscalYear}-{String(b.fiscalMonth).padStart(2, '0')}</span>,
  },
  {
    header: 'Tipo',
    key: 'batchType',
  },
  {
    header: 'Archivo Origen',
    key: 'sourceFileName',
    render: (b) => <span className="font-mono">{b.sourceFileName}</span>,
  },
  {
    header: 'Registros',
    key: 'totalRecordsProcessed',
    align: 'right',
    render: (b) => <span className="font-medium">{b.totalRecordsProcessed}</span>,
  },
  {
    header: 'Discrepancias',
    key: 'discrepanciesCount',
    align: 'right',
    render: (b) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">{b.discrepanciesCount}</span>,
  },
  {
    header: 'SBC ERP',
    key: 'totalErpSbcSumMxn',
    align: 'right',
    render: (b) => <span>${b.totalErpSbcSumMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'SBC IMSS',
    key: 'totalImssSbcSumMxn',
    align: 'right',
    render: (b) => <span>${b.totalImssSbcSumMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Variación',
    key: 'totalVarianceMxn',
    align: 'right',
    render: (b) => (
      <span className={`font-bold ${b.totalVarianceMxn !== 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
        ${b.totalVarianceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    render: (b) => <VortexStatusBadge status={b.status === 'CONCILIADO' ? 'ok' : 'warn'} labelOverride={b.status} />,
  },
];

export const getDiscrepanciesColumns = (
  onResolve: (d: ImssConfrontaDiscrepancyDto) => void
): VortexDataTableColumn<ImssConfrontaDiscrepancyDto>[] => [
  {
    header: 'Folio',
    key: 'discrepancyFolio',
    render: (d) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{d.discrepancyFolio}</span>,
  },
  {
    header: 'No. Emp',
    key: 'employeeNumber',
    render: (d) => <span className="font-mono">{d.employeeNumber}</span>,
  },
  {
    header: 'NSS',
    key: 'socialSecurityNumber',
    render: (d) => <span className="font-mono font-semibold">{d.socialSecurityNumber}</span>,
  },
  {
    header: 'Trabajador',
    key: 'employeeFullName',
    render: (d) => <span className="truncate max-w-[160px] inline-block">{d.employeeFullName}</span>,
  },
  {
    header: 'Tipo Incidencia',
    key: 'discrepancyType',
    render: (d) => <span className="font-medium text-[var(--vtx-semanticWarnText)]">{d.discrepancyType}</span>,
  },
  {
    header: 'Valor ERP',
    key: 'erpValue',
    align: 'right',
    render: (d) => <span>${d.erpValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Valor IMSS',
    key: 'imssValue',
    align: 'right',
    render: (d) => <span>${d.imssValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Variación',
    key: 'varianceAmount',
    align: 'right',
    render: (d) => <span className="font-bold text-[var(--vtx-semanticCritText)]">${d.varianceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Severidad',
    key: 'severity',
    render: (d) => (
      <VortexStatusBadge
        status={d.severity === 'CRITICA' ? 'crit' : d.severity === 'ALTA' ? 'warn' : 'accent'}
        labelOverride={d.severity}
      />
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    render: (d) => <VortexStatusBadge status={d.status === 'RESUELTA' ? 'ok' : 'crit'} labelOverride={d.status} />,
  },
  {
    header: 'Acción',
    key: 'action',
    align: 'right',
    render: (d) =>
      d.status !== 'RESUELTA' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onResolve(d)}
        >
          Resolver
        </VortexButton>
      ) : null,
  },
];

export const getCedulasColumns = (
  onPay: (c: ImssDeterminationCedulaDto) => void
): VortexDataTableColumn<ImssDeterminationCedulaDto>[] => [
  {
    header: 'Folio',
    key: 'cedulaFolio',
    render: (c) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{c.cedulaFolio}</span>,
  },
  {
    header: 'Bimestre',
    key: 'bimester',
    render: (c) => <span>{c.fiscalYear}-B{c.fiscalBimester}</span>,
  },
  {
    header: 'Reg. Patronal',
    key: 'employerRegistrationNumber',
    render: (c) => <span className="font-mono">{c.employerRegistrationNumber}</span>,
  },
  {
    header: 'Trabajadores',
    key: 'activeWorkersCount',
    align: 'right',
    render: (c) => <span className="font-medium">{c.activeWorkersCount}</span>,
  },
  {
    header: 'Fija Patronal',
    key: 'fixedPatronalQuotaMxn',
    align: 'right',
    render: (c) => <span>${c.fixedPatronalQuotaMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Riesgo Trabajo',
    key: 'occupationalRiskQuotaMxn',
    align: 'right',
    render: (c) => <span>${c.occupationalRiskQuotaMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'RCV / Vejez',
    key: 'severanceAndOldAgeQuotaMxn',
    align: 'right',
    render: (c) => <span>${c.severanceAndOldAgeQuotaMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Infonavit',
    key: 'infonavitTotalAmortizationMxn',
    align: 'right',
    render: (c) => <span>${c.infonavitTotalAmortizationMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Total a Liquidar',
    key: 'totalAmountPayableMxn',
    align: 'right',
    render: (c) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${c.totalAmountPayableMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Estatus',
    key: 'paymentStatus',
    render: (c) => <VortexStatusBadge status={c.paymentStatus === 'PAGADA' ? 'ok' : 'crit'} labelOverride={c.paymentStatus} />,
  },
  {
    header: 'Acción',
    key: 'action',
    align: 'right',
    render: (c) =>
      c.paymentStatus !== 'PAGADA' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          icon={CreditCard}
          onClick={() => onPay(c)}
        >
          Pagar
        </VortexButton>
      ) : null,
  },
];

export const getAdjustmentsColumns = (): VortexDataTableColumn<AnnualTaxAdjustmentRecordDto>[] => [
  {
    header: 'Folio',
    key: 'adjustmentFolio',
    render: (a) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{a.adjustmentFolio}</span>,
  },
  {
    header: 'Ejercicio',
    key: 'fiscalYear',
    render: (a) => <span className="font-semibold">{a.fiscalYear}</span>,
  },
  {
    header: 'No. Emp',
    key: 'employeeNumber',
    render: (a) => <span className="font-mono">{a.employeeNumber}</span>,
  },
  {
    header: 'RFC',
    key: 'rfc',
    render: (a) => <span className="font-mono">{a.rfc}</span>,
  },
  {
    header: 'Trabajador',
    key: 'employeeFullName',
    render: (a) => <span className="truncate max-w-[160px] inline-block">{a.employeeFullName}</span>,
  },
  {
    header: 'Ingresos Gravados',
    key: 'totalTaxableEarningsMxn',
    align: 'right',
    render: (a) => <span>${a.totalTaxableEarningsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'ISR Retenido',
    key: 'totalIsrWithheldDuringYearMxn',
    align: 'right',
    render: (a) => <span>${a.totalIsrWithheldDuringYearMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'ISR Anual',
    key: 'calculatedAnnualIsrMxn',
    align: 'right',
    render: (a) => <span className="font-medium">${a.calculatedAnnualIsrMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Saldo a Favor',
    key: 'balanceInFavorMxn',
    align: 'right',
    render: (a) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${a.balanceInFavorMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Saldo a Cargo',
    key: 'balancePayableMxn',
    align: 'right',
    render: (a) => <span className="font-bold text-[var(--vtx-semanticCritText)]">${a.balancePayableMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Dec. Propia',
    key: 'employeePresentsOwnDeclaration',
    render: (a) => (
      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${a.employeePresentsOwnDeclaration ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'}`}>
        {a.employeePresentsOwnDeclaration ? 'Sí' : 'No'}
      </span>
    ),
  },
  {
    header: 'Estatus',
    key: 'status',
    render: (a) => <VortexStatusBadge status={a.status === 'APLICADO' ? 'ok' : 'warn'} labelOverride={a.status} />,
  },
];
