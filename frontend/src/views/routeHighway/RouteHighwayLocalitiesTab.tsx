import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { GeographicLocalityDto } from '../../types/modular-engine';
import { getLocalityColumns } from './routeHighwayColumns';

export interface RouteHighwayLocalitiesTabProps {
  localities: GeographicLocalityDto[];
  localitySearch: string;
  setLocalitySearch: (val: string) => void;
  stateFilter: string;
  setStateFilter: (val: string) => void;
  uniqueStates: string[];
  onNewLocality: () => void;
  onEditLocality: (loc: GeographicLocalityDto) => void;
}

export const RouteHighwayLocalitiesTab: React.FC<RouteHighwayLocalitiesTabProps> = ({
  localities,
  localitySearch,
  setLocalitySearch,
  stateFilter,
  setStateFilter,
  uniqueStates,
  onNewLocality,
  onEditLocality,
}) => {
  const { t } = useVortexI18n();
  const filteredLocalities = useMemo(() => {
    return localities.filter((loc) => {
      const matchesSearch =
        loc.localityCode.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.name.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.municipality.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.postalCode.includes(localitySearch);

      const matchesState = !stateFilter || stateFilter === 'ALL' || loc.state === stateFilter;
      return matchesSearch && matchesState;
    });
  }, [localities, localitySearch, stateFilter]);

  const columns = useMemo(() => getLocalityColumns(onEditLocality), [onEditLocality]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4">
        <div className="flex items-center gap-3 flex-1">
          <div className="flex-1 max-w-md">
            <VortexInput
              type="text"
              placeholder={t('Buscar por código, nombre, municipio o CP...')}
              value={localitySearch}
              onChange={(val) => setLocalitySearch(val)}
            />
          </div>
          <div className="w-56">
            <VortexSelect
              value={stateFilter}
              onChange={(val) => setStateFilter(val)}
              options={[
                { value: 'ALL', label: 'Todos los Estados' },
                ...uniqueStates.map((st) => ({ value: st, label: st })),
              ]}
            />
          </div>
        </div>
        <VortexButton variant="primary" onClick={onNewLocality}>
          <Plus className="w-4 h-4 mr-2" />
          Nueva Localidad / Hub
        </VortexButton>
      </div>

      {filteredLocalities.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron localidades"
          description="No hay localidades que coincidan con los criterios de búsqueda seleccionados."
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={filteredLocalities}
          emptyText="No se encontraron localidades"
          rowKey="id"
        />
      )}
    </div>
  );
};
