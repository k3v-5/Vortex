import React from 'react';
import { VortexBlockShell, VortexSpinner, VortexEnterpriseDataGrid, useVortexI18n } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';

interface BeneficiaryAccountsTabProps {
  tokens: any;
  loading: boolean;
  accounts: any[];
  columns: VortexGridColumnConfig<any>[];
}

export const BeneficiaryAccountsTab: React.FC<BeneficiaryAccountsTabProps> = ({
  tokens,
  loading,
  accounts,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      blockId="blk-bank-accounts"
      code="MST-BEN-03"
      title={t('Cuentas Bancarias e Interbancarias CLABE para Dispersión CXP')}
      subtitle={t('Monitoreo y autorización centralizada de cuentas para recepción de transferencias SPEI y pagos a proveedores.')}
      tokens={tokens}
    >
      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner />
        </div>
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          columns={columns}
          data={accounts}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
