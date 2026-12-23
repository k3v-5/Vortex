import { useState } from 'react';
import {
  FixedAssetTypeDto,
  CreateFixedAssetTypeRequest,
  FixedAssetInvoiceConceptDto,
  CreateFixedAssetInvoiceConceptRequest,
  FixedAssetDisposalInvoiceDto,
  CreateFixedAssetDisposalInvoiceRequest,
  FixedAssetAcquisitionInvoiceDto,
  RegisterFixedAssetAcquisitionInvoiceRequest,
  FixedAssetDepreciationLedgerDto,
  GenerateMonthlyDepreciationRequest,
  MobileAssetTelemetryPositionDto,
  AssetIdleUnitMonitoringDto,
  FixedAssetKpiSummaryDto,
} from '../../types/modular-engine';

export type FixedAssetAndDepreciationTab =
  | 'disposals'
  | 'depreciation'
  | 'telemetry'
  | 'idleUnits'
  | 'catalogs';

export function useFixedAssetAndDepreciationState() {
  const [activeTab, setActiveTab] =
    useState<FixedAssetAndDepreciationTab>('disposals');
  const [loading, setLoading] = useState<boolean>(true);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [toastMessage, setToastMessage] = useState<{
    text: string;
    type: 'success' | 'error' | 'info';
  } | null>(null);

  const [kpis, setKpis] = useState<FixedAssetKpiSummaryDto | null>(null);
  const [assetTypes, setAssetTypes] = useState<FixedAssetTypeDto[]>([]);
  const [invoiceConcepts, setInvoiceConcepts] = useState<
    FixedAssetInvoiceConceptDto[]
  >([]);
  const [disposalInvoices, setDisposalInvoices] = useState<
    FixedAssetDisposalInvoiceDto[]
  >([]);
  const [acquisitionInvoices, setAcquisitionInvoices] = useState<
    FixedAssetAcquisitionInvoiceDto[]
  >([]);
  const [depreciationLedgers, setDepreciationLedgers] = useState<
    FixedAssetDepreciationLedgerDto[]
  >([]);
  const [telemetryPositions, setTelemetryPositions] = useState<
    MobileAssetTelemetryPositionDto[]
  >([]);
  const [idleUnits, setIdleUnits] = useState<AssetIdleUnitMonitoringDto[]>([]);

  const [showCreateDisposalModal, setShowCreateDisposalModal] =
    useState<boolean>(false);
  const [showCreateTypeModal, setShowCreateTypeModal] =
    useState<boolean>(false);
  const [showCreateConceptModal, setShowCreateConceptModal] =
    useState<boolean>(false);
  const [showAcquisitionModal, setShowAcquisitionModal] =
    useState<boolean>(false);
  const [showDepreciationModal, setShowDepreciationModal] =
    useState<boolean>(false);
  const [showCancelDisposalModal, setShowCancelDisposalModal] =
    useState<boolean>(false);
  const [showCancelDepreciationModal, setShowCancelDepreciationModal] =
    useState<boolean>(false);
  const [showAuthorizeDispatchModal, setShowAuthorizeDispatchModal] =
    useState<boolean>(false);

  const [selectedDisposalId, setSelectedDisposalId] = useState<number | null>(
    null
  );
  const [selectedDepreciationId, setSelectedDepreciationId] = useState<
    number | null
  >(null);
  const [selectedIdleUnit, setSelectedIdleUnit] =
    useState<AssetIdleUnitMonitoringDto | null>(null);

  const [disposalForm, setDisposalForm] =
    useState<CreateFixedAssetDisposalInvoiceRequest>({
      assetId: 0,
      conceptId: 0,
      buyerRfc: '',
      buyerName: '',
      buyerTaxRegime: '',
      buyerPostalCode: '',
      currency: 'MXN',
      exchangeRate: 1.0,
      salePrice: 0,
      taxRatePercentage: 16.0,
      notes: '',
      approvalToken: '',
    });

  const [typeForm, setTypeForm] = useState<CreateFixedAssetTypeRequest>({
    assetTypeCode: '',
    name: '',
    nameEnglish: '',
    showOnMap: true,
    annualDepreciationPercentage: 25.0,
    usefulLifeMonths: 48,
  });

  const [conceptForm, setConceptForm] =
    useState<CreateFixedAssetInvoiceConceptRequest>({
      code: '',
      name: '',
      countsForSales: true,
      isAutomaticMaintenanceService: false,
    });

  const [acquisitionForm, setAcquisitionForm] =
    useState<RegisterFixedAssetAcquisitionInvoiceRequest>({
      providerInvoiceFolio: '',
      providerRfc: '',
      providerName: '',
      invoiceDateUtc: new Date().toISOString(),
      totalAmount: 0,
      currency: 'MXN',
      notes: '',
    });

  const [depreciationForm, setDepreciationForm] =
    useState<GenerateMonthlyDepreciationRequest>({
      fiscalYear: new Date().getFullYear(),
      fiscalPeriodMonth: new Date().getMonth() + 1,
    });

  const [cancelDisposalReason, setCancelDisposalReason] = useState<string>('');
  const [cancelDisposalToken, setCancelDisposalToken] = useState<string>('');
  const [cancelDepreciationReason, setCancelDepreciationReason] =
    useState<string>('');
  const [cancelDepreciationToken, setCancelDepreciationToken] =
    useState<string>('');
  const [dispatchRemarks, setDispatchRemarks] = useState<string>('');

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    searchTerm,
    setSearchTerm,
    toastMessage,
    setToastMessage,
    kpis,
    setKpis,
    assetTypes,
    setAssetTypes,
    invoiceConcepts,
    setInvoiceConcepts,
    disposalInvoices,
    setDisposalInvoices,
    acquisitionInvoices,
    setAcquisitionInvoices,
    depreciationLedgers,
    setDepreciationLedgers,
    telemetryPositions,
    setTelemetryPositions,
    idleUnits,
    setIdleUnits,
    showCreateDisposalModal,
    setShowCreateDisposalModal,
    showCreateTypeModal,
    setShowCreateTypeModal,
    showCreateConceptModal,
    setShowCreateConceptModal,
    showAcquisitionModal,
    setShowAcquisitionModal,
    showDepreciationModal,
    setShowDepreciationModal,
    showCancelDisposalModal,
    setShowCancelDisposalModal,
    showCancelDepreciationModal,
    setShowCancelDepreciationModal,
    showAuthorizeDispatchModal,
    setShowAuthorizeDispatchModal,
    selectedDisposalId,
    setSelectedDisposalId,
    selectedDepreciationId,
    setSelectedDepreciationId,
    selectedIdleUnit,
    setSelectedIdleUnit,
    disposalForm,
    setDisposalForm,
    typeForm,
    setTypeForm,
    conceptForm,
    setConceptForm,
    acquisitionForm,
    setAcquisitionForm,
    depreciationForm,
    setDepreciationForm,
    cancelDisposalReason,
    setCancelDisposalReason,
    cancelDisposalToken,
    setCancelDisposalToken,
    cancelDepreciationReason,
    setCancelDepreciationReason,
    cancelDepreciationToken,
    setCancelDepreciationToken,
    dispatchRemarks,
    setDispatchRemarks,
  };
}
