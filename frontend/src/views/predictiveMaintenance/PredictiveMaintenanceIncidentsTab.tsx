import React from 'react';
import { Plus } from 'lucide-react';
import { VortexSelect, VortexCheckbox, VortexButton, VortexDataTable, useVortexI18n } from '../../components/vortex';
import { WorkshopMaintenanceIncidentDto } from '../../types/modular-engine';
import { createIncidentColumns } from './predictiveMaintenanceColumns';

interface PredictiveMaintenanceIncidentsTabProps {
  incidents: WorkshopMaintenanceIncidentDto[];
  incidentStatusFilter: string;
  onStatusFilterChange: (val: string) => void;
  onlyBlockedFilter: boolean;
  onOnlyBlockedChange: (val: boolean) => void;
  onOpenIncidentModal: () => void;
  onResolveIncident: (incident: WorkshopMaintenanceIncidentDto) => void;
}

export const PredictiveMaintenanceIncidentsTab: React.FC<PredictiveMaintenanceIncidentsTabProps> = ({
  incidents,
  incidentStatusFilter,
  onStatusFilterChange,
  onlyBlockedFilter,
  onOnlyBlockedChange,
  onOpenIncidentModal,
  onResolveIncident,
}) => {
  const { t } = useVortexI18n();
  const columns = React.useMemo(() => createIncidentColumns(onResolveIncident), [onResolveIncident]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
        <div className="flex flex-wrap items-center gap-4">
          <div className="w-48">
            <VortexSelect
              label={t('Estatus:')}
              value={incidentStatusFilter}
              onChange={onStatusFilterChange}
              options={[
                { value: 'TODOS', label: 'Todos' },
                { value: 'ABIERTO', label: 'Abiertos' },
                { value: 'EN_TALLER', label: 'En Taller' },
                { value: 'RESUELTO', label: 'Resueltos' },
              ]}
            />
          </div>

          <VortexCheckbox
            label={<span className="font-medium text-[var(--vtx-semanticCritText)]">Solo Unidades Bloqueadas</span>}
            checked={onlyBlockedFilter}
            onChange={onOnlyBlockedChange}
          />
        </div>

        <VortexButton
          onClick={onOpenIncidentModal}
          variant="danger"
          icon={Plus}
        >
          Reportar Incidencia / Falla
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={incidents}
        emptyText="No hay incidencias de taller reportadas con los filtros seleccionados."
        rowKey="id"
      />
    </div>
  );
};
