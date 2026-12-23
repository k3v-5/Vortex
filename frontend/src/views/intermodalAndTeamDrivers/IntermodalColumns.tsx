import { CheckCircle2 } from 'lucide-react';
import { VortexStatusBadge } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import {
  IntermodalContainerDto,
  ForeignUnitInterchangeDto,
  ForeignBoxMovementDto,
  DollyTrailerLinkDto
} from './types';

export const containerColumns: VortexDataTableColumn<IntermodalContainerDto>[] = [
  {
    key: 'containerNumber',
    header: 'Contenedor',
    render: (c: IntermodalContainerDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{c.containerNumber}</span>
    ),
  },
  {
    key: 'sizeType',
    header: 'Tipo / Medida',
    render: (c: IntermodalContainerDto) => <span>{c.sizeType}</span>,
  },
  {
    key: 'shippingLine',
    header: 'Naviera / Línea',
    render: (c: IntermodalContainerDto) => <span className="text-[var(--vtx-textPrimary)]">{c.shippingLine}</span>,
  },
  {
    key: 'tareWeight',
    header: 'Tara (kg)',
    align: 'right',
    render: (c: IntermodalContainerDto) => <span>{c.tareWeightKg.toLocaleString()}</span>,
  },
  {
    key: 'maxPayload',
    header: 'Carga Máx (kg)',
    align: 'right',
    render: (c: IntermodalContainerDto) => <span>{c.maxPayloadKg.toLocaleString()}</span>,
  },
  {
    key: 'location',
    header: 'Ubicación / Hub',
    render: (c: IntermodalContainerDto) => <span>{c.currentLocationOrHub}</span>,
  },
  {
    key: 'customs',
    header: 'Pedimento / Sello',
    render: (c: IntermodalContainerDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">
        {c.customsDeclarationNumber || 'Sin pedimento'} {c.sealNumber ? `(Sello: ${c.sealNumber})` : ''}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (c: IntermodalContainerDto) => (
      <VortexStatusBadge
        status={
          c.status === 'IN_YARD'
            ? 'success'
            : c.status === 'IN_TRANSIT'
            ? 'warning'
            : 'neutral'
        }
        labelOverride={c.status}
      />
    ),
  },
];

export const foreignUnitColumns: VortexDataTableColumn<ForeignUnitInterchangeDto>[] = [
  {
    key: 'economicNumber',
    header: 'Económico',
    render: (u: ForeignUnitInterchangeDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{u.unitEconomicNumber}</span>
    ),
  },
  {
    key: 'carrierLine',
    header: 'Línea Propietaria',
    render: (u: ForeignUnitInterchangeDto) => <span className="text-[var(--vtx-textPrimary)]">{u.foreignCarrierLine}</span>,
  },
  {
    key: 'plates',
    header: 'Placas / Estado',
    render: (u: ForeignUnitInterchangeDto) => (
      <span className="font-mono">{u.foreignPlateNumber} ({u.plateState})</span>
    ),
  },
  {
    key: 'unitType',
    header: 'Tipo',
    render: (u: ForeignUnitInterchangeDto) => <span>{u.unitType}</span>,
  },
  {
    key: 'dotInspection',
    header: 'Inspección DOT',
    render: (u: ForeignUnitInterchangeDto) => (
      <span className="text-[var(--vtx-textMuted)]">
        {u.dotInspectionDateUtc ? u.dotInspectionDateUtc.substring(0, 10) : 'Sin fecha'}
      </span>
    ),
  },
  {
    key: 'gps',
    header: 'GPS',
    align: 'center',
    render: (u: ForeignUnitInterchangeDto) => (
      u.hasGpsTracking ? (
        <span className="text-[var(--vtx-semanticOkText)] flex items-center justify-center gap-1">
          <CheckCircle2 className="w-3.5 h-3.5" /> Sí
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      )
    ),
  },
  {
    key: 'status',
    header: 'Estatus Intercambio',
    align: 'center',
    render: (u: ForeignUnitInterchangeDto) => (
      <VortexStatusBadge
        status={u.interchangeStatus === 'AUTHORIZED' ? 'success' : 'warning'}
        labelOverride={u.interchangeStatus}
      />
    ),
  },
];

export const movementColumns: VortexDataTableColumn<ForeignBoxMovementDto>[] = [
  {
    key: 'folio',
    header: 'Folio',
    render: (m: ForeignBoxMovementDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{m.movementFolio}</span>
    ),
  },
  {
    key: 'type',
    header: 'Tipo Movimiento',
    render: (m: ForeignBoxMovementDto) => <span className="font-medium text-[var(--vtx-semanticCryoText)]">{m.movementType}</span>,
  },
  {
    key: 'box',
    header: 'Caja / Línea',
    render: (m: ForeignBoxMovementDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{m.boxEconomicNumber}</span>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{m.foreignCarrierLine}</div>
      </div>
    ),
  },
  {
    key: 'customer',
    header: 'Cliente / Destino',
    render: (m: ForeignBoxMovementDto) => (
      <div>
        <span className="text-[var(--vtx-textPrimary)]">{m.customerName}</span>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{m.destinationWarehouse}</div>
      </div>
    ),
  },
  {
    key: 'transfer',
    header: 'Transfer Aduanal',
    render: (m: ForeignBoxMovementDto) => (
      <span className="text-[var(--vtx-textMuted)]">{m.transferCarrierName || 'Directo / Sin transfer'}</span>
    ),
  },
  {
    key: 'costMxn',
    header: 'Importe MXN',
    align: 'right',
    render: (m: ForeignBoxMovementDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">${m.movementCostMxn.toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    key: 'costUsd',
    header: 'Importe USD',
    align: 'right',
    render: (m: ForeignBoxMovementDto) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)]">${m.movementCostUsd.toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (m: ForeignBoxMovementDto) => (
      <VortexStatusBadge
        status={m.status === 'COMPLETED' ? 'success' : 'warning'}
        labelOverride={m.status}
      />
    ),
  },
];

export const dollyColumns: VortexDataTableColumn<DollyTrailerLinkDto>[] = [
  {
    key: 'configuration',
    header: 'Configuración',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{dl.configurationCode}</span>
    ),
  },
  {
    key: 'leadTrailer',
    header: 'Remolque Delantero',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{dl.leadTrailerEconomicNumber}</span>
    ),
  },
  {
    key: 'dolly',
    header: 'Dolly',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{dl.dollyEconomicNumber}</span>
    ),
  },
  {
    key: 'rearTrailer',
    header: 'Remolque Trasero',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{dl.rearTrailerEconomicNumber}</span>
    ),
  },
  {
    key: 'weight',
    header: 'Peso Total (Ton)',
    align: 'right',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">{dl.totalCombinationWeightTons} Ton</span>
    ),
  },
  {
    key: 'length',
    header: 'Longitud (m)',
    align: 'right',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-mono">{dl.totalCombinationLengthMeters} m</span>
    ),
  },
  {
    key: 'braking',
    header: 'Frenos ABS / Estabilidad',
    align: 'center',
    render: (dl: DollyTrailerLinkDto) => (
      dl.hasAutomaticBrakingAbs && dl.hasElectronicStabilityControl ? (
        <span className="text-[var(--vtx-semanticOkText)] flex items-center justify-center gap-1">
          <CheckCircle2 className="w-3.5 h-3.5" /> Cumple NOM-012
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticCritText)]">Incompleto</span>
      )
    ),
  },
  {
    key: 'permit',
    header: 'Permiso SCT',
    render: (dl: DollyTrailerLinkDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">{dl.sctFullPermitFolio}</span>
    ),
  },
];
