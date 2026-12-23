import { VortexStatusBadge } from '../../components/vortex';
import {
  WeeklyCashFlowSummary,
  CashFlowForecastItem,
} from '../../types/modular-engine';

export function createWeeklyBreakdownColumns(tokens: any) {
  return [
    {
      key: 'weekNumber',
      header: 'Semana',
      render: (w: WeeklyCashFlowSummary) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>
          Semana {w.weekNumber}
        </span>
      ),
    },
    {
      key: 'dateRange',
      header: 'Rango de Fechas',
      render: (w: WeeklyCashFlowSummary) => (
        <span className="text-[11px]" style={{ color: tokens.textSecondary }}>
          {w.weekStartDateUtc.substring(0, 10)} al {w.weekEndDateUtc.substring(0, 10)}
        </span>
      ),
    },
    {
      key: 'projectedInflowsMxn',
      header: 'Ingresos Proyectados',
      align: 'right' as const,
      render: (w: WeeklyCashFlowSummary) => (
        <span className="font-mono font-semibold" style={{ color: tokens.semanticOkText }}>
          +${w.projectedInflowsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'projectedOutflowsMxn',
      header: 'Egresos Programados',
      align: 'right' as const,
      render: (w: WeeklyCashFlowSummary) => (
        <span className="font-mono font-semibold" style={{ color: tokens.semanticCritText }}>
          -${w.projectedOutflowsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'netOperatingFlowMxn',
      header: 'Flujo Operativo Neto',
      align: 'right' as const,
      render: (w: WeeklyCashFlowSummary) => (
        <span
          className="font-mono font-bold"
          style={{
            color: w.netOperatingFlowMxn >= 0 ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          ${w.netOperatingFlowMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'projectedEndingBalanceMxn',
      header: 'Saldo Final Proyectado',
      align: 'right' as const,
      render: (w: WeeklyCashFlowSummary) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${w.projectedEndingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'liquidityStatus',
      header: 'Estado',
      align: 'center' as const,
      render: (w: WeeklyCashFlowSummary) => (
        <VortexStatusBadge
          status={w.liquidityStatus}
          size="sm"
        />
      ),
    },
  ];
}

export function createForecastColumns(tokens: any) {
  return [
    {
      key: 'forecastDateUtc',
      header: 'Fecha Proyectada',
      render: (item: CashFlowForecastItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {item.forecastDateUtc.substring(0, 10)}
        </span>
      ),
    },
    {
      key: 'flowType',
      header: 'Tipo Flujo',
      render: (item: CashFlowForecastItem) => (
        <span
          className="inline-flex items-center text-[11px] font-bold px-2 py-0.5 rounded-[4px]"
          style={{
            backgroundColor: item.flowType === 'INGRESO' ? tokens.semanticOkBg : tokens.semanticCritBg,
            color: item.flowType === 'INGRESO' ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          {item.flowType}
        </span>
      ),
    },
    {
      key: 'category',
      header: 'Categoría',
      render: (item: CashFlowForecastItem) => (
        <span className="font-mono text-xs" style={{ color: tokens.textPrimary }}>
          {item.category}
        </span>
      ),
    },
    {
      key: 'concept',
      header: 'Concepto / Justificación',
      render: (item: CashFlowForecastItem) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {item.concept}
        </span>
      ),
    },
    {
      key: 'certaintyLevel',
      header: 'Certeza',
      align: 'center' as const,
      render: (item: CashFlowForecastItem) => (
        <span
          className="inline-flex items-center px-2 py-0.5 rounded-[4px] text-[11px] font-medium"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
          }}
        >
          {item.certaintyLevel}
        </span>
      ),
    },
    {
      key: 'projectedAmountMxn',
      header: 'Monto Proyectado',
      align: 'right' as const,
      render: (item: CashFlowForecastItem) => (
        <span
          className="font-mono font-bold"
          style={{
            color: item.flowType === 'INGRESO' ? tokens.semanticOkText : tokens.textPrimary,
          }}
        >
          ${item.projectedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center' as const,
      render: (item: CashFlowForecastItem) => (
        <VortexStatusBadge status={item.status} size="sm" />
      ),
    },
  ];
}
