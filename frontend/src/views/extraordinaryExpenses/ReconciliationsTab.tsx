import React from 'react';
import { Link2 } from 'lucide-react';
import type { ManeuverInvoiceReconciliationDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface ReconciliationsTabProps {
  reconciliations: ManeuverInvoiceReconciliationDto[];
  columns: VortexDataTableColumn<ManeuverInvoiceReconciliationDto>[];
  onOpenNewReconciliationModal: () => void;
}

export const ReconciliationsTab: React.FC<ReconciliationsTabProps> = ({
  reconciliations,
  columns,
  onOpenNewReconciliationModal,
}) => {
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-[var(--vtx-bgSubtle)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Mesa de Conciliación de Facturas vs Vales de Maniobra</h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
            Cruce de comprobantes fiscales de proveedores contra vales emitidos, cálculo de varianza y validación de tolerancia.
          </p>
        </div>

        <VortexButton
          variant="primary"
          icon={Link2}
          onClick={onOpenNewReconciliationModal}
        >
          Nueva Conciliación CXP
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={reconciliations}
        emptyMessage="No hay conciliaciones de maniobra registradas."
      />
    </div>
  );
};
