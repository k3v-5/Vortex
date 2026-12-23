import { useEffect } from 'react';
import { Radio, Plus, RefreshCw } from 'lucide-react';
import { VortexButton, VortexErrorState, useVortexI18n } from '../components/vortex';
import {
  useFixedAssetsTrackingState,
  useFixedAssetsTrackingOperations,
  FixedAssetsTrackingSummaryCards,
  FixedAssetsTrackingTabs,
  FixedAssetsTrackingDetailModal,
  FixedAssetsTrackingAssetAndCategoryModals,
  FixedAssetsTrackingTelemetryAndDepreciationModals,
  FixedAssetsTrackingInvoiceModal,
} from './fixedAssetsTracking';

export const FixedAssetsTrackingView = () => {
  const { t } = useVortexI18n();
  const state = useFixedAssetsTrackingState();
  const operations = useFixedAssetsTrackingOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    summary,
    assets,
    categories,
    selectedAssetId,
    setSelectedAssetId,
    assetDetail,
    loadingDetail,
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
  } = state;

  useEffect(() => {
    operations.loadData();
  }, [operations.loadData]);

  const handleOpenNewAsset = () => {
    setSelectedAssetId(null);
    setAssetForm({
      categoryId: categories.length > 0 ? categories[0].id : 1,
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
    setShowAssetModal(true);
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <Radio className="w-7 h-7 text-[var(--vtx-semanticCryoText)]" />
            Activos Fijos, Flota Capitalizable & Telemetría
          </h1>
          <p className="text-sm text-[var(--vtx-textMuted)] mt-1">
            Gestión patrimonial de unidades, telemetría satelital en tiempo real,
            facturación de activos y depreciación fiscal
          </p>
        </div>
        <div className="flex items-center gap-3">
          <VortexButton
            variant="secondary"
            icon={RefreshCw}
            onClick={operations.loadData}
          >
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            icon={Plus}
            onClick={handleOpenNewAsset}
          >
            Nuevo Activo Vehicular
          </VortexButton>
        </div>
      </div>

      {error && (
        <VortexErrorState
          title={t('Error en Activos Fijos & Telemetría')}
          message={error}
          onRetry={operations.loadData}
        />
      )}

      <FixedAssetsTrackingSummaryCards summary={summary} />

      <FixedAssetsTrackingTabs
        activeTab={activeTab}
        setActiveTab={setActiveTab}
        loading={loading}
        assets={assets}
        onOpenDetail={operations.handleOpenDetail}
        onOpenCategoryModal={() => setShowCategoryModal(true)}
        onOpenTelemetryModal={() => setShowTelemetryModal(true)}
        onOpenDepreciationModal={() => setShowDepreciationModal(true)}
        onOpenInvoiceModal={() => setShowInvoiceModal(true)}
        selectedLookupItem={selectedLookupItem}
        setSelectedLookupItem={setSelectedLookupItem}
      />

      <FixedAssetsTrackingDetailModal
        isOpen={showDetailModal}
        onClose={() => setShowDetailModal(false)}
        assetDetail={assetDetail}
        loadingDetail={loadingDetail}
      />

      <FixedAssetsTrackingAssetAndCategoryModals
        showAssetModal={showAssetModal}
        setShowAssetModal={setShowAssetModal}
        selectedAssetId={selectedAssetId}
        assetForm={assetForm}
        setAssetForm={setAssetForm}
        handleSaveAsset={operations.handleSaveAsset}
        categories={categories}
        showCategoryModal={showCategoryModal}
        setShowCategoryModal={setShowCategoryModal}
        categoryForm={categoryForm}
        setCategoryForm={setCategoryForm}
        handleSaveCategory={operations.handleSaveCategory}
      />

      <FixedAssetsTrackingTelemetryAndDepreciationModals
        showTelemetryModal={showTelemetryModal}
        setShowTelemetryModal={setShowTelemetryModal}
        telemetryForm={telemetryForm}
        setTelemetryForm={setTelemetryForm}
        handleSaveTelemetry={operations.handleSaveTelemetry}
        assets={assets}
        showDepreciationModal={showDepreciationModal}
        setShowDepreciationModal={setShowDepreciationModal}
        depreciationForm={depreciationForm}
        setDepreciationForm={setDepreciationForm}
        handleCalculateDepreciation={operations.handleCalculateDepreciation}
      />

      <FixedAssetsTrackingInvoiceModal
        showInvoiceModal={showInvoiceModal}
        setShowInvoiceModal={setShowInvoiceModal}
        invoiceForm={invoiceForm}
        setInvoiceForm={setInvoiceForm}
        handleSaveInvoice={operations.handleSaveInvoice}
      />
    </div>
  );
};

export default FixedAssetsTrackingView;
