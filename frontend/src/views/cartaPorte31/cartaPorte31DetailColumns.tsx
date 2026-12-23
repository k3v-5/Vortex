import {
  VortexDataTableColumn,
  VortexButton,
} from '../../components/vortex';
import { Trash2 as TrashIcon } from 'lucide-react';
import {
  AddCartaPorteLocationDto,
  AddCartaPorteGoodItemDto,
  AddCartaPorteStretchDto,
} from './cartaPorte31Types';

export const getLocationsColumns = (
  handleDeleteLocation: (id: number) => void
): VortexDataTableColumn<AddCartaPorteLocationDto & { id: number }>[] => [
  {
    key: 'sequenceNumber',
    header: 'Sec.',
    align: 'center',
    render: (loc) => <span className="font-bold">{loc.sequenceNumber}</span>,
  },
  {
    key: 'locationType',
    header: 'Tipo Ubicación',
    render: (loc) => (
      <span
        className={`inline-block px-2 py-0.5 rounded text-xs font-semibold ${
          loc.locationType === 'Origen'
            ? 'bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]'
            : loc.locationType === 'DestinoFinal'
            ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]'
            : 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]'
        }`}
      >
        {loc.locationType}
      </span>
    ),
  },
  {
    key: 'locationIdSat',
    header: 'ID SAT',
    render: (loc) => <span className="font-mono text-xs">{loc.locationIdSat}</span>,
  },
  {
    key: 'locationName',
    header: 'Nombre Ubicación & Domicilio',
    render: (loc) => (
      <div>
        <p className="font-semibold text-xs">{loc.locationName}</p>
        <p className="text-[color:var(--vtx-textMuted)] text-xs truncate max-w-[260px]">
          {loc.streetAddress}, C.P. {loc.postalCode}, {loc.city}, {loc.state}
        </p>
      </div>
    ),
  },
  {
    key: 'nombreRemitenteDestinatario',
    header: 'Remitente / Destinatario',
    render: (loc) => (
      <div className="text-xs">
        <p className="font-medium">{loc.nombreRemitenteDestinatario}</p>
        <p className="text-[color:var(--vtx-textMuted)] font-mono">{loc.rfcRemitenteDestinatario}</p>
      </div>
    ),
  },
  {
    key: 'scheduledDateUtc',
    header: 'Fecha Programada',
    render: (loc) => <span className="text-xs">{new Date(loc.scheduledDateUtc).toLocaleString('es-MX')}</span>,
  },
  {
    key: 'distanceKmFromPrevious',
    header: 'Distancia Tramo',
    align: 'right',
    render: (loc) => <span className="font-medium text-xs">{loc.distanceKmFromPrevious} km</span>,
  },
  {
    key: 'latitude',
    header: 'Coordenadas GPS',
    align: 'center',
    render: (loc) => (
      <span className="text-xs font-mono text-[color:var(--vtx-textMuted)]">
        {loc.latitude && loc.longitude ? `${loc.latitude}, ${loc.longitude}` : 'Sin GPS'}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (loc) => (
      <VortexButton
        size="xs"
        variant="ghost"
        icon={TrashIcon}
        onClick={() => handleDeleteLocation(loc.id)}
        title="Eliminar parada"
      />
    ),
  },
];

export const getGoodsColumns = (
  handleDeleteGood: (id: number) => void
): VortexDataTableColumn<AddCartaPorteGoodItemDto & { id: number }>[] => [
  {
    key: 'satProductServiceCode',
    header: 'Clave SAT',
    render: (g) => (
      <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">
        {g.satProductServiceCode}
      </span>
    ),
  },
  {
    key: 'description',
    header: 'Descripción',
    render: (g) => (
      <div>
        <span className="font-medium">{g.description}</span>
        <span className="block text-[10px] text-[color:var(--vtx-textMuted)]">Embalaje: {g.packagingTypeSat}</span>
      </div>
    ),
  },
  {
    key: 'quantity',
    header: 'Cantidad / Unidad',
    align: 'right',
    render: (g) => `${g.quantity.toLocaleString('es-MX')} ${g.satUnitCode} (${g.unitOfMeasure})`,
  },
  {
    key: 'weightKg',
    header: 'Peso (kg)',
    align: 'right',
    render: (g) => <span className="font-semibold">{g.weightKg.toLocaleString('es-MX')} kg</span>,
  },
  {
    key: 'isHazardousMaterial',
    header: 'Material Peligroso',
    align: 'center',
    render: (g) =>
      g.isHazardousMaterial ? (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-[10px] font-bold bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
          HAZMAT {g.hazMatCode || 'UN'} (Grupo {g.hazMatPackagingGroup || 'I'})
        </span>
      ) : (
        <span className="text-[color:var(--vtx-textMuted)] font-medium text-xs">No peligroso</span>
      ),
  },
  {
    key: 'estimatedValueMxn',
    header: 'Valor Estimado',
    align: 'right',
    render: (g) => `$${g.estimatedValueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'customsPedimentoNumber',
    header: 'Pedimento / COFEPRIS',
    render: (g) => (
      <div>
        <p className="font-mono text-[10px]">{g.customsPedimentoNumber || 'Sin pedimento'}</p>
        {g.sectorCofepris && (
          <span className="text-[10px] text-[color:var(--vtx-semanticOkText)] font-medium">{g.sectorCofepris}</span>
        )}
      </div>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (g) => (
      <VortexButton
        size="xs"
        variant="ghost"
        icon={TrashIcon}
        onClick={() => handleDeleteGood(g.id)}
        title="Eliminar mercancía"
      />
    ),
  },
];

export const getStretchesColumns = (
  handleDeleteStretch: (id: number) => void
): VortexDataTableColumn<AddCartaPorteStretchDto & { id: number }>[] => [
  {
    key: 'stretchOrder',
    header: 'Orden',
    align: 'center',
    render: (s) => <span className="font-bold">{s.stretchOrder}</span>,
  },
  {
    key: 'originLocationName',
    header: 'Origen → Destino Tramo',
    render: (s) => (
      <div>
        <span className="font-semibold">
          {s.originLocationName} &rarr; {s.destinationLocationName}
        </span>
        {s.isCriticalSecurityRoute && (
          <span className="block text-[10px] text-[color:var(--vtx-semanticCritText)] font-bold uppercase">
            Ruta Crítica / Custodia
          </span>
        )}
      </div>
    ),
  },
  {
    key: 'highwayCode',
    header: 'Código Carretera',
    render: (s) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{s.highwayCode || 'MEX-SCT'}</span>,
  },
  {
    key: 'distanceKm',
    header: 'Distancia',
    align: 'right',
    render: (s) => `${s.distanceKm} km`,
  },
  {
    key: 'estimatedTravelTimeMinutes',
    header: 'Tiempo Estimado',
    align: 'center',
    render: (s) => `${s.estimatedTravelTimeMinutes} min`,
  },
  {
    key: 'isFederalJurisdiction',
    header: 'Jurisdicción',
    align: 'center',
    render: () => (
      <span className="inline-flex items-center px-1.5 py-0.5 rounded text-[10px] font-semibold bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
        Federal SCT
      </span>
    ),
  },
  {
    key: 'hasTollBooths',
    header: 'Casetas / Peaje',
    align: 'center',
    render: (s) => (s.hasTollBooths ? `${s.tollsCount} casetas` : 'Libre de peaje'),
  },
  {
    key: 'expectedTollCostMxn',
    header: 'Costo Peaje',
    align: 'right',
    render: (s) => <span className="font-bold text-[color:var(--vtx-textPrimary)]">${s.expectedTollCostMxn.toFixed(2)}</span>,
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (s) => (
      <VortexButton
        size="xs"
        variant="ghost"
        icon={TrashIcon}
        onClick={() => handleDeleteStretch(s.id)}
        title="Eliminar tramo"
      />
    ),
  },
];
