import { VortexDataTableColumn } from '../../components/vortex';
import { BorderCrossingTransferItem, TripProfitabilityRecordItem } from './types';

export const dryRunColumns: VortexDataTableColumn<BorderCrossingTransferItem>[] = [
  {
    id: 'folio',
    header: 'Folio Cruce',
    render: (tr) => <span className="font-bold">{tr.folio}</span>,
  },
  {
    id: 'order',
    header: 'Orden / Pedimento',
    render: (tr) => (
      <div>
        <span className="block font-medium">{tr.orderFolio || 'N/A'}</span>
        <span className="font-mono text-[10px] opacity-75">{tr.entryNumberOrPedimento}</span>
      </div>
    ),
  },
  {
    id: 'equipment',
    header: 'Tracto / Remolque',
    render: (tr) => (
      <span className="font-mono">
        {tr.tractorEconomicNumber} / {tr.trailerEconomicNumber}
      </span>
    ),
  },
  {
    id: 'reason',
    header: 'Motivo del Falso Flete',
    render: (tr) => <span className="font-medium text-[var(--vtx-semanticCritText)]">{tr.dryRunReason}</span>,
  },
  {
    id: 'cost',
    header: 'Tarifa Original',
    render: (tr) => <span>${tr.crossingCost.toFixed(2)} {tr.currency}</span>,
  },
  {
    id: 'charge',
    header: 'Cargo Aplicado (MXN)',
    align: 'right',
    render: (tr) => (
      <span className="font-bold text-[var(--vtx-semanticCritText)]">
        ${tr.dryRunChargeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const profitabilityColumns: VortexDataTableColumn<TripProfitabilityRecordItem>[] = [
  {
    id: 'orderFolio',
    header: 'Orden / Folio',
    render: (tr) => <span className="font-bold">{tr.orderFolio}</span>,
  },
  {
    id: 'customerRoute',
    header: 'Cliente y Ruta',
    render: (tr) => (
      <div>
        <span className="block font-semibold">{tr.customerName}</span>
        <span className="text-[11px] opacity-75">{tr.routeName}</span>
      </div>
    ),
  },
  {
    id: 'km',
    header: 'Km',
    align: 'right',
    render: (tr) => <span className="font-mono">{tr.totalDistanceKm.toFixed(0)}</span>,
  },
  {
    id: 'revenue',
    header: 'Ingreso MXN',
    align: 'right',
    render: (tr) => (
      <span className="font-mono font-medium">
        ${tr.totalRevenueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'costs',
    header: 'Costos MXN',
    align: 'right',
    render: (tr) => (
      <span className="font-mono opacity-80">
        ${tr.totalDirectCostsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'grossProfit',
    header: 'Utilidad MXN',
    align: 'right',
    render: (tr) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        ${tr.grossProfitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'marginPercent',
    header: 'Margen %',
    align: 'right',
    render: (tr) => (
      <span
        className={`font-extrabold ${
          tr.profitMarginPercent >= 25
            ? 'text-[var(--vtx-semanticOkText)]'
            : tr.profitMarginPercent >= 20
            ? 'text-[var(--vtx-semanticCryoText)]'
            : tr.profitMarginPercent > 0
            ? 'text-[var(--vtx-semanticWarnText)]'
            : 'text-[var(--vtx-semanticCritText)]'
        }`}
      >
        {tr.profitMarginPercent.toFixed(1)}%
      </span>
    ),
  },
  {
    id: 'marginPerKm',
    header: 'Margen/Km',
    align: 'right',
    render: (tr) => <span className="font-mono">${tr.marginPerKm.toFixed(2)}</span>,
  },
  {
    id: 'evaluation',
    header: 'Evaluación BI',
    align: 'center',
    render: (tr) => (
      <span
        className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
          tr.profitabilityEvaluation === 'ALTAMENTE_RENTABLE'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : tr.profitabilityEvaluation === 'RENTABLE'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : tr.profitabilityEvaluation === 'MARGEN_BAJO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}
      >
        {tr.profitabilityEvaluation}
      </span>
    ),
  },
];
