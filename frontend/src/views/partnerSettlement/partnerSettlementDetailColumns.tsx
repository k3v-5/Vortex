import { useMemo } from 'react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  SpecializedPartnerSettlementDto,
  SpecializedPartnerTripItemDto,
  SpecializedPartnerExpenseItemDto,
} from '../../types/modular-engine';

export interface UseTripDetailColumnsParams {
  selectedSettlement: SpecializedPartnerSettlementDto | null;
  onExcludeTrip: (tripItemId: number) => void;
}

export const useTripDetailColumns = ({
  selectedSettlement,
  onExcludeTrip,
}: UseTripDetailColumnsParams) => {
  return useMemo<VortexDataTableColumn<SpecializedPartnerTripItemDto>[]>(() => [
    {
      id: 'waybill',
      header: 'Carta Porte',
      accessor: (t) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.waybillNumber}</span>
    },
    {
      id: 'route',
      header: 'Ruta',
      accessor: (t) => <span className="text-[var(--vtx-textSecondary)]">{t.routeName} ({t.totalDistanceKm} km)</span>
    },
    {
      id: 'freight',
      header: 'Flete',
      align: 'right',
      accessor: (t) => <span>${t.freightAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    },
    {
      id: 'fuel',
      header: 'Diésel',
      align: 'right',
      accessor: (t) => <span className="text-[var(--vtx-semanticCritText)]">-${t.fuelExpenseAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    },
    {
      id: 'toll',
      header: 'Casetas',
      align: 'right',
      accessor: (t) => <span className="text-[var(--vtx-semanticCritText)]">-${t.tollExpenseAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    },
    {
      id: 'wage',
      header: 'Sueldo Operador',
      align: 'right',
      accessor: (t) => <span>${t.operatorWageAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      accessor: (t) => (
        t.isExcludedFromSettlement ? (
          <VortexStatusBadge status="EXCLUIDO" />
        ) : (
          <VortexStatusBadge status="LIQUIDADO" />
        )
      )
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      accessor: (t) => (
        !t.isExcludedFromSettlement && !selectedSettlement?.isAuthorized ? (
          <VortexButton
            variant="danger"
            size="xs"
            onClick={() => onExcludeTrip(t.id)}
          >
            Excluir
          </VortexButton>
        ) : null
      )
    }
  ], [selectedSettlement, onExcludeTrip]);
};

export const useExpenseDetailColumns = () => {
  return useMemo<VortexDataTableColumn<SpecializedPartnerExpenseItemDto>[]>(() => [
    {
      id: 'concept',
      header: 'Concepto',
      accessor: (d) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{d.expenseConceptCode}</span>
    },
    {
      id: 'desc',
      header: 'Descripción',
      accessor: (d) => <span className="text-[var(--vtx-textSecondary)]">{d.conceptDescription}</span>
    },
    {
      id: 'receipt',
      header: 'Recibo / Factura',
      accessor: (d) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{d.receiptFolio || 'N/A'}</span>
    },
    {
      id: 'amount',
      header: 'Importe',
      align: 'right',
      accessor: (d) => <span className="font-bold text-[var(--vtx-semanticCritText)]">${d.expenseAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    },
    {
      id: 'type',
      header: 'Tipo',
      align: 'center',
      accessor: (d) => <span className="text-xs bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded text-[var(--vtx-textSecondary)] font-semibold">{d.deductionType}</span>
    }
  ], []);
};
