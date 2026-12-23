import { useState } from 'react';
import {
  CreatePayrollRunPayload,
  CalculatePayrollRunPayload,
  AuthorizePayrollRunPayload,
  DispersePayrollRunPayload,
  UpsertStateTaxConfigPayload,
  GenerateCrossBorderBatchPayload,
  UpsertOperatorSalaryBandPayload,
} from '../../types/modular-engine';

export function usePayrollRunsForms() {
  const [showCreateRunModal, setShowCreateRunModal] = useState<boolean>(false);
  const [showCalculateRunModal, setShowCalculateRunModal] = useState<boolean>(false);
  const [showAuthorizeRunModal, setShowAuthorizeRunModal] = useState<boolean>(false);
  const [showDisperseRunModal, setShowDisperseRunModal] = useState<boolean>(false);
  const [showImportConfrontaModal, setShowImportConfrontaModal] = useState<boolean>(false);
  const [suaImportFile, setSuaImportFile] = useState<File | null>(null);
  const [employerRegistrationNumber, setEmployerRegistrationNumber] = useState<string>('');
  const [suaImportError, setSuaImportError] = useState<string>('');
  const [showStateTaxModal, setShowStateTaxModal] = useState<boolean>(false);
  const [showCrossBorderModal, setShowCrossBorderModal] = useState<boolean>(false);
  const [showSalaryBandModal, setShowSalaryBandModal] = useState<boolean>(false);

  const [createRunForm, setCreateRunForm] = useState<CreatePayrollRunPayload>({
    fiscalYear: new Date().getFullYear(),
    periodNumber: 17,
    periodType: 3,
    description: '',
    startDate: '',
    endDate: '',
    paymentDate: '',
    cutoffDate: '',
  });

  const [calcRunForm, setCalcRunForm] = useState<CalculatePayrollRunPayload>({
    runHeaderId: 0,
    stateCode: '',
    umaValue: 0,
  });

  const [authRunForm, setAuthRunForm] = useState<AuthorizePayrollRunPayload>({
    runHeaderId: 0,
    authorizedBy: '',
    authorizationNotes: '',
  });

  const [disperseRunForm, setDisperseRunForm] = useState<DispersePayrollRunPayload>({
    runHeaderId: 0,
    bankingDispersalReference: '',
  });

  const [stateTaxForm, setStateTaxForm] = useState<UpsertStateTaxConfigPayload>({
    stateCode: '',
    stateName: '',
    taxRatePercentage: 0,
    surchargeOrEcologicalRatePercentage: 0,
    allowsExemptBonuses: true,
    legalTreasuryKey: '',
  });

  const [crossBorderForm, setCrossBorderForm] = useState<GenerateCrossBorderBatchPayload>({
    fiscalYear: new Date().getFullYear(),
    periodNumber: 36,
    description: '',
    exchangeRateUsdMxn: 18.75,
  });

  const [salaryBandForm, setSalaryBandForm] = useState<UpsertOperatorSalaryBandPayload>({
    categoryCode: '',
    categoryName: '',
    operationType: '',
    baseSalaryWeekly: 0,
    guaranteedDailyRate: 0,
    ratePerKilometer: 0,
    performanceFuelBonusTarget: 0,
    fuelBonusAmountPerTarget: 0,
  });

  return {
    showCreateRunModal,
    setShowCreateRunModal,
    showCalculateRunModal,
    setShowCalculateRunModal,
    showAuthorizeRunModal,
    setShowAuthorizeRunModal,
    showDisperseRunModal,
    setShowDisperseRunModal,
    showImportConfrontaModal,
    setShowImportConfrontaModal,
    suaImportFile,
    setSuaImportFile,
    employerRegistrationNumber,
    setEmployerRegistrationNumber,
    suaImportError,
    setSuaImportError,
    showStateTaxModal,
    setShowStateTaxModal,
    showCrossBorderModal,
    setShowCrossBorderModal,
    showSalaryBandModal,
    setShowSalaryBandModal,
    createRunForm,
    setCreateRunForm,
    calcRunForm,
    setCalcRunForm,
    authRunForm,
    setAuthRunForm,
    disperseRunForm,
    setDisperseRunForm,
    stateTaxForm,
    setStateTaxForm,
    crossBorderForm,
    setCrossBorderForm,
    salaryBandForm,
    setSalaryBandForm,
  };
}
