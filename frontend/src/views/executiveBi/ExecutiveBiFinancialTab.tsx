import React from 'react';
import { ExecutiveBiSummaryDto } from '../../types/modular-engine';
import { getHealthBadge } from './ExecutiveBiBadges';

interface ExecutiveBiFinancialTabProps {
  summary: ExecutiveBiSummaryDto | null;
}

export const ExecutiveBiFinancialTab: React.FC<ExecutiveBiFinancialTabProps> = ({ summary }) => {
  if (!summary) return null;
  const { financialHealth } = summary;

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase">
            Liquidez Corriente
          </span>
          <p className="text-2xl font-bold text-[color:var(--vtx-textPrimary)] mt-2">
            {financialHealth.currentRatio.toFixed(2)}
          </p>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">Activo Cir. / Pasivo Cir. (Meta &ge; 1.10)</p>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase">
            Prueba del Ácido
          </span>
          <p className="text-2xl font-bold text-[color:var(--vtx-textPrimary)] mt-2">
            {financialHealth.quickRatio.toFixed(2)}
          </p>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">(Activo - Inv.) / Pasivo</p>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase">
            Solvencia (Apalancamiento)
          </span>
          <p className="text-2xl font-bold text-[color:var(--vtx-textPrimary)] mt-2">
            {financialHealth.solvencyRatio.toFixed(2)}
          </p>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">Pasivo Total / Activo Total</p>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase">
            Margen Neto %
          </span>
          <p className="text-2xl font-bold text-[color:var(--vtx-textPrimary)] mt-2">
            {financialHealth.netProfitMarginPercentage.toFixed(1)}%
          </p>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">Utilidad Neta / Ingresos</p>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
          <span className="text-xs font-semibold text-[color:var(--vtx-textMuted)] uppercase">
            Capital de Trabajo
          </span>
          <p className="text-xl font-bold text-[color:var(--vtx-textPrimary)] mt-2">
            ${(financialHealth.workingCapital / 1000000).toFixed(2)}M
          </p>
          <p className="text-xs text-[color:var(--vtx-textMuted)] mt-1">MXN Neto Disponible</p>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm">
        <h3 className="font-semibold text-[color:var(--vtx-textPrimary)] mb-4">
          Desglose de Balance y Estado de Resultados
        </h3>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 text-sm">
          <div className="space-y-3 bg-[color:var(--vtx-bgSubtle)] p-4 rounded-lg">
            <h4 className="font-semibold text-[color:var(--vtx-textPrimary)] border-b border-[color:var(--vtx-borderDefault)] pb-2">
              Estructura de Balance
            </h4>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Activo Circulante:</span>
              <span className="font-mono font-semibold">
                ${financialHealth.currentAssets.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Inventarios Almacén:</span>
              <span className="font-mono font-semibold">
                ${financialHealth.inventoryAmount.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Activo Total:</span>
              <span className="font-mono font-semibold">
                ${financialHealth.totalAssets.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Pasivo Circulante:</span>
              <span className="font-mono font-semibold text-[color:var(--vtx-semanticCritText)]">
                ${financialHealth.currentLiabilities.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Pasivo Total:</span>
              <span className="font-mono font-semibold text-[color:var(--vtx-semanticCritText)]">
                ${financialHealth.totalLiabilities.toLocaleString()} MXN
              </span>
            </div>
          </div>

          <div className="space-y-3 bg-[color:var(--vtx-bgSubtle)] p-4 rounded-lg">
            <h4 className="font-semibold text-[color:var(--vtx-textPrimary)] border-b border-[color:var(--vtx-borderDefault)] pb-2">
              Estado de Rentabilidad
            </h4>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Ingresos Totales (Fletes):</span>
              <span className="font-mono font-semibold text-[color:var(--vtx-semanticOkText)]">
                ${financialHealth.totalRevenue.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Utilidad Neta Operativa:</span>
              <span className="font-mono font-semibold text-[color:var(--vtx-semanticCryoText)]">
                ${financialHealth.netIncome.toLocaleString()} MXN
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[color:var(--vtx-textSecondary)]">Semáforo de Salud Financiera:</span>
              <div>{getHealthBadge(financialHealth.healthStatus)}</div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
