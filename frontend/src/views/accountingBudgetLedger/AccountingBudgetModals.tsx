import React from 'react';
import {
  CreateAccountingAnnualBudgetDto,
  CreateOrUpdatePeriodBalanceDto,
  CreateEmployerContributionMappingDto,
  GenerateSatElectronicXmlDto,
  ExecutePolicyRegenerationBatchDto,
  SatElectronicAccountingXmlSubmissionDto
} from '../../types/modular-engine';
import { AccountingBudgetRecordModals } from './AccountingBudgetRecordModals';
import { AccountingBudgetSatAndBatchModals } from './AccountingBudgetSatAndBatchModals';

interface AccountingBudgetModalsProps {
  showBudgetModal: boolean;
  setShowBudgetModal: (show: boolean) => void;
  budgetForm: CreateAccountingAnnualBudgetDto;
  setBudgetForm: React.Dispatch<React.SetStateAction<CreateAccountingAnnualBudgetDto>>;
  handleCreateBudget: (e: React.FormEvent) => Promise<void>;

  showPeriodModal: boolean;
  setShowPeriodModal: (show: boolean) => void;
  periodForm: CreateOrUpdatePeriodBalanceDto;
  setPeriodForm: React.Dispatch<React.SetStateAction<CreateOrUpdatePeriodBalanceDto>>;
  handleUpsertPeriod: (e: React.FormEvent) => Promise<void>;

  showMappingModal: boolean;
  setShowMappingModal: (show: boolean) => void;
  mappingForm: CreateEmployerContributionMappingDto;
  setMappingForm: React.Dispatch<React.SetStateAction<CreateEmployerContributionMappingDto>>;
  handleCreateMapping: (e: React.FormEvent) => Promise<void>;

  showXmlModal: boolean;
  setShowXmlModal: (show: boolean) => void;
  xmlForm: GenerateSatElectronicXmlDto;
  setXmlForm: React.Dispatch<React.SetStateAction<GenerateSatElectronicXmlDto>>;
  handleGenerateXml: (e: React.FormEvent) => Promise<void>;

  showBatchModal: boolean;
  setShowBatchModal: (show: boolean) => void;
  batchForm: ExecutePolicyRegenerationBatchDto;
  setBatchForm: React.Dispatch<React.SetStateAction<ExecutePolicyRegenerationBatchDto>>;
  handleExecuteBatch: (e: React.FormEvent) => Promise<void>;

  selectedXmlPreview: SatElectronicAccountingXmlSubmissionDto | null;
  setSelectedXmlPreview: (preview: SatElectronicAccountingXmlSubmissionDto | null) => void;
}

export const AccountingBudgetModals: React.FC<AccountingBudgetModalsProps> = (props) => {
  return (
    <>
      <AccountingBudgetRecordModals
        showBudgetModal={props.showBudgetModal}
        setShowBudgetModal={props.setShowBudgetModal}
        budgetForm={props.budgetForm}
        setBudgetForm={props.setBudgetForm}
        handleCreateBudget={props.handleCreateBudget}
        showPeriodModal={props.showPeriodModal}
        setShowPeriodModal={props.setShowPeriodModal}
        periodForm={props.periodForm}
        setPeriodForm={props.setPeriodForm}
        handleUpsertPeriod={props.handleUpsertPeriod}
        showMappingModal={props.showMappingModal}
        setShowMappingModal={props.setShowMappingModal}
        mappingForm={props.mappingForm}
        setMappingForm={props.setMappingForm}
        handleCreateMapping={props.handleCreateMapping}
      />
      <AccountingBudgetSatAndBatchModals
        showXmlModal={props.showXmlModal}
        setShowXmlModal={props.setShowXmlModal}
        xmlForm={props.xmlForm}
        setXmlForm={props.setXmlForm}
        handleGenerateXml={props.handleGenerateXml}
        showBatchModal={props.showBatchModal}
        setShowBatchModal={props.setShowBatchModal}
        batchForm={props.batchForm}
        setBatchForm={props.setBatchForm}
        handleExecuteBatch={props.handleExecuteBatch}
        selectedXmlPreview={props.selectedXmlPreview}
        setSelectedXmlPreview={props.setSelectedXmlPreview}
      />
    </>
  );
};
