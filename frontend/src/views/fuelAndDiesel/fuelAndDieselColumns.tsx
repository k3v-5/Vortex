import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import { Truck } from 'lucide-react';
import type {
  FuelVoucherDto,
  FuelChargeDto,
  FuelVoucherStatusEnum,
  FuelChargeStatusEnum,
  FuelReconciliationStatusEnum,
  FuelProviderTypeEnum,
} from '../../types/modular-engine';
import type { FuelAndDieselState } from './useFuelAndDieselState';

export const getVoucherStatusBadge = (status: FuelVoucherStatusEnum) => {
  switch (status) {
    case 1:
      return <VortexStatusBadge status="neutral">Borrador</VortexStatusBadge>;
    case 2:
      return <VortexStatusBadge status="warn">Emitido (Por Autorizar)</VortexStatusBadge>;
    case 3:
      return <VortexStatusBadge status="cryo">Autorizado</VortexStatusBadge>;
    case 4:
      return <VortexStatusBadge status="ok">Surtido en Estación</VortexStatusBadge>;
    case 5:
      return <VortexStatusBadge status="ok">Conciliado</VortexStatusBadge>;
    case 6:
      return <VortexStatusBadge status="crit">Cancelado</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">Desconocido</VortexStatusBadge>;
  }
};

export const getChargeStatusBadge = (status: FuelChargeStatusEnum) => {
  switch (status) {
    case 1:
      return <VortexStatusBadge status="warn">Pendiente Conciliación</VortexStatusBadge>;
    case 2:
      return <VortexStatusBadge status="cryo">Conciliado Parcial</VortexStatusBadge>;
    case 3:
      return <VortexStatusBadge status="ok">Conciliado Total</VortexStatusBadge>;
    case 4:
      return <VortexStatusBadge status="ok">Dispersado a Liquidación</VortexStatusBadge>;
    case 5:
      return <VortexStatusBadge status="crit">Observado / Rechazado</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">Desconocido</VortexStatusBadge>;
  }
};

export const getReconciliationStatusBadge = (status: FuelReconciliationStatusEnum) => {
  switch (status) {
    case 1:
      return <VortexStatusBadge status="ok">Exacto (0 Dif)</VortexStatusBadge>;
    case 2:
      return <VortexStatusBadge status="warn">Diferencia Tolerada</VortexStatusBadge>;
    case 3:
      return <VortexStatusBadge status="crit">Excedente No Autorizado</VortexStatusBadge>;
    case 4:
      return <VortexStatusBadge status="neutral">Pendiente de Vale</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">Desconocido</VortexStatusBadge>;
  }
};

export const getProviderName = (type: FuelProviderTypeEnum) => {
  switch (type) {
    case 1: return 'Edenred Diésel';
    case 2: return 'Efectivale Combustible';
    case 3: return 'Pemex Flotilla';
    case 4: return 'Gasolinera Convenio Local';
    case 5: return 'Autoconsumo Patio / Estación Base';
    default: return 'Otro Proveedor';
  }
};

