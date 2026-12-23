import React from 'react';
import { AdvancedFreightOrderEdiModals } from './AdvancedFreightOrderEdiModals';
import { AdvancedFreightOrderPlanModals } from './AdvancedFreightOrderPlanModals';
import { AdvancedFreightOrderChargeAndAuditModals } from './AdvancedFreightOrderChargeAndAuditModals';
import {
  EdiTransactionErrorDto,
  FreightOrderPlanHeaderDto,
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto,
  UploadEdiBatchRequest,
  ResolveEdiErrorRequest,
  CreateFreightOrderPlanRequest,
  CreateAdditionalChargeRequest,
  EvaluateAdditionalChargeDecisionRequest,
  RegisterDispatchAuditItemRequest,
  RegularizeDispatchAuditItemRequest
} from '../../types/modular-engine';

interface AdvancedFreightOrderModalsProps {
  showUploadEdiModal: boolean;
  setShowUploadEdiModal: (show: boolean) => void;
  uploadEdiForm: UploadEdiBatchRequest;
  setUploadEdiForm: React.Dispatch<React.SetStateAction<UploadEdiBatchRequest>>;
  handleUploadEdi: (e: React.FormEvent) => Promise<void>;
  showResolveErrorModal: boolean;
  setShowResolveErrorModal: (show: boolean) => void;
  selectedErrorToResolve: EdiTransactionErrorDto | null;
  resolveErrorForm: ResolveEdiErrorRequest;
  setResolveErrorForm: React.Dispatch<React.SetStateAction<ResolveEdiErrorRequest>>;
  handleResolveError: (e: React.FormEvent) => Promise<void>;

  showCreatePlanModal: boolean;
  setShowCreatePlanModal: (show: boolean) => void;
  createPlanForm: CreateFreightOrderPlanRequest;
  setCreatePlanForm: React.Dispatch<React.SetStateAction<CreateFreightOrderPlanRequest>>;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;
  showPlanItemsModal: boolean;
  setShowPlanItemsModal: (show: boolean) => void;
  selectedPlanForDetails: FreightOrderPlanHeaderDto | null;

  showCreateChargeModal: boolean;
  setShowCreateChargeModal: (show: boolean) => void;
  createChargeForm: CreateAdditionalChargeRequest;
  setCreateChargeForm: React.Dispatch<React.SetStateAction<CreateAdditionalChargeRequest>>;
  handleCreateCharge: (e: React.FormEvent) => Promise<void>;
  showEvaluateChargeModal: boolean;
  setShowEvaluateChargeModal: (show: boolean) => void;
  selectedChargeToEvaluate: FreightOrderAdditionalChargeRequestDto | null;
  evaluateChargeForm: EvaluateAdditionalChargeDecisionRequest;
  setEvaluateChargeForm: React.Dispatch<React.SetStateAction<EvaluateAdditionalChargeDecisionRequest>>;
  handleEvaluateCharge: (e: React.FormEvent) => Promise<void>;
  showRegisterAuditModal: boolean;
  setShowRegisterAuditModal: (show: boolean) => void;
  registerAuditForm: RegisterDispatchAuditItemRequest;
  setRegisterAuditForm: React.Dispatch<React.SetStateAction<RegisterDispatchAuditItemRequest>>;
  handleRegisterAudit: (e: React.FormEvent) => Promise<void>;
  showRegularizeAuditModal: boolean;
  setShowRegularizeAuditModal: (show: boolean) => void;
  selectedAuditToRegularize: FreightOrderDispatchAuditItemDto | null;
  regularizeAuditForm: RegularizeDispatchAuditItemRequest;
  setRegularizeAuditForm: React.Dispatch<React.SetStateAction<RegularizeDispatchAuditItemRequest>>;
  handleRegularizeAudit: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedFreightOrderModals: React.FC<AdvancedFreightOrderModalsProps> = (props) => {
  return (
    <>
      <AdvancedFreightOrderEdiModals
        showUploadEdiModal={props.showUploadEdiModal}
        setShowUploadEdiModal={props.setShowUploadEdiModal}
        uploadEdiForm={props.uploadEdiForm}
        setUploadEdiForm={props.setUploadEdiForm}
        handleUploadEdi={props.handleUploadEdi}
        showResolveErrorModal={props.showResolveErrorModal}
        setShowResolveErrorModal={props.setShowResolveErrorModal}
        selectedErrorToResolve={props.selectedErrorToResolve}
        resolveErrorForm={props.resolveErrorForm}
        setResolveErrorForm={props.setResolveErrorForm}
        handleResolveError={props.handleResolveError}
      />

      <AdvancedFreightOrderPlanModals
        showCreatePlanModal={props.showCreatePlanModal}
        setShowCreatePlanModal={props.setShowCreatePlanModal}
        createPlanForm={props.createPlanForm}
        setCreatePlanForm={props.setCreatePlanForm}
        handleCreatePlan={props.handleCreatePlan}
        showPlanItemsModal={props.showPlanItemsModal}
        setShowPlanItemsModal={props.setShowPlanItemsModal}
        selectedPlanForDetails={props.selectedPlanForDetails}
      />

      <AdvancedFreightOrderChargeAndAuditModals
        showCreateChargeModal={props.showCreateChargeModal}
        setShowCreateChargeModal={props.setShowCreateChargeModal}
        createChargeForm={props.createChargeForm}
        setCreateChargeForm={props.setCreateChargeForm}
        handleCreateCharge={props.handleCreateCharge}
        showEvaluateChargeModal={props.showEvaluateChargeModal}
        setShowEvaluateChargeModal={props.setShowEvaluateChargeModal}
        selectedChargeToEvaluate={props.selectedChargeToEvaluate}
        evaluateChargeForm={props.evaluateChargeForm}
        setEvaluateChargeForm={props.setEvaluateChargeForm}
        handleEvaluateCharge={props.handleEvaluateCharge}
        showRegisterAuditModal={props.showRegisterAuditModal}
        setShowRegisterAuditModal={props.setShowRegisterAuditModal}
        registerAuditForm={props.registerAuditForm}
        setRegisterAuditForm={props.setRegisterAuditForm}
        handleRegisterAudit={props.handleRegisterAudit}
        showRegularizeAuditModal={props.showRegularizeAuditModal}
        setShowRegularizeAuditModal={props.setShowRegularizeAuditModal}
        selectedAuditToRegularize={props.selectedAuditToRegularize}
        regularizeAuditForm={props.regularizeAuditForm}
        setRegularizeAuditForm={props.setRegularizeAuditForm}
        handleRegularizeAudit={props.handleRegularizeAudit}
      />
    </>
  );
};
