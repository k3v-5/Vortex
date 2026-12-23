import { useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import { useYardTireState } from './useYardTireState';

type YardTireState = ReturnType<typeof useYardTireState>;

export function useYardTireOperations(state: YardTireState) {
  const {
    selectedCompanyId,
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    setSummary,
    setTires,
    setMountings,
    setInspections,
    setPendingTires,
    setRotations,
    setRetreadOrders,
    setScraps,
    setShowCreateTireModal,
    setShowMountModal,
    setShowDismountModal,
    setShowInspectionModal,
    setShowRotationModal,
    setShowRetreadShipModal,
    setShowRetreadRecModal,
    setShowScrapModal,
    tireForm,
    mountForm,
    dismountForm,
    inspForm,
    rotForm,
    shipForm,
    recForm,
    scrapForm,
  } = state;

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setErrorMsg(null);
      const [
        summaryRes,
        tiresRes,
        mountingsRes,
        inspectionsRes,
        pendingRes,
        rotationsRes,
        retreadRes,
        scrapsRes,
      ] = await Promise.all([
        api.getYardTiresSummary(selectedCompanyId),
        api.getYardTires({ companyId: selectedCompanyId }),
        api.getYardTireMountings({ companyId: selectedCompanyId }),
        api.getYardTireInspections({ companyId: selectedCompanyId }),
        api.getYardTiresPendingDismount(selectedCompanyId),
        api.getYardTireRotations({ companyId: selectedCompanyId }),
        api.getYardTireRetreadOrders({ companyId: selectedCompanyId }),
        api.getYardTireScrapDisposals(selectedCompanyId),
      ]);

      setSummary(summaryRes);
      setTires(tiresRes);
      setMountings(mountingsRes);
      setInspections(inspectionsRes);
      setPendingTires(pendingRes);
      setRotations(rotationsRes);
      setRetreadOrders(retreadRes);
      setScraps(scrapsRes);
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al cargar los datos operativos de neumáticos.');
    } finally {
      setLoading(false);
    }
  }, [
    selectedCompanyId,
    setLoading,
    setErrorMsg,
    setSummary,
    setTires,
    setMountings,
    setInspections,
    setPendingTires,
    setRotations,
    setRetreadOrders,
    setScraps,
  ]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  const handleCreateTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createYardTire({ ...tireForm, companyId: selectedCompanyId });
      setSuccessMsg(`Neumático ${tireForm.tireCode} registrado exitosamente.`);
      setShowCreateTireModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar neumático.');
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.mountYardTire({ ...mountForm, companyId: selectedCompanyId });
      setSuccessMsg(`Neumático montado en unidad ${mountForm.unitEconomicNumber} posición ${mountForm.positionCode}.`);
      setShowMountModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar montaje.');
    }
  };

  const handleDismountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.dismountYardTire(dismountForm);
      setSuccessMsg('Neumático desmontado correctamente.');
      setShowDismountModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar desmonte.');
    }
  };

  const handleRecordInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordMillimeterInspection({ ...inspForm, companyId: selectedCompanyId });
      setSuccessMsg('Inspección milimétrica y TPMS registrada con éxito.');
      setShowInspectionModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar inspección.');
    }
  };

  const handleProcessRotation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.executeYardTireRotation({ ...rotForm, companyId: selectedCompanyId });
      setSuccessMsg(`Rotación ejecutada en unidad ${rotForm.unitEconomicNumber} con torque calibrado.`);
      setShowRotationModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al ejecutar rotación.');
    }
  };

  const handleCreateRetreadShipment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createRetreadShipment({ ...shipForm, companyId: selectedCompanyId });
      setSuccessMsg('Orden de envío a renovado creada correctamente.');
      setShowRetreadShipModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar envío a planta.');
    }
  };

  const handleReceiveRetreadOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.receiveRetreadOrder(recForm);
      setSuccessMsg('Recepción de neumático renovado procesada.');
      setShowRetreadRecModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al procesar recepción de renovado.');
    }
  };

  const handleRecordScrap = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordScrapDisposal({ ...scrapForm, companyId: selectedCompanyId });
      setSuccessMsg('Dictamen técnico de baja y certificado ecológico registrado.');
      setShowScrapModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMsg(err instanceof Error ? err.message : 'Error al registrar baja de neumático.');
    }
  };

  return {
    loadData,
    handleCreateTire,
    handleMountTire,
    handleDismountTire,
    handleRecordInspection,
    handleProcessRotation,
    handleCreateRetreadShipment,
    handleReceiveRetreadOrder,
    handleRecordScrap,
  };
}
