import React from 'react';
import {
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';
import { CommercialPricingQuotationDto } from '../../types/modular-engine';

interface CommercialPricingAuthorizationsTabProps {
  quotations: CommercialPricingQuotationDto[];
  columns: VortexDataTableColumn<CommercialPricingQuotationDto>[];
}

export const CommercialPricingAuthorizationsTab: React.FC<CommercialPricingAuthorizationsTabProps> = ({
  quotations,
  columns,
}) => {
  const pendingQuotations = quotations.filter((q) => q.status === 'PendingMarginApproval');

  return (
    <div className="space-y-4">
      <VortexDataTable
        columns={columns}
        data={pendingQuotations}
        emptyMessage="No hay cotizaciones pendientes de autorización de margen."
      />
    </div>
  );
};
