import React from 'react';
import type {
  ExtraordinaryExpenseDto,
  ExpenseConceptCatalogDto,
  ExtraordinaryExpensesSummaryDto,
} from './types';

interface AnalyticalReportTabProps {
  expenses: ExtraordinaryExpenseDto[];
  concepts: ExpenseConceptCatalogDto[];
  summary: ExtraordinaryExpensesSummaryDto | null;
}

export const AnalyticalReportTab: React.FC<AnalyticalReportTabProps> = ({
  expenses,
  concepts,
  summary,
}) => {
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm p-6 space-y-6">
      <div>
        <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Reporte Histórico y Analítica de Gastos Extraordinarios</h3>
        <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
          Consolidación analítica por concepto de gasto y distribución de viáticos.
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="p-5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider">Desglose por Concepto de Gasto</h4>
          <div className="space-y-3">
            {concepts.map((concept) => {
              const conceptExpenses = expenses.filter((e) => e.conceptId === concept.id);
              const totalAmount = conceptExpenses.reduce((acc, curr) => acc + curr.amount, 0);
              const percentage =
                summary && summary.totalExpensesAmount > 0
                  ? (totalAmount / summary.totalExpensesAmount) * 100
                  : 0;

              return (
                <div key={concept.id} className="space-y-1">
                  <div className="flex items-center justify-between text-xs font-semibold">
                    <span className="text-[var(--vtx-textSecondary)]">{concept.name} ({conceptExpenses.length})</span>
                    <span className="text-[var(--vtx-textPrimary)]">
                      ${totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} ({percentage.toFixed(1)}%)
                    </span>
                  </div>
                  <div className="w-full bg-[var(--vtx-bgSubtle)] rounded-full h-2 overflow-hidden">
                    <div
                      className="bg-[var(--vtx-semanticWarnText)] h-2 rounded-full transition-all"
                      style={{ width: `${Math.min(percentage, 100)}%` }}
                    />
                  </div>
                </div>
              );
            })}
          </div>
        </div>

        <div className="p-5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider">Políticas Vigentes del Módulo</h4>
          <div className="space-y-3 text-sm text-[var(--vtx-textSecondary)]">
            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
              <span className="font-semibold text-[var(--vtx-textPrimary)]">Tope de Auto-Aprobación: </span>
              <span className="text-[var(--vtx-semanticWarnText)] font-bold">Configurado por nivel de autorización y centro de costo</span>
            </div>
            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
              <span className="font-semibold text-[var(--vtx-textPrimary)]">Tolerancia en Conciliación CXP: </span>
              <span className="text-[var(--vtx-semanticOkText)] font-bold">Validación estricta de varianza en facturación contra vale</span>
            </div>
            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
              <span className="font-semibold text-[var(--vtx-textPrimary)]">Vínculo Obligatorio a Viaje: </span>
              <span className="text-[var(--vtx-semanticCryoText)] font-bold">Requerido para comprobación de ruta y liquidación de operador</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
