import React from 'react';
import { VortexBlockShell, VortexDataTable, useVortexI18n } from '../../components/vortex';
import type { WarehouseStorageLocationDto } from './types';
import { warehouseLocationColumns } from './workshopAndWarehouseColumns';

interface LocationsTabProps {
  warehouseLocations: WarehouseStorageLocationDto[];
  searchTerm: string;
}

export const LocationsTab: React.FC<LocationsTabProps> = ({
  warehouseLocations,
  searchTerm,
}) => {
  const { t } = useVortexI18n();
  const filteredLocations = React.useMemo(() => {
    const term = searchTerm.toLowerCase();
    return warehouseLocations.filter(
      (l) =>
        l.warehouseCode.toLowerCase().includes(term) ||
        l.warehouseName.toLowerCase().includes(term)
    );
  }, [warehouseLocations, searchTerm]);

  return (
    <VortexBlockShell title={t('Catálogo de Bodegas, Racks y Gavetas Físicas de Almacén')}>
      <VortexDataTable
        data={filteredLocations}
        columns={warehouseLocationColumns}
        emptyMessage="No se han registrado ubicaciones físicas en el almacén."
      />
    </VortexBlockShell>
  );
};
