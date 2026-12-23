import { Check, X } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  TripAdvanceRequestDto,
  TripExpenseVoucherExpenseDto,
  TripAdvancePresetRateDto,
} from '../../types/modular-engine';

export interface TripAdvanceColumnsHandlers {
  onAuthorize: (req: TripAdvanceRequestDto) => void;
  onDisburse: (req: TripAdvanceRequestDto) => void;
  onAddExpense: (req: TripAdvanceRequestDto) => void;
  onLiquidate: (req: TripAdvanceRequestDto) => void;
  onReviewVoucher: (voucher: TripExpenseVoucherExpenseDto) => void;
}

export function getRequestsColumns(
  handlers: TripAdvanceColumnsHandlers
): VortexDataTableColumn<TripAdvanceRequestDto>[] {
  return [
    {
      header: 'Folio',
      render: (req) => <span className="font-semibold text-[var(--vtx-semanticOkText)]">{req.advanceFolio}</span>,
    },
    {
      header: 'Orden / Unidad',
      render: (req) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{req.assignmentOrderFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{req.unitEconomicNumber}</div>
        </div>
      ),
    },
    {
      header: 'Operador',
      render: (req) => <span className="font-medium">{req.operatorName}</span>,
    },
    {
      header: 'Ruta',
      render: (req) => <span className="text-xs text-[var(--vtx-textSecondary)]">{req.routeName}</span>,
    },
    {
      header: 'Solicitado',
      align: 'right',
      render: (req) => (
        <span className="font-medium">
          ${req.totalRequestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {req.currency}
        </span>
      ),
    },
    {
      header: 'Autorizado',
      align: 'right',
      render: (req) => (
        <span className="text-[var(--vtx-textPrimary)] font-semibold">
          ${req.totalAuthorizedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Dispersado',
      align: 'right',
      render: (req) => (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">
          ${req.totalDisbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Comprobado',
      align: 'right',
      render: (req) => (
        <span className="text-[var(--vtx-semanticCryoText)] font-semibold">
          ${req.totalVouchedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Diferencia',
      align: 'right',
      render: (req) => (
        <span className="font-bold text-[var(--vtx-semanticWarnText)]">
          ${req.balanceDifferenceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (req) => (
        <VortexStatusBadge
          status={
            req.status === 'COMPROBADO_CUADRADO' ? 'active' :
            req.status === 'DISPERSADO_PAGADO' ? 'info' :
            req.status === 'EN_COMPROBACION' ? 'purple' :
            req.status === 'AUTORIZADO' ? 'info' :
            req.status === 'AUTORIZACION_PARCIAL' ? 'indigo' :
            'warning'
          }
        >
          {req.status}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (req) => (
        <div className="flex items-center justify-center gap-1">
          {(req.status === 'SOLICITADO' || req.status === 'AUTORIZACION_PARCIAL') && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handlers.onAuthorize(req)}
            >
              Autorizar
            </VortexButton>
          )}

          {req.status === 'AUTORIZADO' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => handlers.onDisburse(req)}
            >
              Dispersar
            </VortexButton>
          )}

          {(req.status === 'DISPERSADO_PAGADO' || req.status === 'EN_COMPROBACION') && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handlers.onAddExpense(req)}
            >
              + Gasto
            </VortexButton>
          )}

          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => handlers.onLiquidate(req)}
          >
            Liquidar
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getDisbursementsColumns(): VortexDataTableColumn<TripAdvanceRequestDto>[] {
  return [
    {
      header: 'Folio Anticipo',
      render: (r) => <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">{r.advanceFolio}</span>,
    },
    {
      header: 'Operador',
      render: (r) => <span>{r.operatorName}</span>,
    },
    {
      header: 'Unidad',
      render: (r) => <span>{r.unitEconomicNumber}</span>,
    },
    {
      header: 'Monto Dispersado',
      align: 'right',
      render: (r) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${r.totalDisbursedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {r.currency}
        </span>
      ),
    },
    {
      header: 'Autorizado Por',
      render: (r) => <span>{r.secondAuthorizedBy || r.firstAuthorizedBy || '---'}</span>,
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (r) => (
        <VortexStatusBadge
          status={
            r.status === 'COMPROBADO_CUADRADO' ? 'active' :
            r.status === 'DISPERSADO_PAGADO' ? 'info' :
            r.status === 'EN_COMPROBACION' ? 'purple' :
            'warning'
          }
        >
          {r.status}
        </VortexStatusBadge>
      ),
    },
  ];
}

export function getVouchersColumns(
  onReviewVoucher: (voucher: TripExpenseVoucherExpenseDto) => void
): VortexDataTableColumn<TripExpenseVoucherExpenseDto>[] {
  return [
    {
      header: 'Categoría',
      render: (v) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{v.expenseCategory}</span>,
    },
    {
      header: 'Tipo',
      align: 'center',
      render: (v) => (
        <VortexStatusBadge status={v.isFiscalCfdi ? 'active' : 'warning'}>
          {v.isFiscalCfdi ? 'CFDI 4.0' : 'Nota Simple'}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'UUID SAT / Folio',
      render: (v) => (
        <div>
          {v.cfdiUuid ? (
            <div className="font-mono text-xs text-[var(--vtx-semanticCryoText)] font-semibold">{v.cfdiUuid}</div>
          ) : (
            <div className="text-xs text-[var(--vtx-textMuted)]">Sin UUID fiscal</div>
          )}
          <div className="text-xs text-[var(--vtx-textMuted)]">Folio: {v.invoiceFolio || 'N/A'}</div>
        </div>
      ),
    },
    {
      header: 'Proveedor / Emisor',
      render: (v) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{v.vendorBusinessName || 'Varios / Ruta'}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{v.vendorRfc || 'Sin RFC'}</div>
        </div>
      ),
    },
    {
      header: 'Subtotal',
      align: 'right',
      render: (v) => <span className="font-medium">${v.subtotalAmount.toFixed(2)}</span>,
    },
    {
      header: 'IVA',
      align: 'right',
      render: (v) => <span className="font-medium">${v.vatAmount.toFixed(2)}</span>,
    },
    {
      header: 'Total',
      align: 'right',
      render: (v) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">${v.totalAmount.toFixed(2)} {v.currency}</span>
      ),
    },
    {
      header: 'Deducible LISR',
      align: 'center',
      render: (v) => (
        v.isDeductible ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold text-xs flex items-center justify-center">
            <Check className="w-4 h-4 mr-1" /> Deducible
          </span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-semibold text-xs flex items-center justify-center">
            <X className="w-4 h-4 mr-1" /> No Deducible
          </span>
        )
      ),
    },
    {
      header: 'Auditoría',
      align: 'center',
      render: (v) => (
        <VortexStatusBadge
          status={
            v.reviewStatus === 'APROBADO_AUDITORIA' ? 'active' :
            v.reviewStatus === 'OBJETADO_RECHAZADO' ? 'inactive' :
            'warning'
          }
        >
          {v.reviewStatus}
        </VortexStatusBadge>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (v) => (
        v.reviewStatus === 'PENDIENTE_REVISION' ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onReviewVoucher(v)}
          >
            Dictaminar
          </VortexButton>
        ) : null
      ),
    },
  ];
}

export function getPresetsColumns(): VortexDataTableColumn<TripAdvancePresetRateDto>[] {
  return [
    {
      header: 'Código Tarifa',
      render: (p) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{p.presetCode}</span>,
    },
    {
      header: 'Origen - Destino',
      render: (p) => (
        <div className="font-medium text-[var(--vtx-textPrimary)]">
          {p.routeOrigin} ➔ {p.routeDestination}
        </div>
      ),
    },
    {
      header: 'Configuración Vehicular',
      render: (p) => (
        <div>
          <span className="text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] px-2 py-0.5 rounded font-mono">
            {p.vehicleConfiguration}
          </span>
          <span className="text-xs text-[var(--vtx-textMuted)] ml-2">
            {p.isLoadedTrip ? 'Cargado' : 'Vacío'}
          </span>
        </div>
      ),
    },
    {
      header: 'Casetas Efectivo',
      align: 'right',
      render: (p) => <span>${p.suggestedTollsCash.toFixed(2)}</span>,
    },
    {
      header: 'Combustible Emer.',
      align: 'right',
      render: (p) => <span>${p.suggestedEmergencyFuel.toFixed(2)}</span>,
    },
    {
      header: 'Alimentos / Hosp.',
      align: 'right',
      render: (p) => <span>${p.suggestedMealsAndLodging.toFixed(2)}</span>,
    },
    {
      header: 'Total Sugerido',
      align: 'right',
      render: (p) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">${p.totalSuggestedAmount.toFixed(2)} MXN</span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (p) => (
        <VortexStatusBadge status={p.status === 'ACTIVO' ? 'active' : 'inactive'}>
          {p.status}
        </VortexStatusBadge>
      ),
    },
  ];
}
