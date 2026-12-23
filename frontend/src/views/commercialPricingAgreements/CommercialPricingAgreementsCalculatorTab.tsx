import React from 'react';
import { Calculator, DollarSign, TrendingUp } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexStatusBadge,
  useVortexTheme,
} from '../../components/vortex';
import {
  QuoteCalculationRequestPayload,
  QuoteCalculationResultDto,
} from '../../types/modular-engine';

interface CommercialPricingAgreementsCalculatorTabProps {
  quotePayload: QuoteCalculationRequestPayload;
  setQuotePayload: React.Dispatch<
    React.SetStateAction<QuoteCalculationRequestPayload>
  >;
  quoteResult: QuoteCalculationResultDto | null;
  calculatingQuote: boolean;
  onCalculateQuote: () => void;
}

export const CommercialPricingAgreementsCalculatorTab: React.FC<
  CommercialPricingAgreementsCalculatorTabProps
> = ({
  quotePayload,
  setQuotePayload,
  quoteResult,
  calculatingQuote,
  onCalculateQuote,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <div
        className="rounded-lg border p-6 space-y-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div
          className="flex items-center gap-2 border-b pb-3"
          style={{ borderColor: tokens.borderDefault }}
        >
          <Calculator className="h-5 w-5" style={{ color: tokens.accentPrimary }} />
          <h2 className="text-lg font-bold" style={{ color: tokens.textPrimary }}>
            Parámetros de Ruta y Condiciones
          </h2>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Distancia Total (Km)
            </label>
            <VortexInput
              type="number"
              value={quotePayload.distanceKm}
              onChange={(val) =>
                setQuotePayload({ ...quotePayload, distanceKm: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Precio por Km Base ($)
            </label>
            <VortexInput
              type="number"
              step="0.5"
              value={quotePayload.customPricePerKm}
              onChange={(val) =>
                setQuotePayload({ ...quotePayload, customPricePerKm: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Tipo de Viaje
            </label>
            <VortexSelect
              value={quotePayload.travelType}
              onChange={(val) => setQuotePayload({ ...quotePayload, travelType: val })}
              options={[
                { value: 'LOCAL', label: 'Local' },
                { value: 'FORANEO', label: 'Foráneo' },
                { value: 'CIRCUITO', label: 'Circuito Dedicado' },
                { value: 'TRANSFRONTERIZO', label: 'Transfronterizo' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Modalidad de Unidad
            </label>
            <VortexSelect
              value={quotePayload.tripModality}
              onChange={(val) => setQuotePayload({ ...quotePayload, tripModality: val })}
              options={[
                { value: 'SENCILLO', label: 'Sencillo (1 Remolque)' },
                { value: 'FULL_DOBLE', label: 'Full / Doble Articulado' },
                { value: 'TORTON', label: 'Torton' },
                { value: 'RABON', label: 'Rabón' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Costo Maniobra Carga ($)
            </label>
            <VortexInput
              type="number"
              value={quotePayload.loadingCost}
              onChange={(val) =>
                setQuotePayload({ ...quotePayload, loadingCost: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Costo Maniobra Descarga ($)
            </label>
            <VortexInput
              type="number"
              value={quotePayload.unloadingCost}
              onChange={(val) =>
                setQuotePayload({ ...quotePayload, unloadingCost: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Recargo Combustible (FSC %)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={quotePayload.fuelSurchargePercentage}
              onChange={(val) =>
                setQuotePayload({
                  ...quotePayload,
                  fuelSurchargePercentage: parseFloat(val) || 0,
                })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Descuento Comercial Solicitado (%)
            </label>
            <VortexInput
              type="number"
              step="0.5"
              value={quotePayload.requestedDiscountPercentage}
              onChange={(val) =>
                setQuotePayload({
                  ...quotePayload,
                  requestedDiscountPercentage: parseFloat(val) || 0,
                })
              }
            />
          </div>
        </div>

        <div className="pt-2">
          <VortexButton
            variant="primary"
            onClick={onCalculateQuote}
            loading={calculatingQuote} disabled={calculatingQuote}
          >
            <TrendingUp className="w-4 h-4 mr-1.5" />
            {calculatingQuote ? 'Calculando Matriz...' : 'Calcular Cotización Integral'}
          </VortexButton>
        </div>
      </div>

      <div
        className="rounded-lg border p-6 space-y-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <div
          className="flex items-center justify-between border-b pb-3"
          style={{ borderColor: tokens.borderDefault }}
        >
          <div className="flex items-center gap-2">
            <DollarSign className="h-5 w-5" style={{ color: tokens.semanticOkText }} />
            <h2 className="text-lg font-bold" style={{ color: tokens.textPrimary }}>
              Desglose Económico de Cotización
            </h2>
          </div>
          {quoteResult && (
            <VortexStatusBadge
              status={quoteResult.requiresDualApproval ? 'WARN' : 'OK'}
              labelOverride={
                quoteResult.requiresDualApproval
                  ? 'Requiere Doble Aprobación'
                  : 'Aprobación Comercial Estándar'
              }
            />
          )}
        </div>

        {!quoteResult ? (
          <div className="py-12 text-center" style={{ color: tokens.textMuted }}>
            Haga clic en "Calcular Cotización Integral" para proyectar costos, flete neto y margen operativo.
          </div>
        ) : (
          <div className="space-y-3">
            <div
              className="flex justify-between py-1.5 border-b text-sm"
              style={{ borderColor: tokens.borderDefault }}
            >
              <span style={{ color: tokens.textSecondary }}>Kilómetros Facturables:</span>
              <span className="font-semibold" style={{ color: tokens.textPrimary }}>
                {quoteResult.effectiveKmCharged} km
              </span>
            </div>
            <div
              className="flex justify-between py-1.5 border-b text-sm"
              style={{ borderColor: tokens.borderDefault }}
            >
              <span style={{ color: tokens.textSecondary }}>Flete Base Proyectado:</span>
              <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
                ${quoteResult.baseFreightSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div
              className="flex justify-between py-1.5 border-b text-sm"
              style={{ borderColor: tokens.borderDefault }}
            >
              <span style={{ color: tokens.textSecondary }}>Costos de Maniobras / Carga:</span>
              <span className="font-mono" style={{ color: tokens.textPrimary }}>
                ${quoteResult.extraCostsSubtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div
              className="flex justify-between py-1.5 border-b text-sm"
              style={{ borderColor: tokens.borderDefault }}
            >
              <span style={{ color: tokens.textSecondary }}>Recargo Diésel (FSC):</span>
              <span className="font-mono" style={{ color: tokens.textPrimary }}>
                ${quoteResult.fuelSurchargeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            {quoteResult.discountAmount > 0 && (
              <div
                className="flex justify-between py-1.5 border-b text-sm"
                style={{ borderColor: tokens.borderDefault, color: tokens.semanticWarnText }}
              >
                <span>Descuento Otorgado:</span>
                <span className="font-mono">
                  -${quoteResult.discountAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
            )}
            <div
              className="flex justify-between py-1.5 border-b text-sm font-semibold"
              style={{ borderColor: tokens.borderDefault }}
            >
              <span style={{ color: tokens.textPrimary }}>Subtotal Antes de IVA:</span>
              <span className="font-mono" style={{ color: tokens.textPrimary }}>
                ${quoteResult.subtotalBeforeVat.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div
              className="flex justify-between py-1.5 border-b text-sm"
              style={{ borderColor: tokens.borderDefault, color: tokens.textMuted }}
            >
              <span>IVA Trasladado (16%):</span>
              <span className="font-mono">
                ${quoteResult.vatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
            <div
              className="flex justify-between py-3 border-t-2 text-base font-bold"
              style={{ borderColor: tokens.borderDefault, color: tokens.textPrimary }}
            >
              <span>Total Oferta Comercial:</span>
              <span className="font-mono text-xl" style={{ color: tokens.accentPrimary }}>
                ${quoteResult.totalQuoteAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </span>
            </div>

            <div
              className="p-3 rounded-lg border flex items-center justify-between"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Margen Operativo Estimado:
              </span>
              <span
                className="text-base font-bold"
                style={{
                  color:
                    quoteResult.estimatedProfitMarginPercentage >= 18
                      ? tokens.semanticOkText
                      : quoteResult.estimatedProfitMarginPercentage >= 15
                      ? tokens.semanticWarnText
                      : tokens.semanticCritText,
                }}
              >
                {quoteResult.estimatedProfitMarginPercentage.toFixed(2)}%
              </span>
            </div>

            {quoteResult.approvalJustification && (
              <p className="text-xs italic" style={{ color: tokens.textMuted }}>
                Nota de Gobernanza: {quoteResult.approvalJustification}
              </p>
            )}
          </div>
        )}
      </div>
    </div>
  );
};
