import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexDataTable,
  VortexButton,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import { VortexThemeTokens } from '../../components/vortex/vortex-tokens';
import { CommercialAgreementDto } from '../../types/modular-engine';

interface CommercialAgreementsAgreementsTabProps {
  tokens: VortexThemeTokens;
  agreements: CommercialAgreementDto[];
  columns: VortexDataTableColumn<CommercialAgreementDto>[];
  onOpenNewAgreementModal: () => void;
}

export const CommercialAgreementsAgreementsTab: React.FC<CommercialAgreementsAgreementsTabProps> = ({
  tokens,
  agreements,
  columns,
  onOpenNewAgreementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div
      className="p-4 rounded-2xl space-y-4"
      style={{
        background: tokens.bgElevated,
        border: `1px solid ${tokens.borderDefault}`,
      }}
    >
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-base font-bold" style={{ color: tokens.textPrimary }}>
            Expedientes de Convenios Comerciales de Venta
          </h2>
          <p className="text-xs" style={{ color: tokens.textMuted }}>
            Contratos marco, plazos de pago y condiciones operativas pactadas.
          </p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenNewAgreementModal}
        >
          <PlusCircle className="w-3.5 h-3.5 mr-1" />
          
          {t('Nuevo Convenio')}
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={agreements}
        emptyMessage="No hay convenios comerciales registrados para esta empresa."
      />
    </div>
  );
};
