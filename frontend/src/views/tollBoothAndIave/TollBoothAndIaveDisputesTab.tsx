import React from 'react';
import { TollClearanceDisputeDto } from '../../types/modular-engine';
import {
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';

interface TollBoothAndIaveDisputesTabProps {
  disputes: TollClearanceDisputeDto[];
  columns: VortexDataTableColumn<TollClearanceDisputeDto>[];
}

export const TollBoothAndIaveDisputesTab: React.FC<TollBoothAndIaveDisputesTabProps> = ({
  disputes,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <VortexDataTable<TollClearanceDisputeDto>
        columns={columns}
        data={disputes}
        emptyText="No hay controversias ni aclaraciones activas."
      />
    </div>
  );
};
