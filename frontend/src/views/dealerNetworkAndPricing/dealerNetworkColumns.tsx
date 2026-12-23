import {
  AutomotiveDealerDto,
  DealerClientRelationshipDto,
  DealerTransitUnitDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';

export const dealerColumns: VortexDataTableColumn<AutomotiveDealerDto>[] = [
  {
    id: 'dealerCode',
    header: 'Código',
    render: (d: AutomotiveDealerDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        <VortexCopyChip value={d.dealerCode} />
      </span>
    ),
  },
  {
    id: 'name',
    header: 'Concesionario / Agencia',
    render: (d: AutomotiveDealerDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{d.name}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{d.fullAddress}</div>
      </div>
    ),
  },
  {
    id: 'commercialBrand',
    header: 'Marca Comercial',
    render: (d: AutomotiveDealerDto) => (
      <span className="font-semibold text-[var(--vtx-accentPrimary)]">{d.commercialBrand}</span>
    ),
  },
  {
    id: 'satLocationCode',
    header: 'Ubicación SAT',
    render: (d: AutomotiveDealerDto) => <span className="font-mono text-xs">{d.satLocationCode}</span>,
  },
  {
    id: 'location',
    header: 'Ciudad / Estado',
    render: (d: AutomotiveDealerDto) => (
      <span>
        {d.stateProvince}, C.P. {d.postalCode}
      </span>
    ),
  },
  {
    id: 'contact',
    header: 'Contacto',
    render: (d: AutomotiveDealerDto) => (
      <div>
        <div>{d.contactPerson}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          {d.phoneNumber} · {d.emailAddress}
        </div>
      </div>
    ),
  },
  {
    id: 'hasUnloadingBay',
    header: 'Rampa Descarga',
    render: (d: AutomotiveDealerDto) =>
      d.hasUnloadingBay ? (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded">
          Sí
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-semanticWarnText)] font-medium bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded">
          No
        </span>
      ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (d: AutomotiveDealerDto) => <VortexStatusBadge status={d.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const relationshipColumns: VortexDataTableColumn<DealerClientRelationshipDto>[] = [
  {
    id: 'dealerId',
    header: 'ID Concesionario',
    render: (r: DealerClientRelationshipDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">DLR-{r.dealerId}</span>
    ),
  },
  {
    id: 'clientName',
    header: 'Cliente Beneficiario',
    render: (r: DealerClientRelationshipDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{r.clientName}</span>
    ),
  },
  {
    id: 'originSatLocation',
    header: 'Origen SAT',
    render: (r: DealerClientRelationshipDto) => <span className="font-mono text-xs">{r.originSatLocation}</span>,
  },
  {
    id: 'destinationSatLocation',
    header: 'Destino SAT',
    render: (r: DealerClientRelationshipDto) => <span className="font-mono text-xs">{r.destinationSatLocation}</span>,
  },
  {
    id: 'contractReferenceNumber',
    header: 'Referencia Contrato',
    render: (r: DealerClientRelationshipDto) => <span className="font-mono">{r.contractReferenceNumber || 'N/A'}</span>,
  },
  {
    id: 'isPreferredDealer',
    header: 'Preferencia',
    render: (r: DealerClientRelationshipDto) =>
      r.isPreferredDealer ? (
        <span className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded">
          Preferente
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Estándar</span>
      ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (r: DealerClientRelationshipDto) => <VortexStatusBadge status={r.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const getTransitColumns = (
  onUpdateTransit: (u: DealerTransitUnitDto) => void
): VortexDataTableColumn<DealerTransitUnitDto>[] => [
  {
    id: 'orderFolio',
    header: 'Pedido / Folio',
    render: (u: DealerTransitUnitDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        <VortexCopyChip value={u.orderFolio} />
      </span>
    ),
  },
  {
    id: 'vehiclePlate',
    header: 'Placas / Tracto',
    render: (u: DealerTransitUnitDto) => (
      <span className="font-mono">
        {u.vehiclePlate} ({u.vehicleEconomicNumber})
      </span>
    ),
  },
  {
    id: 'trailerEconomicNumber',
    header: 'Remolque',
    render: (u: DealerTransitUnitDto) => <span className="font-mono">{u.trailerEconomicNumber}</span>,
  },
  {
    id: 'driverFullName',
    header: 'Operador',
    render: (u: DealerTransitUnitDto) => u.driverFullName,
  },
  {
    id: 'vinNumber',
    header: 'VIN / Serie',
    render: (u: DealerTransitUnitDto) => <span className="font-mono text-xs">{u.vinNumber}</span>,
  },
  {
    id: 'departureDateUtc',
    header: 'Salida UTC',
    render: (u: DealerTransitUnitDto) => <span className="text-xs">{new Date(u.departureDateUtc).toLocaleString('es-MX')}</span>,
  },
  {
    id: 'estimatedArrivalUtc',
    header: 'Llegada Estimada',
    render: (u: DealerTransitUnitDto) => (
      <span className="text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
        {u.estimatedArrivalUtc ? new Date(u.estimatedArrivalUtc).toLocaleString('es-MX') : 'Por definir'}
      </span>
    ),
  },
  {
    id: 'transitStatus',
    header: 'Estatus',
    render: (u: DealerTransitUnitDto) => <VortexStatusBadge status={u.transitStatus} />,
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (u: DealerTransitUnitDto) => (
      <VortexButton
        variant="ghost"
        size="sm"
        onClick={() => onUpdateTransit(u)}
      >
        Actualizar
      </VortexButton>
    ),
  },
];
