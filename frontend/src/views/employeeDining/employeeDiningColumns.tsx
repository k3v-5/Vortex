import { Check, AlertTriangle } from 'lucide-react';
import { VortexButton, VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import {
  MealConsumptionRecordResponseDto,
  CateringVendorSettlementResponseDto
} from './employeeDiningTypes';

export const formatCurrency = (val?: number): string => {
  return (val || 0).toLocaleString('es-MX', { style: 'currency', currency: 'MXN' });
};

export const formatDate = (dateStr?: string): string => {
  if (!dateStr) return '-';
  return new Date(dateStr).toLocaleDateString('es-MX', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
};

export const getConsumptionColumns = (): VortexDataTableColumn<MealConsumptionRecordResponseDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    render: (c) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)] font-mono">{c.consumptionFolio}</span>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{formatDate(c.consumptionDateUtc)}</div>
      </div>
    )
  },
  {
    id: 'facility',
    header: 'Comedor / Patio',
    render: (c) => <span className="font-medium text-[var(--vtx-textPrimary)]">{c.diningFacilityName}</span>
  },
  {
    id: 'employee',
    header: 'Colaborador / Puesto',
    render: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.employeeFullName}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">{c.employeeNumber} • {c.department}</div>
      </div>
    )
  },
  {
    id: 'service',
    header: 'Turno & Menú',
    render: (c) => (
      <div>
        <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
          {c.serviceType}
        </span>
        <div className="text-[11px] text-[var(--vtx-textSecondary)] mt-1 line-clamp-1 max-w-xs">{c.menuDescription}</div>
      </div>
    )
  },
  {
    id: 'cost',
    header: 'Costo Total',
    align: 'right',
    render: (c) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(c.totalMealCost)}</span>
  },
  {
    id: 'subsidy',
    header: 'Subsidio Patrón',
    align: 'right',
    render: (c) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{formatCurrency(c.subsidizedAmountByCompany)}</span>
  },
  {
    id: 'employeeShare',
    header: 'Cuota Empleado',
    align: 'right',
    render: (c) => <span className="font-semibold text-[var(--vtx-semanticCritText)]">{formatCurrency(c.chargedAmountToEmployee)}</span>
  },
  {
    id: 'sbc',
    header: 'Exento SBC (LSS 27)',
    align: 'center',
    render: (c) => c.isExemptFromSbcIntegration ? (
      <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
        <Check className="w-3 h-3" /> Exento (&gt;20% SMG)
      </span>
    ) : (
      <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)] border border-[var(--vtx-borderStrong)]">
        Integra a SBC
      </span>
    )
  },
  {
    id: 'audit',
    header: 'Auditoría',
    align: 'center',
    render: (c) => c.isFraudSuspect ? (
      <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]" title={c.fraudAlertReason || ''}>
        <AlertTriangle className="w-3 h-3 text-[var(--vtx-semanticCritText)]" /> Alerta Fraude
      </span>
    ) : (
      <span className="text-[var(--vtx-semanticOkText)] text-xs">Normal</span>
    )
  }
];

export const getSettlementColumns = (
  onApprove: (s: CateringVendorSettlementResponseDto) => void
): VortexDataTableColumn<CateringVendorSettlementResponseDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Periodo',
    render: (s) => (
      <div>
        <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">{s.settlementFolio}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">Periodo: {s.fiscalYear}-{String(s.fiscalMonth).padStart(2, '0')}</div>
      </div>
    )
  },
  {
    id: 'vendor',
    header: 'Proveedor Catering',
    render: (s) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.cateringVendorName}</span>
  },
  {
    id: 'recorded',
    header: 'Comidas Registradas',
    align: 'right',
    render: (s) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.totalMealsRecordedByFacility.toLocaleString()}</span>
  },
  {
    id: 'invoiced',
    header: 'Comidas Facturadas',
    align: 'right',
    render: (s) => <span className="font-medium text-[var(--vtx-semanticWarnText)]">{s.totalMealsInvoicedByVendor.toLocaleString()}</span>
  },
  {
    id: 'validatedAmount',
    header: 'Monto Validado',
    align: 'right',
    render: (s) => <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(s.facilityTotalAmount)}</span>
  },
  {
    id: 'invoicedAmount',
    header: 'Monto Facturado',
    align: 'right',
    render: (s) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">{formatCurrency(s.vendorInvoicedAmount)}</span>
  },
  {
    id: 'discrepancy',
    header: 'Diferencia ($)',
    align: 'right',
    render: (s) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{formatCurrency(s.discrepancyAmount)}</span>
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (s) => <VortexStatusBadge status={s.status} />
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (s) => s.status !== 'Aprobado' ? (
      <VortexButton
        variant="success"
        size="xs"
        icon={Check}
        onClick={() => onApprove(s)}
      >
        Aprobar Pago
      </VortexButton>
    ) : (
      <span className="text-[11px] text-[var(--vtx-semanticOkText)] font-mono">
        {s.bankDisbursementReference || 'Liquidado'}
      </span>
    )
  }
];

export const fraudColumns: VortexDataTableColumn<MealConsumptionRecordResponseDto>[] = [
  {
    id: 'folio',
    header: 'Folio / Fecha',
    render: (f) => (
      <div>
        <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">{f.consumptionFolio}</span>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{formatDate(f.consumptionDateUtc)}</div>
      </div>
    )
  },
  {
    id: 'facility',
    header: 'Comedor',
    render: (f) => <span className="font-medium text-[var(--vtx-textPrimary)]">{f.diningFacilityName}</span>
  },
  {
    id: 'employee',
    header: 'Colaborador',
    render: (f) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{f.employeeFullName}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)]">{f.employeeNumber} • {f.department}</div>
      </div>
    )
  },
  {
    id: 'service',
    header: 'Turno',
    render: (f) => (
      <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
        {f.serviceType}
      </span>
    )
  },
  {
    id: 'cost',
    header: 'Costo',
    align: 'right',
    render: (f) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(f.totalMealCost)}</span>
  },
  {
    id: 'reason',
    header: 'Causa de Alerta',
    render: (f) => <span className="text-[var(--vtx-semanticCritText)] font-medium">{f.fraudAlertReason}</span>
  }
];
