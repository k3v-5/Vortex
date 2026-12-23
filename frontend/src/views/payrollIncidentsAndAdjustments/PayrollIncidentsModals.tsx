import React from 'react';
import {
  CreatePayrollIncidentTypeRequest,
  CreateClientOperationalIncidentTypeRequest,
  CreateIndividualScheduledBonusDeductionRequest,
  IndividualScheduledBonusDeductionDto,
  ApplyIndividualAdjustmentRequest,
  CreateNonFiscalTreasuryDisbursementRequest,
} from '../../types/modular-engine';
import { FeedbackMessage } from './types';
import { PayrollOperationalModals } from './PayrollOperationalModals';
import { PayrollTreasuryAndLayoutModals } from './PayrollTreasuryAndLayoutModals';

export interface PayrollIncidentsModalsProps {
  showIncidentModal: boolean;
  setShowIncidentModal: (show: boolean) => void;
  newIncident: CreatePayrollIncidentTypeRequest;
  setNewIncident: React.Dispatch<React.SetStateAction<CreatePayrollIncidentTypeRequest>>;
  handleCreateIncident: (e: React.FormEvent) => void;
  showClientIncModal: boolean;
  setShowClientIncModal: (show: boolean) => void;
  newClientInc: CreateClientOperationalIncidentTypeRequest;
  setNewClientInc: React.Dispatch<React.SetStateAction<CreateClientOperationalIncidentTypeRequest>>;
  handleCreateClientInc: (e: React.FormEvent) => void;
  showScheduledModal: boolean;
  setShowScheduledModal: (show: boolean) => void;
  newScheduled: CreateIndividualScheduledBonusDeductionRequest;
  setNewScheduled: React.Dispatch<React.SetStateAction<CreateIndividualScheduledBonusDeductionRequest>>;
  handleCreateScheduled: (e: React.FormEvent) => void;
  showAdjustmentModal: boolean;
  setShowAdjustmentModal: (show: boolean) => void;
  selectedScheduled: IndividualScheduledBonusDeductionDto | null;
  newAdjustment: ApplyIndividualAdjustmentRequest;
  setNewAdjustment: React.Dispatch<React.SetStateAction<ApplyIndividualAdjustmentRequest>>;
  handleApplyAdjustment: (e: React.FormEvent) => void;
  showDisbursementModal: boolean;
  setShowDisbursementModal: (show: boolean) => void;
  newDisbursement: CreateNonFiscalTreasuryDisbursementRequest;
  setNewDisbursement: React.Dispatch<React.SetStateAction<CreateNonFiscalTreasuryDisbursementRequest>>;
  handleCreateDisbursement: (e: React.FormEvent) => void;
  showLayoutModal: boolean;
  setShowLayoutModal: (show: boolean) => void;
  layoutImportFile: File | null;
  setLayoutImportFile: (file: File | null) => void;
  layoutPeriodId: number;
  setLayoutPeriodId: (id: number) => void;
  layoutPeriodCode: string;
  setLayoutPeriodCode: (code: string) => void;
  layoutType: string;
  setLayoutType: (type: string) => void;
  handleProcessLayout: (e: React.FormEvent) => void;
  message: FeedbackMessage | null;
}

export const PayrollIncidentsModals: React.FC<PayrollIncidentsModalsProps> = (props) => {
  return (
    <>
      <PayrollOperationalModals
        showIncidentModal={props.showIncidentModal}
        setShowIncidentModal={props.setShowIncidentModal}
        newIncident={props.newIncident}
        setNewIncident={props.setNewIncident}
        handleCreateIncident={props.handleCreateIncident}
        showClientIncModal={props.showClientIncModal}
        setShowClientIncModal={props.setShowClientIncModal}
        newClientInc={props.newClientInc}
        setNewClientInc={props.setNewClientInc}
        handleCreateClientInc={props.handleCreateClientInc}
        showScheduledModal={props.showScheduledModal}
        setShowScheduledModal={props.setShowScheduledModal}
        newScheduled={props.newScheduled}
        setNewScheduled={props.setNewScheduled}
        handleCreateScheduled={props.handleCreateScheduled}
        showAdjustmentModal={props.showAdjustmentModal}
        setShowAdjustmentModal={props.setShowAdjustmentModal}
        selectedScheduled={props.selectedScheduled}
        newAdjustment={props.newAdjustment}
        setNewAdjustment={props.setNewAdjustment}
        handleApplyAdjustment={props.handleApplyAdjustment}
      />
      <PayrollTreasuryAndLayoutModals
        showDisbursementModal={props.showDisbursementModal}
        setShowDisbursementModal={props.setShowDisbursementModal}
        newDisbursement={props.newDisbursement}
        setNewDisbursement={props.setNewDisbursement}
        handleCreateDisbursement={props.handleCreateDisbursement}
        showLayoutModal={props.showLayoutModal}
        setShowLayoutModal={props.setShowLayoutModal}
        layoutImportFile={props.layoutImportFile}
        setLayoutImportFile={props.setLayoutImportFile}
        layoutPeriodId={props.layoutPeriodId}
        setLayoutPeriodId={props.setLayoutPeriodId}
        layoutPeriodCode={props.layoutPeriodCode}
        setLayoutPeriodCode={props.setLayoutPeriodCode}
        layoutType={props.layoutType}
        setLayoutType={props.setLayoutType}
        handleProcessLayout={props.handleProcessLayout}
        message={props.message}
      />
    </>
  );
};
