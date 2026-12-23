import { useState } from 'react';
import {
  TripCashAdvanceDisbursementDto,
  CreateTripCashAdvanceDisbursementRequest,
  TreasuryDisbursementBatchDto,
  VendorSubcontractorAdvanceDto,
  CreateVendorSubcontractorAdvanceRequest,
  TeamDriverAdvanceSettlementDto,
  CreateTeamDriverAdvanceSettlementRequest,
  RouteFixedCashAdvancePolicyDto,
  UpsertRouteFixedCashAdvancePolicyRequest,
  TripCashAdvanceKpisDto,
  CashAdvanceAuditLogDto,
} from '../../types/modular-engine';

export function useTripCashAdvanceState(companyId: number) {
  const [activeTab, setActiveTab] = useState<'operadores' | 'lotes' | 'proveedores' | 'team' | 'politicas' | 'auditoria'>('operadores');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  const [kpis, setKpis] = useState<TripCashAdvanceKpisDto | null>(null);
  const [advances, setAdvances] = useState<TripCashAdvanceDisbursementDto[]>([]);
  const [batches, setBatches] = useState<TreasuryDisbursementBatchDto[]>([]);
  const [vendors, setVendors] = useState<VendorSubcontractorAdvanceDto[]>([]);
  const [teamSettlements, setTeamSettlements] = useState<TeamDriverAdvanceSettlementDto[]>([]);
  const [fixedPolicies, setFixedPolicies] = useState<RouteFixedCashAdvancePolicyDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<CashAdvanceAuditLogDto[]>([]);

  const [isNewAdvanceModalOpen, setIsNewAdvanceModalOpen] = useState<boolean>(false);
  const [isAuthorizeAdvanceModalOpen, setIsAuthorizeAdvanceModalOpen] = useState<boolean>(false);
  const [selectedAdvanceForAuth, setSelectedAdvanceForAuth] = useState<TripCashAdvanceDisbursementDto | null>(null);
  const [authReason, setAuthReason] = useState<string>('');

  const [isVoucherModalOpen, setIsVoucherModalOpen] = useState<boolean>(false);
  const [voucherText, setVoucherText] = useState<string>('');

  const [isNewBatchModalOpen, setIsNewBatchModalOpen] = useState<boolean>(false);
  const [selectedAdvanceIdsForBatch, setSelectedAdvanceIdsForBatch] = useState<number[]>([]);
  const [batchBankCode, setBatchBankCode] = useState<string>('BBVA');
  const [batchOriginAccount, setBatchOriginAccount] = useState<string>('');

  const [isPayloadModalOpen, setIsPayloadModalOpen] = useState<boolean>(false);
  const [activePayload, setActivePayload] = useState<string>('');

  const [isConfirmBankModalOpen, setIsConfirmBankModalOpen] = useState<boolean>(false);
  const [selectedBatchForConfirm, setSelectedBatchForConfirm] = useState<TreasuryDisbursementBatchDto | null>(null);
  const [bankResponseFolio, setBankResponseFolio] = useState<string>('');

  const [isNewVendorAdvanceModalOpen, setIsNewVendorAdvanceModalOpen] = useState<boolean>(false);
  const [isNewTeamSettlementModalOpen, setIsNewTeamSettlementModalOpen] = useState<boolean>(false);
  const [isNewPolicyModalOpen, setIsNewPolicyModalOpen] = useState<boolean>(false);

  const [advanceForm, setAdvanceForm] = useState<CreateTripCashAdvanceDisbursementRequest>({
    companyId,
    assignmentOrderId: 0,
    tripReference: '',
    operatorId: 0,
    operatorName: '',
    conceptId: 0,
    conceptName: '',
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    disbursementMethod: 'SPEI',
    recipientAccount: '',
    recipientBank: '',
    notes: '',
    estimatedFreightAmount: 0,
  });

  const [vendorForm, setVendorForm] = useState<CreateVendorSubcontractorAdvanceRequest>({
    companyId,
    vendorId: 0,
    vendorBusinessName: '',
    tripFolio: '',
    bankName: '',
    bankAccountNumber: '',
    clabe: '',
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    notes: '',
  });

  const [teamForm, setTeamForm] = useState<CreateTeamDriverAdvanceSettlementRequest>({
    companyId,
    assignmentOrderId: 0,
    tripFolio: '',
    conceptId: 0,
    conceptName: '',
    primaryDriverId: 0,
    primaryDriverName: '',
    secondaryDriverId: 0,
    secondaryDriverName: '',
    totalAdvanceAmount: 0,
    primaryDriverSplitPercentage: 50,
    secondaryDriverSplitPercentage: 50,
    notes: '',
  });

  const [policyForm, setPolicyForm] = useState<UpsertRouteFixedCashAdvancePolicyRequest>({
    companyId,
    policyCode: '',
    routeId: 0,
    routeName: '',
    originCity: '',
    destinationCity: '',
    vehicleTypeId: 0,
    vehicleTypeName: '',
    cargoType: '',
    fixedAdvanceAmount: 0,
    maxAdvanceAllowed: 0,
    currency: 'MXN',
    isActive: true,
    notes: '',
  });

  const resetAdvanceForm = () => {
    setAdvanceForm({
      companyId,
      assignmentOrderId: 0,
      tripReference: '',
      operatorId: 0,
      operatorName: '',
      conceptId: 0,
      conceptName: '',
      amount: 0,
      currency: 'MXN',
      exchangeRate: 1.0,
      disbursementMethod: 'SPEI',
      recipientAccount: '',
      recipientBank: '',
      notes: '',
      estimatedFreightAmount: 0,
    });
  };

  const resetVendorForm = () => {
    setVendorForm({
      companyId,
      vendorId: 0,
      vendorBusinessName: '',
      tripFolio: '',
      bankName: '',
      bankAccountNumber: '',
      clabe: '',
      amount: 0,
      currency: 'MXN',
      exchangeRate: 1.0,
      notes: '',
    });
  };

  const resetTeamForm = () => {
    setTeamForm({
      companyId,
      assignmentOrderId: 0,
      tripFolio: '',
      conceptId: 0,
      conceptName: '',
      primaryDriverId: 0,
      primaryDriverName: '',
      secondaryDriverId: 0,
      secondaryDriverName: '',
      totalAdvanceAmount: 0,
      primaryDriverSplitPercentage: 50,
      secondaryDriverSplitPercentage: 50,
      notes: '',
    });
  };

  const resetPolicyForm = () => {
    setPolicyForm({
      companyId,
      policyCode: '',
      routeId: 0,
      routeName: '',
      originCity: '',
      destinationCity: '',
      vehicleTypeId: 0,
      vehicleTypeName: '',
      cargoType: '',
      fixedAdvanceAmount: 0,
      maxAdvanceAllowed: 0,
      currency: 'MXN',
      isActive: true,
      notes: '',
    });
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedback,
    setFeedback,
    kpis,
    setKpis,
    advances,
    setAdvances,
    batches,
    setBatches,
    vendors,
    setVendors,
    teamSettlements,
    setTeamSettlements,
    fixedPolicies,
    setFixedPolicies,
    auditLogs,
    setAuditLogs,
    isNewAdvanceModalOpen,
    setIsNewAdvanceModalOpen,
    isAuthorizeAdvanceModalOpen,
    setIsAuthorizeAdvanceModalOpen,
    selectedAdvanceForAuth,
    setSelectedAdvanceForAuth,
    authReason,
    setAuthReason,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    voucherText,
    setVoucherText,
    isNewBatchModalOpen,
    setIsNewBatchModalOpen,
    selectedAdvanceIdsForBatch,
    setSelectedAdvanceIdsForBatch,
    batchBankCode,
    setBatchBankCode,
    batchOriginAccount,
    setBatchOriginAccount,
    isPayloadModalOpen,
    setIsPayloadModalOpen,
    activePayload,
    setActivePayload,
    isConfirmBankModalOpen,
    setIsConfirmBankModalOpen,
    selectedBatchForConfirm,
    setSelectedBatchForConfirm,
    bankResponseFolio,
    setBankResponseFolio,
    isNewVendorAdvanceModalOpen,
    setIsNewVendorAdvanceModalOpen,
    isNewTeamSettlementModalOpen,
    setIsNewTeamSettlementModalOpen,
    isNewPolicyModalOpen,
    setIsNewPolicyModalOpen,
    advanceForm,
    setAdvanceForm,
    resetAdvanceForm,
    vendorForm,
    setVendorForm,
    resetVendorForm,
    teamForm,
    setTeamForm,
    resetTeamForm,
    policyForm,
    setPolicyForm,
    resetPolicyForm,
  };
}

export type TripCashAdvanceState = ReturnType<typeof useTripCashAdvanceState>;
