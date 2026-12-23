import React from 'react';
import { ClientBankDepositDto } from '../../types/modular-engine';
import {
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { getDepositsColumns } from './financialFactoringColumns';

interface ClientDepositsTabProps {
  deposits: ClientBankDepositDto[];
  searchTerm: string;
  onSearchChange: (value: string) => void;
  onApplyPayment: (deposit: ClientBankDepositDto) => void;
  onAttachDoc: (deposit: ClientBankDepositDto) => void;
}

export const ClientDepositsTab: React.FC<ClientDepositsTabProps> = ({
  deposits,
  searchTerm,
  onSearchChange,
  onApplyPayment,
  onAttachDoc,
}) => {
  const { t } = useVortexI18n();
  const columns = getDepositsColumns({ onApplyPayment, onAttachDoc });

  return (
    <div className="mt-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4 space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 pb-4 border-b border-[var(--vtx-borderDefault)]">
        <div className="w-full sm:w-72">
          <VortexInput
            value={searchTerm}
            onChange={onSearchChange}
            placeholder={t('Buscar por referencia, cliente o banco...')}
          />
        </div>
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          Total movimientos: {deposits.length}
        </span>
      </div>

      <VortexDataTable
        columns={columns}
        data={deposits}
        emptyMessage="No se han registrado depósitos bancarios de clientes."
      />
    </div>
  );
};
