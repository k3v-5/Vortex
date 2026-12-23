import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { HighwayTollBoothDto } from '../../types/modular-engine';

interface TollBoothsAndTagsBoothsTabProps {
  booths: HighwayTollBoothDto[];
  columns: VortexDataTableColumn<HighwayTollBoothDto>[];
  onOpenCreateBoothModal: () => void;
}

export const TollBoothsAndTagsBoothsTab: React.FC<TollBoothsAndTagsBoothsTabProps> = ({
  booths,
  columns,
  onOpenCreateBoothModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Catálogo Oficial de Plazas de Cobro y Tarifas por Eje</h2>
        <VortexButton
          onClick={onOpenCreateBoothModal}
          variant="primary"
          icon={Plus}
        >
          Nueva Caseta
        </VortexButton>
      </div>

      <VortexDataTable<HighwayTollBoothDto>
        columns={columns}
        data={booths}
        emptyText="No hay casetas registradas."
      />
    </div>
  );
};
