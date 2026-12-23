import { useState, useId } from 'react';
import {
  HighwayTollBoothDto,
  CreateHighwayTollBoothDto,
  ElectronicTollTagDto,
  CreateElectronicTollTagDto,
  TollRouteConfigDto,
  CreateTollRouteConfigDto,
  TollCrossRecordDto,
  CreateTollCrossRecordDto,
  ReconcileTollCrossDto,
  AssociateSatInvoiceUuidDto,
  TollDisputeClaimDto,
  CreateTollDisputeClaimDto,
  ResolveTollDisputeClaimDto,
  TollAndTagDashboardSummaryDto
} from '../../types/modular-engine';

export type TollBoothsAndTagsTab = 'crosses' | 'tags' | 'disputes' | 'booths' | 'routes';

export const useTollBoothsAndTagsState = () => {
  const [activeTab, setActiveTab] = useState<TollBoothsAndTagsTab>('crosses');
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  // Modal accessibility IDs
  const modalBoothCodeId = useId();
  const modalBoothNameId = useId();
  const modalHighwaySectionId = useId();
  const modalConcessionaireNameId = useId();
  const modalBoothStateId = useId();
  const modalBoothMunicipalityId = useId();
  const modalRateC5Id = useId();
  const modalRateC9Id = useId();
  const modalTagNumberId = useId();
  const modalTagProviderId = useId();
  const modalTagVehicleId = useId();
  const modalTagDriverId = useId();
  const modalTagBalanceId = useId();
  const modalRouteCodeId = useId();
  const modalRouteNameId = useId();
  const modalRouteOriginId = useId();
  const modalRouteDestId = useId();
  const modalRouteDistId = useId();
  const modalRouteCostC5Id = useId();
  const modalRouteCostC9Id = useId();
  const modalCrossTagId = useId();
  const modalCrossBoothNameId = useId();
  const modalCrossHighwayId = useId();
  const modalCrossVehicleId = useId();
  const modalCrossAxleId = useId();
  const modalCrossAmountId = useId();
  const modalReconcileFolioId = useId();
  const modalReconcileDriverId = useId();
  const modalReconcileVehicleId = useId();
  const modalAssociateUuidId = useId();
  const modalDisputeReasonId = useId();
  const modalDisputeAmountId = useId();
  const modalDisputeTicketId = useId();
  const modalDisputeNotesId = useId();
  const modalResolveStatusId = useId();
  const modalResolveRefundId = useId();
  const modalResolveNotesId = useId();

  // Data collections
  const [dashboard, setDashboard] = useState<TollAndTagDashboardSummaryDto | null>(null);
  const [crosses, setCrosses] = useState<TollCrossRecordDto[]>([]);
  const [tags, setTags] = useState<ElectronicTollTagDto[]>([]);
  const [booths, setBooths] = useState<HighwayTollBoothDto[]>([]);
  const [routes, setRoutes] = useState<TollRouteConfigDto[]>([]);
  const [disputes, setDisputes] = useState<TollDisputeClaimDto[]>([]);

  // Search & Filters
  const [searchCrossTerm, setSearchCrossTerm] = useState<string>('');
  const [crossStatusFilter, setCrossStatusFilter] = useState<string>('TODOS');

  // Modals visibility
  const [showCreateBoothModal, setShowCreateBoothModal] = useState<boolean>(false);
  const [showCreateTagModal, setShowCreateTagModal] = useState<boolean>(false);
  const [showCreateRouteModal, setShowCreateRouteModal] = useState<boolean>(false);
  const [showCreateCrossModal, setShowCreateCrossModal] = useState<boolean>(false);
  const [showReconcileCrossModal, setShowReconcileCrossModal] = useState<boolean>(false);
  const [showAssociateUuidModal, setShowAssociateUuidModal] = useState<boolean>(false);
  const [showCreateDisputeModal, setShowCreateDisputeModal] = useState<boolean>(false);
  const [showResolveDisputeModal, setShowResolveDisputeModal] = useState<boolean>(false);

  // Selected entities for actions
  const [selectedCross, setSelectedCross] = useState<TollCrossRecordDto | null>(null);
  const [selectedDispute, setSelectedDispute] = useState<TollDisputeClaimDto | null>(null);

  // Form states
  const [newBooth, setNewBooth] = useState<CreateHighwayTollBoothDto>({
    boothCode: '',
    boothName: '',
    highwaySection: '',
    concessionaireName: '',
    state: '',
    municipality: '',
    latitude: 0,
    longitude: 0,
    rateC2: 0,
    rateC3: 0,
    rateC4: 0,
    rateC5: 0,
    rateC6: 0,
    rateC7: 0,
    rateC8: 0,
    rateC9: 0,
    notes: ''
  });

  const [newTag, setNewTag] = useState<CreateElectronicTollTagDto>({
    tagNumber: '',
    tagProvider: 'IAVE',
    assignedVehicleEconomicNumber: '',
    assignedDriverFullName: '',
    initialBalanceAmount: 0,
    notes: ''
  });

  const [newRoute, setNewRoute] = useState<CreateTollRouteConfigDto>({
    routeCode: '',
    routeName: '',
    originCity: '',
    destinationCity: '',
    totalDistanceKm: 0,
    expectedTollCostC5: 0,
    expectedTollCostC9: 0,
    notes: ''
  });

  const [newCross, setNewCross] = useState<CreateTollCrossRecordDto>({
    tagNumber: '',
    tollBoothName: '',
    highwayName: '',
    vehicleEconomicNumber: '',
    driverFullName: '',
    tripAssignmentFolio: '',
    crossDateUtc: new Date().toISOString(),
    axleConfigurationKey: 'C5',
    debitedAmount: 0,
    notes: ''
  });

  const [reconcileDto, setReconcileDto] = useState<ReconcileTollCrossDto>({
    tripAssignmentFolio: '',
    driverFullName: '',
    vehicleEconomicNumber: '',
    notes: ''
  });

  const [associateUuidDto, setAssociateUuidDto] = useState<AssociateSatInvoiceUuidDto>({
    satInvoiceUuid: '',
    notes: ''
  });

  const [createDisputeDto, setCreateDisputeDto] = useState<CreateTollDisputeClaimDto>({
    crossRecordId: 0,
    disputeReason: '',
    claimAmount: 0,
    concessionaireTicketNumber: '',
    resolutionNotes: ''
  });

  const [resolveDisputeDto, setResolveDisputeDto] = useState<ResolveTollDisputeClaimDto>({
    claimStatus: '',
    refundAmount: 0,
    concessionaireTicketNumber: '',
    resolutionNotes: ''
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    dashboard,
    setDashboard,
    crosses,
    setCrosses,
    tags,
    setTags,
    booths,
    setBooths,
    routes,
    setRoutes,
    disputes,
    setDisputes,
    searchCrossTerm,
    setSearchCrossTerm,
    crossStatusFilter,
    setCrossStatusFilter,
    showCreateBoothModal,
    setShowCreateBoothModal,
    showCreateTagModal,
    setShowCreateTagModal,
    showCreateRouteModal,
    setShowCreateRouteModal,
    showCreateCrossModal,
    setShowCreateCrossModal,
    showReconcileCrossModal,
    setShowReconcileCrossModal,
    showAssociateUuidModal,
    setShowAssociateUuidModal,
    showCreateDisputeModal,
    setShowCreateDisputeModal,
    showResolveDisputeModal,
    setShowResolveDisputeModal,
    selectedCross,
    setSelectedCross,
    selectedDispute,
    setSelectedDispute,
    newBooth,
    setNewBooth,
    newTag,
    setNewTag,
    newRoute,
    setNewRoute,
    newCross,
    setNewCross,
    reconcileDto,
    setReconcileDto,
    associateUuidDto,
    setAssociateUuidDto,
    createDisputeDto,
    setCreateDisputeDto,
    resolveDisputeDto,
    setResolveDisputeDto,
    // IDs
    modalBoothCodeId,
    modalBoothNameId,
    modalHighwaySectionId,
    modalConcessionaireNameId,
    modalBoothStateId,
    modalBoothMunicipalityId,
    modalRateC5Id,
    modalRateC9Id,
    modalTagNumberId,
    modalTagProviderId,
    modalTagVehicleId,
    modalTagDriverId,
    modalTagBalanceId,
    modalRouteCodeId,
    modalRouteNameId,
    modalRouteOriginId,
    modalRouteDestId,
    modalRouteDistId,
    modalRouteCostC5Id,
    modalRouteCostC9Id,
    modalCrossTagId,
    modalCrossBoothNameId,
    modalCrossHighwayId,
    modalCrossVehicleId,
    modalCrossAxleId,
    modalCrossAmountId,
    modalReconcileFolioId,
    modalReconcileDriverId,
    modalReconcileVehicleId,
    modalAssociateUuidId,
    modalDisputeReasonId,
    modalDisputeAmountId,
    modalDisputeTicketId,
    modalDisputeNotesId,
    modalResolveStatusId,
    modalResolveRefundId,
    modalResolveNotesId,
  };
};
