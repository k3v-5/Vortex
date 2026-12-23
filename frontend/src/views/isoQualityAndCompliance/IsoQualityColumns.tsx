import { useMemo } from 'react';
import { VortexStatusBadge, VortexCopyChip } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  IsoArchiveLocationDto,
  IsoUncontrolledCopyLogDto,
  IsoDocumentPermissionDto,
  QualityDeliveryEstimateDto,
  VolumetricParameterDto,
  DeliveryLocationQualityDto,
} from '../../types/modular-engine';
import { CheckCircle2 } from 'lucide-react';

export function useIsoQualityColumns() {
  const archiveLocationColumns = useMemo<VortexDataTableColumn<IsoArchiveLocationDto>[]>(() => [
    {
      key: 'locationCode',
      header: 'Código',
      render: (b) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{b.locationCode}</span>,
    },
    {
      key: 'locationName',
      header: 'Bóveda / Ubicación',
      render: (b) => (
        <div>
          <span className="font-medium text-[var(--vtx-textPrimary)]">{b.locationName}</span>
          {b.description && <p className="text-xs text-[var(--vtx-textMuted)] font-normal">{b.description}</p>}
        </div>
      ),
    },
    {
      key: 'physicalBuilding',
      header: 'Edificio / Sala',
      render: (b) => b.physicalBuilding || 'N/A',
    },
    {
      key: 'rackOrVaultShelf',
      header: 'Rack / Estante',
      render: (b) => b.rackOrVaultShelf || 'N/A',
    },
    {
      key: 'custodyType',
      header: 'Tipo Custodia',
      render: (b) =>
        b.isCloudStorage ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
            Nube Digital
          </span>
        ) : (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            Bóveda Física
          </span>
        ),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (b) => <VortexStatusBadge status="APROBADO" labelOverride={b.status} />,
    },
  ], []);

  const uncontrolledCopyColumns = useMemo<VortexDataTableColumn<IsoUncontrolledCopyLogDto>[]>(() => [
    {
      key: 'documentCode',
      header: 'Folio Doc.',
      render: (c) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{c.documentCode}</span>,
    },
    {
      key: 'documentTitle',
      header: 'Documento',
      render: (c) => (
        <div>
          <span className="font-medium text-[var(--vtx-textPrimary)]">{c.documentTitle}</span>
          <p className="text-xs text-[var(--vtx-textMuted)] font-mono mt-0.5">{c.watermarkText}</p>
        </div>
      ),
    },
    {
      key: 'requesterName',
      header: 'Solicitante',
      render: (c) => <span className="font-medium text-[var(--vtx-textPrimary)]">{c.requesterName}</span>,
    },
    {
      key: 'departmentName',
      header: 'Departamento',
      render: (c) => c.departmentName,
    },
    {
      key: 'copiesIssued',
      header: 'Copias',
      align: 'center',
      render: (c) => <span className="font-semibold text-center">{c.copiesIssued}</span>,
    },
    {
      key: 'digitalSignatureHash',
      header: 'Firma Digital Control',
      render: (c) => <VortexCopyChip value={c.digitalSignatureHash} />,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (c) => <VortexStatusBadge status="APROBADO" labelOverride={c.status} />,
    },
  ], []);

  const permissionColumns = useMemo<VortexDataTableColumn<IsoDocumentPermissionDto>[]>(() => [
    {
      key: 'userLogin',
      header: 'Usuario',
      render: (p) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{p.userLogin}</span>,
    },
    {
      key: 'userFullName',
      header: 'Nombre Colaborador',
      render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.userFullName}</span>,
    },
    {
      key: 'departmentName',
      header: 'Departamento / Alcance',
      render: (p) => p.departmentName || 'Global Empresa',
    },
    {
      key: 'canRead',
      header: 'Lectura',
      align: 'center',
      render: (p) => (p.canRead ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] inline" /> : <span className="text-[var(--vtx-textMuted)]">-</span>),
    },
    {
      key: 'canDownloadPdf',
      header: 'Descarga PDF',
      align: 'center',
      render: (p) => (p.canDownloadPdf ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] inline" /> : <span className="text-[var(--vtx-textMuted)]">-</span>),
    },
    {
      key: 'canRequestPrintedCopy',
      header: 'Copia Impresa',
      align: 'center',
      render: (p) => (p.canRequestPrintedCopy ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] inline" /> : <span className="text-[var(--vtx-textMuted)]">-</span>),
    },
    {
      key: 'canApproveOrReview',
      header: 'Aprobar / Liberar',
      align: 'center',
      render: (p) => (p.canApproveOrReview ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] inline" /> : <span className="text-[var(--vtx-textMuted)]">-</span>),
    },
    {
      key: 'hasPricingAccess',
      header: 'Acceso Pricing',
      align: 'center',
      render: (p) => (p.hasPricingAccess ? <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticCryoText)] inline" /> : <span className="text-[var(--vtx-textMuted)]">-</span>),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (p) => <VortexStatusBadge status="APROBADO" labelOverride={p.status} />,
    },
  ], []);

  const deliveryEstimateColumns = useMemo<VortexDataTableColumn<QualityDeliveryEstimateDto>[]>(() => [
    {
      key: 'orderFolio',
      header: 'Folio Viaje',
      render: (d) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{d.orderFolio}</span>,
    },
    {
      key: 'clientName',
      header: 'Cliente',
      render: (d) => (
        <div>
          <span className="font-medium text-[var(--vtx-textPrimary)]">{d.clientName}</span>
          {d.qualityAssuranceNotes && <p className="text-xs text-[var(--vtx-textMuted)] font-normal">{d.qualityAssuranceNotes}</p>}
        </div>
      ),
    },
    {
      key: 'contractualScheduledDate',
      header: 'Compromiso Pactado',
      render: (d) => new Date(d.contractualScheduledDate).toLocaleString(),
    },
    {
      key: 'estimatedDeliveryDateUtc',
      header: 'Fecha Estimada Arribo',
      render: (d) => new Date(d.estimatedDeliveryDateUtc).toLocaleString(),
    },
    {
      key: 'confidencePercentage',
      header: 'Confianza',
      render: (d) => (
        <div className="flex items-center gap-2">
          <div className="w-16 bg-[var(--vtx-bgSubtle)] h-1.5 rounded-full overflow-hidden">
            <div className="bg-[var(--vtx-semanticOkText)] h-full rounded-full" style={{ width: `${d.confidencePercentage}%` }} />
          </div>
          <span className="text-xs font-mono">{d.confidencePercentage}%</span>
        </div>
      ),
    },
    {
      key: 'riskLevel',
      header: 'Riesgo Retraso',
      render: (d) =>
        d.riskLevel === 'CRITICO' || d.riskLevel === 'ALTO' ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            {d.riskLevel}
          </span>
        ) : (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            {d.riskLevel}
          </span>
        ),
    },
    {
      key: 'slaCompliance',
      header: 'Cumplimiento SLA',
      render: (d) =>
        d.isSlaCompliant ? (
          <VortexStatusBadge status="APROBADO" labelOverride="En Cumplimiento" />
        ) : (
          <VortexStatusBadge status="RECHAZADO" labelOverride="Riesgo de Desvío" />
        ),
    },
  ], []);

  const volumetricParamColumns = useMemo<VortexDataTableColumn<VolumetricParameterDto>[]>(() => [
    {
      key: 'parameterCode',
      header: 'Código',
      render: (v) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{v.parameterCode}</span>,
    },
    {
      key: 'tankEquipmentType',
      header: 'Equipo / Tanque',
      render: (v) => <span className="font-medium text-[var(--vtx-textPrimary)]">{v.tankEquipmentType}</span>,
    },
    {
      key: 'fluidType',
      header: 'Fluido / Combustible',
      render: (v) => <span className="font-mono text-xs">{v.fluidType}</span>,
    },
    {
      key: 'maxGrossCapacityLiters',
      header: 'Capacidad Bruta (L)',
      align: 'right',
      render: (v) => <span className="font-mono font-semibold">{Number(v.maxGrossCapacityLiters).toLocaleString()} L</span>,
    },
    {
      key: 'expansionTolerancePercentage',
      header: 'Tol. Expansión',
      align: 'right',
      render: (v) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{v.expansionTolerancePercentage}%</span>,
    },
    {
      key: 'calibrationCertificateFolio',
      header: 'Certificado Calibración',
      render: (v) => (
        <div>
          <span className="font-mono text-xs font-medium text-[var(--vtx-textPrimary)]">{v.calibrationCertificateFolio}</span>
          <p className="text-xs text-[var(--vtx-textMuted)]">{v.accreditedLabName}</p>
        </div>
      ),
    },
    {
      key: 'vaporRecoverySystemRequired',
      header: 'Recuperación Vapores',
      render: (v) =>
        v.vaporRecoverySystemRequired ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            Certificado
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">No Requiere</span>
        ),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (v) => <VortexStatusBadge status="APROBADO" labelOverride={v.status} />,
    },
  ], []);

  const deliveryLocationColumns = useMemo<VortexDataTableColumn<DeliveryLocationQualityDto>[]>(() => [
    {
      key: 'locationCode',
      header: 'Código',
      render: (l) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{l.locationCode}</span>,
    },
    {
      key: 'locationName',
      header: 'Localidad / Destino',
      render: (l) => (
        <div>
          <span className="font-medium text-[var(--vtx-textPrimary)]">{l.locationName}</span>
          {l.specialEntryProtocols && <p className="text-xs text-[var(--vtx-textMuted)] font-normal">{l.specialEntryProtocols}</p>}
        </div>
      ),
    },
    {
      key: 'fullAddress',
      header: 'Dirección Completa',
      render: (l) => <span className="text-xs">{l.fullAddress}</span>,
    },
    {
      key: 'coordinates',
      header: 'Coordenadas',
      render: (l) => <span className="font-mono text-xs">{l.latitude.toFixed(4)}, {l.longitude.toFixed(4)}</span>,
    },
    {
      key: 'geofenceRadiusMeters',
      header: 'Radio Geocerca',
      align: 'right',
      render: (l) => <span className="font-mono font-semibold">{l.geofenceRadiusMeters} m</span>,
    },
    {
      key: 'standardUnloadingTimeMinutesSla',
      header: 'SLA Descarga',
      align: 'right',
      render: (l) => <span className="font-mono">{l.standardUnloadingTimeMinutesSla} min</span>,
    },
    {
      key: 'requiresSafetyPpeGear',
      header: 'EPP Obligatorio',
      render: (l) =>
        l.requiresSafetyPpeGear ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
            Requerido
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">Estándar</span>
        ),
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (l) => <VortexStatusBadge status="APROBADO" labelOverride={l.status} />,
    },
  ], []);

  return {
    archiveLocationColumns,
    uncontrolledCopyColumns,
    permissionColumns,
    deliveryEstimateColumns,
    volumetricParamColumns,
    deliveryLocationColumns,
  };
}
