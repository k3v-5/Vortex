import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import { CommercialPricingQuotationDto } from '../../types/modular-engine';

interface CommercialPricingQuotationsTabProps {
  searchFilter: string;
  setSearchFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  filteredQuotations: CommercialPricingQuotationDto[];
  columns: VortexDataTableColumn<CommercialPricingQuotationDto>[];
  onNewQuote: () => void;
}

export const CommercialPricingQuotationsTab: React.FC<CommercialPricingQuotationsTabProps> = ({
  searchFilter,
  setSearchFilter,
  statusFilter,
  setStatusFilter,
  filteredQuotations,
  columns,
  onNewQuote,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row justify-between items-center gap-3">
        <div className="flex items-center space-x-3 w-full md:w-auto">
          <div className="flex-1 md:w-80">
            <VortexInput
              size="sm"
              placeholder={t('Buscar folio, cliente, ruta...')}
              value={searchFilter}
              onChange={(val) => setSearchFilter(val)}
            />
          </div>
          <div className="w-56">
            <VortexSelect
              size="sm"
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: '', label: 'Todos los Estados' },
                { value: 'Draft', label: 'Borrador' },
                { value: 'Calculated', label: 'Calculada' },
                { value: 'PendingMarginApproval', label: 'Pendiente Margen' },
                { value: 'Approved', label: 'Aprobada' },
                { value: 'SentToCustomer', label: 'Enviada Cliente' },
                { value: 'AcceptedByCustomer', label: 'Aceptada Cliente' },
                { value: 'ConvertedToAgreement', label: 'Convertida a Convenio' },
                { value: 'RejectedByCustomer', label: 'Rechazada' },
                { value: 'Expired', label: 'Expirada' },
              ]}
            />
          </div>
        </div>

        <VortexButton
          variant="primary"
          onClick={onNewQuote}
        >
          <Plus className="h-4 w-4 mr-1.5" />
          Nueva Cotización Comercial
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={filteredQuotations}
        emptyMessage="No se encontraron cotizaciones para los filtros especificados."
      />
    </div>
  );
};
