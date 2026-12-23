import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type { TripCarbonFootprintEmissionDto } from '../../types/modular-engine';

interface CarbonFootprintTabProps {
  carbonTrips: TripCarbonFootprintEmissionDto[];
  columns: VortexDataTableColumn<TripCarbonFootprintEmissionDto>[];
  filter: string;
  setFilter: (val: string) => void;
  onOpenModal: () => void;
}

export const CarbonFootprintTab: React.FC<CarbonFootprintTabProps> = ({
  carbonTrips,
  columns,
  filter,
  setFilter,
  onOpenModal,
}) => {
  const { t } = useVortexI18n();
  const filteredCarbon = carbonTrips.filter(
    (c) =>
      c.tripFolio.toLowerCase().includes(filter.toLowerCase()) ||
      c.economicNumber.toLowerCase().includes(filter.toLowerCase()) ||
      c.originLocation.toLowerCase().includes(filter.toLowerCase()) ||
      c.destinationLocation.toLowerCase().includes(filter.toLowerCase())
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={t('Buscar por folio de viaje, ruta o unidad...')}
            value={filter}
            onChange={(val) => setFilter(val)}
          />
        </div>

        <VortexButton
          variant="primary"
          onClick={onOpenModal}
          icon={Plus}
        >
          Calcular Huella de Viaje
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={filteredCarbon}
        emptyMessage="No se encontraron registros de huella de carbono."
      />
    </div>
  );
};
