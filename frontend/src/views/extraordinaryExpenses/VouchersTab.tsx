import React from 'react';
import { Plus } from 'lucide-react';
import type { ManeuverVoucherDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface VouchersTabProps {
  vouchers: ManeuverVoucherDto[];
  columns: VortexDataTableColumn<ManeuverVoucherDto>[];
  onOpenNewVoucherModal: () => void;
}

export const VouchersTab: React.FC<VouchersTabProps> = ({
  vouchers,
  columns,
  onOpenNewVoucherModal,
}) => {
  return (
    <div className="bg-[var(--vtx-bgElevated)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 bg-[var(--vtx-bgSubtle)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Vales de Maniobra Física en Bodega / Patio</h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
            Control de maniobras de carga, descarga y traspaleo vinculadas a unidad y proveedor.
          </p>
        </div>

        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewVoucherModal}
        >
          Emitir Vale de Maniobra
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={vouchers}
        emptyMessage="No hay vales de maniobra registrados."
      />
    </div>
  );
};
