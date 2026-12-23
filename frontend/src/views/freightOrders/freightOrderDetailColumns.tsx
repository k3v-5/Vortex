import { VortexButton, VortexStatusBadge, type VortexDataTableColumn } from '../../components/vortex';
import type {
  FreightOrderItemProductDto,
  FreightOrderCommercialChargeDto,
  FreightOrderAttachmentDto,
} from '../../types/modular-engine';

export function getOrderProductsColumns(
  onDeleteProduct: (productId: number) => void
): VortexDataTableColumn<FreightOrderItemProductDto>[] {
  return [
    {
      header: 'Clave SAT',
      accessor: (p) => <span className="font-mono font-semibold text-[color:var(--vtx-semanticCryoText)]">{p.satProductServiceCode}</span>,
    },
    {
      header: 'Descripción',
      accessor: (p) => <span className="font-medium text-[color:var(--vtx-textPrimary)]">{p.description}</span>,
    },
    {
      header: 'Cantidad & Unidad',
      accessor: (p) => <span>{p.quantity} {p.unitOfMeasure} ({p.satUnitCode})</span>,
    },
    {
      header: 'Peso (kg)',
      accessor: (p) => <span className="font-semibold">{p.weightKg.toLocaleString()} kg</span>,
    },
    {
      header: 'Volumen (m³)',
      accessor: (p) => <span>{p.volumeM3} m³</span>,
    },
    {
      header: 'Embalaje',
      accessor: (p) => <span>{String(p.packagingType)}</span>,
    },
    {
      header: 'HazMat UN',
      accessor: (p) => p.isHazardousMaterial ? (
        <VortexStatusBadge status="crit">{`HazMat: ${p.hazMatCode}`}</VortexStatusBadge>
      ) : (
        <span className="text-[color:var(--vtx-textMuted)]">No</span>
      ),
    },
    {
      header: 'Pedimento',
      accessor: (p) => <span className="text-xs">{p.customsPedimentoNumber || 'Nacional'}</span>,
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (p) => (
        <VortexButton
          variant="danger"
          size="xs"
          onClick={() => onDeleteProduct(p.id)}
        >
          Eliminar
        </VortexButton>
      ),
    },
  ];
}

export function getOrderChargesColumns(): VortexDataTableColumn<FreightOrderCommercialChargeDto>[] {
  return [
    {
      header: 'Concepto',
      accessor: (c) => (
        <div>
          <span className="font-mono text-xs font-bold text-[color:var(--vtx-semanticCryoText)]">{c.conceptCode}</span>
          <div className="text-sm font-medium text-[color:var(--vtx-textPrimary)]">{c.conceptDescription}</div>
        </div>
      ),
    },
    {
      header: 'Subtotal',
      accessor: (c) => <span>${c.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      header: 'IVA (%)',
      accessor: (c) => (
        <span>
          ${c.vatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({c.vatPercentage}%)
        </span>
      ),
    },
    {
      header: 'Retención IVA (%)',
      accessor: (c) => (
        <span className="text-[color:var(--vtx-semanticCritText)]">
          -${c.vatRetentionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({c.vatRetentionPercentage}%)
        </span>
      ),
    },
    {
      header: 'Total Neto',
      accessor: (c) => (
        <span className="font-bold text-[color:var(--vtx-textPrimary)]">
          ${c.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {c.currency}
        </span>
      ),
    },
    {
      header: 'Facturable al Cliente',
      accessor: (c) => c.billableToCustomer ? (
        <VortexStatusBadge status="ok">Sí</VortexStatusBadge>
      ) : (
        <VortexStatusBadge status="neutral">Absorbido</VortexStatusBadge>
      ),
    },
    {
      header: 'Estatus CFDI',
      accessor: (c) => c.isInvoiced ? (
        <span className="text-xs font-medium text-[color:var(--vtx-semanticOkText)]">{c.invoiceUuid ? 'Timbrado' : 'Facturado'}</span>
      ) : (
        <span className="text-xs text-[color:var(--vtx-textMuted)]">Pendiente</span>
      ),
    },
  ];
}

export function getOrderAttachmentsColumns(): VortexDataTableColumn<FreightOrderAttachmentDto>[] {
  return [
    {
      header: 'Tipo de Documento',
      accessor: (a) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{a.documentTypeName}</span>,
    },
    {
      header: 'Archivo',
      accessor: (a) => (
        <div>
          <span className="font-medium text-[color:var(--vtx-semanticCryoText)]">{a.fileName}</span>
          <div className="text-xs text-[color:var(--vtx-textMuted)]">{(a.fileSizeBytes / 1024).toFixed(1)} KB • {a.fileExtension}</div>
        </div>
      ),
    },
    {
      header: 'Subido Por',
      accessor: (a) => <span className="text-xs">{a.uploadedByUser}</span>,
    },
    {
      header: 'Fecha',
      accessor: (a) => <span className="text-xs text-[color:var(--vtx-textMuted)]">{new Date(a.createdAtUtc).toLocaleString()}</span>,
    },
    {
      header: 'Firma Digital Control',
      accessor: (a) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)] block max-w-[150px] truncate" title={a.hashSha256}>
          {a.hashSha256}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (a) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => window.open(a.storageUrl, '_blank')}
        >
          Ver / Descargar
        </VortexButton>
      ),
    },
  ];
}
