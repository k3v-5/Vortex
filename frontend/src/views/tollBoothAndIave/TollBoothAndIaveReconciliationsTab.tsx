import React from 'react';
import { TollConcessionCfdiReconciliationDto } from '../../types/modular-engine';
import {
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';

interface TollBoothAndIaveReconciliationsTabProps {
  reconciliations: TollConcessionCfdiReconciliationDto[];
  columns: VortexDataTableColumn<TollConcessionCfdiReconciliationDto>[];
}

export const TollBoothAndIaveReconciliationsTab: React.FC<TollBoothAndIaveReconciliationsTabProps> = ({
  reconciliations,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <VortexDataTable<TollConcessionCfdiReconciliationDto>
        columns={columns}
        data={reconciliations}
        emptyText="No hay conciliaciones de CFDI registradas."
      />
    </div>
  );
};
