import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n } from '../../components/vortex';
import { VehicleVinMasterDto } from '../../types/modular-engine';

interface CarHaulerVinsTabProps {
  vinSearch: string;
  setVinSearch: (search: string) => void;
  vinStatusFilter: string;
  setVinStatusFilter: (status: string) => void;
  filteredVins: VehicleVinMasterDto[];
  vinsColumns: VortexDataTableColumn<VehicleVinMasterDto>[];
  onOpenVinModal: () => void;
}

export const CarHaulerVinsTab: React.FC<CarHaulerVinsTabProps> = ({
  vinSearch,
  setVinSearch,
  vinStatusFilter,
  setVinStatusFilter,
  filteredVins,
  vinsColumns,
  onOpenVinModal
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-3 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div className="flex flex-1 items-center gap-3 w-full md:w-auto">
          <div className="flex-1 max-w-md">
            <VortexInput
              placeholder={t('Buscar por VIN (17 caracteres), Modelo o Armadora...')}
              value={vinSearch}
              onChange={(val) => setVinSearch(val)}
              size="sm"
            />
          </div>
          <div className="w-56">
            <VortexSelect
              value={vinStatusFilter}
              onChange={(val) => setVinStatusFilter(val)}
              options={[
                { value: '', label: 'Todos los Estatus' },
                { value: 'EnPatioOrigen', label: 'En Patio Origen' },
                { value: 'AsignadoMadrina', label: 'Asignado a Madrina' },
                { value: 'EnTransito', label: 'En Tránsito' },
                { value: 'EntregadoConcesionario', label: 'Entregado a Concesionario' },
                { value: 'RetenidoPorDano', label: 'Retenido por Daño' }
              ]}
              size="sm"
            />
          </div>
        </div>

        <div className="flex items-center gap-2">
          <VortexButton
            size="sm"
            icon={Plus}
            onClick={onOpenVinModal}
          >
            Alta de VIN
          </VortexButton>
        </div>
      </div>

      <VortexDataTable
        columns={vinsColumns}
        data={filteredVins}
        keyExtractor={(v) => v.id}
        emptyMessage="No se encontraron vehículos que coincidan con los criterios."
      />
    </div>
  );
};
