import { useState } from 'react';
import {
  VendorTaxInvoiceDto,
  VendorInvoiceSummaryKpiDto,
  RegisterVendorInvoiceRequest,
  ValidateVendorInvoiceSatRequest,
  AuthorizeVendorInvoiceRequest,
  BatchPostVendorInvoicesRequest,
  BatchPostResultDto,
  AttachVendorCarrierComplementRequest,
  RecordVendorInvoiceCancellationRequest,
} from '../../types/modular-engine';

export type InvoicingTabType = 'vault' | 'approvals' | 'batchPosting' | 'carrierComplements' | 'auditAndCancellation';

export const useVendorInvoicingState = (initialCompanyId: number) => {
  const [activeTab, setActiveTab] = useState<InvoicingTabType>('vault');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<VendorInvoiceSummaryKpiDto | null>(null);
  const [invoices, setInvoices] = useState<VendorTaxInvoiceDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [categoryFilter, setCategoryFilter] = useState<string>('');
  const [satStatusFilter, setSatStatusFilter] = useState<string>('');
  const [approvalStatusFilter, setApprovalStatusFilter] = useState<string>('');

  const [selectedInvoiceIds, setSelectedInvoiceIds] = useState<number[]>([]);
  const [batchPostResult, setBatchPostResult] = useState<BatchPostResultDto | null>(null);

  const [showNewInvoiceModal, setShowNewInvoiceModal] = useState<boolean>(false);
  const [showValidateSatModal, setShowValidateSatModal] = useState<boolean>(false);
  const [showApprovalModal, setShowApprovalModal] = useState<boolean>(false);
  const [showBatchPostModal, setShowBatchPostModal] = useState<boolean>(false);
  const [showCarrierComplementModal, setShowCarrierComplementModal] = useState<boolean>(false);
  const [showCancellationModal, setShowCancellationModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);

  const [selectedInvoice, setSelectedInvoice] = useState<VendorTaxInvoiceDto | null>(null);

  const [newInvoiceForm, setNewInvoiceForm] = useState<RegisterVendorInvoiceRequest>({
    companyId: initialCompanyId,
    series: 'F',
    invoiceFolio: '',
    fiscalUuid: '',
    issuedAtUtc: new Date().toISOString(),
    stampedAtUtc: new Date().toISOString(),
    vendorId: 0,
    vendorRfc: '',
    vendorLegalName: '',
    vendorTaxRegime: '',
    vendorPostalCode: '',
    receiverRfc: '',
    receiverLegalName: '',
    cfdiUse: 'G03',
    subtotalAmount: 0,
    discountAmount: 0,
    ivaAmount: 0,
    ivaWithholdingAmount: 0,
    isrWithholdingAmount: 0,
    totalAmount: 0,
    currencyCode: 'MXN',
    exchangeRate: 1.0,
    paymentMethod: 'PPD',
    paymentFormCode: '99',
    expenseCategory: 'FletePermisionarioTercero',
    purchaseOrderId: 0,
    purchaseOrderFolio: '',
    purchaseOrderTotalExpected: 0,
    notes: '',
    items: [
      {
        itemNumber: 1,
        productServiceSatCode: '',
        unitOfMeasureSatCode: '',
        internalSku: '',
        description: '',
        quantity: 0,
        unitPrice: 0,
        subtotal: 0,
        discount: 0,
        ivaRatePercentage: 0,
        ivaAmount: 0,
        total: 0,
      },
    ],
    addendaFields: {
      DeliveryPointGln: '',
      PurchaseOrderReference: '',
      Department: '',
    },
  });

  const [validateSatForm, setValidateSatForm] = useState<ValidateVendorInvoiceSatRequest>({
    invoiceId: 0,
    satStatus: 'Vigente',
    blacklistStatus: 'Limpio',
    validationMessage: '',
  });

  const [approvalForm, setApprovalForm] = useState<AuthorizeVendorInvoiceRequest>({
    invoiceId: 0,
    authorizerUsername: '',
    notes: '',
    dualApprovalGranted: true,
  });

  const [batchPostForm, setBatchPostForm] = useState<BatchPostVendorInvoicesRequest>({
    companyId: initialCompanyId,
    invoiceIds: [],
    postedByUsername: '',
    accountingPeriodCode: '',
  });

  const [carrierComplementForm, setCarrierComplementForm] = useState<AttachVendorCarrierComplementRequest>({
    invoiceId: 0,
    carrierPermitNumberSct: '',
    vehicleTractorPlate: '',
    driverLicenseNumber: '',
    driverFullName: '',
    originLocationAddress: '',
    destinationLocationAddress: '',
    totalDistanceKm: 0,
    totalWeightTons: 0,
    securitySealNumber: '',
    verifiedByUsername: '',
  });

  const [cancellationForm, setCancellationForm] = useState<RecordVendorInvoiceCancellationRequest>({
    invoiceId: 0,
    satCancellationReasonCode: '',
    replacementFiscalUuid: '',
    requestedByUsername: '',
    cancellationReceiptXmlSnippet: '',
    cancellationNotes: '',
  });

  const toggleSelectInvoice = (id: number) => {
    setSelectedInvoiceIds((prev) => (prev.includes(id) ? prev.filter((item) => item !== id) : [...prev, id]));
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    dashboard,
    setDashboard,
    invoices,
    setInvoices,
    searchTerm,
    setSearchTerm,
    categoryFilter,
    setCategoryFilter,
    satStatusFilter,
    setSatStatusFilter,
    approvalStatusFilter,
    setApprovalStatusFilter,
    selectedInvoiceIds,
    setSelectedInvoiceIds,
    toggleSelectInvoice,
    batchPostResult,
    setBatchPostResult,
    showNewInvoiceModal,
    setShowNewInvoiceModal,
    showValidateSatModal,
    setShowValidateSatModal,
    showApprovalModal,
    setShowApprovalModal,
    showBatchPostModal,
    setShowBatchPostModal,
    showCarrierComplementModal,
    setShowCarrierComplementModal,
    showCancellationModal,
    setShowCancellationModal,
    showDetailModal,
    setShowDetailModal,
    selectedInvoice,
    setSelectedInvoice,
    newInvoiceForm,
    setNewInvoiceForm,
    validateSatForm,
    setValidateSatForm,
    approvalForm,
    setApprovalForm,
    batchPostForm,
    setBatchPostForm,
    carrierComplementForm,
    setCarrierComplementForm,
    cancellationForm,
    setCancellationForm,
  };
};

export type VendorInvoicingState = ReturnType<typeof useVendorInvoicingState>;
