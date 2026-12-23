import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BankBeneficiaryAccount } from '../../types/modular-engine';
import { createBeneficiaryColumns } from './bankingTreasuryColumns';

interface BankingTreasuryBeneficiariesTabProps {
  beneficiaries: BankBeneficiaryAccount[];
}

export const BankingTreasuryBeneficiariesTab: React.FC<BankingTreasuryBeneficiariesTabProps> = ({ beneficiaries }) => {
  const columns = React.useMemo(() => createBeneficiaryColumns(), []);

  return (
    <VortexDataTable
      columns={columns}
      data={beneficiaries}
      emptyMessage="No hay beneficiarios registrados en el padrón de tesorería."
    />
  );
};
