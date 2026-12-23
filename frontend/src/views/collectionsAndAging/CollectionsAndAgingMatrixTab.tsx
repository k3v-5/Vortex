import React from 'react';
import { AgingReportSummaryDto } from '../../types/modular-engine';

interface CollectionsAndAgingMatrixTabProps {
  tokens: any;
  agingSummary: AgingReportSummaryDto | null;
}

export const CollectionsAndAgingMatrixTab: React.FC<CollectionsAndAgingMatrixTabProps> = ({
  tokens,
  agingSummary,
}) => {
  if (!agingSummary) return null;

  return (
    <div
      className="p-6 rounded-2xl space-y-6"
      style={{
        background: tokens.bgElevated,
        border: `1px solid ${tokens.borderDefault}`,
      }}
    >
      <div>
        <h3 className="text-lg font-black" style={{ color: tokens.textPrimary }}>
          Distribución de Cartera por Cubetas de Vencimiento
        </h3>
        <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
          Corte al {new Date(agingSummary.asOfDateUtc).toLocaleString('es-MX')} &bull; Balance Total: ${agingSummary.totalPortfolioBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {agingSummary.buckets.map((b, idx) => (
          <div
            key={idx}
            className="p-4 rounded-xl flex flex-col justify-between"
            style={{
              background: tokens.bgSurface,
              border: `1px solid ${tokens.borderDefault}`,
            }}
          >
            <div>
              <div className="flex justify-between items-center mb-1">
                <span className="font-bold text-xs" style={{ color: tokens.textPrimary }}>{b.bucketDescription}</span>
                <span className="text-xs font-mono font-bold" style={{ color: tokens.textMuted }}>{b.percentageOfTotalPortfolio}%</span>
              </div>
              <div
                className="w-full h-2.5 rounded-full overflow-hidden mb-3"
                style={{ background: tokens.borderDefault }}
              >
                <div
                  className="h-full"
                  style={{
                    width: `${Math.min(b.percentageOfTotalPortfolio, 100)}%`,
                    background: b.bucket.startsWith('Corriente')
                      ? tokens.semanticOkText
                      : b.bucket === 'Vencido1a30'
                      ? tokens.semanticWarnText
                      : tokens.semanticCritText,
                  }}
                />
              </div>
              <h4 className="text-xl font-black font-mono" style={{ color: tokens.textPrimary }}>
                ${b.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </h4>
            </div>
            <span className="text-xs mt-2" style={{ color: tokens.textMuted }}>
              {b.invoicesCount} facturas en esta cubeta
            </span>
          </div>
        ))}
      </div>
    </div>
  );
};
