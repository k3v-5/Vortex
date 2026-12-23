import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { ExtraordinaryTripExpenseDto } from './types';

interface PettyCashExtraordinaryExpensesTabProps {
  expenseFilterStatus: string;
  setExpenseFilterStatus: (st: string) => void;
  openExpenseCreate: () => void;
  filteredExtraordinaryExpenses: ExtraordinaryTripExpenseDto[];
  extraordinaryExpenseColumns: VortexDataTableColumn<ExtraordinaryTripExpenseDto>[];
}

export const PettyCashExtraordinaryExpensesTab: React.FC<PettyCashExtraordinaryExpensesTabProps> = ({
  expenseFilterStatus,
  setExpenseFilterStatus,
  openExpenseCreate,
  filteredExtraordinaryExpenses,
  extraordinaryExpenseColumns
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-3 items-center justify-between">
        <div className="flex items-center gap-2">
          <span className="text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase">Filtrar Status:</span>
          {(['TODOS', 'REGISTRADO', 'APROBADO', 'RECHAZADO'] as const).map(st => (
            <VortexButton
              key={st}
              size="xs"
              variant={expenseFilterStatus === st ? 'primary' : 'ghost'}
              onClick={() => setExpenseFilterStatus(st)}
            >
              {st}
            </VortexButton>
          ))}
        </div>

        <VortexButton
          variant="cryo"
          onClick={openExpenseCreate}
        >
          <Plus className="w-4 h-4 mr-1" />
          Report Route Incident
        </VortexButton>
      </div>

      <VortexDataTable
        data={filteredExtraordinaryExpenses}
        columns={extraordinaryExpenseColumns}
        keyExtractor={e => e.id}
        emptyMessage="No route incidents found for selected filter."
      />
    </div>
  );
};
