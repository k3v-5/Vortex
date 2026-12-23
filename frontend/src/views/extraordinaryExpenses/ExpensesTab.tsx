import React from 'react';
import { Plus, Search } from 'lucide-react';
import type { ExtraordinaryExpenseDto } from './types';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';

interface ExpensesTabProps {
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (status: string) => void;
  filteredExpenses: ExtraordinaryExpenseDto[];
  columns: VortexDataTableColumn<ExtraordinaryExpenseDto>[];
  onOpenNewExpenseModal: () => void;
}

export const ExpensesTab: React.FC<ExpensesTabProps> = ({
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  filteredExpenses,
  columns,
  onOpenNewExpenseModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-4">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex items-center gap-3 flex-1 max-w-md">
          <div className="w-full">
            <VortexInput
              placeholder={t('Buscar por folio, operador, concepto o viaje...')}
              value={searchTerm}
              onChange={setSearchTerm}
              leadingIcon={Search}
            />
          </div>

          <div className="min-w-[180px]">
            <VortexSelect
              value={statusFilter}
              onChange={setStatusFilter}
              options={[
                { value: 'ALL', label: 'Todos los Estatus' },
                { value: 'PENDING', label: 'Pendientes' },
                { value: 'AUTHORIZED', label: 'Autorizados' },
                { value: 'REJECTED', label: 'Rechazados' },
                { value: 'IN_RECEIPT', label: 'En Recibo' },
              ]}
            />
          </div>
        </div>

        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewExpenseModal}
        >
          Registrar Gasto Extraordinario
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={filteredExpenses}
        emptyMessage="No se encontraron gastos extraordinarios registrados."
      />
    </div>
  );
};
