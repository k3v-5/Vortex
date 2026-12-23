import { Hash as HashIcon, Copy as CopyIcon } from 'lucide-react';
import { VortexButton, VortexStatusBadge, type VortexDataTableColumn } from '../../components/vortex';
import type { CustomerFreightOrderDto, FreightOrderCloningLogDto } from '../../types/modular-engine';
import { getStatusBadge, getCargoTypeBadge } from './freightOrderConstants';

export function getOrdersColumns(
  onSelectDetail: (order: CustomerFreightOrderDto) => void,
  onOpenConfirm: (order: CustomerFreightOrderDto) => void,
  onOpenAssign: (order: CustomerFreightOrderDto) => void,
  onOpenClone: (order: CustomerFreightOrderDto) => void
): VortexDataTableColumn<CustomerFreightOrderDto>[] {
  return [
    {
      header: 'Folio / Booking',
      accessor: (o) => (
        <div>
          <div className="font-bold text-[color:var(--vtx-semanticCryoText)]">{o.folio}</div>
          {o.bookingReference && (
            <div className="text-xs text-[color:var(--vtx-textMuted)] flex items-center gap-1">
              <HashIcon className="w-3 h-3" />
              <span>{o.bookingReference}</span>
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Cliente / OC',
      accessor: (o) => (
        <div>
          <div className="font-medium text-[color:var(--vtx-textPrimary)]">{o.customerName}</div>
          {o.customerPurchaseOrder && (
            <div className="text-xs text-[color:var(--vtx-textMuted)]">OC: {o.customerPurchaseOrder}</div>
          )}
        </div>
      ),
    },
    {
      header: 'Ruta (Origen → Destino)',
      accessor: (o) => (
        <div className="text-xs">
          <div className="font-medium text-[color:var(--vtx-textPrimary)]">{o.originLocationName}</div>
          <div className="text-[color:var(--vtx-textMuted)]">↓ {o.estimatedKm} km</div>
          <div className="font-medium text-[color:var(--vtx-textPrimary)]">{o.destinationLocationName}</div>
        </div>
      ),
    },
    {
      header: 'Carga & Peso',
      accessor: (o) => (
        <div>
          {getCargoTypeBadge(o.cargoType)}
          <div className="text-xs text-[color:var(--vtx-textSecondary)] mt-1">
            {o.totalWeightKg.toLocaleString()} kg • {o.totalPieces} pzs
          </div>
        </div>
      ),
    },
    {
      header: 'Importe Total',
      accessor: (o) => (
        <div>
          <div className="font-bold text-[color:var(--vtx-textPrimary)]">
            ${o.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div className="text-xs text-[color:var(--vtx-textMuted)]">{o.currency} (IVA 16% / Ret 4%)</div>
        </div>
      ),
    },
    {
      header: 'Estatus',
      accessor: (o) => getStatusBadge(o.status),
    },
    {
      header: 'Unidad / Chofer',
      accessor: (o) => (
        <div className="text-xs">
          {o.assignedTractorCode ? (
            <div>
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{o.assignedTractorCode}</span>
              {o.assignedTrailerCode && <span className="text-[color:var(--vtx-textMuted)]"> / {o.assignedTrailerCode}</span>}
              <div className="text-[color:var(--vtx-textSecondary)] truncate max-w-[150px]">{o.assignedDriverFullName}</div>
            </div>
          ) : (
            <span className="text-[color:var(--vtx-textMuted)] italic">Sin asignar</span>
          )}
        </div>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (o) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onSelectDetail(o)}
          >
            Detalle
          </VortexButton>

          {(o.status === 'Borrador' || o.status === 1) && (
            <VortexButton
              variant="success"
              size="xs"
              onClick={() => onOpenConfirm(o)}
            >
              Confirmar
            </VortexButton>
          )}

          {(o.status === 'ConfirmadoPendienteAsignar' || o.status === 2) && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => onOpenAssign(o)}
            >
              Asignar
            </VortexButton>
          )}

          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onOpenClone(o)}
            icon={CopyIcon}
            title="Clonar este pedido a nueva fecha"
          />
        </div>
      ),
    },
  ];
}

