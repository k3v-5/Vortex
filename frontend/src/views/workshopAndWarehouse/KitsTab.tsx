import React from 'react';
import { VortexBlockShell, VortexDataTable } from '../../components/vortex';
import type { PreconfiguredMaintenanceKitDto } from './types';
import { maintenanceKitColumns } from './workshopAndWarehouseColumns';

interface KitsTabProps {
  maintenanceKits: PreconfiguredMaintenanceKitDto[];
  searchTerm: string;
}

export const KitsTab: React.FC<KitsTabProps> = ({
  maintenanceKits,
  searchTerm,
}) => {
  const filteredKits = React.useMemo(() => {
    const term = searchTerm.toLowerCase();
    return maintenanceKits.filter(
      (k) =>
        k.kitCode.toLowerCase().includes(term) ||
        k.kitName.toLowerCase().includes(term)
    );
  }, [maintenanceKits, searchTerm]);

  return (
    <VortexBlockShell title="Paquetes y Kits Preconfigurados para Servicios Preventivos">
      <VortexDataTable
        data={filteredKits}
        columns={maintenanceKitColumns}
        emptyMessage="No se han registrado kits preconfigurados de mantenimiento."
      />
    </VortexBlockShell>
  );
};
