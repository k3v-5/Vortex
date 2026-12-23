import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { containerColumns, foreignUnitColumns } from './IntermodalColumns';
import { IntermodalContainerDto, ForeignUnitInterchangeDto } from './types';

interface IntermodalTabContainersAndForeignProps {
  activeTab: 'containers' | 'foreign-units';
  containerSearch: string;
  setContainerSearch: (val: string) => void;
  containerStatusFilter: string;
  setContainerStatusFilter: (val: string) => void;
  filteredContainers: IntermodalContainerDto[];
  onOpenContainerModal: () => void;

  foreignUnitSearch: string;
  setForeignUnitSearch: (val: string) => void;
  filteredForeignUnits: ForeignUnitInterchangeDto[];
  onOpenForeignUnitModal: () => void;
}

export const IntermodalTabContainersAndForeign: React.FC<IntermodalTabContainersAndForeignProps> = ({
  activeTab,
  containerSearch,
  setContainerSearch,
  containerStatusFilter,
  setContainerStatusFilter,
  filteredContainers,
  onOpenContainerModal,
  foreignUnitSearch,
  setForeignUnitSearch,
  filteredForeignUnits,
  onOpenForeignUnitModal,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'containers') {
    return (
      <div className="space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
          <div className="flex items-center gap-3 w-full sm:w-auto">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar contenedor, naviera...')}
                value={containerSearch}
                onChange={(val) => setContainerSearch(val)}
              />
            </div>
            <VortexSelect
              value={containerStatusFilter}
              onChange={(val) => setContainerStatusFilter(String(val))}
              options={[
                { value: 'ALL', label: 'Todos los estatus' },
                { value: 'IN_YARD', label: 'En Patio' },
                { value: 'IN_TRANSIT', label: 'En Tránsito' },
                { value: 'DELIVERED', label: 'Entregado' },
                { value: 'RETURNED_PORT', label: 'Devuelto a Puerto' },
              ]}
            />
          </div>
          <VortexButton
            variant="primary"
            onClick={onOpenContainerModal}
            icon={Plus}
          >
            Registrar Contenedor
          </VortexButton>
        </div>

        <VortexDataTable
          columns={containerColumns}
          data={filteredContainers}
          emptyMessage="No se encontraron contenedores que coincidan con los criterios de búsqueda"
        />
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={t('Buscar caja extranjera, transportista US...')}
            value={foreignUnitSearch}
            onChange={(val) => setForeignUnitSearch(val)}
          />
        </div>
        <VortexButton
          variant="primary"
          onClick={onOpenForeignUnitModal}
          icon={Plus}
        >
          Registrar Unidad Extranjera
        </VortexButton>
      </div>

      <VortexDataTable
        columns={foreignUnitColumns}
        data={filteredForeignUnits}
        emptyMessage="No se encontraron cajas extranjeras registradas"
      />
    </div>
  );
};
