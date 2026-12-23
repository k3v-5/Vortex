import React, { useMemo } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import { CashFlowForecastScheduleDto } from '../../types/modular-engine';
import { getCashFlowForecastColumns } from './costAccountingColumns';

interface CostAccountingCashFlowTabProps {
  loading: boolean;
  cashFlowForecasts: CashFlowForecastScheduleDto[];
  onNewForecast: () => void;
  onReconcileForecast: (f: CashFlowForecastScheduleDto) => void;
}

export const CostAccountingCashFlowTab: React.FC<CostAccountingCashFlowTabProps> = ({
  loading,
  cashFlowForecasts,
  onNewForecast,
  onReconcileForecast,
}) => {
  const { t } = useVortexI18n();
  const columns = useMemo(() => getCashFlowForecastColumns(onReconcileForecast), [onReconcileForecast]);

  return (
    <VortexBlockShell
      title="Pronóstico y Calendario de Flujo de Efectivo"
      subtitle="Programación de compromisos de cobranza a clientes (CxC) y pagos a proveedores (CxP)"
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewForecast}
        >
          <PlusCircle className="w-4 h-4 mr-1.5" />
          Nuevo Compromiso de Flujo
        </VortexButton>
      }
    >
      {loading ? (
        <div className="p-12 flex justify-center">
          <VortexSpinner size="lg" />
        </div>
      ) : cashFlowForecasts.length === 0 ? (
        <VortexEmptyState
          title={t('No hay compromisos de flujo registrados')}
          description="Programe las fechas de pago y cobranza para proyectar el flujo de caja corporativo."
          actionLabel="Programar Flujo"
          onAction={onNewForecast}
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={cashFlowForecasts}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
