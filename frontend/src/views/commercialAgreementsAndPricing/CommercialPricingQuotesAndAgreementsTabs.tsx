import React from 'react';
import { Plus, Send, ShieldCheck } from 'lucide-react';
import { VortexBlockShell, VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { useVortexTheme } from '../../components/vortex/VortexThemeContext';
import {
  FreightPricingQuoteDto,
  CommercialFreightAgreementDto,
} from '../../types/modular-engine';
import { EmailFormState } from './types';

interface CommercialPricingQuotesAndAgreementsTabsProps {
  activeTab: string;
  quotes: FreightPricingQuoteDto[];
  agreements: CommercialFreightAgreementDto[];
  setIsQuoteModalOpen: (open: boolean) => void;
  setIsAgreementModalOpen: (open: boolean) => void;
  setSelectedQuoteId: (id: number | null) => void;
  setEmailForm: React.Dispatch<React.SetStateAction<EmailFormState>>;
  setIsEmailModalOpen: (open: boolean) => void;
  handleAcceptQuote: (quoteId: number) => Promise<void>;
  handleRejectQuote: (quoteId: number) => Promise<void>;
  setSelectedAgreementId: (id: number | null) => void;
  setIsRouteModalOpen: (open: boolean) => void;
  setIsApprovalModalOpen: (open: boolean) => void;
}

export const CommercialPricingQuotesAndAgreementsTabs: React.FC<CommercialPricingQuotesAndAgreementsTabsProps> = ({
  activeTab,
  quotes,
  agreements,
  setIsQuoteModalOpen,
  setIsAgreementModalOpen,
  setSelectedQuoteId,
  setEmailForm,
  setIsEmailModalOpen,
  handleAcceptQuote,
  handleRejectQuote,
  setSelectedAgreementId,
  setIsRouteModalOpen,
  setIsApprovalModalOpen,
}) => {
  const { t } = useVortexI18n();
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';

  if (activeTab === 'cotizaciones_activas') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          businessRulesKey="commercial"
          title={t('Explorador y Bitácora de Cotizaciones de Flete')}
          subtitle={t('Control de presupuestos enviados a clientes, estatus de aceptación y seguimiento de vencimiento.')}
          headerExtra={
            <VortexButton
              variant="secondary"
              icon={Plus}
              onClick={() => setIsQuoteModalOpen(true)}
            >
              Emitir Cotización
            </VortexButton>
          }
        >
          <DynamicBrowserGrid browserKey="pricing-quote-grid" />
        </VortexBlockShell>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {quotes.slice(0, 6).map((q) => (
            <div
              key={q.id}
              className={`p-4 rounded-xl border transition-shadow hover:shadow-md ${
                isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
              }`}
            >
              <div className="flex items-center justify-between mb-2">
                <span className="font-mono font-semibold text-xs text-[var(--vtx-semanticCryoText)]">{q.quoteFolio}</span>
                <VortexStatusBadge status={q.status} />
              </div>
              <h4 className="font-semibold text-sm mb-1">{q.customerName}</h4>
              <p className="text-xs text-[var(--vtx-textMuted)] mb-3">{q.originAddress} → {q.destinationAddress}</p>
              <div className="space-y-1 text-xs border-t border-[var(--vtx-borderDefault)] pt-2 mb-3">
                <div className="flex justify-between">
                  <span className="text-[var(--vtx-textMuted)]">Total Flete:</span>
                  <span className="font-bold text-[var(--vtx-semanticOkText)]">${q.totalAmount.toLocaleString()} {q.currency}</span>
                </div>
                <div className="flex justify-between">
                  <span className="text-[var(--vtx-textMuted)]">Distancia Estimada:</span>
                  <span>{q.estimatedDistanceKm} km</span>
                </div>
              </div>
              <div className="flex items-center justify-end gap-1.5 pt-2 border-t border-[var(--vtx-borderDefault)]">
                <VortexButton
                  variant="secondary"
                  icon={Send}
                  onClick={() => {
                    setSelectedQuoteId(q.id);
                    setEmailForm((prev) => ({ ...prev, recipientEmail: q.contactEmail }));
                    setIsEmailModalOpen(true);
                  }}
                >
                  
                  {t('Enviar')}
                </VortexButton>
                {q.status === 'BORRADOR' || q.status === 'ENVIADA_CLIENTE' ? (
                  <>
                    <VortexButton
                      variant="primary"
                      onClick={() => handleAcceptQuote(q.id)}
                    >
                      Aceptar
                    </VortexButton>
                    <VortexButton
                      variant="danger"
                      onClick={() => handleRejectQuote(q.id)}
                    >
                      
                      {t('Rechazar')}
                    </VortexButton>
                  </>
                ) : null}
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  if (activeTab === 'convenios_comerciales') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title="Padrón de Convenios Comerciales y Acuerdos de Venta"
          subtitle={t('Convenios vigentes con clientes corporativos, escalatorias de combustible y compromisos de facturación mensual.')}
          headerExtra={
            <VortexButton
              variant="secondary"
              icon={Plus}
              onClick={() => setIsAgreementModalOpen(true)}
            >
              
              {t('Nuevo Convenio')}
            </VortexButton>
          }
        >
          <DynamicBrowserGrid browserKey="reporte-convenios-grid" />
        </VortexBlockShell>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {agreements.map((ag) => (
            <div
              key={ag.id}
              className={`p-4 rounded-xl border ${
                isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
              }`}
            >
              <div className="flex justify-between items-start mb-2">
                <div>
                  <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)]">{ag.agreementFolio}</span>
                  <h4 className="font-semibold text-sm">{ag.agreementName}</h4>
                </div>
                <VortexStatusBadge status={ag.status} />
              </div>
              <div className="space-y-1 text-xs text-[var(--vtx-textMuted)] mb-3">
                <div className="flex justify-between">
                  <span>{t('Cliente:')}</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium">{ag.customerName}</span>
                </div>
                <div className="flex justify-between">
                  <span>Modalidad:</span>
                  <span>{ag.agreementType}</span>
                </div>
                <div className="flex justify-between">
                  <span>Escalatoria Diésel:</span>
                  <span className="text-[var(--vtx-semanticWarnText)] font-semibold">{ag.fuelSurchargeBasePercentage}%</span>
                </div>
                <div className="flex justify-between">
                  <span>Facturación Mínima:</span>
                  <span className="text-[var(--vtx-semanticOkText)] font-semibold">${ag.minimumMonthlyBillingAmount.toLocaleString()} {ag.currency}</span>
                </div>
              </div>
              <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
                <VortexButton
                  variant="secondary"
                  icon={Plus}
                  onClick={() => {
                    setSelectedAgreementId(ag.id);
                    setIsRouteModalOpen(true);
                  }}
                >
                  Agregar Ruta
                </VortexButton>
                {ag.status === 'BORRADOR' && (
                  <VortexButton
                    variant="primary"
                    icon={ShieldCheck}
                    onClick={() => {
                      setSelectedAgreementId(ag.id);
                      setIsApprovalModalOpen(true);
                    }}
                  >
                    
                    {t('Autorizar')}
                  </VortexButton>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  return null;
};
