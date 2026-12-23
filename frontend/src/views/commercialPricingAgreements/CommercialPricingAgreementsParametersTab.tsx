import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  CommercialPricingParameterDto,
  CreateOrUpdateCommercialPricingParameterPayload,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsParametersTabProps {
  parameters: CommercialPricingParameterDto[];
  columns: VortexDataTableColumn<CommercialPricingParameterDto>[];
  paramSearch: string;
  setParamSearch: (val: string) => void;
  setParamForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialPricingParameterPayload>
  >;
  setShowParamModal: (val: boolean) => void;
}

export const CommercialPricingAgreementsParametersTab: React.FC<CommercialPricingAgreementsParametersTabProps> = ({
  parameters,
  columns,
  paramSearch,
  setParamSearch,
  setParamForm,
  setShowParamModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex-1 sm:w-72">
          <VortexInput
            size="sm"
            placeholder={t('Buscar parámetro...')}
            value={paramSearch}
            onChange={(val) => setParamSearch(val)}
          />
        </div>
        <VortexButton
          variant="primary"
          onClick={() => {
            setParamForm({
              code: '',
              name: '',
              description: '',
              unitOfMeasure: 'PZA',
              isMandatory: false,
              addLoadingCost: 0,
              addUnloadingCost: 0,
              divideRouteKm: 0,
              divideRouteHours: 0,
              isDefaultConfiguration: true,
              calculationRule: 'DIRECTO',
              currentValue: 1.0,
              effectiveStartDate: new Date().toISOString().split('T')[0],
            });
            setShowParamModal(true);
          }}
        >
          <Plus className="w-4 h-4 mr-1.5" /> Nuevo Parámetro
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={parameters}
        emptyMessage="No se encontraron parámetros de costeo."
      />
    </div>
  );
};
