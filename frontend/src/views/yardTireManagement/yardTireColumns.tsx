import { Disc } from 'lucide-react';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  YardTireResponseDto,
  YardTireMountingResponseDto,
  YardTireRetreadResponseDto,
  YardTireScrapResponseDto,
} from '../../types/modular-engine';

export function getInventoryColumns(): VortexDataTableColumn<YardTireResponseDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Código Llanta',
      render: (tire) => (
        <span className="font-semibold flex items-center gap-2">
          <Disc className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
          {tire.tireCode}
        </span>
      ),
    },
    {
      id: 'brandModel',
      header: 'Marca & Modelo',
      render: (tire) => <span>{tire.brand} - {tire.model}</span>,
    },
    {
      id: 'dot',
      header: 'Serie DOT',
      render: (tire) => <span className="font-mono text-xs opacity-75">{tire.dotSerialNumber}</span>,
    },
    {
      id: 'size',
      header: 'Medida',
      render: (tire) => <span>{tire.sizeSpecification}</span>,
    },
    {
      id: 'condition',
      header: 'Condición',
      render: (tire) => (
        <span className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          tire.tireCondition === 'NUEVA' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
          tire.tireCondition.startsWith('RENOVADA') ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' :
          tire.tireCondition === 'CASCO_USADO' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
          'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}>
          {tire.tireCondition}
        </span>
      ),
    },
    {
      id: 'location',
      header: 'Patio & Rack',
      render: (tire) => <span className="text-xs opacity-75">{tire.yardLocationCode} ({tire.currentRackPosition})</span>,
    },
    {
      id: 'depth',
      header: 'Milimetraje',
      align: 'right',
      render: (tire) => <span className="font-semibold">{tire.treadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'pressure',
      header: 'Presión',
      align: 'right',
      render: (tire) => <span>{tire.pressurePsi.toFixed(0)} PSI</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (tire) => (
        <span className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          tire.status === 'MONTADA' ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' :
          tire.status === 'EN_PATIO_STOCK' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
          tire.status === 'EN_PROCESO_RENOVADO' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
          'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}>
          {tire.status}
        </span>
      ),
    },
    {
      id: 'unit',
      header: 'Unidad / Eje',
      align: 'center',
      render: (tire) => tire.currentUnitEconomicNumber ? (
        <span className="font-semibold text-xs">
          {tire.currentUnitEconomicNumber} ({tire.currentAxlePositionCode})
        </span>
      ) : (
        <span className="opacity-50">-</span>
      ),
    },
  ];
}

export function getMountingsColumns(
  onDismount: (mnt: YardTireMountingResponseDto) => void
): VortexDataTableColumn<YardTireMountingResponseDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Montaje',
      render: (mnt) => <span className="font-mono font-semibold">{mnt.mountingFolio}</span>,
    },
    {
      id: 'tireCode',
      header: 'Código Llanta',
      render: (mnt) => <span className="font-semibold text-[var(--vtx-semanticWarnText)]">{mnt.tireCode}</span>,
    },
    {
      id: 'unit',
      header: 'Unidad Económico',
      render: (mnt) => <span className="font-bold">{mnt.unitEconomicNumber}</span>,
    },
    {
      id: 'position',
      header: 'Posición Eje',
      render: (mnt) => <span>{mnt.positionCode} (Eje {mnt.axleNumber})</span>,
    },
    {
      id: 'axleType',
      header: 'Tipo Eje',
      render: (mnt) => <span className="px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">{mnt.axleType}</span>,
    },
    {
      id: 'date',
      header: 'Fecha Montaje',
      render: (mnt) => <span className="text-xs">{new Date(mnt.mountingDateUtc).toLocaleDateString()}</span>,
    },
    {
      id: 'odo',
      header: 'Odómetro (km)',
      align: 'right',
      render: (mnt) => <span>{mnt.mountingOdometerKm.toLocaleString()} km</span>,
    },
    {
      id: 'torque',
      header: 'Torque (lb-ft)',
      align: 'right',
      render: (mnt) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{mnt.calibratedTorqueFootPounds} lb-ft</span>,
    },
    {
      id: 'tech',
      header: 'Técnico Montador',
      render: (mnt) => <span className="text-xs opacity-75">{mnt.technicianName}</span>,
    },
    {
      id: 'actions',
      header: 'Acción',
      align: 'center',
      render: (mnt) => mnt.isActive ? (
        <VortexButton
          variant="danger"
          size="xs"
          onClick={() => onDismount(mnt)}
        >
          Desmontar
        </VortexButton>
      ) : (
        <span className="text-xs opacity-50">Desmontada</span>
      ),
    },
  ];
}

