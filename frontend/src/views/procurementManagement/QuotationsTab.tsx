import React from 'react';
import {
  type VendorQuotationDto,
  VendorQuotationStatus,
} from './types';
import { VortexButton, useVortexI18n } from '../../components/vortex';

interface QuotationsTabProps {
  quotations: VendorQuotationDto[];
  onSelectQuotation: (id: number) => void;
}

export const QuotationsTab: React.FC<QuotationsTabProps> = ({
  quotations,
  onSelectQuotation,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
            Cuadro Comparativo de Cotizaciones
          </h2>
          <p className="text-xs text-[color:var(--vtx-textMuted)]">
            Selecciona la propuesta más competitiva para generar la orden de adjudicación.
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {quotations.length === 0 ? (
          <div className="col-span-3 p-8 text-center text-[color:var(--vtx-textMuted)] border rounded-xl">
            No hay cotizaciones disponibles para comparar.
          </div>
        ) : (
          quotations.map((quote) => (
            <div
              key={quote.id}
              className={`p-4 rounded-xl border bg-[var(--vtx-bgSurface)] bg-[color:var(--vtx-bgElevated)] shadow-sm space-y-3 ${
                quote.status === VendorQuotationStatus.Seleccionada
                  ? 'border-[color:var(--vtx-semanticOkBorder)] ring-2 ring-[color:var(--vtx-semanticOkText)]'
                  : quote.status === VendorQuotationStatus.Rechazada
                  ? 'opacity-60 border-[color:var(--vtx-borderDefault)]'
                  : 'border-[color:var(--vtx-borderDefault)]'
              }`}
            >
              <div className="flex justify-between items-start">
                <div>
                  <span className="font-mono text-xs text-[color:var(--vtx-textMuted)]">{quote.folio}</span>
                  <h3 className="font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)] text-base">
                    {quote.vendorName}
                  </h3>
                  <p className="text-xs text-[color:var(--vtx-textMuted)]">{quote.vendorRfc}</p>
                </div>
                {quote.status === VendorQuotationStatus.Seleccionada ? (
                  <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
                    Ganadora
                  </span>
                ) : quote.status === VendorQuotationStatus.Rechazada ? (
                  <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]">
                    Descalificada
                  </span>
                ) : (
                  <span className="px-2 py-0.5 text-xs font-semibold rounded-full bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
                    En Evaluación
                  </span>
                )}
              </div>

              <div className="grid grid-cols-2 gap-2 text-xs py-2 border-y border-[color:var(--vtx-borderDefault)]">
                <div>
                  <span className="text-[color:var(--vtx-textMuted)] block">Días de Entrega</span>
                  <span className="font-medium text-[color:var(--vtx-textPrimary)]">
                    {quote.deliveryDays} días hábiles
                  </span>
                </div>
                <div>
                  <span className="text-[color:var(--vtx-textMuted)] block">Condición Pago</span>
                  <span className="font-medium text-[color:var(--vtx-textPrimary)]">
                    {quote.paymentTerms}
                  </span>
                </div>
              </div>

              <div className="flex justify-between items-center pt-1">
                <div>
                  <span className="text-xs text-[color:var(--vtx-textMuted)] block">{t('Monto Total')}</span>
                  <span className="text-lg font-bold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
                    ${quote.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {quote.currency}
                  </span>
                </div>

                {quote.status === VendorQuotationStatus.EnRevision && (
                  <VortexButton
                    variant="primary"
                    size="sm"
                    onClick={() => onSelectQuotation(quote.id)}
                  >
                    Adjudicar
                  </VortexButton>
                )}
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
