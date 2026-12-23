import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import {
  CommercialCustomerIncidentDto,
  RegisterCommercialCustomerIncidentPayload,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsIncidentsTabProps {
  incidents: CommercialCustomerIncidentDto[];
  columns: VortexDataTableColumn<CommercialCustomerIncidentDto>[];
  incidentStatusFilter: string;
  setIncidentStatusFilter: (val: string) => void;
  setIncidentForm: React.Dispatch<
    React.SetStateAction<RegisterCommercialCustomerIncidentPayload>
  >;
  setShowIncidentModal: (val: boolean) => void;
}

export const CommercialPricingAgreementsIncidentsTab: React.FC<CommercialPricingAgreementsIncidentsTabProps> = ({
  incidents,
  columns,
  incidentStatusFilter,
  setIncidentStatusFilter,
  setIncidentForm,
  setShowIncidentModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <VortexSelect
          size="sm"
          value={incidentStatusFilter}
          onChange={(val) => setIncidentStatusFilter(val)}
          options={[
            { value: 'ALL', label: 'Todos los Estados' },
            { value: 'REGISTRADA', label: 'Registrada / Pendiente' },
            { value: 'EN_NEGOCIACION', label: 'En Negociación' },
            { value: 'CONCILIADO', label: 'Conciliado' },
            { value: 'RECHAZADO', label: 'Rechazado' },
          ]}
        />
        <VortexButton
          variant="primary"
          onClick={() => {
            setIncidentForm({
              incidentFolio: '',
              customerId: 0,
              customerName: '',
              travelFolio: '',
              incidentType: 'MERMA_O_DANO',
              severity: 'MEDIA',
              claimAmount: 0,
              description: '',
            });
            setShowIncidentModal(true);
          }}
        >
          <Plus className="w-4 h-4 mr-1.5" />  {t('Reportar Incidencia')}
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={incidents}
        emptyMessage="No se encontraron incidencias comerciales."
      />
    </div>
  );
};
