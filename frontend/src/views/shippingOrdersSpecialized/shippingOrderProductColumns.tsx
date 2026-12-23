import {
  VortexButton,
  VortexStatusBadge,
  type VortexThemeTokens,
} from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type {
  ShippingOrderSpecializedProductData,
  OrderPickupStopData,
} from '../../types/modular-engine';

export function getProductsColumns(
  tokens: VortexThemeTokens,
  onOpenCofepris: (item: ShippingOrderSpecializedProductData) => void,
  onOpenInternational: (item: ShippingOrderSpecializedProductData) => void,
  onOpenTanker: (item: ShippingOrderSpecializedProductData) => void
): VortexGridColumnConfig<ShippingOrderSpecializedProductData>[] {
  return [
    {
      key: 'id',
      header: 'ID',
      width: 70,
      render: (r) => <span>{r.id}</span>,
    },
    {
      key: 'shippingOrderId',
      header: 'Pedido #',
      width: 100,
      render: (r) => <span>#{r.shippingOrderId}</span>,
    },
    {
      key: 'productName',
      header: 'Mercancía / Producto',
      width: 220,
      render: (r) => (
        <div>
          <div style={{ fontWeight: 600, color: tokens.textPrimary }}>{r.productName}</div>
          <div style={{ fontSize: 11, color: tokens.textMuted }}>SAT: {r.satProductCode}</div>
        </div>
      ),
    },
    {
      key: 'cargoSector',
      header: 'Sector Especializado',
      width: 160,
      render: (r) => (
        <VortexStatusBadge
          status={
            r.cargoSector === 'COFEPRIS'
              ? 'APROBADO'
              : r.cargoSector === 'INTERNATIONAL'
              ? 'INFO'
              : 'ALERTA'
          }
          labelOverride={r.cargoSector}
        />
      ),
    },
    {
      key: 'quantity',
      header: 'Cantidad',
      width: 110,
      align: 'right',
      render: (r) => <span>{r.quantity.toLocaleString()} {r.unitOfMeasure}</span>,
    },
    {
      key: 'weight',
      header: 'Peso Bruto',
      width: 120,
      align: 'right',
      render: (r) => <span>{r.grossWeightKg.toLocaleString()} kg</span>,
    },
    {
      key: 'packagingType',
      header: 'Embalaje',
      width: 110,
      render: (r) => <span>{r.packagingType}</span>,
    },
    {
      key: 'isHazardousMaterial',
      header: 'Mat. Peligroso',
      width: 120,
      align: 'center',
      render: (r) => (
        <span style={{ fontSize: 11, fontWeight: 600, color: r.isHazardousMaterial ? tokens.semanticCritText : tokens.textMuted }}>
          {r.isHazardousMaterial ? `PELIGRO (${r.hazardousMaterialCode})` : 'NO'}
        </span>
      ),
    },
    {
      key: 'actions',
      header: 'Regulaciones',
      width: 220,
      render: (r) => (
        <div style={{ display: 'flex', gap: 4 }}>
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onOpenCofepris(r)}
          >
            COFEPRIS
          </VortexButton>
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onOpenInternational(r)}
          >
            Aduana
          </VortexButton>
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={() => onOpenTanker(r)}
          >
            Pipa
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getPickupStopsColumns(
  tokens: VortexThemeTokens
): VortexGridColumnConfig<OrderPickupStopData>[] {
  return [
    {
      key: 'sequenceNumber',
      header: 'Sec.',
      width: 70,
      align: 'center',
      render: (r) => <span style={{ fontWeight: 700, color: tokens.accentPrimary }}>#{r.sequenceNumber}</span>,
    },
    {
      key: 'shippingOrderId',
      header: 'Pedido #',
      width: 100,
      render: (r) => <span>#{r.shippingOrderId}</span>,
    },
    {
      key: 'facilityName',
      header: 'Instalación / Planta',
      width: 220,
      render: (r) => (
        <div>
          <div style={{ fontWeight: 600, color: tokens.textPrimary }}>{r.facilityName}</div>
          <div style={{ fontSize: 11, color: tokens.textMuted }}>{r.address}</div>
        </div>
      ),
    },
    {
      key: 'location',
      header: 'Ciudad / Estado',
      width: 180,
      render: (r) => <span>{r.city}, {r.state} (C.P. {r.postalCode})</span>,
    },
    {
      key: 'scheduledPickupDateUtc',
      header: 'Programada',
      width: 140,
      render: (r) => (
        <span style={{ fontSize: 12, color: tokens.textSecondary }}>
          {new Date(r.scheduledPickupDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'contactPerson',
      header: 'Contacto',
      width: 180,
      render: (r) => (
        <div>
          <div style={{ fontSize: 12, color: tokens.textPrimary }}>{r.contactPerson}</div>
          <div style={{ fontSize: 11, color: tokens.textMuted }}>{r.contactPhone}</div>
        </div>
      ),
    },
    {
      key: 'stopStatus',
      header: 'Estatus',
      width: 120,
      render: (r) => <VortexStatusBadge status={r.stopStatus} />,
    },
    {
      key: 'products',
      header: 'Bultos Registrados',
      width: 140,
      align: 'center',
      render: (r) => (
        <span style={{ fontSize: 12, color: tokens.textSecondary }}>
          {r.pickedUpProducts.length} ítems cargados
        </span>
      ),
    },
  ];
}
