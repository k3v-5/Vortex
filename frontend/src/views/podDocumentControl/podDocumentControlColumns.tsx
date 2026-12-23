import { Eye, UploadCloud, CheckCircle2 } from 'lucide-react';
import {
  TripDocumentPackageDto,
  ClientDocumentRequirementDto,
  DocumentAttachmentGroupDto,
  DeliveryProofDocumentDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';

export const getStatusBadge = (status: string | number) => {
  const statusStr = String(status);
  switch (statusStr) {
    case 'LIBERADO_MESA_CONTROL':
      return <VortexStatusBadge status="OK" labelOverride="Liberado para Facturar" />;
    case 'APROBADO_PARA_FACTURAR':
      return <VortexStatusBadge status="PENDING" labelOverride="Aprobado en Mesa" />;
    case 'EN_REVISION':
      return <VortexStatusBadge status="WARN" labelOverride="En Revisión POD" />;
    case 'RECHAZADO':
      return <VortexStatusBadge status="CRIT" labelOverride="Rechazado" />;
    case 'VALIDADO':
      return <VortexStatusBadge status="OK" labelOverride="Validado Conforme" />;
    case 'CON_DISCREPANCIA':
      return <VortexStatusBadge status="WARN" labelOverride="Con Discrepancia" />;
    default:
      return <VortexStatusBadge status={statusStr} labelOverride={statusStr} />;
  }
};

export function getPackageColumns(
  onOpenDetail: (id: number) => void,
  onOpenUpload: (id: number) => void
): VortexDataTableColumn<TripDocumentPackageDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio Expediente',
      render: (pkg) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{pkg.folio}</span>,
    },
    {
      key: 'tripFolio',
      header: 'Bitácora / Orden',
      render: (pkg) => (
        <div>
          <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)]">
            {pkg.tripFolio}
          </span>
          {pkg.assignmentOrderFolio && (
            <span className="ml-1 text-xs text-[var(--vtx-textMuted)]">
              ({pkg.assignmentOrderFolio})
            </span>
          )}
        </div>
      ),
    },
    {
      key: 'clientName',
      header: 'Cliente',
      render: (pkg) => <span className="text-[var(--vtx-textPrimary)] font-medium">{pkg.clientName}</span>,
    },
    {
      key: 'origin',
      header: 'Ruta',
      render: (pkg) => <span className="text-xs">{pkg.origin} → {pkg.destination}</span>,
    },
    {
      key: 'driverName',
      header: 'Operador / Unidad',
      render: (pkg) => (
        <div className="text-xs">
          <div>{pkg.driverName}</div>
          <div className="text-[var(--vtx-textMuted)]">{pkg.tractorNumber}</div>
        </div>
      ),
    },
    {
      key: 'validatedDocumentsCount',
      header: 'Avance Docs',
      align: 'center',
      render: (pkg) => (
        <div className="flex flex-col items-center">
          <span className="text-xs font-semibold">
            {pkg.validatedDocumentsCount} / {pkg.totalRequiredDocuments}
          </span>
          <div className="w-16 h-1.5 bg-[var(--vtx-bgSubtle)] rounded-full overflow-hidden mt-1">
            <div
              className="h-full bg-[var(--vtx-accentPrimary)]"
              style={{
                width: `${Math.min(
                  100,
                  (pkg.validatedDocumentsCount / (pkg.totalRequiredDocuments || 1)) * 100
                )}%`,
              }}
            />
          </div>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (pkg) => getStatusBadge(pkg.status),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (pkg) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onOpenDetail(pkg.id)}
            icon={Eye}
          >
            Ver 360°
          </VortexButton>
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => onOpenUpload(pkg.id)}
            icon={UploadCloud}
          >
            Subir POD
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getRequirementColumns(): VortexDataTableColumn<ClientDocumentRequirementDto>[] {
  return [
    {
      key: 'clientName',
      header: 'Cliente',
      render: (r) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.clientName}</span>,
    },
    {
      key: 'agreementFolio',
      header: 'Convenio',
      render: (r) => <span className="text-xs font-mono">{r.agreementFolio || 'GENERAL'}</span>,
    },
    {
      key: 'requirementName',
      header: 'Requisito',
      render: (r) => <span className="text-xs font-semibold">{r.requirementName}</span>,
    },
    {
      key: 'isMandatoryForBilling',
      header: 'Obligatorio Factura',
      align: 'center',
      render: (r) => (
        <VortexStatusBadge
          status={r.isMandatoryForBilling ? 'CRIT' : 'OK'}
          labelOverride={r.isMandatoryForBilling ? 'Mandatorio' : 'Opcional'}
        />
      ),
    },
    {
      key: 'requiresCustomerSeal',
      header: 'Sello / Firma',
      align: 'center',
      render: (r) => (
        <span className="text-xs">
          {r.requiresCustomerSeal ? 'Sello ✓' : ''} {r.requiresSignature ? 'Firma ✓' : ''}
        </span>
      ),
    },
    {
      key: 'maxDeliveryWindowHours',
      header: 'SLA Entrega',
      align: 'center',
      render: (r) => <span className="text-xs">{r.maxDeliveryWindowHours > 0 ? `${r.maxDeliveryWindowHours} hrs` : 'Sin Límite'}</span>,
    },
    {
      key: 'isActive',
      header: 'Estatus',
      align: 'center',
      render: (r) => (
        <VortexStatusBadge
          status={r.isActive ? 'OK' : 'INACTIVE'}
          labelOverride={r.isActive ? 'Activo' : 'Inactivo'}
        />
      ),
    },
  ];
}

