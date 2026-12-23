import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  CommercialCustomerAgreementDto,
  CreateOrUpdateCommercialCustomerAgreementPayload,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsListTabProps {
  agreements: CommercialCustomerAgreementDto[];
  columns: VortexDataTableColumn<CommercialCustomerAgreementDto>[];
  agreementSearch: string;
  setAgreementSearch: (val: string) => void;
  agreementStatusFilter: string;
  setAgreementStatusFilter: (val: string) => void;
  setAgreementForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialCustomerAgreementPayload>
  >;
  setShowAgreementModal: (val: boolean) => void;
  userFullName?: string;
}

export const CommercialPricingAgreementsListTab: React.FC<CommercialPricingAgreementsListTabProps> = ({
  agreements,
  columns,
  agreementSearch,
  setAgreementSearch,
  agreementStatusFilter,
  setAgreementStatusFilter,
  setAgreementForm,
  setShowAgreementModal,
  userFullName,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3 w-full sm:w-auto">
          <div className="flex-1 sm:w-72">
            <VortexInput
              size="sm"
              placeholder={t('Buscar convenio o cliente...')}
              value={agreementSearch}
              onChange={(val) => setAgreementSearch(val)}
            />
          </div>
          <VortexSelect
            size="sm"
            value={agreementStatusFilter}
            onChange={(val) => setAgreementStatusFilter(val)}
            options={[
              { value: 'ALL', label: 'Todos los Estados' },
              { value: 'VIGENTE', label: 'Vigente' },
              { value: 'REVISION', label: 'En Revisión' },
              { value: 'EXPIRADO', label: 'Expirado' },
            ]}
          />
        </div>
        <VortexButton
          variant="primary"
          onClick={() => {
            setAgreementForm({
              folio: '',
              customerId: 0,
              customerName: '',
              agreementCategory: 'GENERAL',
              effectiveFrom: new Date().toISOString().split('T')[0],
              effectiveTo: new Date(Date.now() + 365 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
              paymentCreditDays: 30,
              baseTariffAmount: 0,
              fuelSurchargePercentage: 0,
              volumeDiscountPercentage: 0,
              status: 'VIGENTE',
              approvedBy: userFullName || '',
              notes: '',
            });
            setShowAgreementModal(true);
          }}
        >
          <Plus className="w-4 h-4 mr-1.5" />  {t('Nuevo Convenio')}
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={agreements}
        emptyMessage="No se encontraron convenios comerciales con los filtros especificados."
      />
    </div>
  );
};
