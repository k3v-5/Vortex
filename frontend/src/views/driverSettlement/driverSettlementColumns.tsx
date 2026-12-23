import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';
import {
  DriverTripSettlementDto,
  DriverRouteLegPaymentDto,
  DriverSettlementPerceptionDto,
  DriverSettlementDeductionDto
} from '../../types/modular-engine';

export const settlementColumns: VortexDataTableColumn<DriverTripSettlementDto>[] = [
  {
    id: 'folio',
    header: 'Folio',
    render: (s) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{s.settlementFolio}</span>
  },
  {
    id: 'driver',
    header: 'Operador',
    render: (s) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{s.operatorName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{s.operatorRfc}</div>
      </div>
    )
  },
  {
    id: 'type',
    header: 'Modalidad',
    render: (s) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-xs font-medium">
        {s.settlementType}
      </span>
    )
  },
  {
    id: 'distance',
    header: 'Kms Totales',
    align: 'right',
    render: (s) => <span className="font-mono text-[var(--vtx-textSecondary)]">{s.totalDistanceKm.toLocaleString()} km</span>
  },
  {
    id: 'net',
    header: 'Neto a Pagar',
    align: 'right',
    render: (s) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
        ${s.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (s) => <VortexStatusBadge status={s.status} />
  }
];

export const routeLegColumns: VortexDataTableColumn<DriverRouteLegPaymentDto>[] = [
  {
    id: 'order',
    header: 'Orden Asignación',
    render: (leg) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{leg.assignmentOrderFolio}</span>
  },
  {
    id: 'route',
    header: 'Origen - Destino',
    render: (leg) => (
      <span className="text-[var(--vtx-textSecondary)]">
        {leg.routeOrigin} &rarr; {leg.routeDestination}
      </span>
    )
  },
  {
    id: 'type',
    header: 'Tipo Tramo',
    align: 'center',
    render: (leg) => (
      <VortexStatusBadge status={leg.isLoadedLeg ? 'CARGADO' : 'VACIO'} />
    )
  },
  {
    id: 'distance',
    header: 'Distancia',
    align: 'right',
    render: (leg) => <span className="font-mono">{leg.distanceKm} km</span>
  },
  {
    id: 'freight',
    header: 'Flete Facturado',
    align: 'right',
    render: (leg) => <span className="font-mono">${leg.freightBilledAmount.toFixed(2)}</span>
  },
  {
    id: 'rate',
    header: 'Tarifa / %',
    align: 'right',
    render: (leg) => <span className="font-mono">{leg.ratePerKmOrPercent}</span>
  },
  {
    id: 'earnings',
    header: 'Ganancia Destajo',
    align: 'right',
    render: (leg) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
        ${leg.subtotalLegEarnings.toFixed(2)}
      </span>
    )
  }
];

export const perceptionColumns: VortexDataTableColumn<DriverSettlementPerceptionDto>[] = [
  {
    id: 'type',
    header: 'Tipo Percepción',
    render: (p) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] text-xs font-semibold">
        {p.perceptionType}
      </span>
    )
  },
  {
    id: 'description',
    header: 'Descripción',
    render: (p) => <span className="text-[var(--vtx-textSecondary)]">{p.description}</span>
  },
  {
    id: 'sat',
    header: 'Clave SAT',
    align: 'center',
    render: (p) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{p.satPerceptionCode}</span>
  },
  {
    id: 'qty',
    header: 'Cantidad',
    align: 'right',
    render: (p) => <span className="font-mono">{p.quantity}</span>
  },
  {
    id: 'rate',
    header: 'Tarifa Unit.',
    align: 'right',
    render: (p) => <span className="font-mono">${p.unitRate.toFixed(2)}</span>
  },
  {
    id: 'amount',
    header: 'Total Importe',
    align: 'right',
    render: (p) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] font-mono">
        +${p.totalAmount.toFixed(2)}
      </span>
    )
  }
];

export const deductionColumns: VortexDataTableColumn<DriverSettlementDeductionDto>[] = [
  {
    id: 'type',
    header: 'Tipo Deducción',
    render: (d) => (
      <span className="px-2 py-0.5 rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] text-xs font-semibold">
        {d.deductionType}
      </span>
    )
  },
  {
    id: 'description',
    header: 'Descripción',
    render: (d) => <span className="text-[var(--vtx-textSecondary)]">{d.description}</span>
  },
  {
    id: 'sat',
    header: 'Clave SAT',
    align: 'center',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{d.satDeductionCode}</span>
  },
  {
    id: 'ref',
    header: 'Ref. Origen',
    align: 'center',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{d.sourceReferenceFolio || '-'}</span>
  },
  {
    id: 'amount',
    header: 'Monto Descontado',
    align: 'right',
    render: (d) => (
      <span className="font-bold text-[var(--vtx-semanticCritText)] font-mono">
        -${d.amount.toFixed(2)}
      </span>
    )
  }
];
