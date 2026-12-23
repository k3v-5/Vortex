import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import { Check, Send, XCircle } from 'lucide-react';
import type { DieselFuelVoucherDto, ElectronicFuelCardDto } from '../../types/modular-engine';
import type { FuelCardAndDieselVoucherState } from './useFuelCardAndDieselVoucherState';
import type { FuelCardAndDieselVoucherOperations } from './useFuelCardAndDieselVoucherOperations';

export const getVoucherColumns = (
  state: FuelCardAndDieselVoucherState,
  ops: FuelCardAndDieselVoucherOperations
): VortexDataTableColumn<DieselFuelVoucherDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (v: DieselFuelVoucherDto) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{v.folio}</span>
        <div className="text-xs text-[var(--vtx-textMuted)] font-normal">{new Date(v.voucherDateUtc).toLocaleDateString('es-MX')}</div>
      </div>
    ),
  },
  {
    key: 'voucherType',
    header: 'Tipo Vale',
    render: (v: DieselFuelVoucherDto) => (
      <span className="px-2 py-0.5 text-xs font-medium rounded-md bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSubtle)]">
        {v.voucherType}
      </span>
    ),
  },
  {
    key: 'operator',
    header: 'Operador / Unidad',
    render: (v: DieselFuelVoucherDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{v.operatorName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">Unidad: {v.tractorUnitCode} {v.reeferUnitCode ? `| Reefer: ${v.reeferUnitCode}` : ''}</div>
      </div>
    ),
  },
  {
    key: 'liters',
    header: 'Litros Aut. / Desp.',
    align: 'right',
    render: (v: DieselFuelVoucherDto) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{v.authorizedLiters.toLocaleString('es-MX')} L</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">Desp: {v.dispatchedLiters > 0 ? `${v.dispatchedLiters.toLocaleString('es-MX')} L` : 'Pendiente'}</div>
      </div>
    ),
  },
  {
    key: 'yield',
    header: 'Rendimiento',
    align: 'right',
    render: (v: DieselFuelVoucherDto) => (
      <span className={`px-2 py-0.5 text-xs font-semibold rounded-md ${
        v.estimatedYieldKmPerLiter >= 2.1 && v.estimatedYieldKmPerLiter <= 3.1
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
      }`}>
        {v.estimatedYieldKmPerLiter > 0 ? `${v.estimatedYieldKmPerLiter.toFixed(2)} km/L` : 'S/D'}
      </span>
    ),
  },
  {
    key: 'total',
    header: 'Total ($ MXN)',
    align: 'right',
    render: (v: DieselFuelVoucherDto) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        ${v.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (v: DieselFuelVoucherDto) => <VortexStatusBadge status={v.status} />,
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (v: DieselFuelVoucherDto) => (
      <div className="flex items-center justify-center gap-1.5">
        {v.status === 'SOLICITADO' && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => ops.handleAuthorizeVoucher(v.id)}
            title="Autorizar Vale"
          >
            <Check className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
          </VortexButton>
        )}
        {(v.status === 'AUTORIZADO' || v.status === 'SOLICITADO') && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => {
              state.setSelectedVoucherForDispatch(v);
              state.setDispatchData({
                dispatchedLiters: v.authorizedLiters,
                pricePerLiter: v.pricePerLiter,
                stationOrVendorName: v.stationOrVendorName || '',
                stationLocation: v.stationLocation || '',
              });
              state.setShowDispatchVoucherModal(true);
            }}
            title="Despachar Combustible"
          >
            <Send className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          </VortexButton>
        )}
        {v.status !== 'CONCILIADO' && v.status !== 'CANCELADO' && (
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => ops.handleVoidVoucher(v.id)}
            title="Cancelar Vale"
          >
            <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getCardColumns = (): VortexDataTableColumn<ElectronicFuelCardDto>[] => [
  {
    key: 'cardNumber',
    header: 'No. Tarjeta',
    render: (c: ElectronicFuelCardDto) => (
      <div>
        <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">{c.cardNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.cardAlias || 'Sin alias'}</div>
      </div>
    ),
  },
  {
    key: 'cardProvider',
    header: 'Proveedor',
    render: (c: ElectronicFuelCardDto) => (
      <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
        {c.cardProvider}
      </span>
    ),
  },
  {
    key: 'assigned',
    header: 'Operador / Unidad',
    render: (c: ElectronicFuelCardDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.assignedOperatorName || 'Sin Asignar'}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">Unidad: {c.assignedUnitCode || 'N/A'}</div>
      </div>
    ),
  },
  {
    key: 'limits',
    header: 'Límite Crédito / Diario',
    align: 'right',
    render: (c: ElectronicFuelCardDto) => (
      <div className="text-xs">
        <div className="font-semibold text-[var(--vtx-semanticOkText)]">${c.creditLimit.toLocaleString('es-MX')}</div>
        <div className="text-[var(--vtx-textMuted)]">Diario: ${c.dailyLimit.toLocaleString('es-MX')}</div>
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (c: ElectronicFuelCardDto) => <VortexStatusBadge status={c.cardStatus} />,
  },
];
