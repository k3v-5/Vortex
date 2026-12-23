import React from 'react';
import { VortexModal, VortexDataTable, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import {
  EmployeeSeveranceSettlementDto,
} from '../../types/modular-engine';
import { detailPerceptionColumns, getDetailDeductionColumns, formatCurrency } from './employeeSeveranceColumns';

interface EmployeeSeveranceDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedSettlement: EmployeeSeveranceSettlementDto | null;
  onRemoveDeduction: (settlementId: number, deductionId: number) => void;
}

export const EmployeeSeveranceDetailModal: React.FC<EmployeeSeveranceDetailModalProps> = ({
  isOpen,
  onClose,
  selectedSettlement,
  onRemoveDeduction,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedSettlement) return null;

  const detailDeductionColumns = getDetailDeductionColumns({
    onRemoveDeduction,
    selectedSettlement,
  });

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Expediente de Liquidación: ${selectedSettlement.settlementFolio}`}
      subtitle={`${selectedSettlement.employeeFullName} • ${selectedSettlement.jobPosition}`}
      maxWidthClass="max-w-3xl"
    >
      <div className="space-y-4">
        <div>
          <h4 className="text-xs font-bold uppercase text-[var(--vtx-textMuted)] mb-2">Percepciones e Indemnizaciones</h4>
          <VortexDataTable
            data={selectedSettlement.perceptions}
            columns={detailPerceptionColumns}
          />
        </div>

        <div>
          <h4 className="text-xs font-bold uppercase text-[var(--vtx-textMuted)] mb-2">{t('Deducciones Aplicadas')}</h4>
          {selectedSettlement.deductions.length === 0 ? (
            <p className="text-xs text-[var(--vtx-textMuted)] italic">No hay deducciones registradas para este finiquito.</p>
          ) : (
            <VortexDataTable
              data={selectedSettlement.deductions}
              columns={detailDeductionColumns}
            />
          )}
        </div>

        <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl flex justify-between items-center text-sm font-semibold">
          <div>
            <span className="text-[var(--vtx-textMuted)] block text-xs">Estatus de Liquidación</span>
            <VortexStatusBadge status={selectedSettlement.status} />
          </div>
          <div className="text-right">
            <span className="text-[var(--vtx-textMuted)] block text-xs">Neto a Dispersar SPEI</span>
            <span className="text-2xl font-bold text-[var(--vtx-semanticOkText)]">
              {formatCurrency(selectedSettlement.netSeveranceAmountToPay)}
            </span>
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
