import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  CommercialPricingRateMatrixDto,
  CreateOrUpdateCommercialPricingRateMatrixPayload,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsMatricesTabProps {
  rateMatrices: CommercialPricingRateMatrixDto[];
  columns: VortexDataTableColumn<CommercialPricingRateMatrixDto>[];
  rateTravelFilter: string;
  setRateTravelFilter: (val: string) => void;
  rateCargoFilter: string;
  setRateCargoFilter: (val: string) => void;
  setRateMatrixForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialPricingRateMatrixPayload>
  >;
  setShowRateMatrixModal: (val: boolean) => void;
}

export const CommercialPricingAgreementsMatricesTab: React.FC<CommercialPricingAgreementsMatricesTabProps> = ({
  rateMatrices,
  columns,
  rateTravelFilter,
  setRateTravelFilter,
  rateCargoFilter,
  setRateCargoFilter,
  setRateMatrixForm,
  setShowRateMatrixModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3 w-full sm:w-auto">
          <VortexSelect
            size="sm"
            value={rateTravelFilter}
            onChange={(val) => setRateTravelFilter(val)}
            options={[
              { value: 'ALL', label: 'Todo Tipo de Viaje' },
              { value: 'LOCAL', label: 'Local' },
              { value: 'FORANEO', label: 'Foráneo' },
              { value: 'CIRCUITO', label: 'Circuito Dedicado' },
              { value: 'TRANSFRONTERIZO', label: 'Transfronterizo' },
            ]}
          />
          <VortexSelect
            size="sm"
            value={rateCargoFilter}
            onChange={(val) => setRateCargoFilter(val)}
            options={[
              { value: 'ALL', label: 'Todo Tipo de Carga' },
              { value: 'GENERAL', label: 'General' },
              { value: 'REFRIGERADA', label: 'Refrigerada' },
              { value: 'PELIGROSA_HAZMAT', label: 'Peligrosa / Hazmat' },
              { value: 'A GRANEL', label: 'A Granel' },
            ]}
          />
        </div>
        <VortexButton
          variant="primary"
          onClick={() => {
            setRateMatrixForm({
              travelType: 'FORANEO',
              cargoType: 'GENERAL',
              tripModality: 'SENCILLO',
              pricePerKm: 28.5,
              driverSalaryPerKm: 4.2,
              fixedBaseRate: 2500,
              targetProfitMarginPercentage: 20.0,
              minimumKmCharge: 150,
              currency: 'MXN',
            });
            setShowRateMatrixModal(true);
          }}
        >
          <Plus className="w-4 h-4 mr-1.5" /> Nueva Matriz Tarifaria
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={rateMatrices}
        emptyMessage="No se encontraron tarifas registradas."
      />
    </div>
  );
};
