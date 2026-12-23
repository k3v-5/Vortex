import { useCallback } from 'react';
import { api as apiClient } from '../../api/client';
import { useFixedAssetsTrackingState } from './useFixedAssetsTrackingState';

type StateType = ReturnType<typeof useFixedAssetsTrackingState>;

export function useFixedAssetsTrackingOperations(state: StateType) {
  const {
    setLoading,
    setError,
    setSummary,
    setAssets,
    setCategories,
    setSelectedAssetId,
    setAssetDetail,
    setLoadingDetail,
    setShowDetailModal,
    setShowAssetModal,
    setShowCategoryModal,
    setShowTelemetryModal,
    setShowInvoiceModal,
    setShowDepreciationModal,
    selectedAssetId,
    assetForm,
    categoryForm,
    telemetryForm,
    invoiceForm,
    depreciationForm,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [sumRes, assetsRes, catsRes] = await Promise.all([
        apiClient.fixedAssets.getSummary(),
        apiClient.fixedAssets.getAssets(),
        apiClient.fixedAssets.getCategories(),
      ]);
      setSummary(sumRes);
      setAssets(assetsRes);
      setCategories(catsRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando activos fijos y telemetría.');
    } finally {
      setLoading(false);
    }
  }, [setLoading, setError, setSummary, setAssets, setCategories]);

  const handleOpenDetail = useCallback(
    async (assetId: number) => {
      setSelectedAssetId(assetId);
      setLoadingDetail(true);
      setShowDetailModal(true);
      try {
        const detail = await apiClient.fixedAssets.getAssetDetail(assetId);
        setAssetDetail(detail);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Error cargando detalle de activo.');
      } finally {
        setLoadingDetail(false);
      }
    },
    [setSelectedAssetId, setLoadingDetail, setShowDetailModal, setAssetDetail, setError]
  );

  const handleSaveAsset = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (selectedAssetId && selectedAssetId > 0) {
        await apiClient.fixedAssets.updateAsset(selectedAssetId, assetForm);
      } else {
        await apiClient.fixedAssets.createAsset(assetForm);
      }
      setShowAssetModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error guardando activo.');
    }
  };

  const handleSaveCategory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiClient.fixedAssets.createCategory(categoryForm);
      setShowCategoryModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando categoría.');
    }
  };

  const handleSaveTelemetry = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiClient.fixedAssets.ingestTelemetryPosition(telemetryForm);
      setShowTelemetryModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error procesando telemetría.');
    }
  };

  const handleSaveInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiClient.fixedAssets.registerInvoice(invoiceForm);
      setShowInvoiceModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando factura.');
    }
  };

  const handleCalculateDepreciation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiClient.fixedAssets.calculateDepreciation(depreciationForm);
      setShowDepreciationModal(false);
      if (selectedAssetId) {
        await handleOpenDetail(selectedAssetId);
      }
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error calculando depreciación.');
    }
  };

  return {
    loadData,
    handleOpenDetail,
    handleSaveAsset,
    handleSaveCategory,
    handleSaveTelemetry,
    handleSaveInvoice,
    handleCalculateDepreciation,
  };
}
