import { VortexDataTableColumn } from '../../components/vortex';
import type {
  TireConditionCatalogDto,
  TireSizeSpecificationCatalogDto,
  TireDamageTypeCatalogDto,
  TireBrandModelCatalogDto,
} from '../../types/modular-engine';

export const conditionColumns: VortexDataTableColumn<TireConditionCatalogDto>[] = [
  {
    id: 'code',
    header: 'Clave',
    render: (item) => <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{item.conditionCode}</span>,
  },
  {
    id: 'name',
    header: 'Nombre de Condición',
    render: (item) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{item.conditionName}</span>,
  },
  {
    id: 'operational',
    header: 'Operativa',
    render: (item) => (
      <span className={item.isUsableInOperation ? 'text-[color:var(--vtx-semanticOkText)] font-bold' : 'text-[color:var(--vtx-textMuted)]'}>
        {item.isUsableInOperation ? 'SÍ' : 'NO'}
      </span>
    ),
  },
  {
    id: 'retread',
    header: 'Requiere Renovado',
    render: (item) => (
      <span className={item.requiresRetreadProcessing ? 'text-[color:var(--vtx-semanticCryoText)] font-bold' : 'text-[color:var(--vtx-textMuted)]'}>
        {item.requiresRetreadProcessing ? 'SÍ' : 'NO'}
      </span>
    ),
  },
  {
    id: 'scrap',
    header: 'Scrap Final',
    render: (item) => (
      <span className={item.isScrapFinalState ? 'text-[color:var(--vtx-semanticCritText)] font-bold' : 'text-[color:var(--vtx-textMuted)]'}>
        {item.isScrapFinalState ? 'SÍ' : 'NO'}
      </span>
    ),
  },
  {
    id: 'description',
    header: 'Descripción',
    render: (item) => <span className="text-xs text-[color:var(--vtx-textMuted)]">{item.description}</span>,
  },
];

export const sizeColumns: VortexDataTableColumn<TireSizeSpecificationCatalogDto>[] = [
  {
    id: 'sizeCode',
    header: 'Medida',
    render: (s) => <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">{s.sizeCode}</span>,
  },
  {
    id: 'dimensions',
    header: 'Ancho / Perfil / Rin',
    render: (s) => (
      <span className="font-medium">
        {s.nominalWidthMm} mm / {s.aspectRatioPercentage}% / {s.rimDiameterInches}"
      </span>
    ),
  },
  {
    id: 'construction',
    header: 'Construcción',
    render: (s) => <span className="text-xs">{s.constructionType}</span>,
  },
  {
    id: 'loadIndex',
    header: 'Carga Sencilla / Dual',
    render: (s) => (
      <span className="text-xs font-semibold text-[color:var(--vtx-textPrimary)]">
        {s.loadIndexSingleKg} kg / {s.loadIndexDualKg} kg
      </span>
    ),
  },
  {
    id: 'rim',
    header: 'Rin Recomendado',
    render: (s) => <span className="text-xs text-[color:var(--vtx-textMuted)]">{s.recommendedRimType}</span>,
  },
  {
    id: 'smartway',
    header: 'Ecológico',
    render: (s) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-full ${
          s.isSmartWayStandardSize ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]' : 'bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textMuted)]'
        }`}
      >
        {s.isSmartWayStandardSize ? 'ESTÁNDAR EPA' : 'CONVENCIONAL'}
      </span>
    ),
  },
];

export const damageColumns: VortexDataTableColumn<TireDamageTypeCatalogDto>[] = [
  {
    id: 'code',
    header: 'Código Avería',
    render: (dam) => <span className="font-mono font-bold text-[color:var(--vtx-textPrimary)]">{dam.damageCode}</span>,
  },
  {
    id: 'name',
    header: 'Nombre de Daño',
    render: (dam) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{dam.damageName}</span>,
  },
  {
    id: 'zone',
    header: 'Zona Afectada',
    render: (dam) => <span className="text-xs font-medium text-[color:var(--vtx-textSecondary)]">{dam.tireZoneAffected}</span>,
  },
  {
    id: 'severity',
    header: 'Severidad',
    render: (dam) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-full ${
          dam.severityGrade === 'CRITICA'
            ? 'bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]'
            : dam.severityGrade === 'MODERADA'
            ? 'bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]'
            : 'bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]'
        }`}
      >
        {dam.severityGrade}
      </span>
    ),
  },
  {
    id: 'immediate',
    header: 'Desmonte Inmediato',
    render: (dam) => (
      <span className={`text-xs font-semibold ${dam.requiresImmediateDismount ? 'text-[color:var(--vtx-semanticCritText)]' : 'text-[color:var(--vtx-textMuted)]'}`}>
        {dam.requiresImmediateDismount ? 'MANDATORIO' : 'PROGRAMADO'}
      </span>
    ),
  },
  {
    id: 'invalidates',
    header: 'Invalida Casco',
    render: (dam) => (
      <span className={`text-xs font-semibold ${dam.invalidatesCasingForRetread ? 'text-[color:var(--vtx-semanticCritText)]' : 'text-[color:var(--vtx-semanticOkText)]'}`}>
        {dam.invalidatesCasingForRetread ? 'SCRAP FORZOSO' : 'REPARABLE'}
      </span>
    ),
  },
  {
    id: 'standard',
    header: 'Estándar TMC',
    render: (dam) => <span className="text-xs text-[color:var(--vtx-textMuted)] font-mono">{dam.standardReferenceTmc}</span>,
  },
];

export const brandColumns: VortexDataTableColumn<TireBrandModelCatalogDto>[] = [
  {
    id: 'brand',
    header: 'Fabricante',
    render: (b) => <span className="font-bold text-[color:var(--vtx-textPrimary)]">{b.brandName}</span>,
  },
  {
    id: 'model',
    header: 'Modelo',
    render: (b) => <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">{b.modelName}</span>,
  },
  {
    id: 'application',
    header: 'Aplicación de Eje',
    render: (b) => <span className="text-xs font-medium text-[color:var(--vtx-textSecondary)]">{b.targetAxleApplication}</span>,
  },
  {
    id: 'depth',
    header: 'Profundidad Original',
    render: (b) => <span className="font-mono font-semibold text-[color:var(--vtx-textPrimary)]">{b.originalTreadDepthMm} mm</span>,
  },
  {
    id: 'lifespan',
    header: 'Vida Estimada',
    render: (b) => <span className="text-xs text-[color:var(--vtx-textSecondary)]">{b.estimatedLifespanOriginalKm.toLocaleString()} km</span>,
  },
  {
    id: 'smartway',
    header: 'Eficiencia Verificada',
    render: (b) => (
      <span
        className={`px-2 py-0.5 text-xs font-bold rounded-full ${
          b.isEpaSmartWayVerified ? 'bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]' : 'bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textMuted)]'
        }`}
      >
        {b.isEpaSmartWayVerified ? 'VERIFICADO EPA' : 'ESTÁNDAR'}
      </span>
    ),
  },
  {
    id: 'origin',
    header: 'Origen',
    render: (b) => <span className="text-xs text-[color:var(--vtx-textMuted)]">{b.countryOfOrigin}</span>,
  },
];
