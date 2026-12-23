import { VortexDataTableColumn, VortexStatusBadge, VortexButton } from '../../components/vortex';
import { VehicleTireAssetDto, VehicleTireInspectionLogDto } from '../../types/modular-engine';

export const getWearBadge = (depthMm: number) => {
  if (depthMm <= 4.0) {
    return (
      <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
        <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticCritText)] animate-pulse"></span>
        {depthMm.toFixed(1)} mm (Crítico)
      </span>
    );
  } else if (depthMm <= 5.5) {
    return (
      <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
        <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticWarnText)]"></span>
        {depthMm.toFixed(1)} mm (Alerta)
      </span>
    );
  }
  return (
    <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
      <span className="w-2 h-2 rounded-full bg-[var(--vtx-semanticOkText)]"></span>
      {depthMm.toFixed(1)} mm (Óptimo)
    </span>
  );
};

export interface TireColumnsParams {
  onDismount: (tire: VehicleTireAssetDto) => void;
  onMount: (tireId: number) => void;
  onInspect: (tireId: number) => void;
}

export const createTireColumns = ({
  onDismount,
  onMount,
  onInspect,
}: TireColumnsParams): VortexDataTableColumn<VehicleTireAssetDto>[] => [
  {
    id: 'tireCode',
    header: 'Código / Serie DOT',
    accessor: 'tireCode',
    render: (tire) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{tire.tireCode}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{tire.dotSerialNumber}</div>
      </div>
    ),
  },
  {
    id: 'brandModel',
    header: 'Marca & Modelo',
    render: (tire) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{tire.brand}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{tire.model}</div>
      </div>
    ),
  },
  {
    id: 'sizeAxle',
    header: 'Medida / Eje',
    render: (tire) => (
      <div>
        <div className="text-xs font-mono">{tire.sizeSpecification}</div>
        <span
          className={`inline-block px-1.5 py-0.5 text-[10px] rounded font-semibold mt-0.5 ${
            tire.recommendedAxleType === 'DIRECCIONAL'
              ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
              : tire.recommendedAxleType === 'TRACCION'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSubtle)]'
          }`}
        >
          {tire.recommendedAxleType}
        </span>
      </div>
    ),
  },
  {
    id: 'treadDepth',
    header: 'Semáforo Dibujo',
    render: (tire) => (
      <div>
        {getWearBadge(tire.currentTreadDepthMm)}
        <div className="w-24 bg-[var(--vtx-bgSubtle)] h-1.5 rounded-full mt-1.5 overflow-hidden">
          <div
            className={`h-full ${
              tire.currentTreadDepthMm <= 4.0
                ? 'bg-[var(--vtx-semanticCritText)]'
                : tire.currentTreadDepthMm <= 5.5
                ? 'bg-[var(--vtx-semanticWarnText)]'
                : 'bg-[var(--vtx-semanticOkText)]'
            }`}
            style={{ width: `${Math.min(100, (tire.currentTreadDepthMm / tire.originalTreadDepthMm) * 100)}%` }}
          />
        </div>
      </div>
    ),
  },
  {
    id: 'retreads',
    header: 'Renovados',
    render: (tire) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-md ${
          tire.retreadCycleCount === 0
            ? 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSubtle)]'
            : tire.retreadCycleCount === 1
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
        }`}
      >
        {tire.retreadCycleCount === 0 ? 'Original' : `R-${tire.retreadCycleCount}`}
      </span>
    ),
  },
  {
    id: 'accumulatedKm',
    header: 'Km / CPK',
    render: (tire) => (
      <div>
        <div className="text-xs font-mono font-medium text-[var(--vtx-textSecondary)]">
          {tire.accumulatedKm.toLocaleString()} km
        </div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">${tire.costPerKm.toFixed(4)}/km</div>
      </div>
    ),
  },
  {
    id: 'status',
    header: 'Estatus Actual',
    render: (tire) => (
      <VortexStatusBadge
        status={
          tire.status === 'MONTADA_UNIDAD'
            ? 'success'
            : tire.status === 'STOCK_ALMACEN'
            ? 'info'
            : tire.status === 'EN_RENOVADO'
            ? 'warning'
            : 'danger'
        }
        labelOverride={tire.status}
      />
    ),
  },
  {
    id: 'assignment',
    header: 'Asignación',
    render: (tire) =>
      tire.currentUnitEconomicNumber ? (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{tire.currentUnitEconomicNumber}</span>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{tire.currentPositionCode}</div>
        </div>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)] italic">En Patio Almacén</span>
      ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (tire) => (
      <div className="flex items-center justify-end gap-1">
        {tire.status === 'MONTADA_UNIDAD' && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onDismount(tire)}
            title="Desmontar / Rotar neumático"
          >
            Desmontar
          </VortexButton>
        )}
        {tire.status === 'STOCK_ALMACEN' && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onMount(tire.id)}
          >
            Montar
          </VortexButton>
        )}
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onInspect(tire.id)}
          title="Inspeccionar milimetraje"
        >
          Medir
        </VortexButton>
      </div>
    ),
  },
];

export const createInspectionColumns = (): VortexDataTableColumn<VehicleTireInspectionLogDto>[] => [
  {
    id: 'inspectionDateUtc',
    header: 'Fecha / Patio',
    render: (insp) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">
          {new Date(insp.inspectionDateUtc).toLocaleDateString()}
        </div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{insp.inspectionYardLocation}</div>
      </div>
    ),
  },
  {
    id: 'tireCode',
    header: 'Neumático & Unidad',
    render: (insp) => (
      <div>
        <div className="font-semibold text-[var(--vtx-semanticCryoText)]">{insp.tireCode}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          {insp.unitEconomicNumber || 'En Almacén'} ({insp.positionCode || 'N/A'})
        </div>
      </div>
    ),
  },
  {
    id: 'measurements',
    header: 'Medidas mm (Ext / Centro / Int)',
    render: (insp) => (
      <span className="font-mono text-xs">
        {insp.outerTreadDepthMm.toFixed(1)} / {insp.centerTreadDepthMm.toFixed(1)} / {insp.innerTreadDepthMm.toFixed(1)} mm
      </span>
    ),
  },
  {
    id: 'averageDepth',
    header: 'Promedio Dibujo',
    render: (insp) => getWearBadge(insp.averageTreadDepthMm),
  },
  {
    id: 'pressure',
    header: 'Presión Medida',
    render: (insp) => (
      <span className={`font-mono text-xs ${insp.measuredPressurePsi < 90 ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-textPrimary)]'}`}>
        {insp.measuredPressurePsi} PSI
      </span>
    ),
  },
  {
    id: 'wearPattern',
    header: 'Patrón Desgaste',
    render: (insp) => (
      <span className="text-xs px-2 py-0.5 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] rounded text-[var(--vtx-textSecondary)]">
        {insp.wearPattern}
      </span>
    ),
  },
  {
    id: 'wearSeverityLamp',
    header: 'Semáforo',
    render: (insp) => (
      <VortexStatusBadge
        status={
          insp.wearSeverityLamp === 'ROJO'
            ? 'danger'
            : insp.wearSeverityLamp === 'AMARILLO'
            ? 'warning'
            : 'success'
        }
        labelOverride={insp.wearSeverityLamp}
      />
    ),
  },
  {
    id: 'inspectorName',
    header: 'Inspector',
    render: (insp) => <span className="text-xs text-[var(--vtx-textMuted)]">{insp.inspectorName}</span>,
  },
];
