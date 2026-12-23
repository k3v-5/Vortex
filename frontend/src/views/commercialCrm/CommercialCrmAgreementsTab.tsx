import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
 useVortexI18n, } from '../../components/vortex';
import { CommercialSalesAgreementDto } from '../../types/modular-engine';

interface CommercialCrmAgreementsTabProps {
  agreements: CommercialSalesAgreementDto[];
  agreementColumns: VortexDataGridColumn<CommercialSalesAgreementDto>[];
  isLoadingData: boolean;
  onOpenNewAgreementModal: () => void;
}

export const CommercialCrmAgreementsTab: React.FC<CommercialCrmAgreementsTabProps> = ({
  agreements,
  agreementColumns,
  isLoadingData,
  onOpenNewAgreementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
          Matriz de Convenios de Venta y Validación COFEPRIS / Sectorial
        </h2>
        <VortexButton variant="primary" size="sm" onClick={onOpenNewAgreementModal}>
          <Plus className="w-3.5 h-3.5 mr-1" />
          
          {t('Nuevo Convenio')}
        </VortexButton>
      </div>

      <VortexBlockShell title={t('Convenios Comerciales Registrados')}>
        {isLoadingData ? (
          <div className="py-12 flex justify-center">
            <VortexSpinner />
          </div>
        ) : (
          <VortexEnterpriseDataGrid
            columns={agreementColumns}
            data={agreements}
            title={t('Convenios de Venta')}
            exportFileName="Convenios_Venta_COFEPRIS"
          />
        )}
      </VortexBlockShell>
    </div>
  );
};
