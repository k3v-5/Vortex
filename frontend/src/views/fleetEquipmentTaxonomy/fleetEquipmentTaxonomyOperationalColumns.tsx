import {
  VortexCopyChip,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  EquipmentSeriesDto,
  EquipmentSerialNumberDto,
  CargoTypeCategoryDto,
  ModelYearFuelTargetDto,
} from '../../types/modular-engine';

export const seriesColumns: VortexDataTableColumn<EquipmentSeriesDto>[] = [
  {
    key: 'seriesCode',
    header: 'Código Serie',
    render: (s) => <VortexCopyChip value={s.seriesCode} />,
  },
  {
    key: 'modelCommercialName',
    header: 'Modelo Vehicular',
    render: (s) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{s.modelCommercialName}</span>,
  },
  {
    key: 'productionYear',
    header: 'Año',
    render: (s) => <span className="font-mono">{s.productionYear}</span>,
  },
  {
    key: 'chassisPrefix',
    header: 'Prefijo WMI',
    render: (s) => (
      <span className="font-mono text-xs bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded text-[var(--vtx-semanticWarnText)]">
        {s.chassisPrefix}
      </span>
    ),
  },
  {
    key: 'powertrainConfiguration',
    header: 'Tren Motriz',
    render: (s) => <span className="text-xs text-[var(--vtx-textSecondary)]">{s.powertrainConfiguration}</span>,
  },
  {
    key: 'listPriceMxn',
    header: 'Precio Lista MXN',
    align: 'right',
    render: (s) => (
      <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
        ${s.listPriceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'warranty',
    header: 'Garantía Base',
    align: 'center',
    render: (s) => (
      <span className="text-xs">
        {s.baseWarrantyMonths} meses / {(s.baseWarrantyKm / 1000).toLocaleString('es-MX')}k km
      </span>
    ),
  },
  {
    key: 'emissionStandard',
    header: 'Norma Emisión',
    align: 'center',
    render: (s) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-mono font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-borderStrong)]">
        {s.emissionStandard}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (s) => (
      <VortexStatusBadge
        status={s.status === 'ACTIVA' ? 'ACTIVE' : 'PENDING'}
        labelOverride={s.status}
      />
    ),
  },
];

export const serialsColumns: VortexDataTableColumn<EquipmentSerialNumberDto>[] = [
  {
    key: 'serialNumber',
    header: 'Número de Serie',
    render: (sn) => <VortexCopyChip value={sn.serialNumber} />,
  },
  {
    key: 'seriesCode',
    header: 'Serie Chasis',
    render: (sn) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{sn.seriesCode}</span>,
  },
  {
    key: 'componentType',
    header: 'Tipo Componente',
    render: (sn) => (
      <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {sn.componentType}
      </span>
    ),
  },
  {
    key: 'productFamilyName',
    header: 'Familia',
    render: (sn) => <span className="text-xs text-[var(--vtx-textMuted)]">{sn.productFamilyName || '—'}</span>,
  },
  {
    key: 'currentVehicleUnitNumber',
    header: 'Unidad Asignada',
    align: 'center',
    render: (sn) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{sn.currentVehicleUnitNumber || '—'}</span>,
  },
  {
    key: 'currentVehicleVin',
    header: 'VIN Asociado',
    render: (sn) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{sn.currentVehicleVin || '—'}</span>,
  },
  {
    key: 'status',
    header: 'Estatus Físico',
    align: 'center',
    render: (sn) => (
      <span
        className={`inline-flex items-center px-2.5 py-0.5 rounded text-xs font-semibold ${
          sn.status === 'INSTALADO_EN_UNIDAD'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
            : sn.status === 'DISPONIBLE_STOCK'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
        }`}
      >
        {sn.status}
      </span>
    ),
  },
];

