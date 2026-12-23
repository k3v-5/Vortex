import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  useVortexTheme,
} from '../../components/vortex';
import {
  CommercialPricingAuthorizationDto,
  ConfigureCommercialPricingAuthorizationPayload,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsAuthorizationsTabProps {
  authorizations: CommercialPricingAuthorizationDto[];
  columns: VortexDataTableColumn<CommercialPricingAuthorizationDto>[];
  setAuthForm: React.Dispatch<
    React.SetStateAction<ConfigureCommercialPricingAuthorizationPayload>
  >;
  setShowAuthModal: (val: boolean) => void;
  userId?: number;
  userFullName?: string;
  username?: string;
}

export const CommercialPricingAgreementsAuthorizationsTab: React.FC<
  CommercialPricingAgreementsAuthorizationsTabProps
> = ({
  authorizations,
  columns,
  setAuthForm,
  setShowAuthModal,
  userId,
  userFullName,
  username,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <p className="text-sm" style={{ color: tokens.textMuted }}>
          Políticas de autorización escalonada para márgenes de ganancia, límites de descuento comercial y días de crédito.
        </p>
        <VortexButton
          variant="primary"
          onClick={() => {
            setAuthForm({
              userId: userId || 0,
              userName: userFullName || username || '',
              userRole: 'GERENTE_PRICING',
              maxDiscountPercentageAllowed: 10.0,
              minProfitMarginPercentageRequired: 18.0,
              maxCreditDaysAllowed: 45,
              requiresDualApproval: false,
              observations: '',
            });
            setShowAuthModal(true);
          }}
        >
          <Plus className="w-4 h-4 mr-1.5" /> Configurar Permiso
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={authorizations}
        emptyMessage="No se encontraron políticas de autorización."
      />
    </div>
  );
};