export const getVouchersColumns = (
  state: FuelAndDieselState
): VortexDataTableColumn<FuelVoucherDto>[] => [
  {
    header: 'Folio',
    accessor: (v) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{v.folio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(v.createdAtUtc).toLocaleDateString()}</div>
        {v.digitalSecurityHashSha256 && (
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono" title={v.digitalSecurityHashSha256}>
            HASH: {v.digitalSecurityHashSha256.substring(0, 10)}...
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    accessor: (v) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
          <Truck className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
          <span>{v.unitCode}</span>
        </div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{v.driverFullName}</div>
        {v.tripFolio && <div className="text-xs text-[var(--vtx-semanticCryoText)] font-mono">{v.tripFolio}</div>}
      </div>
    ),
  },
  {
    header: 'Estación / Tipo',
    accessor: (v) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{v.stationName}</div>
        <div className="text-xs text-[var(--vtx-semanticWarnText)]">{v.fuelType}</div>
        {v.isFullTankAllowed && (
          <VortexStatusBadge status="ok">Tanque Lleno</VortexStatusBadge>
        )}
      </div>
    ),
  },
  {
    header: 'Litros Aut.',
    accessor: (v) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">{v.authorizedLiters.toLocaleString()} L</span>
    ),
  },
  {
    header: 'P. Unitario',
    accessor: (v) => <span>${v.unitPrice.toFixed(2)}</span>,
  },
  {
    header: 'Monto Estimado',
    accessor: (v) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">${v.estimatedTotalAmount.toFixed(2)}</span>
    ),
  },
  {
    header: 'Odómetro',
    accessor: (v) => (
      <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">{v.odometer.toLocaleString()} km</span>
    ),
  },
  {
    header: 'Estatus',
    accessor: (v) => getVoucherStatusBadge(v.status),
  },
  {
    header: 'Acciones',
    accessor: (v) => (
      <div className="flex items-center justify-center gap-1.5">
        {v.status === 2 && (
          <VortexButton
            variant="cryo"
            size="xs"
            onClick={() => {
              state.setSelectedVoucher(v);
              state.setAuthVoucherForm((prev) => ({ ...prev, voucherId: v.id }));
              state.setShowAuthorizeVoucherModal(true);
            }}
          >
            Autorizar
          </VortexButton>
        )}
        {(v.status === 1 || v.status === 2 || v.status === 3) && (
          <VortexButton
            variant="danger"
            size="xs"
            onClick={() => {
              state.setSelectedVoucher(v);
              state.setCancelVoucherForm((prev) => ({ ...prev, voucherId: v.id }));
              state.setShowCancelVoucherModal(true);
            }}
          >
            Cancelar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getChargesColumns = (): VortexDataTableColumn<FuelChargeDto>[] => [
  {
    header: 'Folio / Ticket',
    accessor: (c) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{c.folio}</div>
        <div className="text-xs text-[var(--vtx-semanticWarnText)] font-mono">Ticket: {c.ticketNumber}</div>
        {c.sourceLayoutBatchFolio && (
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">Lote: {c.sourceLayoutBatchFolio}</div>
        )}
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    accessor: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)] flex items-center gap-1.5">
          <Truck className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
          <span>{c.unitCode}</span>
        </div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{c.driverFullName}</div>
      </div>
    ),
  },
  {
    header: 'Estación',
    accessor: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.stationName}</div>
        {c.cardNumber && <div className="text-xs text-[var(--vtx-textMuted)]">Tarjeta: {c.cardNumber}</div>}
      </div>
    ),
  },
  {
    header: 'Litros',
    accessor: (c) => (
      <span className="font-bold text-[var(--vtx-textPrimary)]">{c.litersCharged.toLocaleString()} L</span>
    ),
  },
  {
    header: 'P. Unitario',
    accessor: (c) => <span>${c.unitPrice.toFixed(2)}</span>,
  },
  {
    header: 'Subtotal',
    accessor: (c) => <span>${c.subtotalAmount.toFixed(2)}</span>,
  },
  {
    header: 'Total Facturado',
    accessor: (c) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">${c.totalAmount.toFixed(2)}</span>
    ),
  },
  {
    header: 'Odómetro',
    accessor: (c) => (
      <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">{c.odometer.toLocaleString()} km</span>
    ),
  },
  {
    header: 'Estatus',
    accessor: (c) => getChargeStatusBadge(c.status),
  },
  {
    header: 'Vale Vinculado',
    accessor: (c) =>
      c.fuelVoucherFolio ? (
        <span className="text-[var(--vtx-semanticCryoText)] font-semibold font-mono text-xs">{c.fuelVoucherFolio}</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] italic text-xs">Sin Vale</span>
      ),
  },
];

export * from './fuelAndDieselSecondaryColumns';
