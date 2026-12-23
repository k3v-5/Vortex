import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  ElectronicTollBoothDto,
  TollTagDto,
  VehicleTagAssignmentDto,
  TollConcessionaireStatementDto,
} from '../../types/modular-engine';

export const getTagColumns = (): VortexDataTableColumn<TollTagDto>[] => [
  {
    header: 'No. TAG',
    id: 'tag',
    render: (t) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.tagNumber}</span>,
  },
  {
    header: 'Proveedor',
    id: 'prov',
    render: (t) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{t.provider}</span>,
  },
  {
    header: 'No. Serie',
    id: 'sn',
    render: (t) => <span className="font-mono text-[var(--vtx-textMuted)]">{t.serialNumber}</span>,
  },
  {
    header: 'Saldo',
    id: 'balance',
    align: 'right',
    render: (t) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${t.balance.toFixed(2)}</span>,
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (t) => <VortexStatusBadge status={t.status} />,
  },
];

export const getAssignmentColumns = (): VortexDataTableColumn<VehicleTagAssignmentDto>[] => [
  {
    header: 'Unidad / Placa',
    id: 'vehicle',
    render: (a) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{a.economicNumber}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{a.vehiclePlate}</div>
      </div>
    ),
  },
  {
    header: 'TAG Asignado',
    id: 'tag',
    render: (a) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{a.tagNumber}</span>,
  },
  {
    header: 'Proveedor',
    id: 'prov',
    render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.tagProvider}</span>,
  },
  {
    header: 'Fecha Asignación',
    id: 'date',
    render: (a) => <span className="text-[var(--vtx-textMuted)]">{new Date(a.assignedDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (a) => (
      <VortexStatusBadge
        status={a.isActive ? 'Active' : 'Inactive'}
        labelOverride={a.isActive ? 'Activa' : 'Desvinculado'}
      />
    ),
  },
];

export const getBoothColumns = (
  onEditBooth: (b: ElectronicTollBoothDto) => void
): VortexDataTableColumn<ElectronicTollBoothDto>[] => [
  {
    header: 'Código',
    id: 'code',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{b.code}</span>,
  },
  {
    header: 'Nombre Caseta',
    id: 'name',
    render: (b) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{b.name}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">SCT: {b.sctName || b.name}</div>
      </div>
    ),
  },
  {
    header: 'Concesionaria',
    id: 'prov',
    render: (b) => (
      <div>
        <div className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{b.providerName}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">Ruta: {b.routeType || 'N/D'}</div>
      </div>
    ),
  },
  {
    header: 'Tarifas 5 / 6 / 9 Ejes',
    id: 'rates',
    render: (b) => (
      <div className="text-xs font-mono">
        <div>5 Ejes: ${b.rate5Axles.toFixed(2)}</div>
        <div className="font-bold text-[var(--vtx-semanticCryoText)]">6 Ejes: ${b.rate6Axles.toFixed(2)}</div>
        <div className="text-[var(--vtx-textMuted)]">9 Ejes: ${b.rate9Axles.toFixed(2)}</div>
      </div>
    ),
  },
  {
    header: 'IVA',
    id: 'tax',
    align: 'right',
    render: (b) => <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">{(b.taxRate * 100).toFixed(0)}%</span>,
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (b) => (
      <VortexStatusBadge
        status={b.isActive ? 'Active' : 'Inactive'}
        labelOverride={b.isActive ? 'Operando' : 'Baja'}
      />
    ),
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'center',
    render: (b) => (
      <VortexButton
        size="sm"
        variant="secondary"
        onClick={() => onEditBooth(b)}
      >
        Editar
      </VortexButton>
    ),
  },
];

export const getStatementColumns = (
  onReconcileStatement: (s: TollConcessionaireStatementDto) => void
): VortexDataTableColumn<TollConcessionaireStatementDto>[] => [
  {
    header: 'Folio Concesionaria',
    id: 'folio',
    render: (s) => (
      <div>
        <div className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{s.statementFolio}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{s.providerName}</div>
      </div>
    ),
  },
  {
    header: 'Fecha Emisión',
    id: 'date',
    render: (s) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(s.statementDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'UUID Factura SAT',
    id: 'uuid',
    render: (s) => (
      <span className="font-mono text-[10px] text-[var(--vtx-textSecondary)]">
        {s.invoiceUuid || 'Sin CFDI asociado'}
      </span>
    ),
  },
  {
    header: 'Importe Neto',
    id: 'net',
    align: 'right',
    render: (s) => <span className="font-mono font-black text-[var(--vtx-textPrimary)]">${s.totalNetAmount.toFixed(2)}</span>,
  },
  {
    header: 'Cruces Totales',
    id: 'crossings',
    align: 'center',
    render: (s) => <span className="font-mono">{s.crossingCount}</span>,
  },
  {
    header: 'Conciliados',
    id: 'reconciled',
    align: 'center',
    render: (s) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">{s.reconciledCount}</span>,
  },
  {
    header: 'Discrepancias',
    id: 'disc',
    align: 'center',
    render: (s) => (
      <span className={`font-mono font-bold ${s.discrepancyCount > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textMuted)]'}`}>
        {s.discrepancyCount}
      </span>
    ),
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (s) => <VortexStatusBadge status={s.status} />,
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'center',
    render: (s) => (
      <VortexButton
        size="sm"
        variant="secondary"
        onClick={() => onReconcileStatement(s)}
      >
        Conciliar CFDI
      </VortexButton>
    ),
  },
];
