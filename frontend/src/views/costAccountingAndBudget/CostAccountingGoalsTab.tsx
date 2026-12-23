import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { BudgetOperationalGoalDto } from '../../types/modular-engine';
import { getBudgetGoalColumns } from './costAccountingColumns';

interface CostAccountingGoalsTabProps {
  loading: boolean;
  budgetGoals: BudgetOperationalGoalDto[];
  onNewGoal: () => void;
}

export const CostAccountingGoalsTab: React.FC<CostAccountingGoalsTabProps> = ({
  loading,
  budgetGoals,
  onNewGoal,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getBudgetGoalColumns(), []);

  return (
    <VortexBlockShell
      title={t('Metas Operativas, Financieras y de Rendimiento')}
      subtitle={t('Fijación de objetivos anuales y mensuales (KM/L, viajes, toneladas, facturación)')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewGoal}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Fijar Nueva Meta
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : budgetGoals.length === 0 ? (
        <VortexEmptyState
          title={t('No hay metas operativas fijadas')}
          description="Defina metas de rendimiento de combustible, kilometraje o volumen para evaluar la productividad de flota."
          actionLabel="Crear Meta"
          onAction={onNewGoal}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={budgetGoals}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
