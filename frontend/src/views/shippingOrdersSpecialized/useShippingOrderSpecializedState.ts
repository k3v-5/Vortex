import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import type {
  ShippingOrderPricingItemData,
  ShippingOrderPricingHistoryData,
  ShippingOrderSpecializedProductData,
  OrderPickupStopData,
  PendingInvoicingOrderSummaryData,
  ShippingOrderPricingKpiSummaryData,
} from '../../types/modular-engine';

export function useShippingOrderSpecializedState(initialCompanyId?: number) {
  const [companyId, setCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<
    'pending-invoicing' | 'pricing-items' | 'specialized-products' | 'pickup-stops' | 'catalogs'
  >('pending-invoicing');

  const [kpiSummary, setKpiSummary] = useState<ShippingOrderPricingKpiSummaryData | null>(null);
  const [pendingOrders, setPendingOrders] = useState<PendingInvoicingOrderSummaryData[]>([]);
  const [pricingItems, setPricingItems] = useState<ShippingOrderPricingItemData[]>([]);
  const [pricingHistory, setPricingHistory] = useState<ShippingOrderPricingHistoryData[]>([]);
  const [products, setProducts] = useState<ShippingOrderSpecializedProductData[]>([]);
  const [pickupStops, setPickupStops] = useState<OrderPickupStopData[]>([]);

  const [selectedOrderId, setSelectedOrderId] = useState<number | null>(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [statusMessage, setStatusMessage] = useState<string | null>(null);

  // Pricing Modal
  const [isUpdatePricingOpen, setIsUpdatePricingOpen] = useState(false);
  const [selectedPricingItem, setSelectedPricingItem] = useState<ShippingOrderPricingItemData | null>(null);
  const [newSubtotal, setNewSubtotal] = useState<number>(0);
  const [modificationReason, setModificationReason] = useState<string>('');
  const [isSpecialB1, setIsSpecialB1] = useState<boolean>(false);

  // Add Product Modal
  const [isAddProductOpen, setIsAddProductOpen] = useState(false);
  const [newProductName, setNewProductName] = useState('');
  const [newSatCode, setNewSatCode] = useState('24101600');
  const [newTariffFraction, setNewTariffFraction] = useState('8708.29.99');
  const [newQuantity, setNewQuantity] = useState(1);
  const [newUnitOfMeasure, setNewUnitOfMeasure] = useState('H87');
  const [newGrossWeight, setNewGrossWeight] = useState(1000);
  const [newPackagingType, setNewPackagingType] = useState('PALLET');
  const [newCargoSector, setNewCargoSector] = useState('GENERAL');
  const [newIsHazardous, setNewIsHazardous] = useState(false);
  const [newHazardousCode, setNewHazardousCode] = useState('');

  // COFEPRIS Modal
  const [isCofeprisModalOpen, setIsCofeprisModalOpen] = useState(false);
  const [selectedProductForSatellite, setSelectedProductForSatellite] = useState<ShippingOrderSpecializedProductData | null>(null);
  const [sanitaryRegNumber, setSanitaryRegNumber] = useState('');
  const [batchNumber, setBatchNumber] = useState('');
  const [expirationDate, setExpirationDate] = useState('2028-12-31');
  const [tempMin, setTempMin] = useState(2);
  const [tempMax, setTempMax] = useState(8);
  const [pharmaForm, setPharmaForm] = useState('Solución inyectable');
  const [issuingLab, setIssuingLab] = useState('');
  const [requiresArmedEscort, setRequiresArmedEscort] = useState(true);

  // International Transit Modal
  const [isInternationalModalOpen, setIsInternationalModalOpen] = useState(false);
  const [customsDeclarationNumber, setCustomsDeclarationNumber] = useState('262439871004561');
  const [customsOfficeCode, setCustomsOfficeCode] = useState('240');
  const [customsBrokerPatent, setCustomsBrokerPatent] = useState('3987');
  const [customsRegimeCode, setCustomsRegimeCode] = useState('A1');
  const [countryOfOrigin, setCountryOfOrigin] = useState('USA');
  const [customsValueUsd, setCustomsValueUsd] = useState(25000);
  const [usManifestUuid, setUsManifestUuid] = useState('ACE-2026-NLD-889021');

  // Tanker Modal
  const [isTankerModalOpen, setIsTankerModalOpen] = useState(false);
  const [tankerType, setTankerType] = useState('ISOTANK');
  const [compartmentCount, setCompartmentCount] = useState(1);
  const [vaporPressure, setVaporPressure] = useState(14.5);
  const [washFolio, setWashFolio] = useState('');
  const [washDate, setWashDate] = useState(new Date().toISOString().slice(0, 10));
  const [washingStation, setWashingStation] = useState('');
  const [domeSeal, setDomeSeal] = useState('');
  const [dischargeSeal, setDischargeSeal] = useState('');
  const [isFoodGrade, setIsFoodGrade] = useState(false);

  // Add Pickup Stop Modal
  const [isAddStopOpen, setIsAddStopOpen] = useState(false);
  const [stopFacility, setStopFacility] = useState('');
  const [stopAddress, setStopAddress] = useState('');
  const [stopPostalCode, setStopPostalCode] = useState('');
  const [stopCity, setStopCity] = useState('');
  const [stopState, setStopState] = useState('');
  const [stopContact, setStopContact] = useState('');
  const [stopPhone, setStopPhone] = useState('');
  const [stopNotes, setStopNotes] = useState('');

  // Catalogs
  const [activeBrowserKey, setActiveBrowserKey] = useState('brw-pedidos-pendientes-facturar');

  return {
    companyId,
    setCompanyId,
    activeTab,
    setActiveTab,
    kpiSummary,
    setKpiSummary,
    pendingOrders,
    setPendingOrders,
    pricingItems,
    setPricingItems,
    pricingHistory,
    setPricingHistory,
    products,
    setProducts,
    pickupStops,
    setPickupStops,
    selectedOrderId,
    setSelectedOrderId,
    searchTerm,
    setSearchTerm,
    loading,
    setLoading,
    statusMessage,
    setStatusMessage,

    // Pricing
    isUpdatePricingOpen,
    setIsUpdatePricingOpen,
    selectedPricingItem,
    setSelectedPricingItem,
    newSubtotal,
    setNewSubtotal,
    modificationReason,
    setModificationReason,
    isSpecialB1,
    setIsSpecialB1,

    // Products
    isAddProductOpen,
    setIsAddProductOpen,
    newProductName,
    setNewProductName,
    newSatCode,
    setNewSatCode,
    newTariffFraction,
    setNewTariffFraction,
    newQuantity,
    setNewQuantity,
    newUnitOfMeasure,
    setNewUnitOfMeasure,
    newGrossWeight,
    setNewGrossWeight,
    newPackagingType,
    setNewPackagingType,
    newCargoSector,
    setNewCargoSector,
    newIsHazardous,
    setNewIsHazardous,
    newHazardousCode,
    setNewHazardousCode,

    // COFEPRIS
    isCofeprisModalOpen,
    setIsCofeprisModalOpen,
    selectedProductForSatellite,
    setSelectedProductForSatellite,
    sanitaryRegNumber,
    setSanitaryRegNumber,
    batchNumber,
    setBatchNumber,
    expirationDate,
    setExpirationDate,
    tempMin,
    setTempMin,
    tempMax,
    setTempMax,
    pharmaForm,
    setPharmaForm,
    issuingLab,
    setIssuingLab,
    requiresArmedEscort,
    setRequiresArmedEscort,

    // International
    isInternationalModalOpen,
    setIsInternationalModalOpen,
    customsDeclarationNumber,
    setCustomsDeclarationNumber,
    customsOfficeCode,
    setCustomsOfficeCode,
    customsBrokerPatent,
    setCustomsBrokerPatent,
    customsRegimeCode,
    setCustomsRegimeCode,
    countryOfOrigin,
    setCountryOfOrigin,
    customsValueUsd,
    setCustomsValueUsd,
    usManifestUuid,
    setUsManifestUuid,

    // Tanker
    isTankerModalOpen,
    setIsTankerModalOpen,
    tankerType,
    setTankerType,
    compartmentCount,
    setCompartmentCount,
    vaporPressure,
    setVaporPressure,
    washFolio,
    setWashFolio,
    washDate,
    setWashDate,
    washingStation,
    setWashingStation,
    domeSeal,
    setDomeSeal,
    dischargeSeal,
    setDischargeSeal,
    isFoodGrade,
    setIsFoodGrade,

    // Stops
    isAddStopOpen,
    setIsAddStopOpen,
    stopFacility,
    setStopFacility,
    stopAddress,
    setStopAddress,
    stopPostalCode,
    setStopPostalCode,
    stopCity,
    setStopCity,
    stopState,
    setStopState,
    stopContact,
    setStopContact,
    stopPhone,
    setStopPhone,
    stopNotes,
    setStopNotes,

    // Catalogs
    activeBrowserKey,
    setActiveBrowserKey,
    error,
    setError,
    actionError,
    setActionError,
  };
}

export type ShippingOrderSpecializedState = ReturnType<typeof useShippingOrderSpecializedState>;
