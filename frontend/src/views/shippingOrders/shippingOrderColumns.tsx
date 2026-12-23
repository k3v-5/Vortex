import { VortexButton, VortexStatusBadge, type VortexDataTableColumn } from '../../components/vortex';
import { ShippingOrderListDto, DocumentAttachmentDto } from '../../types/modular-engine';

export const getShippingOrderColumns = (
  onAssign: (order: ShippingOrderListDto) => void,
  onViewDetail: (order: ShippingOrderListDto) => void
): VortexDataTableColumn<ShippingOrderListDto>[] => [
  {
    id: 'folio',
    header: 'Folio',
    accessor: (o) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
        {o.isExternalEdi && <span className="text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-1 rounded">EDI</span>}
        {o.folio}
      </span>
    ),
  },
  {
    id: 'customerName',
    header: 'Cliente',
    accessor: (o) => <span className="max-w-[140px] truncate block">{o.customerName}</span>,
  },
  {
    id: 'routeDescription',
    header: 'Ruta',
    accessor: (o) => <span className="max-w-[120px] truncate block text-[var(--vtx-textMuted)]">{o.routeDescription || 'N/A'}</span>,
  },
  {
    id: 'scheduledLoadingDate',
    header: 'Cita Carga',
    accessor: (o) => new Date(o.scheduledLoadingDate).toLocaleDateString(),
  },
  {
    id: 'totalWeightKg',
    header: 'Peso',
    accessor: (o) => <span className="font-mono">{o.totalWeightKg.toLocaleString()} kg</span>,
  },
  {
    id: 'assignment',
    header: 'Asignación',
    accessor: (o) =>
      o.tractorEconomicNumber !== 'SIN ASIGNAR' ? (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          {o.tractorEconomicNumber} / {o.trailerEconomicNumber}
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticWarnText)] font-medium">Por asignar</span>
      ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (o) => (
      <VortexStatusBadge
        status={
          o.status === 'Assigned'
            ? 'ACTIVE'
            : o.status === 'PendingAssignment'
            ? 'WARNING'
            : o.status === 'InTransit'
            ? 'ACTIVE'
            : 'NEUTRAL'
        }
      >
        {o.status}
      </VortexStatusBadge>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    accessor: (o) => (
      <div className="flex items-center justify-end gap-1">
        <VortexButton
          size="sm"
          variant="ghost"
          onClick={(e) => {
            e?.stopPropagation();
            onViewDetail(o);
          }}
        >
          Detalle
        </VortexButton>
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={(e) => {
            e?.stopPropagation();
            onAssign(o);
          }}
        >
          Asignar
        </VortexButton>
      </div>
    ),
  },
];

export const getDocumentColumns = (): VortexDataTableColumn<DocumentAttachmentDto>[] => [
  {
    id: 'category',
    header: 'Categoría',
    accessor: (doc) => (
      <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-semanticCryoText)] font-semibold text-[10px]">
        {doc.documentCategory}
      </span>
    ),
  },
  {
    id: 'fileName',
    header: 'Archivo Original',
    accessor: (doc) => <span className="font-medium text-[var(--vtx-textPrimary)]">{doc.originalFileName}</span>,
  },
  {
    id: 'fileSizeBytes',
    header: 'Tamaño',
    accessor: (doc) => <span className="font-mono">{(doc.fileSizeBytes / 1024).toFixed(1)} KB</span>,
  },
  {
    id: 'signature',
    header: 'Firma Digital Control',
    accessor: (doc) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] truncate max-w-[150px] block">
        {doc.digitalSignatureSha256 || 'N/A'}
      </span>
    ),
  },
  {
    id: 'createdBy',
    header: 'Subido Por',
    accessor: (doc) => <span className="text-[var(--vtx-textMuted)]">{doc.createdBy}</span>,
  },
];
