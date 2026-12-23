import React from 'react';
import { CommercialPricingSimulatorTab } from './CommercialPricingSimulatorTab';
import { CommercialPricingQuotesAndAgreementsTabs } from './CommercialPricingQuotesAndAgreementsTabs';
import { CommercialPricingRoutesAndTariffsTabs } from './CommercialPricingRoutesAndTariffsTabs';
import {
  FreightPricingSimulationDto,
  FreightPricingQuoteDto,
  CommercialFreightAgreementDto,
  ManueverChargeTariffDto,
} from '../../types/modular-engine';
import { SimulationFormState, QuoteFormState, EmailFormState } from './types';

interface CommercialPricingTabsContentProps {
  activeTab: string;
  simulationForm: SimulationFormState;
  setSimulationForm: React.Dispatch<React.SetStateAction<SimulationFormState>>;
  handleRunSimulation: (e: React.FormEvent) => Promise<void>;
  simulationResult: FreightPricingSimulationDto | null;
  setQuoteForm: React.Dispatch<React.SetStateAction<QuoteFormState>>;
  setIsQuoteModalOpen: (open: boolean) => void;
  quotes: FreightPricingQuoteDto[];
  agreements: CommercialFreightAgreementDto[];
  setIsAgreementModalOpen: (open: boolean) => void;
  setSelectedQuoteId: (id: number | null) => void;
  setEmailForm: React.Dispatch<React.SetStateAction<EmailFormState>>;
  setIsEmailModalOpen: (open: boolean) => void;
  handleAcceptQuote: (quoteId: number) => Promise<void>;
  handleRejectQuote: (quoteId: number) => Promise<void>;
  setSelectedAgreementId: (id: number | null) => void;
  setIsRouteModalOpen: (open: boolean) => void;
  setIsApprovalModalOpen: (open: boolean) => void;
  manuevers: ManueverChargeTariffDto[];
}

export const CommercialPricingTabsContent: React.FC<CommercialPricingTabsContentProps> = (props) => {
  if (props.activeTab === 'cotizador_simulador') {
    return (
      <CommercialPricingSimulatorTab
        simulationForm={props.simulationForm}
        setSimulationForm={props.setSimulationForm}
        handleRunSimulation={props.handleRunSimulation}
        simulationResult={props.simulationResult}
        setQuoteForm={props.setQuoteForm}
        setIsQuoteModalOpen={props.setIsQuoteModalOpen}
      />
    );
  }

  if (props.activeTab === 'cotizaciones_activas' || props.activeTab === 'convenios_comerciales') {
    return (
      <CommercialPricingQuotesAndAgreementsTabs
        activeTab={props.activeTab}
        quotes={props.quotes}
        agreements={props.agreements}
        setIsQuoteModalOpen={props.setIsQuoteModalOpen}
        setIsAgreementModalOpen={props.setIsAgreementModalOpen}
        setSelectedQuoteId={props.setSelectedQuoteId}
        setEmailForm={props.setEmailForm}
        setIsEmailModalOpen={props.setIsEmailModalOpen}
        handleAcceptQuote={props.handleAcceptQuote}
        handleRejectQuote={props.handleRejectQuote}
        setSelectedAgreementId={props.setSelectedAgreementId}
        setIsRouteModalOpen={props.setIsRouteModalOpen}
        setIsApprovalModalOpen={props.setIsApprovalModalOpen}
      />
    );
  }

  if (
    props.activeTab === 'tramos_rutas' ||
    props.activeTab === 'matriz_km_tarifas' ||
    props.activeTab === 'tarifario_maniobras'
  ) {
    return (
      <CommercialPricingRoutesAndTariffsTabs
        activeTab={props.activeTab}
        manuevers={props.manuevers}
      />
    );
  }

  return null;
};
