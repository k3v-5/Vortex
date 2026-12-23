import { useMemo } from 'react';
import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type {
  IsoQualityDocumentDto,
  IsoRetentionPolicyDto,
  IsoUncontrolledCopyDto,
  PersonnelChecklistItemDto,
  TripDocumentDto,
  DigitalAttachmentDto,
} from '../../types/modular-engine';

export function useIsoQualityDocumentColumns(
  openReviseModal: (doc: IsoQualityDocumentDto) => void,
  handleValidateTripDocument: (tripDocId: number, isValid: boolean) => void
) {
  const documentColumns = useMemo<VortexDataTableColumn<IsoQualityDocumentDto>[]>(
    () => [
      {
        key: 'documentCode',
        header: 'Clave ISO',
        render: (doc) => (
          <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{doc.documentCode}</span>
        ),
      },
      {
        key: 'title',
        header: 'Título del Documento',
        render: (doc) => <span className="font-medium text-[var(--vtx-textPrimary)]">{doc.title}</span>,
      },
      {
        key: 'documentTypeName',
        header: 'Tipo / Jerarquía',
        render: (doc) => (
          <div>
            <span className="inline-block px-2 py-0.5 text-xs bg-[var(--vtx-bgElevated)] rounded text-[var(--vtx-textSecondary)] font-medium">
              {doc.documentTypeName}
            </span>
            <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{doc.hierarchyLevel}</div>
          </div>
        ),
      },
      {
        key: 'departmentName',
        header: 'Departamento',
        render: (doc) => <span className="text-[var(--vtx-textSecondary)]">{doc.departmentName}</span>,
      },
      {
        key: 'revisionNumber',
        header: 'Rev.',
        align: 'center',
        render: (doc) => <span className="font-bold text-[var(--vtx-textSecondary)]">{doc.revisionNumber}</span>,
      },
      {
        key: 'nextReviewDate',
        header: 'Próxima Revisión',
        align: 'center',
        render: (doc) => (
          <span className="text-[var(--vtx-textSecondary)]">
            {doc.nextReviewDate ? new Date(doc.nextReviewDate).toLocaleDateString() : 'N/A'}
          </span>
        ),
      },
      {
        key: 'status',
        header: 'Estatus',
        align: 'center',
        render: (doc) => (
          <VortexStatusBadge
            status={
              doc.status === 'Vigente'
                ? 'APROBADO'
                : doc.status === 'EnRevision'
                ? 'PENDIENTE'
                : 'RECHAZADO'
            }
            labelOverride={doc.status}
          />
        ),
      },
      {
        key: 'actions',
        header: 'Acciones',
        align: 'right',
        render: (doc) => (
          <VortexButton
            size="xs"
            variant="ghost"
            onClick={() => openReviseModal(doc)}
          >
            Incrementar Rev.
          </VortexButton>
        ),
      },
    ],
    [openReviseModal]
  );

  const retentionColumns = useMemo<VortexDataTableColumn<IsoRetentionPolicyDto>[]>(
    () => [
      {
        key: 'policyCode',
        header: 'Código',
        render: (p) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{p.policyCode}</span>,
      },
      {
        key: 'policyName',
        header: 'Nombre de Política',
        render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.policyName}</span>,
      },
      {
        key: 'activeArchiveYears',
        header: 'Archivo Activo',
        align: 'center',
        render: (p) => <span>{p.activeArchiveYears} años</span>,
      },
      {
        key: 'inactiveArchiveYears',
        header: 'Archivo Inactivo',
        align: 'center',
        render: (p) => <span>{p.inactiveArchiveYears} años</span>,
      },
      {
        key: 'finalDispositionMethod',
        header: 'Disposición Final',
        render: (p) => (
          <span className="px-2 py-0.5 bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] text-xs rounded font-medium">
            {p.finalDispositionMethod}
          </span>
        ),
      },
      {
        key: 'legalBasis',
        header: 'Fundamento Legal',
        render: (p) => <span className="text-xs text-[var(--vtx-textMuted)]">{p.legalBasis}</span>,
      },
      {
        key: 'status',
        header: 'Estatus',
        align: 'center',
        render: (p) => <VortexStatusBadge status="APROBADO" labelOverride={p.status} />,
      },
    ],
    []
  );

  const uncontrolledCopyColumns = useMemo<VortexDataTableColumn<IsoUncontrolledCopyDto>[]>(
    () => [
      {
        key: 'document',
        header: 'Documento',
        render: (c) => (
          <div>
            <span className="font-mono text-[var(--vtx-semanticCryoText)] font-semibold">{c.documentCode}</span>
            <div className="text-xs text-[var(--vtx-textSecondary)]">{c.documentTitle}</div>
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
        render: (c) => <span className="text-[var(--vtx-textSecondary)]">{c.departmentName}</span>,
      },
      {
        key: 'purposeReason',
        header: 'Motivo de Emisión',
        render: (c) => <span className="text-[var(--vtx-textSecondary)]">{c.purposeReason}</span>,
      },
      {
        key: 'copiesIssued',
        header: 'Copias',
        align: 'center',
        render: (c) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{c.copiesIssued}</span>,
      },
      {
        key: 'issueDate',
        header: 'Fecha Emisión',
        align: 'center',
        render: (c) => (
          <span className="text-[var(--vtx-textMuted)] text-xs">{new Date(c.issueDate).toLocaleString()}</span>
        ),
      },
      {
        key: 'digitalSignatureHash',
        header: 'Firma Criptográfica',
        render: (c) => (
          <span
            className="font-mono text-xs text-[var(--vtx-textMuted)] max-w-xs truncate block"
            title={c.digitalSignatureHash}
          >
            {c.digitalSignatureHash}
          </span>
        ),
      },
    ],
    []
  );

  const checklistItemColumns = useMemo<VortexDataTableColumn<PersonnelChecklistItemDto>[]>(
    () => [
      {
        key: 'itemCode',
        header: 'Código Requisito',
        render: (item) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.itemCode}</span>,
      },
      {
        key: 'sectionName',
        header: 'Sección / Categoría',
        render: (item) => <span className="text-[var(--vtx-textSecondary)] font-medium">{item.sectionName}</span>,
      },
      {
        key: 'requirementName',
        header: 'Nombre del Documento Requerido',
        render: (item) => <span className="text-[var(--vtx-textPrimary)] font-medium">{item.requirementName}</span>,
      },
      {
        key: 'validityPeriodMonths',
        header: 'Vigencia (Meses)',
        align: 'center',
        render: (item) => <span>{item.validityPeriodMonths} meses</span>,
      },
      {
        key: 'alertThresholdDays',
        header: 'Alerta Preventiva',
        align: 'center',
        render: (item) => (
          <span className="font-bold text-[var(--vtx-semanticWarnText)]">{item.alertThresholdDays} días antes</span>
        ),
      },
      {
        key: 'isMandatory',
        header: 'Obligatorio',
        align: 'center',
        render: (item) => (
          <VortexStatusBadge
            status={item.isMandatory ? 'RECHAZADO' : 'INFO'}
            labelOverride={item.isMandatory ? 'MANDATORIO' : 'OPCIONAL'}
          />
        ),
      },
    ],
    []
  );

  const tripDocumentColumns = useMemo<VortexDataTableColumn<TripDocumentDto>[]>(
    () => [
      {
        key: 'tripFolio',
        header: 'Folio Viaje',
        render: (t) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{t.tripFolio}</span>,
      },
      {
        key: 'documentName',
        header: 'Documento',
        render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.documentName}</span>,
      },
      {
        key: 'documentFolio',
        header: 'Folio Doc.',
        render: (t) => <span className="font-mono text-[var(--vtx-textSecondary)]">{t.documentFolio || 'N/A'}</span>,
      },
      {
        key: 'isRequiredForDispatch',
        header: 'Mandatorio',
        align: 'center',
        render: (t) => (
          <VortexStatusBadge
            status={t.isRequiredForDispatch ? 'ALERTA' : 'INFO'}
            labelOverride={t.isRequiredForDispatch ? 'Mandatorio' : 'Opcional'}
          />
        ),
      },
      {
        key: 'status',
        header: 'Estatus',
        align: 'center',
        render: (t) => (
          <VortexStatusBadge
            status={t.isValidated ? 'APROBADO' : 'PENDIENTE'}
            labelOverride={t.status}
          />
        ),
      },
      {
        key: 'validatedBy',
        header: 'Validador',
        render: (t) => <span className="text-[var(--vtx-textSecondary)] text-xs">{t.validatedBy || 'Pendiente'}</span>,
      },
      {
        key: 'actions',
        header: 'Acción',
        align: 'right',
        render: (t) =>
          !t.isValidated ? (
            <VortexButton
              size="xs"
              variant="primary"
              onClick={() => handleValidateTripDocument(t.id, true)}
            >
              Validar
            </VortexButton>
          ) : (
            <VortexButton
              size="xs"
              variant="danger"
              onClick={() => handleValidateTripDocument(t.id, false)}
            >
              Rechazar
            </VortexButton>
          ),
      },
    ],
    [handleValidateTripDocument]
  );

  const attachmentColumns = useMemo<VortexDataTableColumn<DigitalAttachmentDto>[]>(
    () => [
      {
        key: 'entityId',
        header: 'Entidad / No. Económico',
        render: (att) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{att.entityId}</span>,
      },
      {
        key: 'documentCategory',
        header: 'Categoría',
        render: (att) => <span className="text-[var(--vtx-textSecondary)]">{att.documentCategory}</span>,
      },
      {
        key: 'documentTypeName',
        header: 'Documento / Archivo',
        render: (att) => (
          <div>
            <span className="font-medium text-[var(--vtx-semanticCryoText)]">{att.documentTypeName}</span>
            <div className="text-xs text-[var(--vtx-textMuted)]">{att.fileName}</div>
          </div>
        ),
      },
      {
        key: 'policyNumber',
        header: 'No. Póliza / Cobertura',
        render: (att) => (
          <div className="text-xs text-[var(--vtx-textSecondary)]">
            <div>{att.policyNumber || 'N/A'}</div>
            {att.coverageType && (
              <span className="text-[var(--vtx-textMuted)] font-normal">Cobertura {att.coverageType}</span>
            )}
          </div>
        ),
      },
      {
        key: 'expirationDate',
        header: 'Vigencia',
        align: 'center',
        render: (att) => (
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            {att.expirationDate
              ? new Date(att.expirationDate).toLocaleDateString()
              : 'Permanente'}
          </span>
        ),
      },
      {
        key: 'status',
        header: 'Estatus',
        align: 'center',
        render: (att) => (
          <VortexStatusBadge
            status={att.validationStatus === 'Validado' ? 'APROBADO' : 'PENDIENTE'}
            labelOverride={att.validationStatus}
          />
        ),
      },
    ],
    []
  );

  return {
    documentColumns,
    retentionColumns,
    uncontrolledCopyColumns,
    checklistItemColumns,
    tripDocumentColumns,
    attachmentColumns,
  };
}
