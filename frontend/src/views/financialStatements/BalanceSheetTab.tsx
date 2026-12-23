import React from 'react';
import { VortexBlockShell, VortexStatusBadge } from '../../components/vortex';
import { FinancialStatementReportResultDto } from './types';

interface BalanceSheetTabProps {
  balanceReport: FinancialStatementReportResultDto | null;
}

export const BalanceSheetTab: React.FC<BalanceSheetTabProps> = ({ balanceReport }) => {
  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={balanceReport?.statementName || 'Balance General Contable'}
        subtitle={`Situación Financiera clasificada conforme a NIF B-6 · Autorizó: ${
          balanceReport?.authorizerName || '—'
        } (${balanceReport?.authorizerPosition || '—'})`}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexStatusBadge
              status={balanceReport?.isBalanced ? 'SUCCESS' : 'DANGER'}
              labelOverride={balanceReport?.isBalanced ? 'ECUACIÓN PATRIMONIAL CUADRADA' : 'DESCUADRE CONTABLE'}
            />
          </div>
        }
      >
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="space-y-4">
            <h3 className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)] uppercase border-b pb-2 border-[color:var(--vtx-borderDefault)]">
              ACTIVO TOTAL
            </h3>
            {balanceReport?.sections
              .filter((s) => s.sectionClassification.startsWith('ACTIVO'))
              .map((sec) => (
                <div
                  key={sec.sectionId}
                  className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-lg border border-[color:var(--vtx-borderDefault)]"
                >
                  <div className="flex justify-between items-center mb-2">
                    <span className="font-semibold text-xs text-[color:var(--vtx-textPrimary)]">{sec.sectionTitle}</span>
                    <span className="font-bold text-[color:var(--vtx-semanticCryoText)] text-sm">
                      ${sec.sectionTotalCurrentMonthMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                  <div className="space-y-1.5 text-xs text-[color:var(--vtx-textMuted)]">
                    {sec.lineItems.map((item, idx) => (
                      <div key={idx} className="flex justify-between">
                        <span>
                          <span className="font-mono text-[color:var(--vtx-textMuted)] mr-2">{item.accountCode}</span>
                          {item.accountName}
                        </span>
                        <span className="text-[color:var(--vtx-textPrimary)] font-medium">
                          ${item.currentMonthActualMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            <div className="p-3 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg flex justify-between items-center">
              <span className="font-bold text-sm text-[color:var(--vtx-semanticCryoText)]">SUMA DEL ACTIVO</span>
              <span className="text-base font-black text-[color:var(--vtx-semanticCryoText)]">
                ${balanceReport?.totalAssetsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
          </div>

          <div className="space-y-4">
            <h3 className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)] uppercase border-b pb-2 border-[color:var(--vtx-borderDefault)]">
              PASIVO Y CAPITAL CONTABLE
            </h3>
            {balanceReport?.sections
              .filter((s) => !s.sectionClassification.startsWith('ACTIVO'))
              .map((sec) => (
                <div
                  key={sec.sectionId}
                  className="bg-[color:var(--vtx-bgElevated)] p-4 rounded-lg border border-[color:var(--vtx-borderDefault)]"
                >
                  <div className="flex justify-between items-center mb-2">
                    <span className="font-semibold text-xs text-[color:var(--vtx-textPrimary)]">{sec.sectionTitle}</span>
                    <span className="font-bold text-[color:var(--vtx-semanticCryoText)] text-sm">
                      ${sec.sectionTotalCurrentMonthMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                  <div className="space-y-1.5 text-xs text-[color:var(--vtx-textMuted)]">
                    {sec.lineItems.map((item, idx) => (
                      <div key={idx} className="flex justify-between">
                        <span>
                          <span className="font-mono text-[color:var(--vtx-textMuted)] mr-2">{item.accountCode}</span>
                          {item.accountName}
                        </span>
                        <span className="text-[color:var(--vtx-textPrimary)] font-medium">
                          ${item.currentMonthActualMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            <div className="p-3 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg flex justify-between items-center">
              <span className="font-bold text-sm text-[color:var(--vtx-semanticCryoText)]">SUMA PASIVO + CAPITAL</span>
              <span className="text-base font-black text-[color:var(--vtx-semanticCryoText)]">
                ${(
                  (balanceReport?.totalLiabilitiesMxn || 0) + (balanceReport?.totalEquityMxn || 0)
                ).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
          </div>
        </div>
      </VortexBlockShell>
    </div>
  );
};
