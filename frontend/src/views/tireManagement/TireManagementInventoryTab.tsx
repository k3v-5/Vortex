import { RefreshCw } from 'lucide-react';
import {
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { VehicleTireAssetDto } from '../../types/modular-engine';
import { TireManagementState } from './useTireManagementState';
import { useTireManagementOperations } from './useTireManagementOperations';
import { VortexDataTableColumn } from '../../components/vortex';

export interface TireManagementInventoryTabProps {
  state: TireManagementState;
  operations: ReturnType<typeof useTireManagementOperations>;
  columns: VortexDataTableColumn<VehicleTireAssetDto>[];
  data: VehicleTireAssetDto[];
}

export const TireManagementInventoryTab = ({
  state,
  operations,
  columns,
  data,
}: TireManagementInventoryTabProps) => {
  const { t } = useVortexI18n();
  const {
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    axleFilter,
    setAxleFilter,
  } = state;

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={t('Buscar por código, serie DOT, unidad...')}
            value={searchTerm}
            onChange={(val) => setSearchTerm(val)}
          />
        </div>

        <div className="flex items-center gap-3 w-full sm:w-auto flex-wrap">
          <VortexSelect
            value={statusFilter}
            onChange={(val) => setStatusFilter(String(val))}
            options={[
              { value: '', label: 'Todos los Estatus' },
              { value: 'STOCK_ALMACEN', label: 'Stock Almacén' },
              { value: 'MONTADA_UNIDAD', label: 'Montada en Unidad' },
              { value: 'EN_RENOVADO', label: 'En Planta Renovado' },
              { value: 'DESECHO_RECHAZADO', label: 'Desecho Rechazado' },
            ]}
          />

          <VortexSelect
            value={axleFilter}
            onChange={(val) => setAxleFilter(String(val))}
            options={[
              { value: '', label: 'Todos los Ejes' },
              { value: 'DIRECCIONAL', label: 'Direccional' },
              { value: 'TRACCION', label: 'Tracción Motriz' },
              { value: 'REMOLQUE', label: 'Remolque / Caja' },
              { value: 'TODA_POSICION', label: 'Toda Posición' },
            ]}
          />

          <VortexButton
            variant="ghost"
            size="sm"
            onClick={operations.loadAllData}
            title="Refrescar catálogo"
            icon={RefreshCw}
          />
        </div>
      </div>

      <VortexDataTable<VehicleTireAssetDto>
        columns={columns}
        data={data}
        emptyText="No se encontraron neumáticos con los filtros seleccionados."
      />
    </div>
  );
};
