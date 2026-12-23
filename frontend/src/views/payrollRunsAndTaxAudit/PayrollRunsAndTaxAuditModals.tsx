import React from 'react';
import {
  CreatePayrollRunPayload,
  CalculatePayrollRunPayload,
  AuthorizePayrollRunPayload,
  DispersePayrollRunPayload,
  UpsertStateTaxConfigPayload,
  GenerateCrossBorderBatchPayload,
  UpsertOperatorSalaryBandPayload,
} from '../../types/modular-engine';
import { PayrollRunExecutionModals } from './PayrollRunExecutionModals';
import { PayrollTaxAndCrossBorderModals } from './PayrollTaxAndCrossBorderModals';

export interface PayrollRunsAndTaxAuditModalsProps {
  showCreateRunModal: boolean;
  setShowCreateRunModal: (show: boolean) => void;
  createRunForm: CreatePayrollRunPayload;
  setCreateRunForm: React.Dispatch<React.SetStateAction<CreatePayrollRunPayload>>;
  handleCreateRun: (e: React.FormEvent) => void;

  showCalculateRunModal: boolean;
  setShowCalculateRunModal: (show: boolean) => void;
  calcRunForm: CalculatePayrollRunPayload;
  setCalcRunForm: React.Dispatch<React.SetStateAction<CalculatePayrollRunPayload>>;
  handleCalculateRun: (e: React.FormEvent) => void;

  showAuthorizeRunModal: boolean;
  setShowAuthorizeRunModal: (show: boolean) => void;
  authRunForm: AuthorizePayrollRunPayload;
  setAuthRunForm: React.Dispatch<React.SetStateAction<AuthorizePayrollRunPayload>>;
  handleAuthorizeRun: (e: React.FormEvent) => void;

  showDisperseRunModal: boolean;
  setShowDisperseRunModal: (show: boolean) => void;
  disperseRunForm: DispersePayrollRunPayload;
  setDisperseRunForm: React.Dispatch<React.SetStateAction<DispersePayrollRunPayload>>;
  handleDisperseRun: (e: React.FormEvent) => void;

  showImportConfrontaModal: boolean;
  setShowImportConfrontaModal: (show: boolean) => void;
  employerRegistrationNumber: string;
  setEmployerRegistrationNumber: (val: string) => void;
  suaImportFile: File | null;
  setSuaImportFile: (file: File | null) => void;
  suaImportError: string;
  setSuaImportError: (err: string) => void;
  handleImportConfronta: (e: React.FormEvent) => void;

  showStateTaxModal: boolean;
  setShowStateTaxModal: (show: boolean) => void;
  stateTaxForm: UpsertStateTaxConfigPayload;
  setStateTaxForm: React.Dispatch<React.SetStateAction<UpsertStateTaxConfigPayload>>;
  handleSaveStateTax: (e: React.FormEvent) => void;

  showCrossBorderModal: boolean;
  setShowCrossBorderModal: (show: boolean) => void;
  crossBorderForm: GenerateCrossBorderBatchPayload;
  setCrossBorderForm: React.Dispatch<React.SetStateAction<GenerateCrossBorderBatchPayload>>;
  handleCreateCrossBorder: (e: React.FormEvent) => void;

  showSalaryBandModal: boolean;
  setShowSalaryBandModal: (show: boolean) => void;
  salaryBandForm: UpsertOperatorSalaryBandPayload;
  setSalaryBandForm: React.Dispatch<React.SetStateAction<UpsertOperatorSalaryBandPayload>>;
  handleSaveSalaryBand: (e: React.FormEvent) => void;
}

export const PayrollRunsAndTaxAuditModals: React.FC<PayrollRunsAndTaxAuditModalsProps> = (props) => {
  return (
    <>
      <PayrollRunExecutionModals
        showCreateRunModal={props.showCreateRunModal}
        setShowCreateRunModal={props.setShowCreateRunModal}
        createRunForm={props.createRunForm}
        setCreateRunForm={props.setCreateRunForm}
        handleCreateRun={props.handleCreateRun}
        showCalculateRunModal={props.showCalculateRunModal}
        setShowCalculateRunModal={props.setShowCalculateRunModal}
        calcRunForm={props.calcRunForm}
        setCalcRunForm={props.setCalcRunForm}
        handleCalculateRun={props.handleCalculateRun}
        showAuthorizeRunModal={props.showAuthorizeRunModal}
        setShowAuthorizeRunModal={props.setShowAuthorizeRunModal}
        authRunForm={props.authRunForm}
        setAuthRunForm={props.setAuthRunForm}
        handleAuthorizeRun={props.handleAuthorizeRun}
        showDisperseRunModal={props.showDisperseRunModal}
        setShowDisperseRunModal={props.setShowDisperseRunModal}
        disperseRunForm={props.disperseRunForm}
        setDisperseRunForm={props.setDisperseRunForm}
        handleDisperseRun={props.handleDisperseRun}
      />
      <PayrollTaxAndCrossBorderModals
        showImportConfrontaModal={props.showImportConfrontaModal}
        setShowImportConfrontaModal={props.setShowImportConfrontaModal}
        employerRegistrationNumber={props.employerRegistrationNumber}
        setEmployerRegistrationNumber={props.setEmployerRegistrationNumber}
        suaImportFile={props.suaImportFile}
        setSuaImportFile={props.setSuaImportFile}
        suaImportError={props.suaImportError}
        setSuaImportError={props.setSuaImportError}
        handleImportConfronta={props.handleImportConfronta}
        showStateTaxModal={props.showStateTaxModal}
        setShowStateTaxModal={props.setShowStateTaxModal}
        stateTaxForm={props.stateTaxForm}
        setStateTaxForm={props.setStateTaxForm}
        handleSaveStateTax={props.handleSaveStateTax}
        showCrossBorderModal={props.showCrossBorderModal}
        setShowCrossBorderModal={props.setShowCrossBorderModal}
        crossBorderForm={props.crossBorderForm}
        setCrossBorderForm={props.setCrossBorderForm}
        handleCreateCrossBorder={props.handleCreateCrossBorder}
        showSalaryBandModal={props.showSalaryBandModal}
        setShowSalaryBandModal={props.setShowSalaryBandModal}
        salaryBandForm={props.salaryBandForm}
        setSalaryBandForm={props.setSalaryBandForm}
        handleSaveSalaryBand={props.handleSaveSalaryBand}
      />
    </>
  );
};
