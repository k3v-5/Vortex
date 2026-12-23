import { Eye, MapPin, AlertTriangle } from 'lucide-react';
import type {
  PhysicalMechanicalInspectionDto,
  VehicleWeightAndDimensionAuditDto,
  DriverElectronicLogRecordDto,
  SctRegulatoryPermitDto,
} from './types';
import { VortexButton, type VortexDataTableColumn } from '../../components/vortex';

export const getInspectionColumns = (
  onViewDetail: (inspection: PhysicalMechanicalInspectionDto) => void
): VortexDataTableColumn<PhysicalMechanicalInspectionDto>[] => [
  {
    id: 'folio',
    header: 'Folio Inspección',
    render: (i) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{i.inspectionFolio}</span>,
  },
  {
    id: 'unit',
    header: 'Unidad',
    render: (i) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{i.economicNumber}</span>,
  },
  {
    id: 'operator',
    header: 'Operador',
    render: (i) => <span className="text-[var(--vtx-textSecondary)]">{i.operatorName || 'N/A'}</span>,
  },
  {
    id: 'inspector',
    header: 'Inspector',
    render: (i) => <span className="text-[var(--vtx-textSecondary)]">{i.inspectorName}</span>,
  },
  {
    id: 'date',
    header: 'Fecha / Odómetro',
    render: (i) => (
      <span className="text-[var(--vtx-textSecondary)]">
        {new Date(i.inspectionDateUtc).toLocaleDateString()} &bull; {i.odometerKm.toLocaleString()} km
      </span>
    ),
  },
  {
    id: 'type',
    header: 'Tipo',
    render: (i) => (
      <span className="px-2 py-0.5 text-xs font-medium rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
        {i.inspectionType}
      </span>
    ),
  },
  {
    id: 'result',
    header: 'Dictamen',
    align: 'center',
    render: (i) =>
      i.overallResult === 'APROBADO_CONFORME' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Aprobado Conforme
        </span>
      ) : i.overallResult === 'DEFECTO_MENOR_CONDICIONADO' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">
          Menor Condicionado (48h)
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Defecto Crítico
        </span>
      ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (i) =>
      i.isOutOfService ? (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] animate-pulse">
          FUERA DE SERVICIO
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-medium rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Apta para Ruta
        </span>
      ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (i) => (
      <VortexButton
        variant="secondary"
        size="xs"
        icon={Eye}
        onClick={() => onViewDetail(i)}
      >
        Ver ({i.items.length})
      </VortexButton>
    ),
  },
];

export const getWeightColumns = (): VortexDataTableColumn<VehicleWeightAndDimensionAuditDto>[] => [
  {
    id: 'folio',
    header: 'Folio Auditoría',
    render: (a) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{a.auditFolio}</span>,
  },
  {
    id: 'unit',
    header: 'Unidad / Config',
    render: (a) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        {a.economicNumber} &bull; <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{a.configurationCode}</span>
      </span>
    ),
  },
  {
    id: 'road',
    header: 'Camino',
    render: (a) => (
      <span className="px-2 py-0.5 text-xs font-bold rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)]">
        Tipo {a.roadClassification}
      </span>
    ),
  },
  {
    id: 'maxWeight',
    header: 'PBVM Máx (kg)',
    align: 'right',
    render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.maximumAuthorizedWeightKg.toLocaleString()}</span>,
  },
  {
    id: 'actualWeight',
    header: 'Peso Báscula (kg)',
    align: 'right',
    render: (a) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{a.actualGrossWeightKg.toLocaleString()}</span>,
  },
  {
    id: 'overweight',
    header: 'Sobrepeso',
    align: 'right',
    render: (a) =>
      a.overweightKg > 0 ? (
        <span className="text-[var(--vtx-semanticCritText)] font-bold">
          +{a.overweightKg.toLocaleString()} kg ({a.overweightPercentage}%)
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticOkText)] font-medium">0 kg</span>
      ),
  },
  {
    id: 'dimensions',
    header: 'Dimensiones (L x A x H)',
    align: 'center',
    render: (a) => (
      <span className="text-[var(--vtx-textSecondary)] text-xs font-mono">
        {a.totalLengthMeters}m &times; {a.totalWidthMeters}m &times; {a.totalHeightMeters}m
      </span>
    ),
  },
  {
    id: 'conn',
    header: 'Conectividad',
    align: 'center',
    render: (a) =>
      a.hasConnectivityAuthorization ? (
        <span className="px-2 py-0.5 text-xs font-medium rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          Autorización SICT
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">N/A</span>
      ),
  },
  {
    id: 'status',
    header: 'Dictamen',
    align: 'center',
    render: (a) =>
      a.complianceStatus === 'APROBADO_CONFORME' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Aprobado Conforme
        </span>
      ) : a.complianceStatus === 'SOBREPESO_DETECTADO' ? (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Sobrepeso Bloqueado
        </span>
      ) : a.complianceStatus === 'RUTA_NO_AUTORIZADA' ? (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Ruta No Autorizada
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">
          Falta Conectividad Full
        </span>
      ),
  },
];

