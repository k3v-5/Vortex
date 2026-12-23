import React from 'react';
import { ShieldCheck } from 'lucide-react';
import { VortexDataTable } from '../../components/vortex';
import { CashFlowForecastProjection } from '../../types/modular-engine';
import { createWeeklyBreakdownColumns, createForecastColumns } from './bankReconciliationColumns';

interface BankReconciliationCashFlowTabProps {
  tokens: any;
  cashFlowProjection: CashFlowForecastProjection | null;
}

export const BankReconciliationCashFlowTab: React.FC<BankReconciliationCashFlowTabProps> = ({
  tokens,
  cashFlowProjection,
}) => {
  if (!cashFlowProjection) return null;

  const weeklyColumns = createWeeklyBreakdownColumns(tokens);
  const forecastColumns = createForecastColumns(tokens);

  return (
    <div className="space-y-6">
      <div
        className="p-4 rounded-[6px] border flex items-start gap-3.5 text-xs"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
          color: tokens.textPrimary,
        }}
      >
        <ShieldCheck className="w-6 h-6 shrink-0 mt-0.5" style={{ color: tokens.accentPrimary }} />
        <div className="space-y-1">
          <div className="font-bold text-sm">
            Determinación Estratégica de Liquidez: {cashFlowProjection.globalLiquidityStatus}
          </div>
          <p style={{ color: tokens.textSecondary }}>{cashFlowProjection.liquidityAlertMessage}</p>
          <div className="mt-2 text-xs font-semibold flex items-center gap-4">
            <span>Reserva Mínima: ${cashFlowProjection.minimumRequiredReserveMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>
            <span>Saldo Final Proyectado: ${cashFlowProjection.finalProjectedBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>
          </div>
        </div>
      </div>

      <div
        className="border rounded-[6px] overflow-hidden"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div
          className="p-3 border-b font-semibold text-xs flex justify-between items-center"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          <span>Proyección Semanal Consolidada de Flujo de Caja (Horizonte de 4 Semanas)</span>
          <span className="text-[11px]" style={{ color: tokens.textSecondary }}>Modelo Continuo de Tesorería</span>
        </div>

        <VortexDataTable
          tokens={tokens}
          data={cashFlowProjection.weeklyBreakdown}
          rowKey="weekNumber"
          columns={weeklyColumns}
        />
      </div>

      <div
        className="border rounded-[6px] overflow-hidden"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div
          className="p-3 border-b font-semibold text-xs"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          Detalle de Partidas Proyectadas de Tesorería ({cashFlowProjection.forecastItems.length})
        </div>

        <VortexDataTable
          tokens={tokens}
          data={cashFlowProjection.forecastItems}
          rowKey="id"
          columns={forecastColumns}
        />
      </div>
    </div>
  );
};