export function getRetreadOrdersColumns(
  onReceive: (ord: YardTireRetreadResponseDto) => void
): VortexDataTableColumn<YardTireRetreadResponseDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Orden',
      render: (ord) => <span className="font-mono font-semibold">{ord.orderFolio}</span>,
    },
    {
      id: 'tire',
      header: 'Llanta / DOT',
      render: (ord) => (
        <div>
          <span className="font-semibold text-[var(--vtx-semanticWarnText)]">{ord.tireCode}</span>
          <span className="block text-xs font-mono opacity-75">{ord.dotSerialNumber}</span>
        </div>
      ),
    },
    {
      id: 'plant',
      header: 'Planta Renovadora',
      render: (ord) => <span>{ord.retreadPlantName}</span>,
    },
    {
      id: 'guide',
      header: 'No. Guía',
      render: (ord) => <span className="font-mono text-xs">{ord.shipmentGuideNumber}</span>,
    },
    {
      id: 'cycle',
      header: 'Ciclo (R1/R2/R3)',
      render: (ord) => <span className="px-2 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">{ord.retreadCycleIndex}</span>,
    },
    {
      id: 'pattern',
      header: 'Dibujo Aprobado',
      render: (ord) => <span>{ord.approvedRetreadTreadPattern}</span>,
    },
    {
      id: 'cost',
      header: 'Costo Renovado',
      align: 'right',
      render: (ord) => <span className="font-semibold">${ord.retreadCost.toLocaleString()}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (ord) => (
        <span className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          ord.status === 'RECIBIDA_APROBADA' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
          ord.status === 'EN_PLANTA_RENOVADO' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
          'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}>
          {ord.status}
        </span>
      ),
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      render: (ord) => ord.status === 'EN_PLANTA_RENOVADO' ? (
        <VortexButton
          variant="primary"
          size="xs"
          onClick={() => onReceive(ord)}
        >
          Recepción
        </VortexButton>
      ) : (
        <span className="text-xs opacity-50">Completada</span>
      ),
    },
  ];
}

export function getScrapsColumns(): VortexDataTableColumn<YardTireScrapResponseDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Scrap',
      render: (s) => <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">{s.scrapFolio}</span>,
    },
    {
      id: 'tireCode',
      header: 'Código Llanta',
      render: (s) => <span className="font-bold">{s.tireCode}</span>,
    },
    {
      id: 'damage',
      header: 'Clasificación Daño',
      render: (s) => <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">{s.damageClassification}</span>,
    },
    {
      id: 'depth',
      header: 'Milimetraje Final',
      align: 'center',
      render: (s) => <span>{s.finalTreadDepthMm.toFixed(1)} mm</span>,
    },
    {
      id: 'totalKm',
      header: 'Km Totales',
      align: 'right',
      render: (s) => <span>{s.accumulatedTotalKm.toLocaleString()} km</span>,
    },
    {
      id: 'certificate',
      header: 'Certificado Ecológico',
      render: (s) => <span className="font-mono text-xs opacity-75">{s.ecologicalDisposalCertificateNumber}</span>,
    },
    {
      id: 'facility',
      header: 'Recicladora Autorizada',
      render: (s) => <span className="text-xs">{s.scrapRecyclingFacilityName}</span>,
    },
    {
      id: 'recovery',
      header: 'Recuperación',
      align: 'right',
      render: (s) => <span className="font-semibold text-[var(--vtx-semanticOkText)]">${s.salvageRecoveryAmount.toLocaleString()}</span>,
    },
    {
      id: 'authorizer',
      header: 'Gerente Autorizador',
      render: (s) => <span className="text-xs opacity-75">{s.authorizingManagerName}</span>,
    },
  ];
}
