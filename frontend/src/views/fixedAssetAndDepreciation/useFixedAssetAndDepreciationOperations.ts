import { useCallback } from 'react';
import { api } from '../../api/client';
import { useFixedAssetAndDepreciationState } from './useFixedAssetAndDepreciationState';

type StateType = ReturnType<typeof useFixedAssetAndDepreciationState>;

export function useFixedAssetAndDepreciationOperations(
  companyId: number,
  actorName: string,
  state: StateType
) {
  const {
    setLoading,
    setToastMessage,
    setKpis,
    setAssetTypes,
    setInvoiceConcepts,
    setDisposalInvoices,
    setAcquisitionInvoices,
    setDepreciationLedgers,
    setTelemetryPositions,
    setIdleUnits,
    disposalForm,
    setShowCreateDisposalModal,
    selectedDisposalId,
    cancelDisposalReason,
    cancelDisposalToken,
    setShowCancelDisposalModal,
    typeForm,
    setShowCreateTypeModal,
    conceptForm,
    setShowCreateConceptModal,
    acquisitionForm,
    setShowAcquisitionModal,
    depreciationForm,
    setShowDepreciationModal,
    selectedDepreciationId,
    cancelDepreciationReason,
    cancelDepreciationToken,
    setShowCancelDepreciationModal,
    selectedIdleUnit,
    dispatchRemarks,
    setShowAuthorizeDispatchModal,
  } = state;

  const showToast = useCallback(
    (text: string, type: 'success' | 'error' | 'info' = 'success') => {
      setToastMessage({ text, type });
      setTimeout(() => setToastMessage(null), 5000);
    },
    [setToastMessage]
  );

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [
        kpisRes,
        typesRes,
        conceptsRes,
        disposalsRes,
        acquisitionsRes,
        depreciationsRes,
        telemetryRes,
        idleRes,
      ] = await Promise.all([
        api.fixedAssetsAndDepreciation.getKpiSummary(companyId),
        api.fixedAssetsAndDepreciation.getAssetTypes(companyId),
        api.fixedAssetsAndDepreciation.getInvoiceConcepts(companyId),
        api.fixedAssetsAndDepreciation.getDisposalInvoices(companyId),
        api.fixedAssetsAndDepreciation.getAcquisitionInvoices(companyId),
        api.fixedAssetsAndDepreciation.getDepreciationLedger(companyId),
        api.fixedAssetsAndDepreciation.getTelemetryPositions(companyId),
        api.fixedAssetsAndDepreciation.getIdleUnits(companyId),
      ]);

      setKpis(kpisRes);
      setAssetTypes(typesRes || []);
      setInvoiceConcepts(conceptsRes || []);
      setDisposalInvoices(disposalsRes || []);
      setAcquisitionInvoices(acquisitionsRes || []);
      setDepreciationLedgers(depreciationsRes || []);
      setTelemetryPositions(telemetryRes || []);
      setIdleUnits(idleRes || []);
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al cargar datos del módulo';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  }, [
    companyId,
    setLoading,
    setKpis,
    setAssetTypes,
    setInvoiceConcepts,
    setDisposalInvoices,
    setAcquisitionInvoices,
    setDepreciationLedgers,
    setTelemetryPositions,
    setIdleUnits,
    showToast,
  ]);

  const handleCreateDisposal = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.createDisposalInvoice(
        companyId,
        disposalForm,
        actorName
      );
      showToast('Factura de activo fijo registrada exitosamente en borrador');
      setShowCreateDisposalModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al registrar la factura de enajenación';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleStampDisposal = async (id: number) => {
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.stampDisposalInvoice(id, companyId, actorName);
      showToast('Factura CFDI 4.0 timbrada exitosamente con el PAC SAT');
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al timbrar factura con el SAT';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleCancelDisposal = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDisposalId) return;
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.cancelDisposalInvoice(
        companyId,
        {
          policyId: selectedDisposalId,
          cancellationReason: cancelDisposalReason,
          approvalToken: cancelDisposalToken || undefined,
        },
        actorName
      );
      showToast('Factura de activo cancelada exitosamente');
      setShowCancelDisposalModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al cancelar la factura';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateType = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.createAssetType(companyId, typeForm, actorName);
      showToast('Tipo de activo clasificado exitosamente');
      setShowCreateTypeModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al crear tipo de activo';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateConcept = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.createInvoiceConcept(
        companyId,
        conceptForm,
        actorName
      );
      showToast('Concepto de facturación registrado exitosamente');
      setShowCreateConceptModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al crear concepto';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterAcquisition = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.registerAcquisitionInvoice(
        companyId,
        acquisitionForm,
        actorName
      );
      showToast('Factura de adquisición vinculada al activo fijo');
      setShowAcquisitionModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al registrar adquisición';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateDepreciation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      const generated =
        await api.fixedAssetsAndDepreciation.generateMonthlyDepreciation(
          companyId,
          depreciationForm,
          actorName
        );
      showToast(
        `Generadas ${generated.length} pólizas de depreciación contable LISR`
      );
      setShowDepreciationModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al generar depreciación';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleCancelDepreciation = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDepreciationId) return;
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.cancelDepreciationPolicy(
        companyId,
        {
          policyId: selectedDepreciationId,
          cancellationReason: cancelDepreciationReason,
          approvalToken: cancelDepreciationToken || undefined,
        },
        actorName
      );
      showToast('Póliza de depreciación cancelada exitosamente');
      setShowCancelDepreciationModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al cancelar póliza de depreciación';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeDispatch = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedIdleUnit) return;
    try {
      setLoading(true);
      await api.fixedAssetsAndDepreciation.authorizeIdleUnitDispatch(
        companyId,
        {
          recordId: selectedIdleUnit.id,
          authorizedBy: actorName || 'SUPERVISOR_TRAFICO',
          remarks: dispatchRemarks,
        },
        actorName
      );
      showToast(
        `Despacho autorizado para la unidad ${selectedIdleUnit.economicNumber}`
      );
      setShowAuthorizeDispatchModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg =
        err instanceof Error ? err.message : 'Error al autorizar despacho';
      showToast(msg, 'error');
    } finally {
      setLoading(false);
    }
  };

  return {
    showToast,
    loadData,
    handleCreateDisposal,
    handleStampDisposal,
    handleCancelDisposal,
    handleCreateType,
    handleCreateConcept,
    handleRegisterAcquisition,
    handleGenerateDepreciation,
    handleCancelDepreciation,
    handleAuthorizeDispatch,
  };
}
