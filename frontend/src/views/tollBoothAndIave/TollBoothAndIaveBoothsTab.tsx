import React from 'react';
import { TollBoothMasterDto } from '../../types/modular-engine';
import {
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';

interface TollBoothAndIaveBoothsTabProps {
  booths: TollBoothMasterDto[];
  columns: VortexDataTableColumn<TollBoothMasterDto>[];
  boothSearch: string;
  setBoothSearch: (val: string) => void;
  concessionaireFilter: string;
  setConcessionaireFilter: (val: string) => void;
}

export const TollBoothAndIaveBoothsTab: React.FC<TollBoothAndIaveBoothsTabProps> = ({
  booths,
  columns,
  boothSearch,
  setBoothSearch,
  concessionaireFilter,
  setConcessionaireFilter,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-4 justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <div className="relative flex-1">
          <VortexInput
            placeholder={t('Buscar por código, nombre o tramo carretero...')}
            value={boothSearch}
            onChange={(val) => setBoothSearch(val)}
          />
        </div>
        <VortexSelect
          value={concessionaireFilter}
          onChange={(val) => setConcessionaireFilter(val)}
          options={[
            { value: '', label: 'Todas las Concesionarias' },
            { value: 'CAPUFE', label: 'CAPUFE' },
            { value: 'PINFRA', label: 'PINFRA' },
            { value: 'RCO', label: 'RCO' },
            { value: 'IDEAL', label: 'IDEAL' },
            { value: 'AUTOVIA', label: 'AUTOVIA' },
          ]}
        />
      </div>

      <VortexDataTable<TollBoothMasterDto>
        columns={columns}
        data={booths}
        emptyText="No hay casetas registradas que coincidan con el criterio."
      />
    </div>
  );
};