export function getPendingDispatchColumns(
  onMarkInTransit: (order: CustomerFreightOrderDto) => Promise<void>
): VortexDataTableColumn<CustomerFreightOrderDto>[] {
  return [
    {
      header: 'Folio / Booking',
      accessor: (d) => <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">{d.folio}</span>,
    },
    {
      header: 'Cliente',
      accessor: (d) => <span className="font-medium text-[color:var(--vtx-textPrimary)]">{d.customerName}</span>,
    },
    {
      header: 'Orden de Asignación',
      accessor: (d) => <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">{d.assignmentOrderFolio}</span>,
    },
    {
      header: 'Tractor / Remolque',
      accessor: (d) => (
        <div>
          <span className="font-bold text-[color:var(--vtx-textPrimary)]">{d.assignedTractorCode}</span>
          {d.assignedTrailerCode && <span className="text-[color:var(--vtx-textMuted)]"> / {d.assignedTrailerCode}</span>}
        </div>
      ),
    },
    {
      header: 'Operador Asignado',
      accessor: (d) => <span className="text-[color:var(--vtx-textPrimary)]">{d.assignedDriverFullName}</span>,
    },
    {
      header: 'Fecha Programada',
      accessor: (d) => (
        <span className="text-xs">{new Date(d.scheduledLoadingDateUtc).toLocaleString()}</span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (d) => (
        <VortexButton
          variant="primary"
          size="xs"
          onClick={() => onMarkInTransit(d)}
        >
          Dar Salida a Tránsito
        </VortexButton>
      ),
    },
  ];
}

export function getPendingInvoicingColumns(
  onOpenInvoiceModal: (order: CustomerFreightOrderDto) => void
): VortexDataTableColumn<CustomerFreightOrderDto>[] {
  return [
    {
      header: 'Folio / Booking',
      accessor: (pi) => <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">{pi.folio}</span>,
    },
    {
      header: 'Cliente / OC',
      accessor: (pi) => (
        <div>
          <span className="font-medium text-[color:var(--vtx-textPrimary)]">{pi.customerName}</span>
          <div className="text-xs text-[color:var(--vtx-textMuted)]">OC: {pi.customerPurchaseOrder || 'N/A'}</div>
        </div>
      ),
    },
    {
      header: 'Fecha Entrega',
      accessor: (pi) => (
        <span className="text-xs">
          {pi.actualDeliveryDateUtc ? new Date(pi.actualDeliveryDateUtc).toLocaleString() : 'Reciente'}
        </span>
      ),
    },
    {
      header: 'Subtotal',
      accessor: (pi) => (
        <span className="font-medium">
          ${pi.freightRateAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'IVA 16% / Ret 4%',
      accessor: (pi) => (
        <div className="text-xs">
          <div>+${pi.vatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} IVA</div>
          <div className="text-[color:var(--vtx-semanticCritText)]">-${pi.vatRetentionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} Ret</div>
        </div>
      ),
    },
    {
      header: 'Total Facturable',
      accessor: (pi) => (
        <span className="font-bold text-[color:var(--vtx-semanticOkText)] text-base">
          ${pi.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {pi.currency}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      accessor: (pi) => (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => onOpenInvoiceModal(pi)}
        >
          Facturar CFDI 4.0
        </VortexButton>
      ),
    },
  ];
}

export function getCloningLogsColumns(): VortexDataTableColumn<FreightOrderCloningLogDto>[] {
  return [
    {
      header: 'Pedido Origen',
      accessor: (log) => <span className="font-bold text-[color:var(--vtx-textPrimary)]">{log.sourceFolio}</span>,
    },
    {
      header: 'Nuevo Pedido Generado',
      accessor: (log) => <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">{log.targetFolio}</span>,
    },
    {
      header: 'Fecha Programada Carga',
      accessor: (log) => (
        <span className="text-xs">{new Date(log.targetScheduledLoadingDateUtc).toLocaleDateString()}</span>
      ),
    },
    {
      header: 'Usuario Clonador',
      accessor: (log) => <span className="text-xs font-medium text-[color:var(--vtx-textSecondary)]">{log.clonedByUser}</span>,
    },
    {
      header: 'Fecha de Clonación',
      accessor: (log) => (
        <span className="text-xs text-[color:var(--vtx-textMuted)]">{new Date(log.clonedAtUtc).toLocaleString()}</span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (log) => <VortexStatusBadge status="ok">{log.status}</VortexStatusBadge>,
    },
    {
      header: 'Notas',
      accessor: (log) => <span className="text-xs text-[color:var(--vtx-textMuted)] max-w-[200px] truncate block">{log.notes}</span>,
    },
  ];
}