export const getEldColumns = (
  onAcknowledgeAlert: (logId: number) => void
): VortexDataTableColumn<DriverElectronicLogRecordDto>[] => [
  {
    id: 'folio',
    header: 'Folio ELD',
    render: (l) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{l.logFolio}</span>,
  },
  {
    id: 'operator',
    header: 'Conductor',
    render: (l) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{l.operatorName}</span>,
  },
  {
    id: 'unit',
    header: 'Unidad',
    render: (l) => <span className="font-medium text-[var(--vtx-textSecondary)]">{l.economicNumber}</span>,
  },
  {
    id: 'status',
    header: 'Estatus de Servicio',
    render: (l) =>
      l.dutyStatus === 'DRIVING' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          Conduciendo (Driving)
        </span>
      ) : l.dutyStatus === 'ON_DUTY_NOT_DRIVING' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          En Servicio (Maniobras)
        </span>
      ) : l.dutyStatus === 'SLEEPER_BERTH' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Camarote (Sleeper)
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          Fuera de Servicio (Descanso)
        </span>
      ),
  },
  {
    id: 'continuous',
    header: 'Horas Continuas',
    align: 'center',
    render: (l) => (
      <span className="font-mono font-medium">
        {(l.continuousDrivingMinutes / 60).toFixed(1)} h
        {l.continuousDrivingMinutes > 300 && (
          <span className="ml-1 text-[var(--vtx-semanticCritText)] font-bold">(&gt;5h)</span>
        )}
      </span>
    ),
  },
  {
    id: 'accumulated',
    header: 'Acumulado 24h',
    align: 'center',
    render: (l) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">
        {(l.accumulated24hDrivingMinutes / 60).toFixed(1)} h / 14h
      </span>
    ),
  },
  {
    id: 'location',
    header: 'Ubicación / Georreferencia',
    render: (l) => (
      <div className="flex items-center gap-1 text-[var(--vtx-textSecondary)] text-xs">
        <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
        <span>{l.locationName}</span>
      </div>
    ),
  },
  {
    id: 'violation',
    header: 'Infracción Horas de Servicio',
    align: 'center',
    render: (l) =>
      l.violationType === 'NINGUNA' ? (
        <span className="px-2 py-0.5 text-xs font-medium rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          En Norma
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] flex items-center gap-1 justify-center">
          <AlertTriangle className="w-3 h-3" />
          {l.violationType}
        </span>
      ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (l) =>
      l.isAlertActive ? (
        <VortexButton
          variant="danger"
          size="xs"
          onClick={() => onAcknowledgeAlert(l.id)}
        >
          Atender
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Atendida</span>
      ),
  },
];

export const getPermitColumns = (): VortexDataTableColumn<SctRegulatoryPermitDto>[] => [
  {
    id: 'folio',
    header: 'Folio Permiso',
    render: (p) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{p.permitFolio}</span>,
  },
  {
    id: 'type',
    header: 'Tipo de Permiso',
    render: (p) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{p.permitType}</span>,
  },
  {
    id: 'unit',
    header: 'Unidad / Remolque',
    render: (p) => <span className="text-[var(--vtx-textPrimary)]">{p.economicNumber || 'Flota General'}</span>,
  },
  {
    id: 'authority',
    header: 'Autoridad',
    render: (p) => <span className="text-[var(--vtx-textSecondary)]">{p.issuedByAuthority}</span>,
  },
  {
    id: 'issued',
    header: 'Fecha Emisión',
    render: (p) => <span className="text-[var(--vtx-textSecondary)]">{new Date(p.issuedDateUtc).toLocaleDateString()}</span>,
  },
  {
    id: 'expiration',
    header: 'Vencimiento',
    render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{new Date(p.expirationDateUtc).toLocaleDateString()}</span>,
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (p) =>
      p.status === 'VIGENTE' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Vigente
        </span>
      ) : p.status === 'POR_VENCER' ? (
        <span className="px-2.5 py-1 text-xs font-semibold rounded-full bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">
          Por Vencer (&lt;30d)
        </span>
      ) : (
        <span className="px-2.5 py-1 text-xs font-bold rounded-full bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Vencido
        </span>
      ),
  },
];
