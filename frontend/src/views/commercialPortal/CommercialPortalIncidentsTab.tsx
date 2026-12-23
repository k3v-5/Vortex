import React from 'react';
import { Plus } from 'lucide-react';
import { CommercialIncidentDto } from '../../types/modular-engine';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalIncidentsTabProps {
  incidents: CommercialIncidentDto[];
  columns: VortexDataTableColumn<CommercialIncidentDto>[];
  selectedAccountId: number | undefined;
  selectedIncidentStatusFilter: string;
  onStatusFilterChange: (val: string) => void;
  onReportIncident: () => void;
}

export const CommercialPortalIncidentsTab: React.FC<CommercialPortalIncidentsTabProps> = ({
  incidents,
  columns,
  selectedAccountId,
  selectedIncidentStatusFilter,
  onStatusFilterChange,
  onReportIncident,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Mesa de Incidencias Comerciales y Aclaraciones B2B')}
      subtitle="Seguimiento de demoras, daños en carga, discrepancias de tarifa y acuerdos de conciliación"
    >
      <div className="space-y-4">
        <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
          <div className="w-64">
            <VortexSelect
              size="sm"
              value={selectedIncidentStatusFilter}
              onChange={onStatusFilterChange}
              options={[
                { value: 'ALL', label: 'Todos los Estatus de Incidencia' },
                { value: 'Open', label: 'Abiertas' },
                { value: 'UnderReview', label: 'En Revisión' },
                { value: 'Resolved', label: 'Resueltas' },
                { value: 'Rejected', label: 'Rechazadas' },
              ]}
            />
          </div>

          <VortexButton
            variant="secondary"
            onClick={onReportIncident}
            disabled={!selectedAccountId}
          >
            <Plus className="w-3.5 h-3.5 mr-1" />  {t('Reportar Incidencia')}
          </VortexButton>
        </div>

        {incidents.length === 0 ? (
          <VortexEmptyState
            title={t('No hay incidencias registradas')}
            description="No existen reclamaciones o aclaraciones comerciales registradas para esta cuenta."
          />
        ) : (
          <VortexDataTable
            columns={columns}
            data={incidents}
            emptyMessage="No hay incidencias comerciales registradas."
          />
        )}
      </div>
    </VortexBlockShell>
  );
};
