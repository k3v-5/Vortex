import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  FirstMilePickupOrderDto,
  CrossDockHubConsolidationDto,
  PickupZoneTariffAgreementDto,
  FirstMilePickupDashboardSummaryDto,
  AddPackageToPickupDto,
  PickupIncidentType,
} from '../../types/modular-engine';

export function useFirstMilePickupState(initialCompanyId?: number) {
  const [activeTab, setActiveTab] = useState<'orders' | 'packages' | 'crossdock' | 'incidents' | 'tariffs'>('orders');
  const [companyId, setCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== companyId) {
      setCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [dashboard, setDashboard] = useState<FirstMilePickupDashboardSummaryDto | null>(null);

  const [orders, setOrders] = useState<FirstMilePickupOrderDto[]>([]);
  const [crossDockManifests, setCrossDockManifests] = useState<CrossDockHubConsolidationDto[]>([]);
  const [tariffs, setTariffs] = useState<PickupZoneTariffAgreementDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showNewOrderModal, setShowNewOrderModal] = useState<boolean>(false);
  const [showCompleteModal, setShowCompleteModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showNewCrossDockModal, setShowNewCrossDockModal] = useState<boolean>(false);
  const [showNewTariffModal, setShowNewTariffModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [selectedOrder, setSelectedOrder] = useState<FirstMilePickupOrderDto | null>(null);

  const [newOrderFolio, setNewOrderFolio] = useState<string>('');
  const newCustomerId = 101;
  const [newCustomerRfc, setNewCustomerRfc] = useState<string>('');
  const [newCustomerName, setNewCustomerName] = useState<string>('');
  const newOriginLocation = 'PLANTA-CHURUBUSCO';
  const [newOriginAddress, setNewOriginAddress] = useState<string>('');
  const [newContactPerson, setNewContactPerson] = useState<string>('');
  const [newContactPhone, setNewContactPhone] = useState<string>('');
  const [newScheduledDate, setNewScheduledDate] = useState<string>(new Date().toISOString().split('T')[0]);
  const [newDriverName, setNewDriverName] = useState<string>('');
  const [newTractorPlate, setNewTractorPlate] = useState<string>('');
  const [newAgreedAmount, setNewAgreedAmount] = useState<number>(0);
  const [newGeneralNotes, setNewGeneralNotes] = useState<string>('');

  const [newPkgTracking, setNewPkgTracking] = useState<string>(`GUIA-${Date.now().toString().slice(-6)}`);
  const [newPkgDesc, setNewPkgDesc] = useState<string>('');
  const newPkgPackaging = 'PL';
  const newPkgQty = 1;
  const [newPkgGrossWeight, setNewPkgGrossWeight] = useState<number>(0);
  const [newPkgLength, setNewPkgLength] = useState<number>(120);
  const [newPkgWidth, setNewPkgWidth] = useState<number>(100);
  const [newPkgHeight, setNewPkgHeight] = useState<number>(80);
  const newPkgDeclaredVal = 45000;
  const [newPackagesList, setNewPackagesList] = useState<AddPackageToPickupDto[]>([
    {
      waybillTrackingCode: 'GUIA-2026-0881',
      productDescription: 'Tarima de motores de tracción para ensamblaje',
      packagingTypeCode: 'PL',
      quantityPieces: 2,
      grossWeightKg: 180,
      lengthCm: 120,
      widthCm: 100,
      heightCm: 90,
      satProductServiceCode: '78101802',
      isHazardousMaterial: false,
      unHazardousCode: undefined,
      declaredCommercialValue: 65000,
    },
  ]);

  const [completeReceiverName, setCompleteReceiverName] = useState<string>('');
  const [completePodToken, setCompletePodToken] = useState<string>(`POD-REC-${Date.now().toString().slice(-8)}`);

  const [incidentType, setIncidentType] = useState<PickupIncidentType>('CargoNotReady');
  const [incidentDesc, setIncidentDesc] = useState<string>('');
  const [incidentDelayMinutes, setIncidentDelayMinutes] = useState<number>(30);

  const [cdFolio, setCdFolio] = useState<string>('');
  const [cdSourceHubName, setCdSourceHubName] = useState<string>('');
  const [cdDestHubName, setCdDestHubName] = useState<string>('');
  const [cdSortingDock, setCdSortingDock] = useState<string>('');
  const [cdOutboundDock, setCdOutboundDock] = useState<string>('');
  const [cdTotalPkgs, setCdTotalPkgs] = useState<number>(0);
  const [cdTotalWeight, setCdTotalWeight] = useState<number>(0);
  const [cdSupervisor, setCdSupervisor] = useState<string>('');

  const [tariffCode, setTariffCode] = useState<string>('');
  const [tariffZoneName, setTariffZoneName] = useState<string>('');
  const [tariffBaseFee, setTariffBaseFee] = useState<number>(0);
  const [tariffIncWeight, setTariffIncWeight] = useState<number>(0);
  const [tariffExcessPrice, setTariffExcessPrice] = useState<number>(0);
  const [tariffFreeWait, setTariffFreeWait] = useState<number>(45);
  const [tariffDetentionFee, setTariffDetentionFee] = useState<number>(450);

  return {
    companyId,
    setCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    dashboard,
    setDashboard,
    orders,
    setOrders,
    crossDockManifests,
    setCrossDockManifests,
    tariffs,
    setTariffs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showNewOrderModal,
    setShowNewOrderModal,
    showCompleteModal,
    setShowCompleteModal,
    showIncidentModal,
    setShowIncidentModal,
    showNewCrossDockModal,
    setShowNewCrossDockModal,
    showNewTariffModal,
    setShowNewTariffModal,
    showDetailModal,
    setShowDetailModal,
    selectedOrder,
    setSelectedOrder,
    newOrderFolio,
    setNewOrderFolio,
    newCustomerId,
    newCustomerRfc,
    setNewCustomerRfc,
    newCustomerName,
    setNewCustomerName,
    newOriginLocation,
    newOriginAddress,
    setNewOriginAddress,
    newContactPerson,
    setNewContactPerson,
    newContactPhone,
    setNewContactPhone,
    newScheduledDate,
    setNewScheduledDate,
    newDriverName,
    setNewDriverName,
    newTractorPlate,
    setNewTractorPlate,
    newAgreedAmount,
    setNewAgreedAmount,
    newGeneralNotes,
    setNewGeneralNotes,
    newPkgTracking,
    setNewPkgTracking,
    newPkgDesc,
    setNewPkgDesc,
    newPkgPackaging,
    newPkgQty,
    newPkgGrossWeight,
    setNewPkgGrossWeight,
    newPkgLength,
    setNewPkgLength,
    newPkgWidth,
    setNewPkgWidth,
    newPkgHeight,
    setNewPkgHeight,
    newPkgDeclaredVal,
    newPackagesList,
    setNewPackagesList,
    completeReceiverName,
    setCompleteReceiverName,
    completePodToken,
    setCompletePodToken,
    incidentType,
    setIncidentType,
    incidentDesc,
    setIncidentDesc,
    incidentDelayMinutes,
    setIncidentDelayMinutes,
    cdFolio,
    setCdFolio,
    cdSourceHubName,
    setCdSourceHubName,
    cdDestHubName,
    setCdDestHubName,
    cdSortingDock,
    setCdSortingDock,
    cdOutboundDock,
    setCdOutboundDock,
    cdTotalPkgs,
    setCdTotalPkgs,
    cdTotalWeight,
    setCdTotalWeight,
    cdSupervisor,
    setCdSupervisor,
    tariffCode,
    setTariffCode,
    tariffZoneName,
    setTariffZoneName,
    tariffBaseFee,
    setTariffBaseFee,
    tariffIncWeight,
    setTariffIncWeight,
    tariffExcessPrice,
    setTariffExcessPrice,
    tariffFreeWait,
    setTariffFreeWait,
    tariffDetentionFee,
    setTariffDetentionFee,
    error,
    setError,
    actionError,
    setActionError,
  };
}
