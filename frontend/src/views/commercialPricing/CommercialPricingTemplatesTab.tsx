import React from 'react';
import { CommercialQuotationTemplateClauseDto } from '../../types/modular-engine';
import { useVortexI18n } from '../../components/vortex';

interface CommercialPricingTemplatesTabProps {
  tokens: any;
  clauses: CommercialQuotationTemplateClauseDto[];
}

export const CommercialPricingTemplatesTab: React.FC<CommercialPricingTemplatesTabProps> = ({
  tokens,
  clauses,
}) => {
  const { t } = useVortexI18n();
  return (
    <div
      className="p-6 rounded-xl border space-y-4"
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderDefault,
      }}
    >
      <div
        className="flex items-center justify-between pb-3 border-b"
        style={{ borderColor: tokens.borderDefault }}
      >
        <div>
          <h3 className="text-base font-bold" style={{ color: tokens.textPrimary }}>
            Cláusulas Contractuales & Plantillas PDF
          </h3>
          <p className="text-xs mt-1" style={{ color: tokens.textMuted }}>
            Textos legales y términos comerciales exportados automáticamente en las cotizaciones PDF para clientes.
          </p>
        </div>
        <span
          className="text-xs font-mono px-3 py-1 rounded-md border"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          {clauses.length} Cláusulas Parametrizadas
        </span>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {clauses.map((c) => (
          <div
            key={c.id}
            className="p-4 border rounded-lg space-y-2 transition-colors"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <div className="flex items-center justify-between">
              <span className="font-bold text-sm" style={{ color: tokens.textPrimary }}>
                {c.clauseTitle}
              </span>
              <span
                className="text-[10px] font-mono px-2 py-0.5 rounded border"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.accentPrimary,
                }}
              >
                {c.clauseCode}
              </span>
            </div>
            <p className="text-xs leading-relaxed" style={{ color: tokens.textSecondary }}>
              {c.clauseBodyText}
            </p>
            <div className="flex items-center space-x-2 pt-1 text-[11px]" style={{ color: tokens.textMuted }}>
              <span>{t('Orden:')} {c.displayOrder}</span>
              {c.isMandatoryForHazmat && (
                <span
                  className="px-1.5 py-0.5 rounded font-semibold border"
                  style={{
                    backgroundColor: tokens.semanticCritBg,
                    borderColor: tokens.semanticCritBorder,
                    color: tokens.semanticCritText,
                  }}
                >
                  Mandatorio HazMat
                </span>
              )}
              {c.isMandatoryForInternational && (
                <span
                  className="px-1.5 py-0.5 rounded font-semibold border"
                  style={{
                    backgroundColor: tokens.bgSubtle,
                    borderColor: tokens.borderDefault,
                    color: tokens.accentPrimary,
                  }}
                >
                  Binacional
                </span>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
