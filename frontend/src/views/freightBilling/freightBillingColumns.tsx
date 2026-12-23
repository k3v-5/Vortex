import {
  VortexButton,
  VortexStatusBadge,
  VortexCheckbox,
  type VortexDataTableColumn,
} from '../../components/vortex';
import {
  FileText,
  XCircle,
  Zap,
  Eye,
} from 'lucide-react';
import type {
  FreightInvoiceSummary,
  PendingTripToBill,
  FreightInvoiceItem,
} from '../../types/modular-engine';
import type { FreightBillingState } from './useFreightBillingState';
import type { FreightBillingOperations } from './useFreightBillingOperations';

export const getInvoicesColumns = (
  state: FreightBillingState,
  ops: FreightBillingOperations
): VortexDataTableColumn<FreightInvoiceSummary>[] => [
  {
    id: 'folio',
    header: 'Folio',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{inv.folio}</span>
    ),
    sortable: true,
  },
  {
    id: 'customer',
    header: 'Cliente / Razón Social',
    render: (inv: FreightInvoiceSummary) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{inv.customerName}</span>
        {inv.hasAddenda && (
          <span className="ml-2 text-[10px] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] px-1.5 py-0.5 rounded font-bold">
            Addenda {inv.addendaType}
          </span>
        )}
        {inv.hasCartaPorteComplement && (
          <span className="ml-1 text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-1.5 py-0.5 rounded font-bold">
            CP 3.1
          </span>
        )}
      </div>
    ),
    sortable: true,
  },
  {
    id: 'customerRfc',
    header: 'RFC',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">{inv.customerRfc}</span>
    ),
    sortable: true,
  },
  {
    id: 'subtotal',
    header: 'Subtotal',
    render: (inv: FreightInvoiceSummary) => `$${inv.subtotal.toFixed(2)}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'vatAmount',
    header: 'IVA (16%)',
    render: (inv: FreightInvoiceSummary) => `$${inv.vatAmount.toFixed(2)}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'retentionVatAmount',
    header: 'Ret. Flete (4%)',
    render: (inv: FreightInvoiceSummary) => `-$${inv.retentionVatAmount.toFixed(2)}`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'totalAmount',
    header: 'Total Factura',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
        ${inv.totalAmount.toFixed(2)}
      </span>
    ),
    align: 'right',
    sortable: true,
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (inv: FreightInvoiceSummary) => (
      <VortexStatusBadge
        status={inv.status === 'Stamped' ? 'ok' : inv.status === 'Draft' ? 'warn' : 'err'}
        labelOverride={inv.status}
      />
    ),
    align: 'center',
    sortable: true,
  },
  {
    id: 'fiscalUuid',
    header: 'UUID Fiscal SAT',
    render: (inv: FreightInvoiceSummary) =>
      inv.fiscalUuid ? (
        <span title={inv.fiscalUuid} className="font-mono text-[10px] text-[var(--vtx-textMuted)]">
          {inv.fiscalUuid.substring(0, 8)}...{inv.fiscalUuid.substring(inv.fiscalUuid.length - 4)}
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-[10px]">Sin Timbrar</span>
      ),
    align: 'center',
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (inv: FreightInvoiceSummary) => (
      <div className="flex items-center justify-center gap-1.5">
        {inv.status === 'Draft' && (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => {
              state.setStampModalInvoice(inv);
              state.setForceFailover(false);
            }}
            icon={Zap}
            title="Timbrar con PAC SAT"
          >
            Timbrar
          </VortexButton>
        )}

        {inv.status === 'Stamped' && (
          <>
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => state.setAddendaModalInvoice(inv)}
              icon={FileText}
              title="Generar o Inyectar Addenda"
            >
              Addenda
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              onClick={() => state.setCancelModalInvoice(inv)}
              icon={XCircle}
              title="Cancelar ante el SAT"
            >
              Cancelar
            </VortexButton>
          </>
        )}

        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => ops.handleViewDetail(inv.id)}
          icon={Eye}
          title="Ver Detalle y CFDI 4.0"
        />
      </div>
    ),
    align: 'center',
  },
];

