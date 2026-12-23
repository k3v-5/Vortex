import React from 'react';
import {
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import { ElectronicTollBoothDto } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';
import { getBoothColumns } from './tollAuditColumns';

interface TollAuditBoothsTabProps {
  state: TollAuditState;
  onOpenNewBooth: () => void;
  onEditBooth: (b: ElectronicTollBoothDto) => void;
}

export const TollAuditBoothsTab: React.FC<TollAuditBoothsTabProps> = ({
  state,
  onOpenNewBooth,
  onEditBooth,
}) => {
  const { booths } = state;

  const boothColumns = React.useMemo(
    () => getBoothColumns(onEditBooth),
    [onEditBooth]
  );

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Casetas de Peaje</h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Matriz oficial de tarifas por clase de vehículo (2 a 9 ejes) y coordenadas SCT.
          </p>
        </div>
        <VortexButton
          variant="primary"
          onClick={onOpenNewBooth}
        >
          + Nueva Caseta de Peaje
        </VortexButton>
      </div>

      <VortexDataTable<ElectronicTollBoothDto>
        columns={boothColumns}
        data={booths}
        emptyText="No hay casetas registradas."
      />
    </div>
  );
};
