import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { CommercialPricingQuotationDto } from '../../types/modular-engine';

interface CommercialPricingPipelineTabProps {
  tokens: any;
  quotations: CommercialPricingQuotationDto[];
  onEvaluateApproval: (q: CommercialPricingQuotationDto) => void;
  onConvertToAgreement: (q: CommercialPricingQuotationDto) => void;
}

export const CommercialPricingPipelineTab: React.FC<CommercialPricingPipelineTabProps> = ({
  tokens,
  quotations,
  onEvaluateApproval,
  onConvertToAgreement,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        {/* Col 1 */}
        <div
          className="p-4 rounded-xl border"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
        >
          <div
            className="flex items-center justify-between pb-2 border-b"
            style={{ borderColor: tokens.borderDefault }}
          >
            <span className="font-bold text-xs uppercase" style={{ color: tokens.textSecondary }}>
              1. Negociación / Borrador
            </span>
            <span
              className="text-xs px-2 py-0.5 rounded-full font-bold border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              {quotations.filter((q) => q.status === 'Draft' || q.status === 'Calculated').length}
            </span>
          </div>
          <div className="mt-3 space-y-2">
            {quotations
              .filter((q) => q.status === 'Draft' || q.status === 'Calculated')
              .map((q) => (
                <div
                  key={q.id}
                  className="p-3 rounded-lg border space-y-1"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                  }}
                >
                  <div className="flex justify-between items-center text-xs">
                    <span className="font-bold" style={{ color: tokens.accentPrimary }}>
                      {q.quotationFolio}
                    </span>
                    <span className="font-mono" style={{ color: tokens.textPrimary }}>
                      ${q.totalFreightOffered.toLocaleString('es-MX')} {q.currency}
                    </span>
                  </div>
                  <p className="text-xs font-semibold truncate" style={{ color: tokens.textPrimary }}>
                    {q.customerName}
                  </p>
                  <p className="text-xs truncate" style={{ color: tokens.textMuted }}>
                    {q.originLocationName} → {q.destinationLocationName}
                  </p>
                </div>
              ))}
          </div>
        </div>

        {/* Col 2 */}
        <div
          className="p-4 rounded-xl border"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.semanticWarnBorder,
          }}
        >
          <div
            className="flex items-center justify-between pb-2 border-b"
            style={{ borderColor: tokens.semanticWarnBorder }}
          >
            <span className="font-bold text-xs uppercase" style={{ color: tokens.semanticWarnText }}>
              2. Revisión de Margen
            </span>
            <span
              className="text-xs px-2 py-0.5 rounded-full font-bold"
              style={{
                backgroundColor: tokens.semanticWarnBg,
                color: tokens.semanticWarnText,
              }}
            >
              {quotations.filter((q) => q.status === 'PendingMarginApproval').length}
            </span>
          </div>
          <div className="mt-3 space-y-2">
            {quotations
              .filter((q) => q.status === 'PendingMarginApproval')
              .map((q) => (
                <div
                  key={q.id}
                  className="p-3 rounded-lg border space-y-1"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.semanticWarnBorder,
                  }}
                >
                  <div className="flex justify-between items-center text-xs">
                    <span className="font-bold" style={{ color: tokens.semanticWarnText }}>
                      {q.quotationFolio}
                    </span>
                    <span className="font-bold" style={{ color: tokens.semanticWarnText }}>
                      {q.quotedMarginPercent.toFixed(1)}%
                    </span>
                  </div>
                  <p className="text-xs font-semibold truncate" style={{ color: tokens.textPrimary }}>
                    {q.customerName}
                  </p>
                  <VortexButton
                    size="xs"
                    variant="primary"
                    className="w-full mt-2"
                    onClick={() => onEvaluateApproval(q)}
                  >
                    Evaluar Dictamen
                  </VortexButton>
                </div>
              ))}
          </div>
        </div>

        {/* Col 3 */}
        <div
          className="p-4 rounded-xl border"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
        >
          <div
            className="flex items-center justify-between pb-2 border-b"
            style={{ borderColor: tokens.borderDefault }}
          >
            <span className="font-bold text-xs uppercase" style={{ color: tokens.textSecondary }}>
              3. Aprobada / Negociación
            </span>
            <span
              className="text-xs px-2 py-0.5 rounded-full font-bold border"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textPrimary,
              }}
            >
              {quotations.filter((q) => q.status === 'Approved' || q.status === 'SentToCustomer').length}
            </span>
          </div>
          <div className="mt-3 space-y-2">
            {quotations
              .filter((q) => q.status === 'Approved' || q.status === 'SentToCustomer')
              .map((q) => (
                <div
                  key={q.id}
                  className="p-3 rounded-lg border space-y-1"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                  }}
                >
                  <div className="flex justify-between items-center text-xs">
                    <span className="font-bold" style={{ color: tokens.accentPrimary }}>
                      {q.quotationFolio}
                    </span>
                    <span className="text-xs" style={{ color: tokens.textMuted }}>
                      
                      {t('Vence:')} {new Date(q.expirationDateUtc).toLocaleDateString()}
                    </span>
                  </div>
                  <p className="text-xs font-semibold truncate" style={{ color: tokens.textPrimary }}>
                    {q.customerName}
                  </p>
                  <p className="text-xs font-mono" style={{ color: tokens.textMuted }}>
                    ${q.totalFreightOffered.toLocaleString('es-MX')} {q.currency}
                  </p>
                  <VortexButton
                    size="xs"
                    variant="secondary"
                    className="w-full mt-2"
                    onClick={() => onConvertToAgreement(q)}
                  >
                    Cerrar y Convertir Convenio
                  </VortexButton>
                </div>
              ))}
          </div>
        </div>

        {/* Col 4 */}
        <div
          className="p-4 rounded-xl border"
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.semanticOkBorder,
          }}
        >
          <div
            className="flex items-center justify-between pb-2 border-b"
            style={{ borderColor: tokens.semanticOkBorder }}
          >
            <span className="font-bold text-xs uppercase" style={{ color: tokens.semanticOkText }}>
              4. Cerradas / Ganadas
            </span>
            <span
              className="text-xs px-2 py-0.5 rounded-full font-bold"
              style={{
                backgroundColor: tokens.semanticOkBg,
                color: tokens.semanticOkText,
              }}
            >
              {quotations.filter((q) => q.status === 'AcceptedByCustomer' || q.status === 'ConvertedToAgreement').length}
            </span>
          </div>
          <div className="mt-3 space-y-2">
            {quotations
              .filter((q) => q.status === 'AcceptedByCustomer' || q.status === 'ConvertedToAgreement')
              .map((q) => (
                <div
                  key={q.id}
                  className="p-3 rounded-lg border space-y-1"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.semanticOkBorder,
                  }}
                >
                  <div className="flex justify-between items-center text-xs">
                    <span className="font-bold" style={{ color: tokens.semanticOkText }}>
                      {q.quotationFolio}
                    </span>
                    <span className="text-xs font-bold" style={{ color: tokens.semanticOkText }}>
                      {q.quotedMarginPercent.toFixed(1)}%
                    </span>
                  </div>
                  <p className="text-xs font-semibold truncate" style={{ color: tokens.textPrimary }}>
                    {q.customerName}
                  </p>
                  {q.convertedToAgreementCode && (
                    <span
                      className="inline-block text-[10px] px-1.5 py-0.5 rounded font-mono font-bold border"
                      style={{
                        backgroundColor: tokens.bgSubtle,
                        borderColor: tokens.borderDefault,
                        color: tokens.textPrimary,
                      }}
                    >
                      {q.convertedToAgreementCode}
                    </span>
                  )}
                </div>
              ))}
          </div>
        </div>
      </div>
    </div>
  );
};
