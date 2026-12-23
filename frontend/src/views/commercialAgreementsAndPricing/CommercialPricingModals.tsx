import React from 'react';
import { CommercialPricingQuoteAndSimulationModals } from './CommercialPricingQuoteAndSimulationModals';
import { CommercialPricingAgreementAndRouteModals } from './CommercialPricingAgreementAndRouteModals';
import {
  QuoteFormState,
  SimulationFormState,
  AgreementFormState,
  RouteFormState,
  ApprovalFormState,
  EmailFormState,
} from './types';

interface CommercialPricingModalsProps {
  isQuoteModalOpen: boolean;
  setIsQuoteModalOpen: (open: boolean) => void;
  quoteForm: QuoteFormState;
  setQuoteForm: React.Dispatch<React.SetStateAction<QuoteFormState>>;
  handleCreateQuote: (e: React.FormEvent) => Promise<void>;

  isSimulationModalOpen: boolean;
  setIsSimulationModalOpen: (open: boolean) => void;
  simulationForm: SimulationFormState;
  setSimulationForm: React.Dispatch<React.SetStateAction<SimulationFormState>>;
  handleRunSimulation: (e: React.FormEvent) => Promise<void>;

  isEmailModalOpen: boolean;
  setIsEmailModalOpen: (open: boolean) => void;
  emailForm: EmailFormState;
  setEmailForm: React.Dispatch<React.SetStateAction<EmailFormState>>;
  handleSendEmail: (e: React.FormEvent) => Promise<void>;

  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (open: boolean) => void;
  agreementForm: AgreementFormState;
  setAgreementForm: React.Dispatch<React.SetStateAction<AgreementFormState>>;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;

  isRouteModalOpen: boolean;
  setIsRouteModalOpen: (open: boolean) => void;
  routeForm: RouteFormState;
  setRouteForm: React.Dispatch<React.SetStateAction<RouteFormState>>;
  handleAddRoute: (e: React.FormEvent) => Promise<void>;

  isApprovalModalOpen: boolean;
  setIsApprovalModalOpen: (open: boolean) => void;
  approvalForm: ApprovalFormState;
  setApprovalForm: React.Dispatch<React.SetStateAction<ApprovalFormState>>;
  handleProcessApproval: (e: React.FormEvent) => Promise<void>;
}

export const CommercialPricingModals: React.FC<CommercialPricingModalsProps> = (props) => {
  return (
    <>
      <CommercialPricingQuoteAndSimulationModals
        isQuoteModalOpen={props.isQuoteModalOpen}
        setIsQuoteModalOpen={props.setIsQuoteModalOpen}
        quoteForm={props.quoteForm}
        setQuoteForm={props.setQuoteForm}
        handleCreateQuote={props.handleCreateQuote}
        isSimulationModalOpen={props.isSimulationModalOpen}
        setIsSimulationModalOpen={props.setIsSimulationModalOpen}
        simulationForm={props.simulationForm}
        setSimulationForm={props.setSimulationForm}
        handleRunSimulation={props.handleRunSimulation}
        isEmailModalOpen={props.isEmailModalOpen}
        setIsEmailModalOpen={props.setIsEmailModalOpen}
        emailForm={props.emailForm}
        setEmailForm={props.setEmailForm}
        handleSendEmail={props.handleSendEmail}
      />
      <CommercialPricingAgreementAndRouteModals
        isAgreementModalOpen={props.isAgreementModalOpen}
        setIsAgreementModalOpen={props.setIsAgreementModalOpen}
        agreementForm={props.agreementForm}
        setAgreementForm={props.setAgreementForm}
        handleCreateAgreement={props.handleCreateAgreement}
        isRouteModalOpen={props.isRouteModalOpen}
        setIsRouteModalOpen={props.setIsRouteModalOpen}
        routeForm={props.routeForm}
        setRouteForm={props.setRouteForm}
        handleAddRoute={props.handleAddRoute}
        isApprovalModalOpen={props.isApprovalModalOpen}
        setIsApprovalModalOpen={props.setIsApprovalModalOpen}
        approvalForm={props.approvalForm}
        setApprovalForm={props.setApprovalForm}
        handleProcessApproval={props.handleProcessApproval}
      />
    </>
  );
};
