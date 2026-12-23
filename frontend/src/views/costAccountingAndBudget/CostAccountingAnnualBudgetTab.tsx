import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { AnnualBudgetDto } from '../../types/modular-engine';
import { getAnnualBudgetColumns } from './costAccountingColumns';

interface CostAccountingAnnualBudgetTabProps {
  loading: boolean;
  annualBudgets: AnnualBudgetDto[];
  onNewBudget: () => void;
  onExecuteBudget: (b: AnnualBudgetDto) => void;
}

export const CostAccountingAnnualBudgetTab: React.FC<CostAccountingAnnualBudgetTabProps> = ({
  loading,
  annualBudgets,
  onNewBudget,
  onExecuteBudget,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getAnnualBudgetColumns(onExecuteBudget), [onExecuteBudget]);

  return (
    <VortexBlockShell
      title={t('Matriz de Presupuesto Anual Contable')}
      subtitle="Programación mensualizada por cuenta contable y monitoreo de variaciones presupuestales"
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewBudget}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Nueva Partida Presupuestal
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : annualBudgets.length === 0 ? (
        <VortexEmptyState
          title="No hay partidas presupuestales para este ejercicio"
          description="Configure el presupuesto anual por cuenta contable para dar seguimiento al gasto operativo."
          actionLabel="Crear Partida Presupuestal"
          onAction={onNewBudget}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={annualBudgets}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
