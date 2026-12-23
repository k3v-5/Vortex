import React from 'react';
import {
  Calculator,
  RefreshCw,
  Fuel,
  Clock,
  Shield,
} from 'lucide-react';
import {
  VortexStatusBadge,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { VortexThemeTokens } from '../../components/vortex/vortex-tokens';
import {
  CommercialQuotationInputPayload,
  FreightQuotationResultDto,
} from '../../types/modular-engine';

interface CommercialAgreementsQuotationsTabProps {
  tokens: VortexThemeTokens;
  quoteInput: CommercialQuotationInputPayload;
  setQuoteInput: React.Dispatch<React.SetStateAction<CommercialQuotationInputPayload>>;
  quoteResult: FreightQuotationResultDto | null;
  calculatingQuote: boolean;
}

export const CommercialAgreementsQuotationsTab: React.FC<CommercialAgreementsQuotationsTabProps> = ({
  tokens,
  quoteInput,
  setQuoteInput,
  quoteResult,
  calculatingQuote,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
      {/* Left Column: Form */}
      <div
        className="lg:col-span-7 rounded-2xl p-6 space-y-4"
        style={{
          background: tokens.bgElevated,
          border: `1px solid ${tokens.borderDefault}`,
        }}
      >
        <div
          className="flex items-center justify-between pb-3"
          style={{ borderBottom: `1px solid ${tokens.borderDefault}` }}
        >
          <div className="flex items-center gap-2">
            <Calculator className="w-5 h-5" style={{ color: tokens.accentPrimary }} />
            <h3 className="text-base font-bold" style={{ color: tokens.textPrimary }}>
              Parámetros de la Cotización de Flete
            </h3>
          </div>
          <span className="text-xs" style={{ color: tokens.textMuted }}>Cálculo dinámico en tiempo real</span>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Corredor / Ruta
            </label>
            <VortexInput
              size="sm"
              value={quoteInput.corridorOrRoute}
              onChange={(val) => setQuoteInput({ ...quoteInput, corridorOrRoute: val })}
              placeholder="ej. NUEVO LAREDO - QUERETARO"
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              
              {t('Configuración Vehicular')}
            </label>
            <VortexSelect
              size="sm"
              value={quoteInput.vehicleConfiguration}
              onChange={(val) => setQuoteInput({ ...quoteInput, vehicleConfiguration: val })}
              options={[
                { value: 'FULL_DOBLE_ARTICULADO', label: 'FULL Doble Articulado' },
                { value: 'SENCILLO_53', label: "Sencillo Caja Seca 53'" },
                { value: 'PLATAFORMA', label: "Plataforma 48'/53'" },
                { value: 'REFRIGERADO', label: 'Refrigerado Thermo' },
              ]}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Tarifa Flete Base ($)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.baseFreightRate)}
              onChange={(val) => setQuoteInput({ ...quoteInput, baseFreightRate: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Distancia de Ruta (kms)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.distanceKm)}
              onChange={(val) => setQuoteInput({ ...quoteInput, distanceKm: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Casetas de Peaje IAVE ($)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.tollsAmount)}
              onChange={(val) => setQuoteInput({ ...quoteInput, tollsAmount: parseFloat(val) || 0 })}
            />
          </div>

          <div className="flex items-center pt-6">
            <VortexCheckbox
              checked={quoteInput.tollsIncludedInBaseRate}
              onChange={(checked) => setQuoteInput({ ...quoteInput, tollsIncludedInBaseRate: checked })}
              label="Casetas incluidas en la tarifa base"
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Precio Actual Diésel ($/lt)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.currentDieselPrice)}
              onChange={(val) => setQuoteInput({ ...quoteInput, currentDieselPrice: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Precio Base Diésel de Contrato ($/lt)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.baseDieselPrice)}
              onChange={(val) => setQuoteInput({ ...quoteInput, baseDieselPrice: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Horas de Estadía Solicitadas
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.layoverHours)}
              onChange={(val) => setQuoteInput({ ...quoteInput, layoverHours: parseInt(val, 10) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textPrimary }}>
              Costo Operativo Estimado ($)
            </label>
            <VortexInput
              type="number"
              size="sm"
              value={String(quoteInput.estimatedOperatingCost)}
              onChange={(val) => setQuoteInput({ ...quoteInput, estimatedOperatingCost: parseFloat(val) || 0 })}
            />
          </div>
        </div>

        <div className="pt-2">
          <VortexCheckbox
            checked={quoteInput.requiresArmedEscort}
            onChange={(checked) => setQuoteInput({ ...quoteInput, requiresArmedEscort: checked })}
            label="Solicitar Custodia Armada Preventiva (Protocolo de Seguridad)"
          />
        </div>
      </div>

      {/* Right Column: Breakdown */}
      <div
        className="lg:col-span-5 rounded-2xl p-6 shadow-sm flex flex-col justify-between"
        style={{
          background: tokens.bgElevated,
          border: `1px solid ${tokens.borderDefault}`,
        }}
      >
        <div>
          <div
            className="flex items-center justify-between pb-3"
            style={{ borderBottom: `1px solid ${tokens.borderDefault}` }}
          >
            <h3 className="text-base font-bold" style={{ color: tokens.textPrimary }}>
              Desglose Comercial y Fiscal
            </h3>
            {calculatingQuote ? (
              <RefreshCw className="w-4 h-4 animate-spin" style={{ color: tokens.accentPrimary }} />
            ) : (
              <VortexStatusBadge status="CRYO" labelOverride={quoteResult?.currency || 'MXN'} />
            )}
          </div>

          {quoteResult ? (
            <div className="space-y-3 mt-4 text-sm">
              <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                <span>Flete Base Pactado:</span>
                <span className="font-semibold" style={{ color: tokens.textPrimary }}>
                  ${quoteResult.baseFreightRate.toLocaleString()}
                </span>
              </div>

              <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                <span>Casetas IAVE Facturables:</span>
                <span>
                  ${quoteResult.tollsBillableAmount.toLocaleString()}
                  {quoteResult.tollsIncludedInBaseRate ? ' (Incluidas $0)' : ''}
                </span>
              </div>

              <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                <span className="flex items-center gap-1">
                  <Fuel className="w-3.5 h-3.5" style={{ color: tokens.semanticWarnText }} />
                  FSC Combustible ({quoteResult.fuelSurchargePercentage.toFixed(2)}%):
                </span>
                <span className="font-medium" style={{ color: tokens.semanticWarnText }}>
                  +${quoteResult.fuelSurchargeAmount.toLocaleString()}
                </span>
              </div>

              <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                <span className="flex items-center gap-1">
                  <Clock className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
                  Estadías ({quoteResult.layoverBillableHours} hrs de {quoteResult.layoverHoursRequested}h):
                </span>
                <span className="font-medium" style={{ color: tokens.accentPrimary }}>
                  +${quoteResult.layoverTotalCharge.toLocaleString()}
                </span>
              </div>

              {quoteResult.armedEscortCharge > 0 && (
                <div className="flex justify-between" style={{ color: tokens.textMuted }}>
                  <span className="flex items-center gap-1" style={{ color: tokens.semanticOkText }}>
                    <Shield className="w-3.5 h-3.5" />
                    Custodia Armada:
                  </span>
                  <span className="font-medium" style={{ color: tokens.semanticOkText }}>
                    +${quoteResult.armedEscortCharge.toLocaleString()}
                  </span>
                </div>
              )}

              <div
                className="pt-2 flex justify-between font-bold"
                style={{
                  borderTop: `1px solid ${tokens.borderDefault}`,
                  color: tokens.textPrimary,
                }}
              >
                <span>Subtotal antes de Impuestos:</span>
                <span>${quoteResult.subtotalBeforeTax.toLocaleString()}</span>
              </div>

              <div className="flex justify-between text-xs" style={{ color: tokens.textMuted }}>
                <span>IVA ({(quoteResult.vatRate * 100).toFixed(0)}%):</span>
                <span>+${quoteResult.vatAmount.toLocaleString()}</span>
              </div>

              <div className="flex justify-between text-xs" style={{ color: tokens.textMuted }}>
                <span>Retención SAT ({(quoteResult.vatWithholdingRate * 100).toFixed(0)}%):</span>
                <span>-${quoteResult.vatWithholdingAmount.toLocaleString()}</span>
              </div>

              <div
                className="pt-3 flex justify-between text-lg font-extrabold"
                style={{
                  borderTop: `2px solid ${tokens.borderDefault}`,
                  color: tokens.accentPrimary,
                }}
              >
                <span>Total de Cotización:</span>
                <span>${quoteResult.totalQuotationAmount.toLocaleString()} {quoteResult.currency}</span>
              </div>

              <div
                className="mt-4 p-4 rounded-xl space-y-2"
                style={{
                  background: tokens.bgSurface,
                  border: `1px solid ${tokens.borderDefault}`,
                }}
              >
                <div className="flex justify-between items-center text-xs">
                  <span style={{ color: tokens.textMuted }}>Margen de Utilidad Proyectado:</span>
                  <span
                    className="font-bold text-sm font-mono"
                    style={{
                      color: quoteResult.projectedProfitMarginPercentage >= quoteResult.minimumRequiredProfitMargin
                        ? tokens.semanticOkText
                        : tokens.semanticCritText,
                    }}
                  >
                    {quoteResult.projectedProfitMarginPercentage.toFixed(2)}% (Mínimo: {quoteResult.minimumRequiredProfitMargin}%)
                  </span>
                </div>

                <div className="flex items-center gap-2 pt-1">
                  <VortexStatusBadge
                    status={quoteResult.requiresManagerAuthorization ? 'WARN' : 'OK'}
                    labelOverride={quoteResult.requiresManagerAuthorization ? 'Requiere Autorización de Dirección' : 'Autorización Automática Aprobada'}
                  />
                </div>

                <div className="text-xs italic pt-1" style={{ color: tokens.textMuted }}>
                  {quoteResult.summaryNotes}
                </div>
              </div>
            </div>
          ) : (
            <div className="py-12 text-center" style={{ color: tokens.textMuted }}>
              Calculando desglose comercial...
            </div>
          )}
        </div>

        <div
          className="pt-4 text-xs"
          style={{
            borderTop: `1px solid ${tokens.borderDefault}`,
            color: tokens.textMuted,
          }}
        >
          Política aplicada: <span className="font-semibold" style={{ color: tokens.textPrimary }}>{quoteResult?.policyApplied || 'En espera'}</span>
        </div>
      </div>
    </div>
  );
};
