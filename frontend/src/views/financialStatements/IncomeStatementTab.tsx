import React from 'react';
import {
  VortexBlockShell,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import { FinancialStatementReportResultDto } from './types';

interface IncomeStatementTabProps {
  incomeReport: FinancialStatementReportResultDto | null;
}

export const IncomeStatementTab: React.FC<IncomeStatementTabProps> = ({ incomeReport }) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <VortexBlockShell
        businessRulesKey="treasury"
        title={incomeReport?.statementName || 'Estado de Resultados'}
        subtitle={`${incomeReport?.periodLabel || 'Ejercicio 2026'} · Contador: ${
          incomeReport?.accountantName || '—'
        } (${incomeReport?.professionalLicense || '—'})`}
        headerExtra={
          <div className="flex items-center gap-2">
            {incomeReport?.approvalSealSha256 && (
              <VortexCopyChip
                value={incomeReport.approvalSealSha256}
                label={`Sello Auditoría: ${incomeReport.approvalSealSha256.substring(0, 10)}...`}
              />
            )}
            <VortexStatusBadge status="SUCCESS" labelOverride="NIF B-3 AUDITADO" />
          </div>
        }
      >
        {incomeReport?.sections.map((sec) => (
          <div key={sec.sectionId} className="mb-6 last:mb-0">
            <div className="flex items-center justify-between pb-2 mb-3 border-b border-[color:var(--vtx-borderDefault)]">
              <h3 className="text-sm font-bold tracking-wider text-[color:var(--vtx-semanticCryoText)] uppercase">
                {sec.sectionTitle}
              </h3>
              <div className="flex items-center gap-4 text-xs font-semibold">
                <span className="text-[color:var(--vtx-textMuted)]">Total Mes Actual:</span>
                <span className="text-[var(--vtx-textPrimary)] text-sm">
                  ${sec.sectionTotalCurrentMonthMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
                <span className="text-[color:var(--vtx-textMuted)] ml-2">Total Acumulado:</span>
                <span className="text-[color:var(--vtx-semanticOkText)] text-sm">
                  ${sec.sectionTotalYearToDateMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
            </div>

            <VortexDataTable className="w-full text-xs text-left">
              <thead className="bg-[color:var(--vtx-bgElevated)] text-[color:var(--vtx-textPrimary)]">
                <tr>
                  <th className="py-2 px-3">{t('Cuenta')}</th>
                  <th className="py-2 px-3">Concepto / Nombre de Cuenta</th>
                  <th className="py-2 px-3 text-right">Mes Real</th>
                  <th className="py-2 px-3 text-right">Mes Presupuesto</th>
                  <th className="py-2 px-3 text-right">Variación $</th>
                  <th className="py-2 px-3 text-right">Variación %</th>
                  <th className="py-2 px-3 text-right">Acumulado Real</th>
                  <th className="py-2 px-3 text-right">Acumulado Ppto</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[color:var(--vtx-textPrimary)]">
                {sec.lineItems.map((item, idx) => (
                  <tr key={idx} className="hover:bg-[color:var(--vtx-bgElevated)] transition-colors">
                    <td className="py-2 px-3 font-mono text-[color:var(--vtx-semanticCryoText)]">{item.accountCode}</td>
                    <td className="py-2 px-3 font-medium text-[color:var(--vtx-textPrimary)]">{item.accountName}</td>
                    <td className="py-2 px-3 text-right font-semibold">
                      ${item.currentMonthActualMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </td>
                    <td className="py-2 px-3 text-right text-[color:var(--vtx-textMuted)]">
                      ${item.currentMonthBudgetMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </td>
                    <td
                      className={`py-2 px-3 text-right font-semibold ${
                        item.currentMonthVarianceMxn >= 0
                          ? 'text-[color:var(--vtx-semanticOkText)]'
                          : 'text-[color:var(--vtx-semanticCritText)]'
                      }`}
                    >
                      ${item.currentMonthVarianceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </td>
                    <td
                      className={`py-2 px-3 text-right ${
                        item.currentMonthVariancePercent >= 0
                          ? 'text-[color:var(--vtx-semanticOkText)]'
                          : 'text-[color:var(--vtx-semanticCritText)]'
                      }`}
                    >
                      {item.currentMonthVariancePercent}%
                    </td>
                    <td className="py-2 px-3 text-right font-semibold text-[color:var(--vtx-textPrimary)]">
                      ${item.yearToDateActualMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </td>
                    <td className="py-2 px-3 text-right text-[color:var(--vtx-textMuted)]">
                      ${item.yearToDateBudgetMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </td>
                  </tr>
                ))}
              </tbody>
            </VortexDataTable>
          </div>
        ))}

        <div className="mt-6 pt-4 border-t border-[color:var(--vtx-borderDefault)] bg-[color:var(--vtx-bgElevated)] p-4 rounded-lg flex flex-wrap items-center justify-between gap-4">
          <div>
            <span className="text-xs text-[color:var(--vtx-textMuted)]">Leyenda Oficial:</span>
            <p className="text-xs text-[color:var(--vtx-textPrimary)] italic">{incomeReport?.reportLegend}</p>
          </div>
          <div className="flex items-center gap-6">
            <div>
              <span className="text-xs text-[color:var(--vtx-textMuted)] block">Utilidad Bruta</span>
              <span className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)]">
                ${incomeReport?.grossProfitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div>
              <span className="text-xs text-[color:var(--vtx-textMuted)] block">Utilidad de Operación</span>
              <span className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)]">
                ${incomeReport?.operatingIncomeMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div>
              <span className="text-xs text-[color:var(--vtx-textMuted)] block">Utilidad Neta del Ejercicio</span>
              <span className="text-base font-extrabold text-[color:var(--vtx-semanticOkText)]">
                ${incomeReport?.netIncomeMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
