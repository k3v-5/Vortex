import { CheckCircle2 } from 'lucide-react';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  BillingOrderLinkDto,
  BillingVaultDocumentDto,
  BillingCancellationRecordDto,
  BillingConceptGroupDto,
  BillingClientFrequencyConfigDto,
} from '../../types/modular-engine';

export const pendingOrderColumns: VortexDataTableColumn<BillingOrderLinkDto>[] = [
  {
    id: 'invoiceMasterId',
    header: 'ID Factura',
    render: (ord) => (
      <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">FAC-#{ord.invoiceMasterId}</span>
    ),
  },
  {
    id: 'orderFolio',
    header: 'Folio Pedido',
    render: (ord) => <span className="text-[var(--vtx-textPrimary)] font-mono">{ord.orderFolio}</span>,
  },
  {
    id: 'tripFolio',
    header: 'Viaje / Despacho',
    render: (ord) => <span className="text-[var(--vtx-textSecondary)] font-mono">{ord.tripFolio}</span>,
  },
  {
    id: 'route',
    header: 'Ruta Operativa',
    render: (ord) => (
      <span className="font-sans text-[var(--vtx-textSecondary)]">
        {ord.originLocation} → {ord.destinationLocation}
      </span>
    ),
  },
  {
    id: 'amount',
    header: 'Importe Asignado',
    align: 'right',
    render: (ord) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
        ${ord.billedOrderAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'date',
    header: 'Fecha Enlace',
    align: 'center',
    render: (ord) => (
      <span className="font-sans text-[var(--vtx-textMuted)]">
        {new Date(ord.linkedAtUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
];

export const vaultDocColumns: VortexDataTableColumn<BillingVaultDocumentDto>[] = [
  {
    id: 'type',
    header: 'Tipo',
    render: (doc) => <span className="font-sans font-semibold text-[var(--vtx-semanticCryoText)]">{doc.documentType}</span>,
  },
  {
    id: 'uuid',
    header: 'UUID Fiscal SAT',
    render: (doc) => <span className="text-[var(--vtx-textPrimary)] font-mono">{doc.fiscalUuid}</span>,
  },
  {
    id: 'rfcs',
    header: 'Emisor / Receptor',
    render: (doc) => (
      <span className="font-sans">
        <span className="text-[var(--vtx-textSecondary)]">{doc.issuerRfc}</span> → <span className="text-[var(--vtx-textMuted)]">{doc.receiverRfc}</span>
      </span>
    ),
  },
  {
    id: 'fileName',
    header: 'Archivo',
    render: (doc) => (
      <span className="font-mono text-[var(--vtx-textMuted)] truncate max-w-[200px] block" title={doc.fileName}>
        {doc.fileName}
      </span>
    ),
  },
  {
    id: 'total',
    header: 'Importe',
    align: 'right',
    render: (doc) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
        ${doc.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'integrity',
    header: 'Integridad',
    align: 'center',
    render: () => (
      <span className="inline-flex items-center gap-1 text-[var(--vtx-semanticOkText)] text-xs font-sans">
        <CheckCircle2 className="w-3.5 h-3.5" /> Verificado
      </span>
    ),
  },
];

export const cancellationColumns: VortexDataTableColumn<BillingCancellationRecordDto>[] = [
  {
    id: 'uuid',
    header: 'UUID Fiscal',
    render: (c) => <span className="text-[var(--vtx-semanticCritText)] font-semibold font-mono">{c.fiscalUuid}</span>,
  },
  {
    id: 'motive',
    header: 'Motivo SAT',
    render: (c) => (
      <span className="font-sans text-[var(--vtx-textPrimary)]">
        Motivo {c.cancellationMotive} - {c.cancellationMotive === '01' ? 'Con relación' : 'Sin relación'}
      </span>
    ),
  },
  {
    id: 'replacementUuid',
    header: 'UUID Sustituto',
    render: (c) => (
      <span className="font-mono text-[var(--vtx-textMuted)] truncate max-w-[150px] block">
        {c.replacementUuid || 'N/A'}
      </span>
    ),
  },
  {
    id: 'requestedBy',
    header: 'Solicitado Por',
    render: (c) => <span className="font-sans text-[var(--vtx-textSecondary)]">{c.requestedBy}</span>,
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (c) => (
      <span className="inline-flex px-2 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] font-sans">
        {c.cancellationStatus}
      </span>
    ),
  },
  {
    id: 'date',
    header: 'Fecha Cancelado',
    render: (c) => (
      <span className="font-sans text-[var(--vtx-textMuted)]">
        {new Date(c.cancellationRequestedAtUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
];

export const conceptGroupColumns: VortexDataTableColumn<BillingConceptGroupDto>[] = [
  {
    id: 'groupCode',
    header: 'Código',
    render: (g) => <span className="text-[var(--vtx-semanticCryoText)] font-semibold font-mono">{g.groupCode}</span>,
  },
  {
    id: 'name',
    header: 'Nombre',
    render: (g) => <span className="font-sans text-[var(--vtx-textPrimary)]">{g.name}</span>,
  },
  {
    id: 'satCode',
    header: 'Clave SAT',
    render: (g) => <span className="font-mono text-[var(--vtx-textMuted)]">{g.defaultSatProductCode} ({g.defaultSatUnitCode})</span>,
  },
  {
    id: 'vatRet',
    header: 'Ret. 4%',
    align: 'center',
    render: (g) => (
      <span className={`text-xs font-sans ${g.appliesVatRetention4Pct ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}`}>
        {g.appliesVatRetention4Pct ? 'Sí' : 'No'}
      </span>
    ),
  },
];

export const clientFrequencyColumns: VortexDataTableColumn<BillingClientFrequencyConfigDto>[] = [
  {
    id: 'client',
    header: 'Cliente',
    render: (f) => <span className="font-sans text-[var(--vtx-textPrimary)]">{f.clientBusinessName}</span>,
  },
  {
    id: 'frequency',
    header: 'Periodicidad',
    render: (f) => <span className="font-sans text-[var(--vtx-semanticCryoText)]">{f.frequencyType}</span>,
  },
  {
    id: 'credit',
    header: 'Crédito ($)',
    align: 'right',
    render: (f) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        ${f.maxCreditAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'days',
    header: 'Días',
    align: 'center',
    render: (f) => <span className="font-mono text-[var(--vtx-textMuted)]">{f.creditDaysAllowed}</span>,
  },
];