export const cargoTypesColumns: VortexDataTableColumn<CargoTypeCategoryDto>[] = [
  {
    key: 'code',
    header: 'Código',
    render: (c) => <VortexCopyChip value={c.code} />,
  },
  {
    key: 'name',
    header: 'Descripción de Carga',
    render: (c) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{c.name}</span>,
  },
  {
    key: 'satClaveProdServDefault',
    header: 'SAT ProdServ',
    render: (c) => <span className="font-mono text-xs">{c.satClaveProdServDefault}</span>,
  },
  {
    key: 'requiresHazmatEndorsement',
    header: 'HAZMAT Peligroso',
    align: 'center',
    render: (c) =>
      c.requiresHazmatEndorsement ? (
        <span className="text-[var(--vtx-semanticCritText)] font-bold text-xs bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCritBorder)]">
          HAZMAT
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">No</span>
      ),
  },
  {
    key: 'requiresTemperatureControl',
    header: 'Temp. Controlada',
    align: 'center',
    render: (c) =>
      c.requiresTemperatureControl ? (
        <span className="text-[var(--vtx-semanticCryoText)] font-bold text-xs bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCryoBorder)]">
          Refrigerada
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Ambiente</span>
      ),
  },
  {
    key: 'tempRange',
    header: 'Rango Temp. (°C)',
    align: 'center',
    render: (c) => (
      <span className="font-mono text-xs">
        {c.targetTemperatureMinCelsius !== null && c.targetTemperatureMaxCelsius !== null
          ? `${c.targetTemperatureMinCelsius}°C a ${c.targetTemperatureMaxCelsius}°C`
          : '—'}
      </span>
    ),
  },
  {
    key: 'insuranceRiskFactor',
    header: 'Factor Seguro',
    align: 'center',
    render: (c) => <span className="font-mono text-[var(--vtx-semanticWarnText)]">{c.insuranceRiskFactor.toFixed(2)}x</span>,
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (c) => (
      <VortexStatusBadge
        status={c.isActive ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={c.isActive ? 'ACTIVO' : 'INACTIVO'}
      />
    ),
  },
];

export const fuelTargetsColumns: VortexDataTableColumn<ModelYearFuelTargetDto>[] = [
  {
    key: 'modelCommercialName',
    header: 'Modelo Vehicular',
    render: (ft) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{ft.modelCommercialName}</span>,
  },
  {
    key: 'modelYear',
    header: 'Año Modelo',
    render: (ft) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{ft.modelYear}</span>,
  },
  {
    key: 'engineFamily',
    header: 'Especificación Motor',
    render: (ft) => <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">{ft.engineFamily}</span>,
  },
  {
    key: 'loadedKmLiterTarget',
    header: 'Meta Cargado',
    align: 'right',
    render: (ft) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticWarnText)]">
        {ft.loadedKmLiterTarget.toFixed(2)} km/L
      </span>
    ),
  },
  {
    key: 'emptyKmLiterTarget',
    header: 'Meta Vacío',
    align: 'right',
    render: (ft) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">
        {ft.emptyKmLiterTarget.toFixed(2)} km/L
      </span>
    ),
  },
  {
    key: 'combinedBaselineKmLiter',
    header: 'Línea Base Combinada',
    align: 'right',
    render: (ft) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        {ft.combinedBaselineKmLiter.toFixed(2)} km/L
      </span>
    ),
  },
  {
    key: 'fuelBonusThresholdKmLiter',
    header: 'Umbral Bono',
    align: 'right',
    render: (ft) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)]">
        &gt;= {ft.fuelBonusThresholdKmLiter.toFixed(2)} km/L
      </span>
    ),
  },
  {
    key: 'tariffPerKmChargeMxn',
    header: 'Tarifa Cobro/Km',
    align: 'right',
    render: (ft) => (
      <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
        ${ft.tariffPerKmChargeMxn.toFixed(2)} MXN
      </span>
    ),
  },
  {
    key: 'maxToleratedDeviationPercent',
    header: 'Tolerancia',
    align: 'center',
    render: (ft) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
        ±{ft.maxToleratedDeviationPercent.toFixed(1)}%
      </span>
    ),
  },
];
