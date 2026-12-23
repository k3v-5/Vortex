import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  FixedAssetDto,
  TireAssetDto,
} from '../../types/modular-engine';

export interface FixedAssetColumnsProps {
  onDepreciate: (asset: FixedAssetDto) => void;
}

export function createFixedAssetColumns({
  onDepreciate,
}: FixedAssetColumnsProps): VortexDataTableColumn<FixedAssetDto>[] {
  return [
    {
      id: 'assetCode',
      header: 'Código / Serie',
      render: (asset) => (
        <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {asset.assetCode}
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">{asset.serialOrVin || 'Sin VIN'}</div>
        </div>
      ),
    },
    {
      id: 'description',
      header: 'Descripción',
      render: (asset) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{asset.description}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            Adquirido: {new Date(asset.acquisitionDateUtc).toLocaleDateString('es-MX')} |{' '}
            {asset.associatedUnitNumber ? `Unidad: ${asset.associatedUnitNumber}` : 'Sin asignación'}
          </div>
        </div>
      ),
    },
    {
      id: 'assetType',
      header: 'Tipo',
      render: (asset) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{asset.assetType}</span>,
    },
    {
      id: 'originalAcquisitionCost',
      header: 'Costo MOI',
      align: 'right',
      render: (asset) => (
        <span className="font-medium">
          ${asset.originalAcquisitionCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'annualDepreciationRate',
      header: 'Tasa LISR',
      align: 'center',
      render: (asset) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{asset.annualDepreciationRate}% anual</span>,
    },
    {
      id: 'accumulatedDepreciation',
      header: 'Deprec. Acum.',
      align: 'right',
      render: (asset) => {
        const depPercent =
          asset.originalAcquisitionCost > 0
            ? Math.min(
                100,
                Math.round(
                  (asset.accumulatedDepreciation /
                    (asset.originalAcquisitionCost - asset.residualValue || 1)) *
                    100
                )
              )
            : 0;
        return (
          <div>
            <div className="font-semibold text-[var(--vtx-semanticCritText)]">
              ${asset.accumulatedDepreciation.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </div>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">{depPercent}% amortizado</div>
          </div>
        );
      },
    },
    {
      id: 'currentBookValue',
      header: 'Valor Libros',
      align: 'right',
      render: (asset) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${asset.currentBookValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (asset) => (
        <VortexStatusBadge
          status={asset.status === 'ACTIVO' ? 'active' : 'neutral'}
          labelOverride={asset.status}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (asset) =>
        asset.status === 'ACTIVO' ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onDepreciate(asset)}
          >
            Depreciar Mes
          </VortexButton>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">Completado</span>
        ),
    },
  ];
}

export interface TireAssetColumnsProps {
  onInspect: (tire: TireAssetDto) => void;
  onMount: (tire: TireAssetDto) => void;
  onRetread: (tire: TireAssetDto) => void;
}

export function createTireAssetColumns({
  onInspect,
  onMount,
  onRetread,
}: TireAssetColumnsProps): VortexDataTableColumn<TireAssetDto>[] {
  return [
    {
      id: 'tireCode',
      header: 'Código / Serie DOT',
      render: (tire) => (
        <div>
          <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">{tire.tireCode}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{tire.serialNumber}</div>
        </div>
      ),
    },
    {
      id: 'brand',
      header: 'Marca / Modelo / Medida',
      render: (tire) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">
            {tire.brand} - {tire.model}
          </div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{tire.size}</div>
        </div>
      ),
    },
    {
      id: 'tireType',
      header: 'Tipo / Casco',
      align: 'center',
      render: (tire) => (
        <div>
          <span
            className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
              tire.tireType === 'NUEVA'
                ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            {tire.tireType}
          </span>
          <div className="text-[10px] text-[var(--vtx-textMuted)] mt-0.5">
            {tire.retreadCount} / {tire.maxAllowedRetreads} renovados
          </div>
        </div>
      ),
    },
    {
      id: 'currentUnitNumber',
      header: 'Unidad / Eje',
      render: (tire) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{tire.currentUnitNumber || 'En Almacén'}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">
            {tire.axlePosition} {tire.isSteerAxle ? '(Dirección)' : ''}
          </div>
        </div>
      ),
    },
    {
      id: 'currentTreadDepthMm',
      header: 'Profundidad (mm)',
      align: 'right',
      render: (tire) => {
        const isAlert = tire.conditionStatus === 'ALERTA_ROTACION_PREVENTIVA';
        const isCritical =
          tire.conditionStatus === 'RETIRO_OBLIGATORIO_DESGASTE' ||
          tire.conditionStatus === 'FUERA_DE_PARAMETRO_RENOVADOS';
        return (
          <div>
            <div
              className={`font-mono font-bold text-sm ${
                isCritical ? 'text-[var(--vtx-semanticCritText)]' : isAlert ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'
              }`}
            >
              {tire.currentTreadDepthMm.toFixed(1)} mm
            </div>
            <div className="text-[10px] text-[var(--vtx-textMuted)]">Orig: {tire.originalTreadDepthMm.toFixed(1)} mm</div>
          </div>
        );
      },
    },
    {
      id: 'totalAccumulatedKm',
      header: 'Km Acumulados',
      align: 'right',
      render: (tire) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{tire.totalAccumulatedKm.toLocaleString()} km</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">${tire.costPerKilometer.toFixed(3)}/km</div>
        </div>
      ),
    },
    {
      id: 'conditionStatus',
      header: 'Semáforo Condición',
      align: 'center',
      render: (tire) => {
        const isAlert = tire.conditionStatus === 'ALERTA_ROTACION_PREVENTIVA';
        const isCritical =
          tire.conditionStatus === 'RETIRO_OBLIGATORIO_DESGASTE' ||
          tire.conditionStatus === 'FUERA_DE_PARAMETRO_RENOVADOS';
        return (
          <VortexStatusBadge
            status={isCritical ? 'error' : isAlert ? 'warn' : 'active'}
            labelOverride={tire.conditionStatus}
          />
        );
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (tire) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onInspect(tire)}
            title="Inspección Milimétrica"
          >
            Inspeccionar
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onMount(tire)}
            title="Montar / Rotar en Unidad"
          >
            Montar
          </VortexButton>

          {tire.conditionStatus === 'RETIRO_OBLIGATORIO_DESGASTE' &&
            tire.retreadCount < tire.maxAllowedRetreads && (
              <VortexButton
                variant="secondary"
                size="xs"
                onClick={() => onRetread(tire)}
                title="Renovar Casco"
              >
                Renovar
              </VortexButton>
            )}
        </div>
      ),
    },
  ];
}