export function getGroupColumns(): VortexDataTableColumn<DocumentAttachmentGroupDto>[] {
  return [
    {
      key: 'groupCode',
      header: 'Código',
      render: (g) => <span className="font-mono text-xs font-bold">{g.groupCode}</span>,
    },
    {
      key: 'groupName',
      header: 'Grupo',
      render: (g) => <span className="font-semibold text-xs text-[var(--vtx-textPrimary)]">{g.groupName}</span>,
    },
    {
      key: 'description',
      header: 'Descripción',
      render: (g) => <span className="text-xs text-[var(--vtx-textMuted)]">{g.description || '—'}</span>,
    },
    {
      key: 'appliesTo',
      header: 'Aplica a',
      align: 'center',
      render: (g) => <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)]">{g.appliesTo}</span>,
    },
    {
      key: 'isActive',
      header: 'Estatus',
      align: 'center',
      render: (g) => (
        <VortexStatusBadge
          status={g.isActive ? 'OK' : 'INACTIVE'}
          labelOverride={g.isActive ? 'Activo' : 'Inactivo'}
        />
      ),
    },
  ];
}

export function getProofValidationColumns(
  onValidate: (proof: DeliveryProofDocumentDto) => void
): VortexDataTableColumn<DeliveryProofDocumentDto>[] {
  return [
    {
      key: 'fileName',
      header: 'Archivo / Documento',
      render: (d) => (
        <div>
          <span className="font-medium text-xs text-[var(--vtx-textPrimary)]">{d.fileName}</span>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{d.sha256Checksum ? `${d.sha256Checksum.substring(0, 16)}...` : 'N/A'}</div>
        </div>
      ),
    },
    {
      key: 'documentType',
      header: 'Tipo Documento',
      render: (d) => <span className="text-xs font-medium">{d.customDocumentTypeName || `Tipo ${d.documentType}`}</span>,
    },
    {
      key: 'hasCustomerStamp',
      header: 'Sellos y Firmas',
      align: 'center',
      render: (d) => (
        <div className="text-xs">
          <span>{d.hasCustomerStamp ? 'Sello ✓' : 'Sin Sello ✗'}</span> |{' '}
          <span>{d.hasCustomerSignature ? 'Firma ✓' : 'Sin Firma ✗'}</span>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Dictamen',
      align: 'center',
      render: (d) => getStatusBadge(d.status),
    },
    {
      key: 'actions',
      header: 'Acción',
      align: 'center',
      render: (d) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onValidate(d)}
          icon={CheckCircle2}
        >
          Dictaminar
        </VortexButton>
      ),
    },
  ];
}
