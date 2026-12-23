import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexDataTable,
  VortexButton,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  SpecializedPartnerSettlementDto,
  SpecializedPartnerTripItemDto,
  SpecializedPartnerExpenseItemDto,
} from '../../types/modular-engine';

export interface PartnerSettlementDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedSettlement: SpecializedPartnerSettlementDto | null;
  tripDetailColumns: VortexDataTableColumn<SpecializedPartnerTripItemDto>[];
  expenseDetailColumns: VortexDataTableColumn<SpecializedPartnerExpenseItemDto>[];
  onOpenExpenseModal: () => void;
}

export const PartnerSettlementDetailModal = ({
  isOpen,
  onClose,
  selectedSettlement,
  tripDetailColumns,
  expenseDetailColumns,
  onOpenExpenseModal,
}: PartnerSettlementDetailModalProps) => {
  const { t: vt } = useVortexI18n();
  if (!isOpen || !selectedSettlement) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Detalle de Liquidación: ${selectedSettlement.folio}`}
      subtitle={`${selectedSettlement.partnerName} (${selectedSettlement.partnerRfc})`}
      maxWidthClass="max-w-4xl"
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl">
          <div>
            <p className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Total Flete</p>
            <p className="text-base font-bold text-[var(--vtx-textPrimary)]">
              ${selectedSettlement.totalFreightRevenue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </p>
          </div>
          <div>
            <p className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">
              Comisión ({selectedSettlement.managementFeePercentage}%)
            </p>
            <p className="text-base font-bold text-[var(--vtx-textSecondary)]">
              ${selectedSettlement.managementFeeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </p>
          </div>
          <div>
            <p className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Diésel y Casetas</p>
            <p className="text-base font-bold text-[var(--vtx-semanticCritText)]">
              -${(selectedSettlement.fuelDeductionsAmount + selectedSettlement.tollDeductionsAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </p>
          </div>
          <div>
            <p className="text-xs text-[var(--vtx-textMuted)] uppercase font-semibold">Neto Liquidable</p>
            <p className="text-lg font-extrabold text-[var(--vtx-accentPrimary)]">
              ${selectedSettlement.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </p>
          </div>
        </div>

        <div className="space-y-2">
          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center justify-between">
            <span>Bitácoras de Viaje y Cartas Porte ({selectedSettlement.tripDetails?.length || 0})</span>
          </h4>
          <VortexDataTable<SpecializedPartnerTripItemDto>
            data={selectedSettlement.tripDetails || []}
            columns={tripDetailColumns}
            keyExtractor={t => String(t.id)}
            emptyMessage="Sin bitácoras registradas."
          />
        </div>

        <div className="space-y-2">
          <div className="flex items-center justify-between">
            <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
              Conceptos de Gasto y Deducciones Complementarias
            </h4>
            {!selectedSettlement.isAuthorized && (
              <VortexButton
                variant="primary"
                size="xs"
                onClick={onOpenExpenseModal}
                icon={Plus}
              >
                
                {vt('Agregar Deducción')}
              </VortexButton>
            )}
          </div>
          <VortexDataTable<SpecializedPartnerExpenseItemDto>
            data={selectedSettlement.deductibleExpenses || []}
            columns={expenseDetailColumns}
            keyExtractor={d => String(d.id)}
            emptyMessage="Sin gastos deducibles complementarios registrados."
          />
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-1">
          <p className="text-[11px] font-semibold text-[var(--vtx-textMuted)]">Firma Digital e Integridad Verificada:</p>
          <p className="font-mono text-[10px] text-[var(--vtx-textSecondary)] break-all">{selectedSettlement.auditDigestSha256}</p>
          <p className="text-[10px] text-[var(--vtx-textMuted)]">Token de Acuse: {selectedSettlement.voucherToken}</p>
        </div>
      </div>
    </VortexModal>
  );
};
