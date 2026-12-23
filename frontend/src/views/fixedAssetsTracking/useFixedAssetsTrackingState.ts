import { useState } from 'react';
import {
  CapitalizableAssetDto,
  FixedAssetCategoryDto,
  FixedAssetsSummaryDto,
  CapitalizableAssetDetailDto,
  CreateOrUpdateAssetPayload,
  CreateAssetCategoryPayload,
  IngestTelemetryPositionPayload,
  RegisterAssetInvoicePayload,
  CalculateAssetDepreciationPayload,
  LookupItem,
} from '../../types/modular-engine';

export type FixedAssetsTrackingTab =
  | 'fleet-assets'
  | 'telemetry-map'
  | 'depreciation'
  | 'invoicing'
  | 'lookups';

export function useFixedAssetsTrackingState() {
  const [activeTab, setActiveTab] =
    useState<FixedAssetsTrackingTab>('fleet-assets');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [summary, setSummary] = useState<FixedAssetsSummaryDto | null>(null);
  const [assets, setAssets] = useState<CapitalizableAssetDto[]>([]);
  const [categories, setCategories] = useState<FixedAssetCategoryDto[]>([]);

  const [selectedAssetId, setSelectedAssetId] = useState<number | null>(null);
  const [assetDetail, setAssetDetail] =
    useState<CapitalizableAssetDetailDto | null>(null);
  const [loadingDetail, setLoadingDetail] = useState(false);

  const [showAssetModal, setShowAssetModal] = useState(false);
  const [showCategoryModal, setShowCategoryModal] = useState(false);
  const [showTelemetryModal, setShowTelemetryModal] = useState(false);
  const [showInvoiceModal, setShowInvoiceModal] = useState(false);
  const [showDepreciationModal, setShowDepreciationModal] = useState(false);
  const [showDetailModal, setShowDetailModal] = useState(false);

  const [assetForm, setAssetForm] = useState<CreateOrUpdateAssetPayload>({
    categoryId: 0,
    assetCode: '',
    economicNumber: '',
    serialVinNumber: '',
    licensePlates: '',
    brand: '',
    model: '',
    modelYear: 2024,
    capacity: '',
    description: '',
    acquisitionDate: new Date().toISOString().split('T')[0],
    acquisitionCost: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    salvageValue: 0,
    status: 0,
    currentLocationOrHub: '',
    isMotorized: true,
    hasTelematicsGps: true,
  });

  const [categoryForm, setCategoryForm] = useState<CreateAssetCategoryPayload>({
    code: '',
    name: '',
    description: '',
    annualDepreciationRatePercent: 0,
    accountingTemplateCode: '',
    isActive: true,
  });

  const [telemetryForm, setTelemetryForm] =
    useState<IngestTelemetryPositionPayload>({
      assetId: 0,
      latitude: 19.502,
      longitude: -99.1234,
      altitudeMeters: 0,
      speedKmh: 0,
      headingDegrees: 180,
      batteryLevelPercent: 0,
      cumulativeOdometerKm: 0,
      telematicsProvider: 'TTK',
      lastStreetOrHighway: '',
      municipalityOrZone: '',
      stateOrProvince: '',
      panicButtonPressed: false,
      ignitionOn: true,
    });

  const [invoiceForm, setInvoiceForm] = useState<RegisterAssetInvoicePayload>({
    assetId: undefined,
    invoiceFolio: '',
    fiscalUuid: '',
    beneficiaryId: 0,
    beneficiaryName: '',
    beneficiaryTaxId: '',
    invoiceDate: new Date().toISOString().split('T')[0],
    currency: 'MXN',
    exchangeRate: 1.0,
    subtotalAmount: 0,
    taxesAmount: 0,
    totalAmount: 0,
    conceptDescription: '',
    isExportUsa: false,
    accountingEntryFolio: '',
  });

  const [depreciationForm, setDepreciationForm] =
    useState<CalculateAssetDepreciationPayload>({
      assetId: 0,
      fiscalYear: 2026,
      fiscalMonth: 1,
    });

  const [selectedLookupItem, setSelectedLookupItem] =
    useState<LookupItem | null>(null);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    summary,
    setSummary,
    assets,
    setAssets,
    categories,
    setCategories,
    selectedAssetId,
    setSelectedAssetId,
    assetDetail,
    setAssetDetail,
    loadingDetail,
    setLoadingDetail,
    showAssetModal,
    setShowAssetModal,
    showCategoryModal,
    setShowCategoryModal,
    showTelemetryModal,
    setShowTelemetryModal,
    showInvoiceModal,
    setShowInvoiceModal,
    showDepreciationModal,
    setShowDepreciationModal,
    showDetailModal,
    setShowDetailModal,
    assetForm,
    setAssetForm,
    categoryForm,
    setCategoryForm,
    telemetryForm,
    setTelemetryForm,
    invoiceForm,
    setInvoiceForm,
    depreciationForm,
    setDepreciationForm,
    selectedLookupItem,
    setSelectedLookupItem,
  };
}
