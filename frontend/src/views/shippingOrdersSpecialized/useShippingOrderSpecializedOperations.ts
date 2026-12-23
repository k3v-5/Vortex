import { useCallback } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type { ShippingOrderSpecializedState } from './useShippingOrderSpecializedState';
import type {
  UpdateOrderPricingPayload,
  AddSpecializedProductPayload,
  RegisterCofeprisDetailPayload,
  RegisterInternationalCargoPayload,
  RegisterTankerDetailPayload,
  AddPickupStopPayload,
} from '../../types/modular-engine';

export function useShippingOrderSpecializedOperations(state: ShippingOrderSpecializedState) {
  const { user } = useAuth();
  const {
    companyId,
    selectedOrderId,
    searchTerm,
    setLoading,
    setStatusMessage,
    setKpiSummary,
    setPendingOrders,
    setPricingItems,
    setPricingHistory,
    setProducts,
    setPickupStops,
    // Pricing
    selectedPricingItem,
    newSubtotal,
    modificationReason,
    isSpecialB1,
    setIsUpdatePricingOpen,
    // Products
    newProductName,
    newSatCode,
    newTariffFraction,
    newQuantity,
    newUnitOfMeasure,
    newGrossWeight,
    newPackagingType,
    newCargoSector,
    newIsHazardous,
    newHazardousCode,
    setIsAddProductOpen,
    pendingOrders,
    // COFEPRIS
    selectedProductForSatellite,
    sanitaryRegNumber,
    batchNumber,
    expirationDate,
    tempMin,
    tempMax,
    pharmaForm,
    issuingLab,
    requiresArmedEscort,
    setIsCofeprisModalOpen,
    // International
    customsDeclarationNumber,
    customsOfficeCode,
    customsBrokerPatent,
    customsRegimeCode,
    countryOfOrigin,
    customsValueUsd,
    usManifestUuid,
    setIsInternationalModalOpen,
    // Tanker
    tankerType,
    compartmentCount,
    vaporPressure,
    washFolio,
    washDate,
    washingStation,
    domeSeal,
    dischargeSeal,
    isFoodGrade,
    setIsTankerModalOpen,
    // Stops
    pickupStops,
    stopFacility,
    stopAddress,
    stopPostalCode,
    stopCity,
    stopState,
    stopContact,
    stopPhone,
    stopNotes,
    setIsAddStopOpen,
    setError,
    setActionError,
  } = state;

  const loadInitialData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, pendingRes, pricingRes, historyRes, prodRes, stopRes] = await Promise.all([
        api.shippingOrdersSpecialized.getKpiSummary(companyId),
        api.shippingOrdersSpecialized.getPendingInvoicing(searchTerm, companyId),
        api.shippingOrdersSpecialized.getPricingItems(selectedOrderId || undefined, companyId),
        api.shippingOrdersSpecialized.getPricingHistory(selectedOrderId || undefined, companyId),
        api.shippingOrdersSpecialized.getProducts(selectedOrderId || undefined, companyId),
        api.shippingOrdersSpecialized.getPickupStops(selectedOrderId || undefined, companyId),
      ]);
      setKpiSummary(kpiRes);
      setPendingOrders(pendingRes);
      setPricingItems(pricingRes);
      setPricingHistory(historyRes);
      setProducts(prodRes);
      setPickupStops(stopRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos operativos de pedidos');
    } finally {
      setLoading(false);
    }
  }, [
    companyId,
    selectedOrderId,
    searchTerm,
    setLoading,
    setKpiSummary,
    setPendingOrders,
    setPricingItems,
    setPricingHistory,
    setProducts,
    setPickupStops,
  ]);

  const handleUpdatePricing = async () => {
    if (!selectedPricingItem) return;
    try {
      setLoading(true);
      setActionError(null);
      const payload: UpdateOrderPricingPayload = {
        shippingOrderId: selectedPricingItem.shippingOrderId,
        orderFolio: selectedPricingItem.orderFolio,
        chargeConceptId: selectedPricingItem.chargeConceptId,
        chargeConceptCode: selectedPricingItem.chargeConceptCode,
        chargeConceptDescription: selectedPricingItem.chargeConceptDescription,
        newSubtotal: Number(newSubtotal),
        taxIvaPercentage: selectedPricingItem.taxIvaPercentage,
        taxRetIvaPercentage: selectedPricingItem.taxRetIvaPercentage,
        currency: selectedPricingItem.currency,
        modificationReason,
        isSpecialB1Tariff: isSpecialB1,
        authorizedBy: user?.fullName || user?.username || '',
      };
      await api.shippingOrdersSpecialized.updatePricing(payload, companyId);
      setIsUpdatePricingOpen(false);
      setStatusMessage('Tarifa actualizada y registrada exitosamente en la bitácora de auditoría.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al actualizar tarifa: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  const handleAddProduct = async () => {
    const orderId = selectedOrderId || (pendingOrders.length > 0 ? pendingOrders[0].shippingOrderId : 201);
    try {
      setLoading(true);
      setActionError(null);
      const payload: AddSpecializedProductPayload = {
        shippingOrderId: orderId,
        productName: newProductName,
        satProductCode: newSatCode,
        tariffFraction: newTariffFraction,
        quantity: Number(newQuantity),
        unitOfMeasure: newUnitOfMeasure,
        grossWeightKg: Number(newGrossWeight),
        netWeightKg: Number(newGrossWeight) * 0.95,
        packagingType: newPackagingType,
        isHazardousMaterial: newIsHazardous,
        hazardousMaterialCode: newHazardousCode,
        cargoSector: newCargoSector,
      };
      await api.shippingOrdersSpecialized.addProduct(payload, companyId);
      setIsAddProductOpen(false);
      setStatusMessage('Mercancía agregada satisfactoriamente al pedido.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al agregar producto: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  const handleSaveCofepris = async () => {
    if (!selectedProductForSatellite) return;
    try {
      setLoading(true);
      setActionError(null);
      const payload: RegisterCofeprisDetailPayload = {
        shippingOrderId: selectedProductForSatellite.shippingOrderId,
        productId: selectedProductForSatellite.id,
        sanitaryRegistrationNumber: sanitaryRegNumber,
        batchNumber: batchNumber,
        expirationDate: new Date(expirationDate).toISOString(),
        requiredTemperatureMinC: Number(tempMin),
        requiredTemperatureMaxC: Number(tempMax),
        pharmaceuticalForm: pharmaForm,
        issuingLaboratory: issuingLab,
        requiresArmedEscort: requiresArmedEscort,
      };
      await api.shippingOrdersSpecialized.registerCofepris(payload, companyId);
      setIsCofeprisModalOpen(false);
      setStatusMessage('Certificación sanitaria COFEPRIS vinculada correctamente.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error COFEPRIS: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  const handleSaveInternational = async () => {
    if (!selectedProductForSatellite) return;
    try {
      setLoading(true);
      setActionError(null);
      const payload: RegisterInternationalCargoPayload = {
        shippingOrderId: selectedProductForSatellite.shippingOrderId,
        productId: selectedProductForSatellite.id,
        customsDeclarationNumber: customsDeclarationNumber,
        customsOfficeCode: customsOfficeCode,
        customsBrokerPatent: customsBrokerPatent,
        customsRegimeCode: customsRegimeCode,
        countryOfOrigin: countryOfOrigin,
        declaredCustomsValueUsd: Number(customsValueUsd),
        usCustomsManifestUuid: usManifestUuid,
      };
      await api.shippingOrdersSpecialized.registerInternational(payload, companyId);
      setIsInternationalModalOpen(false);
      setStatusMessage('Tránsito aduanal e IMMEX registrado exitosamente.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error Tránsito Internacional: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  const handleSaveTanker = async () => {
    if (!selectedProductForSatellite) return;
    try {
      setLoading(true);
      setActionError(null);
      const payload: RegisterTankerDetailPayload = {
        shippingOrderId: selectedProductForSatellite.shippingOrderId,
        productId: selectedProductForSatellite.id,
        tankerType: tankerType,
        compartmentCount: Number(compartmentCount),
        vaporPressurePsi: Number(vaporPressure),
        washCertificateFolio: washFolio,
        washCertificateDateUtc: new Date(washDate).toISOString(),
        washingStationName: washingStation,
        domeSecuritySeal1: domeSeal,
        dischargeValveSecuritySeal: dischargeSeal,
        isFoodGradeCertified: isFoodGrade,
      };
      await api.shippingOrdersSpecialized.registerTanker(payload, companyId);
      setIsTankerModalOpen(false);
      setStatusMessage('Certificado de lavado y sellos de cisterna registrados.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error Cisterna/Pipa: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  const handleAddStop = async () => {
    const orderId = selectedOrderId || (pendingOrders.length > 0 ? pendingOrders[0].shippingOrderId : 202);
    try {
      setLoading(true);
      setActionError(null);
      const payload: AddPickupStopPayload = {
        shippingOrderId: orderId,
        sequenceNumber: pickupStops.length + 1,
        facilityName: stopFacility,
        address: stopAddress,
        postalCode: stopPostalCode,
        city: stopCity,
        state: stopState,
        scheduledPickupDateUtc: new Date().toISOString(),
        contactPerson: stopContact,
        contactPhone: stopPhone,
        notes: stopNotes,
      };
      await api.shippingOrdersSpecialized.addPickupStop(payload, companyId);
      setIsAddStopOpen(false);
      setStatusMessage('Parada de recolección agregada a la ruta del pedido.');
      await loadInitialData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error Recolección: ${errorMsg}`);
    } finally {
      setLoading(false);
    }
  };

  return {
    loadInitialData,
    handleUpdatePricing,
    handleAddProduct,
    handleSaveCofepris,
    handleSaveInternational,
    handleSaveTanker,
    handleAddStop,
  };
}
