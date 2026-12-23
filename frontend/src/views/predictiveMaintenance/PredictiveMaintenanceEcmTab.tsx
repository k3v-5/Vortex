import React from 'react';
import { Search, Plus } from 'lucide-react';
import { VortexInput, VortexButton, VortexDataTable, useVortexI18n } from '../../components/vortex';
import { EcmTelematicsIngestionDto } from '../../types/modular-engine';
import { telematicsColumns } from './predictiveMaintenanceColumns';

interface PredictiveMaintenanceEcmTabProps {
  telematics: EcmTelematicsIngestionDto[];
  searchTerm: string;
  onSearchChange: (val: string) => void;
  onOpenTelematicsModal: () => void;
}

export const PredictiveMaintenanceEcmTab: React.FC<PredictiveMaintenanceEcmTabProps> = ({
  telematics,
  searchTerm,
  onSearchChange,
  onOpenTelematicsModal,
}) => {
  const { t: vt } = useVortexI18n();
  const filteredTelematics = telematics.filter((t) => {
    if (!searchTerm) return true;
    const term = searchTerm.toLowerCase();
    return (
      t.unitEconomicNumber.toLowerCase().includes(term) ||
      (t.telematicsProvider && t.telematicsProvider.toLowerCase().includes(term))
    );
  });

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-center gap-3">
        <div className="w-full sm:w-80">
          <VortexInput
            placeholder={vt('Buscar por unidad o proveedor...')}
            value={searchTerm}
            onChange={onSearchChange}
            icon={Search}
          />
        </div>
        <VortexButton
          onClick={onOpenTelematicsModal}
          variant="primary"
          icon={Plus}
        >
          Registrar Ingesta ECM
        </VortexButton>
      </div>

      <VortexDataTable
        columns={telematicsColumns}
        data={filteredTelematics}
        emptyText="No hay lecturas telemáticas ECM registradas."
        rowKey="id"
      />
    </div>
  );
};
