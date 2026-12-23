import { CheckCircle2, XCircle, Send } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  FuelDispatchVoucherDto,
  FuelLoadingEventDto,
  FuelPriceAgreementDto,
  FuelInvoiceConciliationMatchDto,
} from '../../types/modular-engine';

export const getVoucherColumns = (
  onAuthorize: (v: FuelDispatchVoucherDto) => void,
  onCancel: (id: number) => void
): VortexDataTableColumn<FuelDispatchVoucherDto>[] => [
  {
    key: 'folio',
    header: 'Folio Vale',
    render: (v: FuelDispatchVoucherDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">{v.folio}</span>
    ),
  },
  {
    key: 'vehicle',
    header: 'Unidad & Viaje',
    render: (v: FuelDispatchVoucherDto) => (
      <div>
        <span className="font-semibold">{v.vehicleCode}</span>
        <span className="block text-xs text-[var(--vtx-textSecondary)] font-mono">{v.tripFolio}</span>
      </div>
    ),
  },
  {
    key: 'driver',
    header: 'Operador',
    render: (v: FuelDispatchVoucherDto) => <span>{v.driverFullName}</span>,
  },
  {
    key: 'station',
    header: 'Estación de Servicio',
    render: (v: FuelDispatchVoucherDto) => (
      <div>
        <span className="font-medium">{v.gasStationName}</span>
        <span className="block text-xs text-[var(--vtx-textSecondary)]">
          Odómetro: {v.odometerReading.toLocaleString()} km
        </span>
      </div>
    ),
  },
  {
    key: 'liters',
    header: 'Litros',
    align: 'right',
    render: (v: FuelDispatchVoucherDto) => <span className="font-medium">{v.requestedLiters.toLocaleString()} L</span>,
  },
  {
    key: 'price',
    header: 'Precio / L',
    align: 'right',
    render: (v: FuelDispatchVoucherDto) => <span>${v.unitPrice.toFixed(2)}</span>,
  },
  {
    key: 'total',
    header: 'Total ($)',
    align: 'right',
    render: (v: FuelDispatchVoucherDto) => (
      <span className="font-semibold">${v.totalAmount.toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (v: FuelDispatchVoucherDto) => (
      <VortexStatusBadge
        status={
          v.status === 'AUTORIZADO'
            ? 'SUCCESS'
            : v.status === 'EMITIDO'
            ? 'WARNING'
            : v.status === 'SURTIDO'
            ? 'INFO'
            : 'ERROR'
        }
        labelOverride={v.status}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (v: FuelDispatchVoucherDto) => (
      <div className="flex items-center justify-end gap-2">
        {v.status === 'EMITIDO' && (
          <VortexButton
            variant="primary"
            size="sm"
            icon={CheckCircle2}
            onClick={() => onAuthorize(v)}
          >
            Autorizar
          </VortexButton>
        )}
        {v.status !== 'CANCELADO' && v.status !== 'SURTIDO' && (
          <VortexButton
            variant="danger"
            size="sm"
            icon={XCircle}
            onClick={() => onCancel(v.id)}
          >
            Cancelar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getLoadingColumns = (
  onConciliate: (l: FuelLoadingEventDto) => void
): VortexDataTableColumn<FuelLoadingEventDto>[] => [
  {
    key: 'folio',
    header: 'Folio Carga',
    render: (l: FuelLoadingEventDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">{l.loadingFolio}</span>
    ),
  },
  {
    key: 'unit',
    header: 'Unidad / Operador',
    render: (l: FuelLoadingEventDto) => (
      <div>
        <span className="font-semibold">{l.vehicleCode}</span>
        <span className="block text-xs text-[var(--vtx-textSecondary)]">{l.driverFullName}</span>
      </div>
    ),
  },
  {
    key: 'station',
    header: 'Estación & Fecha',
    render: (l: FuelLoadingEventDto) => (
      <div>
        <span className="font-medium">{l.gasStationName}</span>
        <span className="block text-xs text-[var(--vtx-textSecondary)]">
          {new Date(l.fuelDateUtc).toLocaleDateString()}
        </span>
      </div>
    ),
  },
  {
    key: 'ticket',
    header: 'Ticket / Tarjeta',
    render: (l: FuelLoadingEventDto) => (
      <div className="font-mono text-xs">
        <span>{l.ticketNumber || 'SIN TICKET'}</span>
        <span className="block text-[var(--vtx-textSecondary)]">{l.fuelCardNumber || 'VALE FÍSICO'}</span>
      </div>
    ),
  },
  {
    key: 'liters',
    header: 'Litros',
    align: 'right',
    render: (l: FuelLoadingEventDto) => <span className="font-medium">{l.litersLoaded.toLocaleString()} L</span>,
  },
  {
    key: 'total',
    header: 'Total ($)',
    align: 'right',
    render: (l: FuelLoadingEventDto) => (
      <span className="font-semibold">${l.totalCost.toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    key: 'odometer',
    header: 'Odómetro',
    align: 'right',
    render: (l: FuelLoadingEventDto) => <span>{l.odometerAtLoading.toLocaleString()} km</span>,
  },
  {
    key: 'efficiency',
    header: 'Rendimiento',
    align: 'right',
    render: (l: FuelLoadingEventDto) => (
      <span className="font-mono font-medium">{l.efficiencyKmL ? `${l.efficiencyKmL.toFixed(2)} km/L` : '---'}</span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (l: FuelLoadingEventDto) => (
      <VortexStatusBadge
        status={l.status === 'CONCILIADA' ? 'SUCCESS' : 'WARNING'}
        labelOverride={l.status}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (l: FuelLoadingEventDto) =>
      l.status === 'PENDIENTE_CONCILIAR' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          icon={CheckCircle2}
          onClick={() => onConciliate(l)}
        >
          Conciliar SAT
        </VortexButton>
      ) : null,
  },
];

export const getAgreementColumns = (): VortexDataTableColumn<FuelPriceAgreementDto>[] => [
  {
    key: 'code',
    header: 'Código Convenio',
    render: (a: FuelPriceAgreementDto) => <span className="font-mono font-medium">{a.agreementCode}</span>,
  },
  {
    key: 'station',
    header: 'Estación ID',
    render: (a: FuelPriceAgreementDto) => <span>Estación #{a.gasStationId}</span>,
  },
  {
    key: 'fuelType',
    header: 'Combustible',
    render: (a: FuelPriceAgreementDto) => <span className="font-semibold">{a.fuelType}</span>,
  },
  {
    key: 'price',
    header: 'Precio Pactado / L',
    align: 'right',
    render: (a: FuelPriceAgreementDto) => <span className="font-medium">${a.contractedPricePerLiter.toFixed(2)}</span>,
  },
  {
    key: 'discount',
    header: 'Descuento Mayoreo',
    align: 'right',
    render: (a: FuelPriceAgreementDto) => <span className="text-[var(--vtx-semanticOkText)]">-${a.wholesaleDiscountPerLiter.toFixed(2)}</span>,
  },
  {
    key: 'net',
    header: 'Precio Neto Final',
    align: 'right',
    render: (a: FuelPriceAgreementDto) => (
      <span className="font-bold text-[var(--vtx-accentPrimary)]">${a.netPricePerLiter.toFixed(2)}</span>
    ),
  },
  {
    key: 'validity',
    header: 'Vigencia',
    align: 'center',
    render: (a: FuelPriceAgreementDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(a.effectiveStartDateUtc).toLocaleDateString()} al {new Date(a.effectiveEndDateUtc).toLocaleDateString()}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (a: FuelPriceAgreementDto) => (
      <VortexStatusBadge status={a.isActive ? 'SUCCESS' : 'ERROR'} labelOverride={a.isActive ? 'VIGENTE' : 'VENCIDO'} />
    ),
  },
];

export const getConciliationColumns = (
  onPassToCxp: (id: number) => void
): VortexDataTableColumn<FuelInvoiceConciliationMatchDto>[] => [
  {
    key: 'invoice',
    header: 'Factura Folio',
    render: (c: FuelInvoiceConciliationMatchDto) => <span className="font-mono font-medium">{c.supplierInvoiceFolio}</span>,
  },
  {
    key: 'uuid',
    header: 'UUID SAT',
    render: (c: FuelInvoiceConciliationMatchDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
        {c.fiscalUuid.slice(0, 16)}...
      </span>
    ),
  },
  {
    key: 'rfc',
    header: 'Proveedor RFC',
    render: (c: FuelInvoiceConciliationMatchDto) => <span className="font-mono">{c.supplierRfc}</span>,
  },
  {
    key: 'litersInvoiced',
    header: 'Litros Fact.',
    align: 'right',
    render: (c: FuelInvoiceConciliationMatchDto) => <span className="font-medium">{c.invoicedLiters.toLocaleString()} L</span>,
  },
  {
    key: 'litersDispatched',
    header: 'Litros Bomba',
    align: 'right',
    render: (c: FuelInvoiceConciliationMatchDto) => <span>{c.dispatchedLiters.toLocaleString()} L</span>,
  },
  {
    key: 'amount',
    header: 'Importe Fact.',
    align: 'right',
    render: (c: FuelInvoiceConciliationMatchDto) => (
      <span className="font-semibold">${c.invoicedAmount.toLocaleString(undefined, { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    key: 'variance',
    header: 'Variación ($)',
    align: 'right',
    render: (c: FuelInvoiceConciliationMatchDto) =>
      c.varianceAmount === 0 ? (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">$0.00</span>
      ) : (
        <span className="text-[var(--vtx-semanticWarnText)]">${c.varianceAmount.toFixed(2)}</span>
      ),
  },
  {
    key: 'matchStatus',
    header: 'Resultado',
    align: 'center',
    render: (c: FuelInvoiceConciliationMatchDto) => (
      <VortexStatusBadge
        status={c.matchStatus === 'CONCILIADO_EXACTO' ? 'SUCCESS' : 'WARNING'}
        labelOverride={c.matchStatus}
      />
    ),
  },
  {
    key: 'cxp',
    header: 'Pase CXP',
    align: 'center',
    render: (c: FuelInvoiceConciliationMatchDto) =>
      c.passedToAccountsPayable ? (
        <span className="inline-flex items-center gap-1 font-mono text-xs text-[var(--vtx-semanticOkText)] font-medium">
          <CheckCircle2 className="w-3.5 h-3.5" />
          {c.cxpFolio}
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textSecondary)]">Pendiente</span>
      ),
  },
  {
    key: 'actions',
    header: 'Acción',
    align: 'right',
    render: (c: FuelInvoiceConciliationMatchDto) =>
      !c.passedToAccountsPayable ? (
        <VortexButton
          variant="primary"
          size="sm"
          icon={Send}
          onClick={() => onPassToCxp(c.id)}
        >
          Remitir CXP
        </VortexButton>
      ) : null,
  },
];
