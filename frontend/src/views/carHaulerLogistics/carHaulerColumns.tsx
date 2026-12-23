import { VortexDataTableColumn, VortexButton } from '../../components/vortex';
import { VehicleVinMasterDto, VinDeliveryPreManifestDto } from '../../types/modular-engine';

interface VinsColumnsOptions {
  onReassign: (vin: VehicleVinMasterDto) => void;
  onAddDamage: (vin: VehicleVinMasterDto) => void;
}

export const getVinsColumns = ({
  onReassign,
  onAddDamage
}: VinsColumnsOptions): VortexDataTableColumn<VehicleVinMasterDto>[] => [
  {
    key: 'vin',
    header: 'VIN (17 Dígitos ISO 3779)',
    render: (v) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{v.vin}</span>,
  },
  {
    key: 'oemManufacturer',
    header: 'Armadora / Modelo',
    render: (v) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{v.oemManufacturer}</span> - {v.vehicleModel} ({v.modelYear})
      </div>
    ),
  },
  {
    key: 'colorDescription',
    header: 'Color / Carrocería',
    render: (v) => (
      <div>
        <span className="text-[var(--vtx-textSecondary)]">{v.colorDescription}</span>
        <span className="text-[var(--vtx-textMuted)] block text-[10px]">{v.bodyType} • {v.weightKg} kg</span>
      </div>
    ),
  },
  {
    key: 'destinationDealershipName',
    header: 'Concesionario Destino',
    render: (v) => (
      <div>
        <span className="font-medium text-[var(--vtx-textPrimary)]">{v.destinationDealershipName}</span>
        <span className="text-[var(--vtx-textMuted)] block text-[10px]">{v.destinationCity}, {v.destinationState}</span>
      </div>
    ),
  },
  {
    key: 'unitTariffMxn',
    header: 'Tarifa Unit.',
    align: 'right',
    render: (v) => (
      <span className="font-medium text-[var(--vtx-semanticOkText)]">
        ${v.unitTariffMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'currentStatus',
    header: 'Estatus',
    align: 'center',
    render: (v) => (
      <span className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${
        v.currentStatus === 'EntregadoConcesionario'
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
          : v.currentStatus === 'RetenidoPorDano'
          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
          : v.currentStatus === 'AsignadoMadrina'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
          : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
      }`}>
        {v.currentStatus}
      </span>
    ),
  },
  {
    key: 'hasActiveDamageClaims',
    header: 'Daños',
    align: 'center',
    render: (v) => (
      v.hasActiveDamageClaims ? (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] text-[10px] font-bold">
          ⚠ {v.totalDamageClaimsCount} AIAG
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticOkText)] text-[11px] font-semibold">✓ Limpio</span>
      )
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (v) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onReassign(v)}
        >
          Reasignar
        </VortexButton>
        <VortexButton
          size="xs"
          variant="danger"
          onClick={() => onAddDamage(v)}
        >
          + Daño AIAG
        </VortexButton>
      </div>
    ),
  },
];

interface ManifestsColumnsOptions {
  onRegisterPod: (manifest: VinDeliveryPreManifestDto) => void;
}

export const getManifestsColumns = ({
  onRegisterPod
}: ManifestsColumnsOptions): VortexDataTableColumn<VinDeliveryPreManifestDto>[] => [
  {
    key: 'preManifestFolio',
    header: 'Folio Pre-Bitácora',
    render: (m) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{m.preManifestFolio}</span>,
  },
  {
    key: 'carrierEconomicNumber',
    header: 'Madrina / Conductor',
    render: (m) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{m.carrierEconomicNumber}</span>
        <span className="text-[var(--vtx-textMuted)] block text-[10px]">{m.driverName}</span>
      </div>
    ),
  },
  {
    key: 'dealershipName',
    header: 'Cliente / Concesionario',
    render: (m) => (
      <div>
        <span className="text-[var(--vtx-textPrimary)]">{m.dealershipName}</span>
        <span className="text-[var(--vtx-textMuted)] block text-[10px]">{m.customerName}</span>
      </div>
    ),
  },
  {
    key: 'routeName',
    header: 'Ruta / Distancia',
    render: (m) => (
      <div>
        <span>{m.routeName}</span>
        <span className="text-[var(--vtx-textMuted)] block text-[10px]">{m.totalDistanceKm} km • {m.dieselLitersAssigned} L Diésel</span>
      </div>
    ),
  },
  {
    key: 'totalVinsDelivered',
    header: 'Unidades',
    align: 'center',
    render: (m) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{m.totalVinsDelivered}</span>,
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (m) => (
      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${
        m.status === 'EntregadaConforme' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
      }`}>
        {m.status}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (m) => (
      m.status !== 'EntregadaConforme' ? (
        <VortexButton
          size="xs"
          onClick={() => onRegisterPod(m)}
        >
          Registrar POD
        </VortexButton>
      ) : null
    ),
  },
];
