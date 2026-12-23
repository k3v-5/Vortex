import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type { useFirstMilePickupState } from './useFirstMilePickupState';
import type {
  CreateFirstMilePickupOrderDto,
  CompletePickupOrderDto,
  ReportPickupIncidentDto,
  CreateCrossDockHubConsolidationDto,
  UpdateCrossDockStatusDto,
  CreatePickupZoneTariffAgreementDto,
  CrossDockStatus,
} from '../../types/modular-engine';

export function useFirstMilePickupOperations(
  state: ReturnType<typeof useFirstMilePickupState>,
  user: { fullName?: string; username?: string } | null,
) {
  const {
    companyId,
    statusFilter,
    searchTerm,
    setLoading,
    setDashboard,
    setOrders,
    setCrossDockManifests,
    setTariffs,
    selectedOrder,
    setSelectedOrder,
    newOrderFolio,
    setNewOrderFolio,
    newCustomerId,
    newCustomerRfc,
    newCustomerName,
    newOriginLocation,
    newOriginAddress,
    newContactPerson,
    newContactPhone,
    newScheduledDate,
    newDriverName,
    newTractorPlate,
    newAgreedAmount,
    newGeneralNotes,
    newPackagesList,
    setNewPackagesList,
    newPkgTracking,
    setNewPkgTracking,
    newPkgDesc,
    setNewPkgDesc,
    newPkgPackaging,
    newPkgQty,
    newPkgGrossWeight,
    setNewPkgGrossWeight,
    newPkgLength,
    newPkgWidth,
    newPkgHeight,
    newPkgDeclaredVal,
    completeReceiverName,
    completePodToken,
    incidentType,
    incidentDesc,
    incidentDelayMinutes,
    cdFolio,
    setCdFolio,
    cdSourceHubName,
    cdDestHubName,
    cdSortingDock,
    cdOutboundDock,
    cdTotalPkgs,
    cdTotalWeight,
    cdSupervisor,
    tariffCode,
    setTariffCode,
    tariffZoneName,
    tariffBaseFee,
    tariffIncWeight,
    tariffExcessPrice,
    tariffFreeWait,
    tariffDetentionFee,
    setShowNewOrderModal,
    setShowCompleteModal,
    setShowIncidentModal,
    setShowNewCrossDockModal,
    setShowNewTariffModal,
    setError,
    setActionError,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    setActionError(null);
    try {
      const [sumRes, ordersRes, cdRes, tariffsRes] = await Promise.all([
        api.getFirstMilePickupSummary(companyId),
        api.getFirstMilePickupOrders({ companyId, status: statusFilter || undefined, search: searchTerm || undefined }),
        api.getCrossDockManifests({ companyId }),
        api.getPickupTariffAgreements({ companyId }),
      ]);

      if (sumRes) setDashboard(sumRes);
      if (ordersRes && ordersRes.items) setOrders(ordersRes.items);
      if (cdRes && cdRes.items) setCrossDockManifests(cdRes.items);
      if (tariffsRes && tariffsRes.items) setTariffs(tariffsRes.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de recolecciones LTL');
    } finally {
      setLoading(false);
    }
  }, [companyId, statusFilter, searchTerm, setLoading, setDashboard, setOrders, setCrossDockManifests, setTariffs, setError, setActionError]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    loadData();
  };

  const handleAddPackageToNewOrder = () => {
    if (!newPkgDesc || newPkgGrossWeight <= 0) return;
    setNewPackagesList([
      ...newPackagesList,
      {
        waybillTrackingCode: newPkgTracking,
        productDescription: newPkgDesc,
        packagingTypeCode: newPkgPackaging,
        quantityPieces: newPkgQty,
        grossWeightKg: newPkgGrossWeight,
        lengthCm: newPkgLength,
        widthCm: newPkgWidth,
        heightCm: newPkgHeight,
        satProductServiceCode: '78101802',
        isHazardousMaterial: false,
        declaredCommercialValue: newPkgDeclaredVal,
      },
    ]);
    setNewPkgTracking(`GUIA-${Date.now().toString().slice(-6)}`);
    setNewPkgDesc('');
    setNewPkgGrossWeight(50);
  };

  const handleRemovePackageFromNewOrder = (idx: number) => {
    setNewPackagesList(newPackagesList.filter((_, i) => i !== idx));
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (newPackagesList.length === 0) {
      setActionError('Debe amparar al menos un paquete o bulto en la recolección.');
      return;
    }

    try {
      const payload: CreateFirstMilePickupOrderDto = {
        companyId,
        pickupFolio: newOrderFolio,
        customerId: newCustomerId,
        customerRfc: newCustomerRfc,
        customerBusinessName: newCustomerName,
        originLocationCode: newOriginLocation,
        originAddress: newOriginAddress,
        contactPerson: newContactPerson,
        contactPhone: newContactPhone,
        scheduledPickupDateUtc: new Date(newScheduledDate).toISOString(),
        assignedDriverName: newDriverName,
        assignedTractorEconomicNumber: newTractorPlate,
        serviceAgreedAmount: Number(newAgreedAmount),
        currency: 'MXN',
        generalNotes: newGeneralNotes,
        packages: newPackagesList,
      };

      await api.createFirstMilePickupOrder(payload);
      setShowNewOrderModal(false);
      setNewOrderFolio('');
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al registrar orden de recolección: ${msg}`);
    }
  };

  const handleScanPackage = async (packageId: number) => {
    try {
      await api.scanPackageAtPickup(packageId, companyId, user?.fullName || user?.username || '');
      loadData();
      if (selectedOrder) {
        const updated = await api.getFirstMilePickupOrderById(selectedOrder.id, companyId);
        setSelectedOrder(updated);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al escanear código de barras de paquete: ${msg}`);
    }
  };

  const handleCompletePickup = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;

    try {
      const payload: CompletePickupOrderDto = {
        id: selectedOrder.id,
        actualDepartureDateUtc: new Date().toISOString(),
        receiverSignatureName: completeReceiverName || 'Personal Autorizado de Embarques',
        digitalProofOfDeliveryPodToken: completePodToken,
        completedByUser: user?.fullName || user?.username || '',
      };

      await api.completeFirstMilePickupOrder(selectedOrder.id, payload, companyId);
      setShowCompleteModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al completar custodia de recolección: ${msg}`);
    }
  };

  const handleReportIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;

    try {
      const payload: ReportPickupIncidentDto = {
        firstMilePickupOrderId: selectedOrder.id,
        incidentFolio: `INC-REC-${Date.now().toString().slice(-6)}`,
        incidentType,
        reportedByDriverName: selectedOrder.assignedDriverName || 'Operador en Sitio',
        detailedDescription: incidentDesc,
        delayTimeInMinutes: Number(incidentDelayMinutes),
      };

      await api.reportPickupIncident(payload, companyId);
      setShowIncidentModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al reportar incidencia de recolección: ${msg}`);
    }
  };

  const handleUpdateCrossDockStatus = async (manifestId: number, newStatus: CrossDockStatus) => {
    try {
      const payload: UpdateCrossDockStatusDto = {
        id: manifestId,
        newStatus,
        updatedByUser: user?.fullName || user?.username || '',
        notes: `Estatus actualizado a ${newStatus} desde consola operativa`,
      };
      await api.updateCrossDockStatus(manifestId, payload, companyId);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al actualizar estatus de manifiesto cross-dock: ${msg}`);
    }
  };

  const handleCreateCrossDock = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateCrossDockHubConsolidationDto = {
        companyId,
        hubManifestFolio: cdFolio,
        sourceHubWarehouseId: 1,
        sourceHubWarehouseName: cdSourceHubName,
        destinationHubWarehouseId: 2,
        destinationHubWarehouseName: cdDestHubName,
        sortingDockNumber: cdSortingDock,
        outboundLoadingDockNumber: cdOutboundDock,
        totalConsolidatedPackages: Number(cdTotalPkgs),
        totalConsolidatedWeightKg: Number(cdTotalWeight),
        supervisorEmployeeName: cdSupervisor,
        notes: 'Manifiesto LTL consolidado en andén hub central',
      };

      await api.createCrossDockManifest(payload);
      setShowNewCrossDockModal(false);
      setCdFolio('');
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al registrar manifiesto cross-dock: ${msg}`);
    }
  };

  const handleCreateTariff = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreatePickupZoneTariffAgreementDto = {
        companyId,
        agreementCode: tariffCode,
        zoneName: tariffZoneName,
        zoneClassification: 'MetropolitanIndustrial',
        basePickupFee: Number(tariffBaseFee),
        includedWeightBaseKg: Number(tariffIncWeight),
        pricePerExcessKg: Number(tariffExcessPrice),
        specialHandlingPalletFee: 150,
        freeWaitTimeMinutes: Number(tariffFreeWait),
        detentionFeePerHour: Number(tariffDetentionFee),
        notes: 'Tarifa preferencial para distribución metropolitana e industrial',
      };

      await api.createPickupTariffAgreement(payload);
      setShowNewTariffModal(false);
      setTariffCode('');
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setActionError(`Error al registrar convenio tarifario: ${msg}`);
    }
  };

  return {
    loadData,
    handleSearch,
    handleAddPackageToNewOrder,
    handleRemovePackageFromNewOrder,
    handleCreateOrder,
    handleScanPackage,
    handleCompletePickup,
    handleReportIncident,
    handleUpdateCrossDockStatus,
    handleCreateCrossDock,
    handleCreateTariff,
  };
}
