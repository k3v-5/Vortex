import { Eye } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import { TripSettlementSummary, FuelLoadSummary } from '../../types/modular-engine';
import { getAuditStatusBadge } from './tripSettlementAndFuelColumns';

interface ThemeTokens {
  textPrimary: string;
  textSecondary: string;
  textMuted: string;
  bgElevated: string;
  semanticOkText: string;
  semanticWarnText: string;
  semanticCritText: string;
  accentPrimary: string;
}

export const getFuelLoadColumns = (
  tokens: ThemeTokens,
  onViewFuelDetail: (id: number) => void
) => [
  {
    key: 'folio',
    header: 'Folio Carga',
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
        {f.folio}
      </span>
    ),
  },
  {
    key: 'unit',
    header: 'Unidad',
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-semibold">
        {f.unitEconomicNumber}
      </span>
    ),
  },
  {
    key: 'driver',
    header: 'Operador',
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textSecondary }}>
        {f.operatorName}
      </span>
    ),
  },
  {
    key: 'date',
    header: 'Fecha',
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textMuted }}>
        {new Date(f.loadDateUtc).toLocaleDateString()}
      </span>
    ),
  },
  {
    key: 'station',
    header: 'Estación / Patio',
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-medium">
        {f.stationName} <span style={{ color: tokens.textMuted }}>({f.stationCity})</span>
      </span>
    ),
  },
  {
    key: 'source',
    header: 'Origen',
    align: 'center' as const,
    render: (f: FuelLoadSummary) => (
      <span
        style={{
          backgroundColor: tokens.bgElevated,
          color: tokens.textSecondary,
        }}
        className="inline-flex items-center px-2 py-0.5 rounded text-[11px] font-medium"
      >
        {f.sourceType.replace('_', ' ')}
      </span>
    ),
  },
  {
    key: 'odometer',
    header: 'Odómetro',
    align: 'right' as const,
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textMuted }} className="font-mono">
        {f.odometerKm.toLocaleString()} km
      </span>
    ),
  },
  {
    key: 'liters',
    header: 'Litros',
    align: 'right' as const,
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.semanticOkText }} className="font-mono font-bold">
        {f.liters.toLocaleString()} L
      </span>
    ),
  },
  {
    key: 'price',
    header: 'Precio/L',
    align: 'right' as const,
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textSecondary }} className="font-mono">
        ${f.pricePerLiter.toFixed(2)}
      </span>
    ),
  },
  {
    key: 'total',
    header: 'Importe Total',
    align: 'right' as const,
    render: (f: FuelLoadSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
        ${f.totalAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center' as const,
    render: (f: FuelLoadSummary) => (
      <VortexStatusBadge status="COMPLETED" labelOverride={f.status} size="sm" />
    ),
  },
  {
    key: 'action',
    header: 'Acción',
    align: 'center' as const,
    render: (f: FuelLoadSummary) => (
      <VortexButton
        variant="ghost"
        size="xs"
        onClick={() => onViewFuelDetail(f.id)}
        icon={Eye}
      >
        Detalle
      </VortexButton>
    ),
  },
];

export const getAuditColumns = (tokens: ThemeTokens) => [
  {
    key: 'folio',
    header: 'Folio Liquidación',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
        {s.folio}
      </span>
    ),
  },
  {
    key: 'unit',
    header: 'Unidad',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textPrimary }} className="font-mono font-semibold">
        {s.unitEconomicNumber}
      </span>
    ),
  },
  {
    key: 'driver',
    header: 'Operador',
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textSecondary }}>
        {s.operatorName}
      </span>
    ),
  },
  {
    key: 'distance',
    header: 'Distancia',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.textMuted }} className="font-mono">
        {s.totalKmTraveled.toLocaleString()} km
      </span>
    ),
  },
  {
    key: 'liters',
    header: 'Litros Cargados',
    align: 'right' as const,
    render: () => (
      <span style={{ color: tokens.textSecondary }} className="font-mono">
        395.00 L
      </span>
    ),
  },
  {
    key: 'yield',
    header: 'Rendimiento Real',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => {
      const hasFuel = s.totalKmTraveled > 0;
      return (
        <span style={{ color: tokens.textPrimary }} className="font-mono font-bold">
          {hasFuel ? (s.totalKmTraveled / 395).toFixed(2) : '0.00'} km/L
        </span>
      );
    },
  },
  {
    key: 'target',
    header: 'Meta (km/L)',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => {
      const targetYield = s.totalKmTraveled > 0 && (s.totalKmTraveled / 395) >= 2.55 ? 2.60 : 2.40;
      return (
        <span style={{ color: tokens.textMuted }} className="font-mono">
          {targetYield.toFixed(2)} km/L
        </span>
      );
    },
  },
  {
    key: 'variance',
    header: 'Variación %',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => {
      const actual = s.totalKmTraveled > 0 ? (s.totalKmTraveled / 395) : 0;
      const target = actual >= 2.55 ? 2.60 : 2.40;
      const variance = target > 0 ? ((actual - target) / target) * 100 : 0;
      const isPositive = variance >= 0;
      return (
        <span
          style={{ color: isPositive ? tokens.semanticOkText : tokens.semanticCritText }}
          className="font-mono font-semibold"
        >
          {isPositive ? `+${variance.toFixed(1)}%` : `${variance.toFixed(1)}%`}
        </span>
      );
    },
  },
  {
    key: 'deduction',
    header: 'Deducción',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => (
      <span style={{ color: tokens.semanticCritText }} className="font-mono font-semibold">
        ${s.fuelDeductionAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'bonus',
    header: 'Bono',
    align: 'right' as const,
    render: (s: TripSettlementSummary) => {
      const actual = s.totalKmTraveled > 0 ? (s.totalKmTraveled / 395) : 0;
      const bonus = actual > 2.60 ? 122.50 : 0.00;
      return (
        <span style={{ color: tokens.semanticOkText }} className="font-mono font-bold">
          ${bonus.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      );
    },
  },
  {
    key: 'status',
    header: 'Estatus Auditoría',
    align: 'center' as const,
    render: (s: TripSettlementSummary) => {
      const actual = s.totalKmTraveled > 0 ? (s.totalKmTraveled / 395) : 0;
      const status = actual > 2.60 ? 'EXCELENCIA_BONIFICABLE' : actual >= 2.30 ? 'CONFORME' : 'SOBRECONSUMO_PENALIZABLE';
      return getAuditStatusBadge(status);
    },
  },
];
