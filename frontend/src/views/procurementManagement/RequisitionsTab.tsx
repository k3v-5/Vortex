import React from 'react';
import { Plus } from 'lucide-react';
import type { PurchaseRequisitionDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';

interface RequisitionsTabProps {
  requisitions: PurchaseRequisitionDto[];
  columns: VortexDataTableColumn<PurchaseRequisitionDto>[] ;
  onOpenNewRequisitionModal: () => void;
}

export const RequisitionsTab: React.FC<RequisitionsTabProps> = ({
  requisitions,
  columns,
  onOpenNewRequisitionModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
          Requisiciones de Materiales y Refacciones
        </h2>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenNewRequisitionModal}
        >
          <Plus className="w-4 h-4 mr-2" />
          
          {t('Nueva Requisición')}
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={requisitions}
        emptyText="No hay requisiciones registradas."
        rowKey="id"
      />
    </div>
  );
};
