import {
  VortexButton,
  VortexStatusBadge,
  type VortexThemeTokens,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type {
  PendingInvoicingOrderSummaryData,
  ShippingOrderPricingItemData,
  ShippingOrderPricingHistoryData,
} from '../../types/modular-engine';

export function getPendingOrdersColumns(
  tokens: VortexThemeTokens,
  onSelectOrder: (orderId: number) => void
): VortexGridColumnConfig<PendingInvoicingOrderSummaryData>[] {
  return [
    {
      key: 'orderFolio',
      header: 'Folio Pedido',
      width: 130,
      render: (r) => (
        <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
          <span style={{ fontWeight: 600, color: tokens.textPrimary }}>{r.orderFolio}</span>
          {r.hasSpecialB1Tariff && (
            <span
              style={{
                fontSize: 10,
                padding: '2px 6px',
                borderRadius: 4,
                backgroundColor: tokens.bgElevated,
                border: `1px solid ${tokens.accentPrimary}`,
                color: tokens.accentPrimary,
                fontWeight: 600,
              }}
            >
              B1
            </span>
          )}
        </div>
      ),
    },
    {
      key: 'customerName',
      header: 'Cliente / RFC',
      width: 240,
      render: (r) => (
        <div>
          <div style={{ fontWeight: 500, color: tokens.textPrimary }}>{r.customerName}</div>
          <div style={{ fontSize: 11, color: tokens.textMuted }}>{r.customerRfc}</div>
        </div>
      ),
    },
    {
      key: 'routeName',
      header: 'Ruta Operativa',
      width: 220,
      render: (r) => <span style={{ color: tokens.textSecondary }}>{r.routeName}</span>,
    },
    {
      key: 'dispatchDateUtc',
      header: 'Fecha Despacho',
      width: 140,
      render: (r) => (
        <span style={{ fontSize: 12, color: tokens.textSecondary }}>
          {new Date(r.dispatchDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'totalPendingInvoicingAmount',
      header: 'Importe Pendiente',
      width: 160,
      align: 'right',
      render: (r) => (
        <span style={{ fontWeight: 600, color: tokens.semanticOkText }}>
          ${r.totalPendingInvoicingAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {r.currency}
        </span>
      ),
    },
    {
      key: 'counts',
      header: 'Conceptos / Prod.',
      width: 130,
      align: 'center',
      render: (r) => (
        <span style={{ fontSize: 12, color: tokens.textSecondary }}>
          {r.pricingItemsCount} conc. / {r.productsCount} prod.
        </span>
      ),
    },
    {
      key: 'operationalStatus',
      header: 'Estatus',
      width: 120,
      render: (r) => <VortexStatusBadge status={r.operationalStatus} />,
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 140,
      render: (r) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onSelectOrder(r.shippingOrderId)}
        >
          Tarifas ({r.pricingItemsCount})
        </VortexButton>
      ),
    },
  ];
}

export function getPricingItemsColumns(
  tokens: VortexThemeTokens,
  onEditPricing: (item: ShippingOrderPricingItemData) => void
): VortexGridColumnConfig<ShippingOrderPricingItemData>[] {
  return [
    {
      key: 'orderFolio',
      header: 'Pedido',
      width: 110,
      render: (r) => <span style={{ color: tokens.textPrimary }}>{r.orderFolio}</span>,
    },
    {
      key: 'chargeConceptCode',
      header: 'Clave Concepto',
      width: 140,
      render: (r) => (
        <span style={{ fontWeight: 600, color: tokens.accentPrimary }}>{r.chargeConceptCode}</span>
      ),
    },
    {
      key: 'chargeConceptDescription',
      header: 'Descripción',
      width: 220,
      render: (r) => <span style={{ color: tokens.textSecondary }}>{r.chargeConceptDescription}</span>,
    },
    {
      key: 'subtotal',
      header: 'Subtotal',
      width: 130,
      align: 'right',
      render: (r) => <span>${r.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'taxIva',
      header: 'IVA (16%)',
      width: 110,
      align: 'right',
      render: (r) => <span>${r.taxIva.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'taxRetIva',
      header: 'Ret IVA (4%)',
      width: 110,
      align: 'right',
      render: (r) => <span>-${r.taxRetIva.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      key: 'totalAmount',
      header: 'Total Neto',
      width: 140,
      align: 'right',
      render: (r) => (
        <span style={{ fontWeight: 600, color: tokens.textPrimary }}>
          ${r.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {r.currency}
        </span>
      ),
    },
    {
      key: 'isSpecialB1Tariff',
      header: 'Tarifa B1',
      width: 100,
      align: 'center',
      render: (r) => (
        <span style={{ fontSize: 12, fontWeight: 500, color: r.isSpecialB1Tariff ? tokens.accentPrimary : tokens.textMuted }}>
          {r.isSpecialB1Tariff ? 'SÍ (B1)' : 'ESTÁNDAR'}
        </span>
      ),
    },
    {
      key: 'pricingStatus',
      header: 'Estatus',
      width: 110,
      render: (r) => <VortexStatusBadge status={r.pricingStatus} />,
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 120,
      render: (r) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onEditPricing(r)}
        >
          Modificar
        </VortexButton>
      ),
    },
  ];
}

export function getPricingHistoryColumns(
  tokens: VortexThemeTokens
): VortexDataTableColumn<ShippingOrderPricingHistoryData>[] {
  return [
    {
      id: 'date',
      header: 'Fecha',
      accessor: (h) => (
        <span style={{ color: tokens.textMuted }}>
          {new Date(h.authorizationDateUtc).toLocaleString()}
        </span>
      ),
    },
    {
      id: 'order',
      header: 'Pedido',
      accessor: (h) => (
        <span style={{ fontWeight: 600, color: tokens.textPrimary }}>
          #{h.shippingOrderId}
        </span>
      ),
    },
    {
      id: 'prevSubtotal',
      header: 'Subtotal Anterior',
      align: 'right',
      accessor: (h) => (
        <span style={{ color: tokens.textSecondary }}>
          ${h.previousSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'newSubtotal',
      header: 'Nuevo Subtotal',
      align: 'right',
      accessor: (h) => (
        <span style={{ fontWeight: 600, color: tokens.accentPrimary }}>
          ${h.newSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'diff',
      header: 'Diferencia',
      align: 'right',
      accessor: (h) => {
        const diff = h.newSubtotal - h.previousSubtotal;
        return (
          <span style={{ color: diff >= 0 ? tokens.semanticOkText : tokens.semanticCritText, fontWeight: 600 }}>
            {diff >= 0 ? '+' : ''}${diff.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        );
      },
    },
    {
      id: 'authorizedBy',
      header: 'Autorizado Por',
      accessor: (h) => h.authorizedBy,
    },
    {
      id: 'reason',
      header: 'Motivo',
      accessor: (h) => (
        <span style={{ fontSize: 12, color: tokens.textSecondary }}>
          {h.changeReason}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: (h) => (
        <VortexStatusBadge status={h.authorizationStatus === 'AUTHORIZED' ? 'ACTIVE' : 'WARNING'}>
          {h.authorizationStatus}
        </VortexStatusBadge>
      ),
    },
  ];
}
