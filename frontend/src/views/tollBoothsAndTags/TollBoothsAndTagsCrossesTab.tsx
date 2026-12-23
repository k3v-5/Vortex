import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n } from '../../components/vortex';
import { TollCrossRecordDto } from '../../types/modular-engine';

interface TollBoothsAndTagsCrossesTabProps {
  crosses: TollCrossRecordDto[];
  columns: VortexDataTableColumn<TollCrossRecordDto>[];
  searchCrossTerm: string;
  setSearchCrossTerm: (val: string) => void;
  crossStatusFilter: string;
  setCrossStatusFilter: (val: string) => void;
  onOpenCreateCrossModal: () => void;
}

export const TollBoothsAndTagsCrossesTab: React.FC<TollBoothsAndTagsCrossesTabProps> = ({
  crosses,
  columns,
  searchCrossTerm,
  setSearchCrossTerm,
  crossStatusFilter,
  setCrossStatusFilter,
  onOpenCreateCrossModal,
}) => {
  const { t } = useVortexI18n();
  const filteredCrosses = crosses.filter(c => {
    const matchesSearch =
      c.crossFolio.toLowerCase().includes(searchCrossTerm.toLowerCase()) ||
      c.tagNumber.toLowerCase().includes(searchCrossTerm.toLowerCase()) ||
      c.tollBoothName.toLowerCase().includes(searchCrossTerm.toLowerCase()) ||
      c.vehicleEconomicNumber.toLowerCase().includes(searchCrossTerm.toLowerCase()) ||
      Boolean(c.tripAssignmentFolio && c.tripAssignmentFolio.toLowerCase().includes(searchCrossTerm.toLowerCase()));

    const matchesStatus =
      crossStatusFilter === 'TODOS' || c.matchedStatus === crossStatusFilter;

    return matchesSearch && matchesStatus;
  });

  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div className="flex flex-1 items-center gap-3">
          <div className="relative flex-1 max-w-md">
            <VortexInput
              placeholder={t('Buscar folio, tag, caseta o placas...')}
              value={searchCrossTerm}
              onChange={(val) => setSearchCrossTerm(val)}
            />
          </div>

          <VortexSelect
            aria-label={t('Filtrar por estatus de conciliación')}
            value={crossStatusFilter}
            onChange={(val) => setCrossStatusFilter(val)}
            options={[
              { value: 'TODOS', label: 'Todos los estatus' },
              { value: 'PENDIENTE_CONCILIAR', label: 'Pendiente de Conciliar' },
              { value: 'CONCILIADO_VIAJE', label: 'Conciliado con Viaje' },
              { value: 'FUERA_DE_RUTA', label: 'Fuera de Ruta' },
              { value: 'EN_DISPUTA', label: 'En Disputa' },
            ]}
          />
        </div>

        <VortexButton
          onClick={onOpenCreateCrossModal}
          variant="primary"
          icon={Plus}
        >
          Registrar Cruce Manual
        </VortexButton>
      </div>

      <VortexDataTable<TollCrossRecordDto>
        columns={columns}
        data={filteredCrosses}
        emptyText="No se encontraron cruces con los filtros seleccionados."
      />
    </div>
  );
};
