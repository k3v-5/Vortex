import React from 'react';
import { CheckCircle } from 'lucide-react';
import type { ExtraordinaryExpenseDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface AuthorizationTabProps {
  selectedExpenseIds: number[];
  pendingExpenses: ExtraordinaryExpenseDto[];
  columns: VortexDataTableColumn<ExtraordinaryExpenseDto>[];
  onBatchAuthorize: () => void;
}

export const AuthorizationTab: React.FC<AuthorizationTabProps> = ({
  selectedExpenseIds,
  pendingExpenses,
  columns,
  onBatchAuthorize,
}) => {
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-[var(--vtx-bgSubtle)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Mesa de Autorización Operativa</h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
            Seleccione gastos en lote para aprobación inmediata con firma digital o gestione casos particulares con motivo de rechazo.
          </p>
        </div>

        <div className="flex items-center gap-2">
          <VortexButton
            variant="success"
            icon={CheckCircle}
            disabled={selectedExpenseIds.length === 0}
            onClick={onBatchAuthorize}
          >
            Autorizar Selección ({selectedExpenseIds.length})
          </VortexButton>
        </div>
      </div>

      <VortexDataTable
        columns={columns}
        data={pendingExpenses}
        emptyMessage="No hay gastos pendientes de autorización en este momento."
      />
    </div>
  );
};
