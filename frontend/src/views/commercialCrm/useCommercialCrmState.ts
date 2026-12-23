import { useState } from 'react';
import {
  CommercialCrmDashboardKpis,
  CrmCompanyAccountDto,
  CreateCrmCompanyAccountRequest,
  CrmContactPersonDto,
  RegisterCrmContactRequest,
  CrmExecutiveAccountDto,
  RegisterCrmExecutiveRequest,
  CommercialFreightQuotationDto,
  CreateFreightQuotationRequest,
  SimulatedPricingResult,
  CommercialSalesAgreementDto,
  CreateSalesAgreementRequest,
  CrmActivityScheduleDto,
  ScheduleCrmActivityRequest,
} from '../../types/modular-engine';

export function useCommercialCrmState(initialCompanyId: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<string>('accounts');

  const [kpis, setKpis] = useState<CommercialCrmDashboardKpis | null>(null);
  const [accounts, setAccounts] = useState<CrmCompanyAccountDto[]>([]);
  const [quotations, setQuotations] = useState<CommercialFreightQuotationDto[]>([]);
  const [agreements, setAgreements] = useState<CommercialSalesAgreementDto[]>([]);
  const [activities, setActivities] = useState<CrmActivityScheduleDto[]>([]);
  const [executives, setExecutives] = useState<CrmExecutiveAccountDto[]>([]);
  const [selectedAccountContacts, setSelectedAccountContacts] = useState<CrmContactPersonDto[]>([]);
  const [selectedAccountForContacts, setSelectedAccountForContacts] = useState<CrmCompanyAccountDto | null>(null);

  const [isLoadingKpis, setIsLoadingKpis] = useState<boolean>(false);
  const [isLoadingData, setIsLoadingData] = useState<boolean>(false);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [isAccountModalOpen, setIsAccountModalOpen] = useState<boolean>(false);
  const [isContactModalOpen, setIsContactModalOpen] = useState<boolean>(false);
  const [isQuotationModalOpen, setIsQuotationModalOpen] = useState<boolean>(false);
  const [isAgreementModalOpen, setIsAgreementModalOpen] = useState<boolean>(false);
  const [isActivityModalOpen, setIsActivityModalOpen] = useState<boolean>(false);
  const [isExecutiveModalOpen, setIsExecutiveModalOpen] = useState<boolean>(false);
  const [isAuthorizeQuoteModalOpen, setIsAuthorizeQuoteModalOpen] = useState<boolean>(false);
  const [isAuthorizeAgreeModalOpen, setIsAuthorizeAgreeModalOpen] = useState<boolean>(false);
  const [selectedQuotationToAuthorize, setSelectedQuotationToAuthorize] = useState<CommercialFreightQuotationDto | null>(null);
  const [selectedAgreementToAuthorize, setSelectedAgreementToAuthorize] = useState<CommercialSalesAgreementDto | null>(null);
  const [activeBrowserKey, setActiveBrowserKey] = useState<string | null>(null);

  const [simDistanceKm, setSimDistanceKm] = useState<number>(0);
  const [simVehicleConfig, setSimVehicleConfig] = useState<string>('');
  const [simIsHazMat, setSimIsHazMat] = useState<boolean>(false);
  const [simIsRefrigerated, setSimIsRefrigerated] = useState<boolean>(false);
  const [simRequiresCofepris, setSimRequiresCofepris] = useState<boolean>(false);
  const [simTargetMargin, setSimTargetMargin] = useState<number>(0);
  const [simResult, setSimResult] = useState<SimulatedPricingResult | null>(null);

  const [accountForm, setAccountForm] = useState<CreateCrmCompanyAccountRequest>({
    accountCode: '',
    taxIdRfc: '',
    legalName: '',
    tradeName: '',
    industryGiro: '',
    website: '',
    mainPhoneNumber: '',
    mainEmail: '',
    assignedExecutiveId: null,
    creditTermsDays: 0,
    creditLimitAmount: 0,
    operationalNotes: '',
  });

  const [contactForm, setContactForm] = useState<RegisterCrmContactRequest>({
    crmCompanyAccountId: 0,
    firstName: '',
    lastName: '',
    jobTitle: '',
    department: '',
    emailAddress: '',
    phoneNumber: '',
    mobileNumber: '',
    decisionLevel: '',
    isPrimaryContact: true,
  });

  const [executiveForm, setExecutiveForm] = useState<RegisterCrmExecutiveRequest>({
    employeeNumber: '',
    fullName: '',
    corporateEmail: '',
    phoneNumber: '',
    monthlySalesQuota: 0,
    commissionPercentage: 0,
  });

  const [quotationForm, setQuotationForm] = useState<CreateFreightQuotationRequest>({
    crmCompanyAccountId: 0,
    executiveId: 0,
    originCity: '',
    destinationCity: '',
    distanceKm: 0,
    vehicleConfiguration: '',
    isHazMat: false,
    isRefrigerated: false,
    requiresCofepris: false,
    baseFreightCharge: 0,
    estimatedDieselCost: 0,
    estimatedTollsCost: 0,
    specialChargesAmount: 0,
    marginPercentage: 0,
    legalTermsConditions: '',
  });

  const [agreementForm, setAgreementForm] = useState<CreateSalesAgreementRequest>({
    crmCompanyAccountId: 0,
    agreementTitle: '',
    validFrom: new Date().toISOString().split('T')[0],
    validTo: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().split('T')[0],
    agreedFreightRate: 0,
    rateType: 'POR_VIAJE_COMPLETO',
    requiresCofeprisValidation: false,
    cofeprisSector: 'FARMACO_MEDICO',
    sanitaryRegistrationNumber: '',
  });

  const [activityForm, setActivityForm] = useState<ScheduleCrmActivityRequest>({
    crmCompanyAccountId: 0,
    executiveId: 0,
    activityType: 'REUNION_COMERCIAL',
    subject: '',
    description: '',
    scheduledStartUtc: new Date(Date.now() + 2 * 24 * 3600 * 1000).toISOString(),
    scheduledEndUtc: new Date(Date.now() + 2 * 24 * 3600 * 1000 + 3600 * 1000).toISOString(),
  });

  const [authComment, setAuthComment] = useState<string>('');

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    accounts,
    setAccounts,
    quotations,
    setQuotations,
    agreements,
    setAgreements,
    activities,
    setActivities,
    executives,
    setExecutives,
    selectedAccountContacts,
    setSelectedAccountContacts,
    selectedAccountForContacts,
    setSelectedAccountForContacts,
    isLoadingKpis,
    setIsLoadingKpis,
    isLoadingData,
    setIsLoadingData,
    isSubmitting,
    setIsSubmitting,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    isAccountModalOpen,
    setIsAccountModalOpen,
    isContactModalOpen,
    setIsContactModalOpen,
    isQuotationModalOpen,
    setIsQuotationModalOpen,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    isActivityModalOpen,
    setIsActivityModalOpen,
    isExecutiveModalOpen,
    setIsExecutiveModalOpen,
    isAuthorizeQuoteModalOpen,
    setIsAuthorizeQuoteModalOpen,
    isAuthorizeAgreeModalOpen,
    setIsAuthorizeAgreeModalOpen,
    selectedQuotationToAuthorize,
    setSelectedQuotationToAuthorize,
    selectedAgreementToAuthorize,
    setSelectedAgreementToAuthorize,
    activeBrowserKey,
    setActiveBrowserKey,
    simDistanceKm,
    setSimDistanceKm,
    simVehicleConfig,
    setSimVehicleConfig,
    simIsHazMat,
    setSimIsHazMat,
    simIsRefrigerated,
    setSimIsRefrigerated,
    simRequiresCofepris,
    setSimRequiresCofepris,
    simTargetMargin,
    setSimTargetMargin,
    simResult,
    setSimResult,
    accountForm,
    setAccountForm,
    contactForm,
    setContactForm,
    executiveForm,
    setExecutiveForm,
    quotationForm,
    setQuotationForm,
    agreementForm,
    setAgreementForm,
    activityForm,
    setActivityForm,
    authComment,
    setAuthComment,
  };
}

export type CommercialCrmState = ReturnType<typeof useCommercialCrmState>;