export const getPendingTripsColumns = (
  state: FreightBillingState
): VortexDataTableColumn<PendingTripToBill>[] => [
  {
    id: 'select',
    header: (
      <VortexCheckbox
        checked={
          state.selectedTripIds.length > 0 &&
          state.selectedTripIds.length === state.pendingTrips.length
        }
        onChange={(checked) => {
          if (checked) {
            state.setSelectedTripIds(state.pendingTrips.map((t) => t.tripAssignmentId));
          } else {
            state.setSelectedTripIds([]);
          }
        }}
      />
    ),
    render: (t: PendingTripToBill) => (
      <VortexCheckbox
        checked={state.selectedTripIds.includes(t.tripAssignmentId)}
        onChange={(checked) => {
          if (checked) {
            state.setSelectedTripIds([...state.selectedTripIds, t.tripAssignmentId]);
          } else {
            state.setSelectedTripIds(
              state.selectedTripIds.filter((id) => id !== t.tripAssignmentId)
            );
          }
        }}
      />
    ),
    align: 'center',
    width: '48px',
  },
  {
    id: 'tripFolio',
    header: 'Folio Viaje',
    render: (t: PendingTripToBill) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.tripFolio}</span>
    ),
    sortable: true,
  },
  {
    id: 'customerName',
    header: 'Cliente Receptor',
    render: (t: PendingTripToBill) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.customerName}</span>
    ),
    sortable: true,
  },
  {
    id: 'route',
    header: 'Ruta de Transporte',
    render: (t: PendingTripToBill) => `${t.originCity} ➔ ${t.destinationCity}`,
    sortable: true,
  },
  {
    id: 'distanceKm',
    header: 'Distancia (km)',
    render: (t: PendingTripToBill) => `${t.distanceKm} km`,
    align: 'right',
    sortable: true,
  },
  {
    id: 'estimatedFreightAmount',
    header: 'Flete Estimado',
    render: (t: PendingTripToBill) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        ${t.estimatedFreightAmount.toFixed(2)}
      </span>
    ),
    align: 'right',
    sortable: true,
  },
  {
    id: 'vehiclePlate',
    header: 'Tracto / Placas',
    render: (t: PendingTripToBill) => <span className="font-mono">{t.vehiclePlate}</span>,
    sortable: true,
  },
  {
    id: 'driverName',
    header: 'Operador',
    render: (t: PendingTripToBill) => t.driverName,
    sortable: true,
  },
  {
    id: 'deliveredAtUtc',
    header: 'Fecha Entrega',
    render: (t: PendingTripToBill) => new Date(t.deliveredAtUtc).toLocaleDateString('es-MX'),
    align: 'center',
    sortable: true,
  },
];

export const getCancellationsColumns = (): VortexDataTableColumn<FreightInvoiceSummary>[] => [
  {
    id: 'folio',
    header: 'Folio Factura',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{inv.folio}</span>
    ),
    sortable: true,
  },
  {
    id: 'fiscalUuid',
    header: 'UUID Fiscal SAT',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono text-[11px]">{inv.fiscalUuid}</span>
    ),
  },
  {
    id: 'cancellationReasonCode',
    header: 'Motivo Cancelación',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-semibold text-[var(--vtx-semanticCritText)]">
        {inv.cancellationReasonCode || 'Motivo02_ErroresSinRelacion'}
      </span>
    ),
    sortable: true,
  },
  {
    id: 'substituteUuid',
    header: 'UUID Sustituto (Motivo 01)',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono">{inv.substituteUuid || 'N/A'}</span>
    ),
  },
  {
    id: 'cancelledByUser',
    header: 'Usuario Solicitante',
    render: (inv: FreightInvoiceSummary) => inv.cancelledByUser || 'SISTEMA',
  },
  {
    id: 'cancellationAcuseSha256',
    header: 'Acuse Fiscal',
    render: (inv: FreightInvoiceSummary) => (
      <span className="font-mono text-[10px] text-[var(--vtx-textMuted)]">
        {inv.cancellationAcuseSha256
          ? `${inv.cancellationAcuseSha256.substring(0, 12)}...`
          : 'N/A'}
      </span>
    ),
    align: 'center',
  },
  {
    id: 'status',
    header: 'Estatus SAT',
    render: () => <VortexStatusBadge status="err" labelOverride="CANCELADO SAT (201)" />,
    align: 'center',
  },
];

export const getItemsColumns = (): VortexDataTableColumn<FreightInvoiceItem>[] => [
  {
    id: 'description',
    header: 'Descripción',
    render: (item: FreightInvoiceItem) => <span className="font-medium">{item.description}</span>,
  },
  {
    id: 'route',
    header: 'Ruta',
    render: (item: FreightInvoiceItem) => `${item.stretchOrigin} ➔ ${item.stretchDestination}`,
  },
  {
    id: 'unitPrice',
    header: 'Precio Unitario',
    render: (item: FreightInvoiceItem) => `$${item.unitPrice.toFixed(2)}`,
    align: 'right',
  },
  {
    id: 'subtotal',
    header: 'Importe',
    render: (item: FreightInvoiceItem) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] font-mono">
        ${item.subtotal.toFixed(2)}
      </span>
    ),
    align: 'right',
  },
];
