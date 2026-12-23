import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  TollCrossingEventDto,
  TollDiscrepancyAuditDto,
} from '../../types/modular-engine';

export * from './tollAuditCatalogColumns';

export const getCrossingColumns = (
  onOpenReconcile: (c: TollCrossingEventDto) => void
): VortexDataTableColumn<TollCrossingEventDto>[] => [
  {
    header: 'Folio / TAG',
    id: 'folio',
    render: (c) => (
      <div>
        <div className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{c.crossingFolio}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">TAG: {c.tagNumber}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    id: 'unit',
    render: (c) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{c.economicNumber}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{c.driverName || 'Sin asignar'}</div>
      </div>
    ),
  },
  {
    header: 'Caseta & Carril',
    id: 'booth',
    render: (c) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{c.boothName || c.boothCode}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">Carril: {c.laneNumber || 'N/D'}</div>
      </div>
    ),
  },
  {
    header: 'Fecha Cruce',
    id: 'date',
    render: (c) => (
      <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
        {new Date(c.crossingDateTimeUtc).toLocaleString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Ejes & Importes',
    id: 'amount',
    align: 'right',
    render: (c) => (
      <div className="font-mono text-xs">
        <div>
          <span className="text-[var(--vtx-textMuted)]">Cobrado:</span> {c.billedAxleClass || 'N/D'}
        </div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">${c.chargedAmount.toFixed(2)}</div>
      </div>
    ),
  },
  {
    header: 'Viaje / Asignación',
    id: 'trip',
    render: (c) => (
      <div>
        <div className="font-mono text-xs font-semibold text-[var(--vtx-textPrimary)]">
          {c.tripFolio || 'Sin viaje'}
        </div>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
          Aut: {c.authorizedAxleClass || 'N/D'}
        </div>
      </div>
    ),
  },
  {
    header: 'GPS Match',
    id: 'gps',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.gpsVerificationStatus} />,
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.status} />,
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'center',
    render: (c) =>
      c.status !== 'Reconciled' ? (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => onOpenReconcile(c)}
        >
          Conciliar
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold">Conciliado</span>
      ),
  },
];

export const getDiscrepancyColumns = (
  onOpenResolve: (d: TollDiscrepancyAuditDto) => void
): VortexDataTableColumn<TollDiscrepancyAuditDto>[] => [
  {
    header: 'Folio Cruce',
    id: 'folio',
    render: (d) => <span className="font-mono font-bold text-xs text-[var(--vtx-textPrimary)]">{d.crossingFolio}</span>,
  },
  {
    header: 'Tipo Discrepancia',
    id: 'type',
    render: (d) => <VortexStatusBadge status={d.discrepancyType} />,
  },
  {
    header: 'Esperado vs Cobrado',
    id: 'comparison',
    render: (d) => (
      <div className="text-xs">
        <div className="text-[var(--vtx-textSecondary)]">Esp: <span className="font-semibold">{d.expectedValue}</span></div>
        <div className="text-[var(--vtx-textPrimary)]">Cob: <span className="font-bold">{d.billedValue}</span></div>
      </div>
    ),
  },
  {
    header: 'Impacto Financiero',
    id: 'impact',
    align: 'right',
    render: (d) => <span className="font-black text-[var(--vtx-semanticCritText)]">${d.financialImpact.toFixed(2)}</span>,
  },
  {
    header: 'Operador / Permisionario',
    id: 'entity',
    render: (d) => (
      <div className="text-xs">
        <div className="font-bold text-[var(--vtx-textPrimary)]">{d.operatorName || d.carrierName || 'No especificado'}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">
          {d.operatorName ? 'Operador Nómina' : 'Permisionario Tercero'}
        </div>
      </div>
    ),
  },
  {
    header: 'Resolución',
    id: 'res',
    align: 'center',
    render: (d) => <VortexStatusBadge status={d.resolution} />,
  },
  {
    header: 'Folio Liquidación / Deducción',
    id: 'settlement',
    render: (d) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{d.settlementFolio || 'Pendiente'}</span>,
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'center',
    render: (d) =>
      d.resolution === 'Pending' ? (
        <VortexButton
          size="sm"
          variant="primary"
          onClick={() => onOpenResolve(d)}
        >
          Resolver
        </VortexButton>
      ) : null,
  },
];
