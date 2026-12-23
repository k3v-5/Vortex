import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { FinancialRatioAnalysisDto } from '../../types/modular-engine';
import { getFinancialRatioColumns } from './costAccountingColumns';

interface CostAccountingRatiosTabProps {
  loading: boolean;
  financialRatios: FinancialRatioAnalysisDto[];
  onCalculateRatios: () => void;
}

export const CostAccountingRatiosTab: React.FC<CostAccountingRatiosTabProps> = ({
  loading,
  financialRatios,
  onCalculateRatios,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getFinancialRatioColumns(), []);

  return (
    <VortexBlockShell
      title={t('Histórico de Razones Financieras y Salud Corporativa')}
      subtitle={t('Evaluación objetiva de liquidez, prueba ácida, margen operativo, apalancamiento y rentabilidad (ROA/ROE)')}
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onCalculateRatios}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Calcular Razones Financieras
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : financialRatios.length === 0 ? (
        <VortexEmptyState
          title="No hay razones financieras calculadas"
          description="Ejecute el análisis financiero del trimestre o mes para obtener la calificación de salud corporativa."
          actionLabel="Calcular Ahora"
          onAction={onCalculateRatios}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={financialRatios}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
