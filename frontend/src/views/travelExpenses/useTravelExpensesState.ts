import { useState } from 'react';
import {
  TravelExpenseAdvanceDto,
  TravelExpenseCategory,
  ExpenseDocumentType,
  DisbursementMethod,
  CreateTravelExpenseAdvanceRequest,
  AuthorizeTravelExpenseAdvanceRequest,
  CreateTravelExpenseDisbursementRequest,
  RegisterTravelExpenseVoucherRequest,
  LiquidateTravelExpenseAdvanceRequest,
  TravelExpenseDashboardSummaryDto,
} from '../../types/modular-engine';

export type TravelExpensesTabType = 'advances' | 'disbursements' | 'vouchers' | 'audit' | 'policies';

export interface TravelExpensesFeedback {
  type: 'success' | 'error';
  message: string;
}

export function useTravelExpensesState(_initialCompanyId?: number) {
  const [activeTab, setActiveTab] = useState<TravelExpensesTabType>('advances');
  const [loading, setLoading] = useState<boolean>(false);
  const [advances, setAdvances] = useState<TravelExpenseAdvanceDto[]>([]);
  const [dashboardSummary, setDashboardSummary] = useState<TravelExpenseDashboardSummaryDto | null>(null);
  const [filterEmployee, setFilterEmployee] = useState<string>('');
  const [filterStatus, setFilterStatus] = useState<string>('ALL');
  const [feedback, setFeedback] = useState<TravelExpensesFeedback | null>(null);

  const [isNewAdvanceModalOpen, setIsNewAdvanceModalOpen] = useState<boolean>(false);
  const [isAuthorizeModalOpen, setIsAuthorizeModalOpen] = useState<boolean>(false);
  const [isDisburseModalOpen, setIsDisburseModalOpen] = useState<boolean>(false);
  const [isVoucherModalOpen, setIsVoucherModalOpen] = useState<boolean>(false);
  const [isLiquidateModalOpen, setIsLiquidateModalOpen] = useState<boolean>(false);
  const [selectedAdvance, setSelectedAdvance] = useState<TravelExpenseAdvanceDto | null>(null);

  const [newAdvanceForm, setNewAdvanceForm] = useState<CreateTravelExpenseAdvanceRequest>({
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    vehicleUnitCode: '',
    trailerNumber: '',
    tripAssignmentFolio: '',
    originCity: '',
    destinationCity: '',
    estimatedTripDays: 1,
    requestedAmount: 7500,
    departureDateUtc: new Date().toISOString().split('T')[0],
    estimatedReturnDateUtc: new Date(Date.now() + 4 * 86400000).toISOString().split('T')[0],
    purpose: '',
    notes: '',
  });

  const [authForm, setAuthForm] = useState<AuthorizeTravelExpenseAdvanceRequest>({
    authorizedAmount: 0,
    firstAuthorizer: '',
    secondAuthorizer: '',
    notes: '',
  });

  const [disburseForm, setDisburseForm] = useState<CreateTravelExpenseDisbursementRequest>({
    paymentMethod: DisbursementMethod.SpeiTransfer,
    bankKey: '',
    bankAccountNumber: '',
    disbursedAmount: 0,
    transactionReference: '',
    disbursedBy: '',
    notes: '',
  });

  const [voucherForm, setVoucherForm] = useState<RegisterTravelExpenseVoucherRequest>({
    expenseConceptCode: '',
    expenseConceptName: '',
    category: TravelExpenseCategory.Combustible,
    documentType: ExpenseDocumentType.CfdiFactura,
    documentFolio: '',
    vendorRfc: '',
    vendorName: '',
    expenseDateUtc: new Date().toISOString().split('T')[0],
    subtotalAmount: 0,
    taxAmount: 0,
    totalAmount: 0,
    isDeductible: true,
    nonDeductibleReason: '',
    fiscalUuid: '',
    notes: '',
  });

  const [liquidateForm, setLiquidateForm] = useState<LiquidateTravelExpenseAdvanceRequest>({
    actualReturnDateUtc: new Date().toISOString().split('T')[0],
    liquidatedBy: '',
    notes: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    advances,
    setAdvances,
    dashboardSummary,
    setDashboardSummary,
    filterEmployee,
    setFilterEmployee,
    filterStatus,
    setFilterStatus,
    feedback,
    setFeedback,
    isNewAdvanceModalOpen,
    setIsNewAdvanceModalOpen,
    isAuthorizeModalOpen,
    setIsAuthorizeModalOpen,
    isDisburseModalOpen,
    setIsDisburseModalOpen,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    isLiquidateModalOpen,
    setIsLiquidateModalOpen,
    selectedAdvance,
    setSelectedAdvance,
    newAdvanceForm,
    setNewAdvanceForm,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    voucherForm,
    setVoucherForm,
    liquidateForm,
    setLiquidateForm,
  };
}

export type TravelExpensesState = ReturnType<typeof useTravelExpensesState>;
