import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  FinancialRatioAnalysisDto,
  CashFlowForecastScheduleDto,
  TaxFuelIepsCostParameterDto,
} from '../../types/modular-engine';

export function getFinancialRatioColumns(): VortexDataTableColumn<FinancialRatioAnalysisDto>[] {
  return [
    {
      key: 'fiscalPeriod',
      header: 'Período',
      render: (r) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.fiscalPeriod}</span>,
    },
    {
      key: 'financialHealthGrade',
      header: 'Calificación',
      align: 'center',
      render: (r) => (
        <span
          className={`px-2.5 py-1 rounded text-xs font-bold font-mono ${
            r.financialHealthGrade.startsWith('A')
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : r.financialHealthGrade === 'B'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
          }`}
        >
          {r.financialHealthGrade}
        </span>
      ),
    },
    {
      key: 'liquidityRatio',
      header: 'Razón Corriente',
      align: 'right',
      className: 'font-mono font-semibold text-[var(--vtx-accentPrimary)]',
      render: (r) => `${r.liquidityRatio.toFixed(2)}x`,
    },
    {
      key: 'acidTestRatio',
      header: 'Prueba Ácida',
      align: 'right',
      className: 'font-mono',
      render: (r) => `${r.acidTestRatio.toFixed(2)}x`,
    },
    {
      key: 'workingCapital',
      header: 'Capital de Trabajo',
      align: 'right',
      className: 'font-mono font-medium',
      render: (r) => `$${r.workingCapital.toLocaleString('es-MX')}`,
    },
    {
      key: 'debtToEquityRatio',
      header: 'Apalancamiento',
      align: 'right',
      className: 'font-mono',
      render: (r) => `${r.debtToEquityRatio.toFixed(2)}x`,
    },
    {
      key: 'netMarginPercentage',
      header: 'Margen Neto',
      align: 'right',
      className: 'font-mono font-bold text-[var(--vtx-textPrimary)]',
      render: (r) => `${r.netMarginPercentage.toFixed(1)}%`,
    },
    {
      key: 'returnOnAssetsRoa',
      header: 'ROA',
      align: 'right',
      className: 'font-mono',
      render: (r) => `${r.returnOnAssetsRoa.toFixed(1)}%`,
    },
    {
      key: 'evaluatorUser',
      header: 'Evaluador',
      className: 'text-[var(--vtx-textSecondary)]',
    },
  ];
}

export function getCashFlowForecastColumns(
  onReconcile: (f: CashFlowForecastScheduleDto) => void
): VortexDataTableColumn<CashFlowForecastScheduleDto>[] {
  return [
    {
      key: 'forecastFolio',
      header: 'Folio',
      render: (f) => (
        <span className="font-mono font-semibold text-[var(--vtx-accentPrimary)]">
          <VortexCopyChip value={f.forecastFolio} />
        </span>
      ),
    },
    {
      key: 'forecastType',
      header: 'Tipo',
      render: (f) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-semibold ${
            f.forecastType === 'Cobranza'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          }`}
        >
          {f.forecastType}
        </span>
      ),
    },
    {
      key: 'partnerName',
      header: 'Cliente / Proveedor',
      render: (f) => <span className="font-medium text-[var(--vtx-textPrimary)]">{f.partnerName}</span>,
    },
    {
      key: 'invoiceNumber',
      header: 'Factura',
      className: 'font-mono text-[var(--vtx-textSecondary)]',
      render: (f) => f.invoiceNumber || 'Pendiente',
    },
    {
      key: 'forecastedPaymentDateUtc',
      header: 'Fecha Estimada',
      className: 'text-[var(--vtx-textSecondary)]',
      render: (f) => new Date(f.forecastedPaymentDateUtc).toLocaleDateString('es-MX'),
    },
    {
      key: 'expectedAmount',
      header: 'Importe Esperado ($)',
      align: 'right',
      className: 'font-mono font-bold text-[var(--vtx-textPrimary)]',
      render: (f) => `$${f.expectedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'actualReceivedAmount',
      header: 'Liquidado Real ($)',
      align: 'right',
      className: 'font-mono font-bold text-[var(--vtx-accentPrimary)]',
      render: (f) => `$${f.actualReceivedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'probabilityPercentage',
      header: 'Probabilidad',
      align: 'center',
      className: 'font-mono font-semibold',
      render: (f) => `${f.probabilityPercentage}%`,
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (f) => <VortexStatusBadge status={f.status} />,
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (f) =>
        f.status === 'Programado' ? (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onReconcile(f)}
          >
            Conciliar
          </VortexButton>
        ) : null,
    },
  ];
}

export function getTaxFuelIepsColumns(): VortexDataTableColumn<TaxFuelIepsCostParameterDto>[] {
  return [
    {
      key: 'fuelTypeDescription',
      header: 'Combustible',
      render: (i) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{i.fuelTypeDescription}</span>,
    },
    {
      key: 'legalDecreeReference',
      header: 'Referencia DOF',
      className: 'text-[var(--vtx-textSecondary)] font-mono',
    },
    {
      key: 'effectiveStartDateUtc',
      header: 'Inicio Vigencia',
      className: 'text-[var(--vtx-textSecondary)]',
      render: (i) => new Date(i.effectiveStartDateUtc).toLocaleDateString('es-MX'),
    },
    {
      key: 'effectiveEndDateUtc',
      header: 'Fin Vigencia',
      className: 'text-[var(--vtx-textSecondary)]',
      render: (i) => new Date(i.effectiveEndDateUtc).toLocaleDateString('es-MX'),
    },
    {
      key: 'incentiveAmountPerLiter',
      header: 'Estímulo ($/L)',
      align: 'right',
      className: 'font-mono font-bold text-[var(--vtx-semanticOkText)]',
      render: (i) => `$${i.incentiveAmountPerLiter.toFixed(4)}`,
    },
    {
      key: 'quotaAmountPerLiter',
      header: 'Cuota Oficial ($/L)',
      align: 'right',
      className: 'font-mono font-medium',
      render: (i) => `$${i.quotaAmountPerLiter.toFixed(4)}`,
    },
    {
      key: 'netEffectiveFuelTaxPerLiter',
      header: 'Cuota Neta ($/L)',
      align: 'right',
      className: 'font-mono font-bold text-[var(--vtx-accentPrimary)]',
      render: (i) => `$${i.netEffectiveFuelTaxPerLiter.toFixed(4)}`,
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (i) => <VortexStatusBadge status={i.status} />,
    },
  ];
}
