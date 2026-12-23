import { ShieldCheck } from 'lucide-react';
import {
  type ProcurementOrderDto,
  type PurchaseRequisitionDto,
  PurchaseOrderStatus,
  RequisitionStatus,
  PurchaseDestinationType,
} from './types';
import { VortexButton, type VortexDataTableColumn } from '../../components/vortex';

export const getOrderStatusBadge = (status: PurchaseOrderStatus) => {
  switch (status) {
    case PurchaseOrderStatus.Autorizada:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
          Autorizada
        </span>
      );
    case PurchaseOrderStatus.PorAutorizar:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
          Por Autorizar
        </span>
      );
    case PurchaseOrderStatus.EnviadaProveedor:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
          Enviada
        </span>
      );
    case PurchaseOrderStatus.Completada:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
          Completada
        </span>
      );
    default:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textPrimary)]">
          {PurchaseOrderStatus[status]}
        </span>
      );
  }
};

export const getReqStatusBadge = (status: RequisitionStatus) => {
  switch (status) {
    case RequisitionStatus.Solicitada:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
          Solicitada
        </span>
      );
    case RequisitionStatus.ConvertidaAOrden:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
          Convertida a OC
        </span>
      );
    case RequisitionStatus.SurtidaTotal:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
          Surtida Total
        </span>
      );
    case RequisitionStatus.SurtidaParcial:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
          Surtida Parcial
        </span>
      );
    default:
      return (
        <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textPrimary)]">
          {RequisitionStatus[status]}
        </span>
      );
  }
};

export const getOrderColumns = (
  onAuthorize: (ord: ProcurementOrderDto) => void
): VortexDataTableColumn<ProcurementOrderDto>[] => [
  {
    header: 'Folio',
    accessor: 'folio',
    render: (ord) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{ord.folio}</span>,
  },
  {
    header: 'Proveedor',
    accessor: 'vendorName',
    render: (ord) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{ord.vendorName}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{ord.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'Fecha Orden',
    accessor: (ord) => new Date(ord.orderDateUtc).toLocaleDateString(),
    render: (ord) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(ord.orderDateUtc).toLocaleDateString()}
      </span>
    ),
  },
  {
    header: 'Monto Total',
    accessor: (ord) => `$${ord.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ${ord.currency}`,
    render: (ord) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${ord.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {ord.currency}
      </span>
    ),
  },
  {
    header: 'Estatus',
    render: (ord) => getOrderStatusBadge(ord.status),
  },
  {
    header: 'Firma Digital (Control)',
    render: (ord) =>
      ord.approvalDigestSha256 ? (
        <div className="flex items-center gap-1.5 text-xs text-[color:var(--vtx-semanticOkText)] font-mono">
          <ShieldCheck className="w-3.5 h-3.5" />
          <span title={ord.approvalDigestSha256}>
            {ord.approvalDigestSha256.substring(0, 12)}...
          </span>
        </div>
      ) : ord.requiresDualApproval ? (
        <span className="text-xs text-[color:var(--vtx-semanticCryoText)] font-medium">
          Requiere 2ª Firma
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textSecondary)]">Firma simple pendiente</span>
      ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (ord) =>
      ord.status === PurchaseOrderStatus.PorAutorizar ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onAuthorize(ord)}
        >
          Autorizar
        </VortexButton>
      ) : null,
  },
];

export const getRequisitionColumns = (
  onConvert: (req: PurchaseRequisitionDto) => void
): VortexDataTableColumn<PurchaseRequisitionDto>[] => [
  {
    header: 'Folio',
    accessor: 'folio',
    render: (req) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{req.folio}</span>,
  },
  {
    header: 'Solicitante',
    accessor: 'requestedByEmployeeName',
    render: (req) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{req.requestedByEmployeeName}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{req.justification}</div>
      </div>
    ),
  },
  {
    header: 'Destino / Depto',
    accessor: (req) => `${PurchaseDestinationType[req.destinationType]} • ${req.department}`,
    render: (req) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {PurchaseDestinationType[req.destinationType]} &bull; {req.department}
      </span>
    ),
  },
  {
    header: 'C. Costo / Unidad',
    accessor: (req) => req.costCenterCode || req.targetUnitNumber || 'N/A',
    render: (req) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {req.costCenterCode || req.targetUnitNumber || 'N/A'}
      </span>
    ),
  },
  {
    header: 'Total Estimado',
    accessor: (req) => `$${req.estimatedTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    render: (req) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${req.estimatedTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    render: (req) => getReqStatusBadge(req.status),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (req) =>
      req.status === RequisitionStatus.Solicitada ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onConvert(req)}
        >
          Convertir a OC
        </VortexButton>
      ) : null,
  },
];
