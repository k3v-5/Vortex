import React from 'react';
import { FinancialFactoringContractDto } from '../../types/modular-engine';
import {
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { getContractsColumns } from './financialFactoringColumns';

interface FactoringContractsTabProps {
  contracts: FinancialFactoringContractDto[];
  searchTerm: string;
  onSearchChange: (value: string) => void;
  statusFilter: string;
  onStatusFilterChange: (value: string) => void;
  onAuthorize: (contract: FinancialFactoringContractDto) => void;
}

export const FactoringContractsTab: React.FC<FactoringContractsTabProps> = ({
  contracts,
  searchTerm,
  onSearchChange,
  statusFilter,
  onStatusFilterChange,
  onAuthorize,
}) => {
  const { t } = useVortexI18n();
  const columns = getContractsColumns({ onAuthorize });

  return (
    <div className="mt-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4 space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3 pb-4 border-b border-[var(--vtx-borderDefault)]">
        <div className="w-full sm:w-72">
          <VortexInput
            value={searchTerm}
            onChange={onSearchChange}
            placeholder={t('Buscar por folio, institución o contrato...')}
          />
        </div>
        <div className="min-w-[180px]">
          <VortexSelect
            value={statusFilter}
            onChange={onStatusFilterChange}
            options={[
              { value: '', label: 'Todos los Estados' },
              { value: 'BORRADOR', label: 'Borrador' },
              { value: 'AUTORIZADO', label: 'Autorizado' },
              { value: 'CEDIDO', label: 'Cedido' },
              { value: 'LIQUIDADO', label: 'Liquidado' },
            ]}
          />
        </div>
      </div>

      <VortexDataTable
        columns={columns}
        data={contracts}
        emptyMessage="No se encontraron contratos de factoraje para los criterios seleccionados."
      />
    </div>
  );
};
