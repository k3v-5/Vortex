import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
 useVortexI18n, } from '../../components/vortex';
import { CommercialFreightQuotationDto } from '../../types/modular-engine';

interface CommercialCrmQuotationsTabProps {
  quotations: CommercialFreightQuotationDto[];
  quotationColumns: VortexDataGridColumn<CommercialFreightQuotationDto>[];
  isLoadingData: boolean;
  onOpenNewQuotationModal: () => void;
}

export const CommercialCrmQuotationsTab: React.FC<CommercialCrmQuotationsTabProps> = ({
  quotations,
  quotationColumns,
  isLoadingData,
  onOpenNewQuotationModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
          Cotizador de Fletes y Pipeline Comercial
        </h2>
        <VortexButton variant="primary" size="sm" onClick={onOpenNewQuotationModal}>
          <Plus className="w-3.5 h-3.5 mr-1" />
          Nueva Cotización
        </VortexButton>
      </div>

      <VortexBlockShell title="Pipeline de Cotizaciones Emitidas">
        {isLoadingData ? (
          <div className="py-12 flex justify-center">
            <VortexSpinner />
          </div>
        ) : (
          <VortexEnterpriseDataGrid
            columns={quotationColumns}
            data={quotations}
            title={t('Cotizaciones de Flete')}
            exportFileName="Cotizaciones_Fletes_Pricing"
          />
        )}
      </VortexBlockShell>
    </div>
  );
};
