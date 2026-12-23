import React, { useEffect, useMemo } from 'react';
import {
  Receipt,
  DollarSign,
  PackageCheck,
  MapPin,
  Search,
  Plus,
  RefreshCw,
  CheckCircle2,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import { useShippingOrderSpecializedState } from './shippingOrdersSpecialized/useShippingOrderSpecializedState';
import { useShippingOrderSpecializedOperations } from './shippingOrdersSpecialized/useShippingOrderSpecializedOperations';
import { ShippingOrderSpecializedSummaryCards } from './shippingOrdersSpecialized/ShippingOrderSpecializedSummaryCards';
import {
  getPendingOrdersColumns,
  getPricingItemsColumns,
  getPricingHistoryColumns,
  getProductsColumns,
  getPickupStopsColumns,
} from './shippingOrdersSpecialized/shippingOrderSpecializedColumns';
import { ShippingOrderSpecializedInvoicingTab } from './shippingOrdersSpecialized/ShippingOrderSpecializedInvoicingTab';
import { ShippingOrderSpecializedPricingTab } from './shippingOrdersSpecialized/ShippingOrderSpecializedPricingTab';
import { ShippingOrderSpecializedProductsTab } from './shippingOrdersSpecialized/ShippingOrderSpecializedProductsTab';
import { ShippingOrderSpecializedStopsTab } from './shippingOrdersSpecialized/ShippingOrderSpecializedStopsTab';
import { ShippingOrderSpecializedCatalogsTab } from './shippingOrdersSpecialized/ShippingOrderSpecializedCatalogsTab';
import { ShippingOrderSpecializedPricingModal } from './shippingOrdersSpecialized/ShippingOrderSpecializedPricingModal';
import { ShippingOrderSpecializedProductModal } from './shippingOrdersSpecialized/ShippingOrderSpecializedProductModal';
import { ShippingOrderSpecializedSectorModals } from './shippingOrdersSpecialized/ShippingOrderSpecializedSectorModals';
import { ShippingOrderSpecializedStopsModal } from './shippingOrdersSpecialized/ShippingOrderSpecializedStopsModal';

export interface ShippingOrderSpecializedViewProps {
  companyId?: number;
}

export const ShippingOrderSpecializedView: React.FC<ShippingOrderSpecializedViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useShippingOrderSpecializedState(companyId);
  const ops = useShippingOrderSpecializedOperations(state);

  const {
    activeTab,
    setActiveTab,
    kpiSummary,
    pendingOrders,
    pricingItems,
    pricingHistory,
    products,
    pickupStops,
    selectedOrderId,
    setSelectedOrderId,
    searchTerm,
    setSearchTerm,
    loading,
    statusMessage,
    setStatusMessage,
    setSelectedPricingItem,
    setNewSubtotal,
    setModificationReason,
    setIsSpecialB1,
    setIsUpdatePricingOpen,
    setIsAddProductOpen,
    setSelectedProductForSatellite,
    setSanitaryRegNumber,
    setBatchNumber,
    setPharmaForm,
    setIssuingLab,
    setTempMin,
    setTempMax,
    setRequiresArmedEscort,
    setIsCofeprisModalOpen,
    setCustomsDeclarationNumber,
    setCustomsOfficeCode,
    setCustomsBrokerPatent,
    setCustomsRegimeCode,
    setCountryOfOrigin,
    setCustomsValueUsd,
    setUsManifestUuid,
    setIsInternationalModalOpen,
    setTankerType,
    setCompartmentCount,
    setVaporPressure,
    setWashFolio,
    setWashingStation,
    setDomeSeal,
    setDischargeSeal,
    setIsFoodGrade,
    setIsTankerModalOpen,
    setIsAddStopOpen,
    activeBrowserKey,
    setActiveBrowserKey,
  } = state;

  const {
    loadInitialData,
    handleUpdatePricing,
    handleAddProduct,
    handleSaveCofepris,
    handleSaveInternational,
    handleSaveTanker,
    handleAddStop,
  } = ops;

  useEffect(() => {
    loadInitialData();
  }, [loadInitialData]);

  const pendingOrdersColumns = useMemo(
    () =>
      getPendingOrdersColumns(tokens, (orderId) => {
        setSelectedOrderId(orderId);
        setActiveTab('pricing-items');
      }),
    [tokens, setSelectedOrderId, setActiveTab]
  );

  const pricingItemsColumns = useMemo(
    () =>
      getPricingItemsColumns(tokens, (item) => {
        setSelectedPricingItem(item);
        setNewSubtotal(item.subtotal);
        setModificationReason(item.modificationReason || '');
        setIsSpecialB1(item.isSpecialB1Tariff);
        setIsUpdatePricingOpen(true);
      }),
    [tokens, setSelectedPricingItem, setNewSubtotal, setModificationReason, setIsSpecialB1, setIsUpdatePricingOpen]
  );

  const pricingHistoryColumns = useMemo(() => getPricingHistoryColumns(tokens), [tokens]);

  const productsColumns = useMemo(
    () =>
      getProductsColumns(
        tokens,
        (prod) => {
          setSelectedProductForSatellite(prod);
          if (prod.cofeprisDetail) {
            setSanitaryRegNumber(prod.cofeprisDetail.sanitaryRegistrationNumber);
            setBatchNumber(prod.cofeprisDetail.batchNumber);
            setPharmaForm(prod.cofeprisDetail.pharmaceuticalForm);
            setIssuingLab(prod.cofeprisDetail.issuingLaboratory);
            setTempMin(prod.cofeprisDetail.requiredTemperatureMinC);
            setTempMax(prod.cofeprisDetail.requiredTemperatureMaxC);
            setRequiresArmedEscort(prod.cofeprisDetail.requiresArmedEscort);
          }
          setIsCofeprisModalOpen(true);
        },
        (prod) => {
          setSelectedProductForSatellite(prod);
          if (prod.internationalDetail) {
            setCustomsDeclarationNumber(prod.internationalDetail.customsDeclarationNumber);
            setCustomsOfficeCode(prod.internationalDetail.customsOfficeCode);
            setCustomsBrokerPatent(prod.internationalDetail.customsBrokerPatent);
            setCustomsRegimeCode(prod.internationalDetail.customsRegimeCode);
            setCountryOfOrigin(prod.internationalDetail.countryOfOrigin);
            setCustomsValueUsd(prod.internationalDetail.declaredCustomsValueUsd);
            setUsManifestUuid(prod.internationalDetail.usCustomsManifestUuid);
          }
          setIsInternationalModalOpen(true);
        },
        (prod) => {
          setSelectedProductForSatellite(prod);
          if (prod.tankerDetail) {
            setTankerType(prod.tankerDetail.tankerType);
            setCompartmentCount(prod.tankerDetail.compartmentCount);
            setVaporPressure(prod.tankerDetail.vaporPressurePsi);
            setWashFolio(prod.tankerDetail.washCertificateFolio);
            setWashingStation(prod.tankerDetail.washingStationName);
            setDomeSeal(prod.tankerDetail.domeSecuritySeal1);
            setDischargeSeal(prod.tankerDetail.dischargeValveSecuritySeal);
            setIsFoodGrade(prod.tankerDetail.isFoodGradeCertified);
          }
          setIsTankerModalOpen(true);
        }
      ),
    [
      tokens,
      setSelectedProductForSatellite,
      setSanitaryRegNumber,
      setBatchNumber,
      setPharmaForm,
      setIssuingLab,
      setTempMin,
      setTempMax,
      setRequiresArmedEscort,
      setIsCofeprisModalOpen,
      setCustomsDeclarationNumber,
      setCustomsOfficeCode,
      setCustomsBrokerPatent,
      setCustomsRegimeCode,
      setCountryOfOrigin,
      setCustomsValueUsd,
      setUsManifestUuid,
      setIsInternationalModalOpen,
      setTankerType,
      setCompartmentCount,
      setVaporPressure,
      setWashFolio,
      setWashingStation,
      setDomeSeal,
      setDischargeSeal,
      setIsFoodGrade,
      setIsTankerModalOpen,
    ]
  );

  const pickupStopsColumns = useMemo(() => getPickupStopsColumns(tokens), [tokens]);

  const tabs = [
    { id: 'pending-invoicing', label: 'Pedidos por Facturar', icon: Receipt },
    { id: 'pricing-items', label: 'Conceptos Tarifarios', icon: DollarSign },
    { id: 'specialized-products', label: 'Productos y Regulaciones', icon: PackageCheck },
    { id: 'pickup-stops', label: 'Paradas de Recolección', icon: MapPin },
    { id: 'catalogs', label: 'Explorador de Catálogos', icon: Search },
  ];

  return (
    <VortexBlockShell
      blockId="blk-shippingorderspecialized"
      code="TRF-02"
      title="Tarifas Especializadas y Regulaciones de Carga"
      subtitle={t('Ajustes de facturación, mercancías reguladas COFEPRIS/IMMEX, isotanques y paradas intermedias')}
      businessRulesKey="Traffic.ShippingOrderSpecialized"
      showBusinessRules={true}
      headerExtra={
        <div style={{ display: 'flex', gap: 12, alignItems: 'center' }}>
          {selectedOrderId && (
            <div
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: 8,
                padding: '6px 12px',
                borderRadius: 6,
                backgroundColor: tokens.bgElevated,
                border: `1px solid ${tokens.borderDefault}`,
                fontSize: 13,
                color: tokens.textPrimary,
              }}
            >
              <span>Filtro Pedido: <strong>#{selectedOrderId}</strong></span>
              <VortexButton
                size="sm"
                variant="ghost"
                onClick={() => setSelectedOrderId(null)}
              >
                ✕
              </VortexButton>
            </div>
          )}

          <VortexButton
            variant="secondary"
            size="md"
            icon={RefreshCw}
            onClick={loadInitialData}
            loading={loading} disabled={loading}
          >
            
            {t('Actualizar')}
          </VortexButton>

          <VortexButton
            variant="primary"
            size="md"
            icon={Plus}
            onClick={() => setIsAddProductOpen(true)}
          >
            Agregar Mercancía
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(state.error || state.actionError) && (
          <VortexErrorState
            title={t('Error en Pedidos Especializados')}
            message={state.error || state.actionError || ''}
            onRetry={loadInitialData}
          />
        )}

        {statusMessage && (
          <div
            style={{
              padding: '12px 16px',
              borderRadius: 8,
              backgroundColor: tokens.semanticOkBg,
              border: `1px solid ${tokens.semanticOkBorder}`,
              color: tokens.semanticOkText,
              fontSize: 13,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'space-between',
            }}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
              <CheckCircle2 size={16} />
              <span>{statusMessage}</span>
            </div>
            <VortexButton
              size="sm"
              variant="ghost"
              onClick={() => setStatusMessage(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <ShippingOrderSpecializedSummaryCards kpiSummary={kpiSummary} />

        <VortexTabs
          activeTab={activeTab}
          onChangeTab={(id) => setActiveTab(id as any)}
          tabs={tabs}
        />

        {activeTab === 'pending-invoicing' && (
          <ShippingOrderSpecializedInvoicingTab
            loading={loading}
            searchTerm={searchTerm}
            onSearchChange={(val) => setSearchTerm(val)}
            onSearchSubmit={loadInitialData}
            pendingOrders={pendingOrders}
            columns={pendingOrdersColumns}
          />
        )}

        {activeTab === 'pricing-items' && (
          <ShippingOrderSpecializedPricingTab
            loading={loading}
            pricingItems={pricingItems}
            pricingHistory={pricingHistory}
            pricingItemsColumns={pricingItemsColumns}
            pricingHistoryColumns={pricingHistoryColumns}
          />
        )}

        {activeTab === 'specialized-products' && (
          <ShippingOrderSpecializedProductsTab
            loading={loading}
            products={products}
            columns={productsColumns}
            onOpenAddProduct={() => setIsAddProductOpen(true)}
          />
        )}

        {activeTab === 'pickup-stops' && (
          <ShippingOrderSpecializedStopsTab
            loading={loading}
            pickupStops={pickupStops}
            columns={pickupStopsColumns}
            onOpenAddStop={() => setIsAddStopOpen(true)}
          />
        )}

        {activeTab === 'catalogs' && (
          <ShippingOrderSpecializedCatalogsTab
            activeBrowserKey={activeBrowserKey}
            onSelectBrowserKey={(key) => setActiveBrowserKey(key)}
          />
        )}

        <ShippingOrderSpecializedPricingModal
          state={state}
          onUpdatePricing={handleUpdatePricing}
        />

        <ShippingOrderSpecializedProductModal
          state={state}
          onAddProduct={handleAddProduct}
        />

        <ShippingOrderSpecializedSectorModals
          state={state}
          onSaveCofepris={handleSaveCofepris}
          onSaveInternational={handleSaveInternational}
          onSaveTanker={handleSaveTanker}
        />

        <ShippingOrderSpecializedStopsModal
          state={state}
          onAddStop={handleAddStop}
        />
      </div>
    </VortexBlockShell>
  );
};

export default ShippingOrderSpecializedView;
