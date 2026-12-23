import React from 'react';
import { api } from '../../api/client';
import {
  TollCrossRecordDto,
  CreateHighwayTollBoothDto,
  CreateElectronicTollTagDto,
  CreateTollRouteConfigDto,
  CreateTollCrossRecordDto,
  ReconcileTollCrossDto,
  AssociateSatInvoiceUuidDto,
  TollDisputeClaimDto,
  CreateTollDisputeClaimDto,
  ResolveTollDisputeClaimDto,
  TollAndTagDashboardSummaryDto,
  ElectronicTollTagDto,
  HighwayTollBoothDto,
  TollRouteConfigDto
} from '../../types/modular-engine';

interface UseTollBoothsAndTagsOperationsProps {
  companyId: number;
  setLoading: (val: boolean) => void;
  setErrorMsg: (val: string | null) => void;
  setSuccessMsg: (val: string | null) => void;
  setDashboard: (val: TollAndTagDashboardSummaryDto | null) => void;
  setCrosses: (val: TollCrossRecordDto[]) => void;
  setTags: (val: ElectronicTollTagDto[]) => void;
  setBooths: (val: HighwayTollBoothDto[]) => void;
  setRoutes: (val: TollRouteConfigDto[]) => void;
  setDisputes: (val: TollDisputeClaimDto[]) => void;
  newBooth: CreateHighwayTollBoothDto;
  setNewBooth: React.Dispatch<React.SetStateAction<CreateHighwayTollBoothDto>>;
  setShowCreateBoothModal: (val: boolean) => void;
  newTag: CreateElectronicTollTagDto;
  setNewTag: React.Dispatch<React.SetStateAction<CreateElectronicTollTagDto>>;
  setShowCreateTagModal: (val: boolean) => void;
  newRoute: CreateTollRouteConfigDto;
  setNewRoute: React.Dispatch<React.SetStateAction<CreateTollRouteConfigDto>>;
  setShowCreateRouteModal: (val: boolean) => void;
  newCross: CreateTollCrossRecordDto;
  setNewCross: React.Dispatch<React.SetStateAction<CreateTollCrossRecordDto>>;
  setShowCreateCrossModal: (val: boolean) => void;
  selectedCross: TollCrossRecordDto | null;
  reconcileDto: ReconcileTollCrossDto;
  setShowReconcileCrossModal: (val: boolean) => void;
  associateUuidDto: AssociateSatInvoiceUuidDto;
  setShowAssociateUuidModal: (val: boolean) => void;
  selectedDispute: TollDisputeClaimDto | null;
  createDisputeDto: CreateTollDisputeClaimDto;
  setShowCreateDisputeModal: (val: boolean) => void;
  resolveDisputeDto: ResolveTollDisputeClaimDto;
  setShowResolveDisputeModal: (val: boolean) => void;
}

export const useTollBoothsAndTagsOperations = ({
  companyId,
  setLoading,
  setErrorMsg,
  setSuccessMsg,
  setDashboard,
  setCrosses,
  setTags,
  setBooths,
  setRoutes,
  setDisputes,
  newBooth,
  setNewBooth,
  setShowCreateBoothModal,
  newTag,
  setNewTag,
  setShowCreateTagModal,
  newRoute,
  setNewRoute,
  setShowCreateRouteModal,
  newCross,
  setNewCross,
  setShowCreateCrossModal,
  selectedCross,
  reconcileDto,
  setShowReconcileCrossModal,
  associateUuidDto,
  setShowAssociateUuidModal,
  selectedDispute,
  createDisputeDto,
  setShowCreateDisputeModal,
  resolveDisputeDto,
  setShowResolveDisputeModal
}: UseTollBoothsAndTagsOperationsProps) => {

  const showNotification = (msg: string) => {
    setSuccessMsg(msg);
    setTimeout(() => setSuccessMsg(null), 4000);
  };

  const loadData = async () => {
    try {
      setLoading(true);
      setErrorMsg(null);
      const [sum, crs, tgs, bths, rts, dsps] = await Promise.all([
        api.getTollDashboardSummary(companyId),
        api.getTollCrossRecords({ companyId }),
        api.getElectronicTollTags({ companyId }),
        api.getHighwayTollBooths({ companyId }),
        api.getTollRouteConfigs({ companyId }),
        api.getTollDisputeClaims({ companyId })
      ]);

      setDashboard(sum);
      setCrosses(crs);
      setTags(tgs);
      setBooths(bths);
      setRoutes(rts);
      setDisputes(dsps);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar los datos del módulo de casetas y telepeaje.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateBooth = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createHighwayTollBooth(newBooth, companyId);
      setShowCreateBoothModal(false);
      showNotification('Caseta de peaje registrada exitosamente.');
      setNewBooth({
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
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al crear la caseta de peaje.');
    }
  };

  const handleCreateTag = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createElectronicTollTag(newTag, companyId);
      setShowCreateTagModal(false);
      showNotification('Tag de telepeaje registrado exitosamente.');
      setNewTag({
        tagNumber: '',
        tagProvider: 'IAVE',
        assignedVehicleEconomicNumber: '',
        assignedDriverFullName: '',
        initialBalanceAmount: 5000,
        notes: ''
      });
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar el tag de telepeaje.');
    }
  };

  const handleCreateRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTollRouteConfig(newRoute, companyId);
      setShowCreateRouteModal(false);
      showNotification('Ruta carretera registrada exitosamente.');
      setNewRoute({
        routeCode: '',
        routeName: '',
        originCity: '',
        destinationCity: '',
        totalDistanceKm: 0,
        expectedTollCostC5: 0,
        expectedTollCostC9: 0,
        notes: ''
      });
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar la ruta.');
    }
  };

  const handleCreateCross = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTollCrossRecord(newCross, companyId);
      setShowCreateCrossModal(false);
      showNotification('Cruce de telepeaje registrado exitosamente.');
      setNewCross({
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
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar cruce.');
    }
  };

  const handleReconcileCross = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCross) return;
    try {
      await api.reconcileTollCross(selectedCross.id, reconcileDto, companyId);
      setShowReconcileCrossModal(false);
      showNotification(`Cruce ${selectedCross.crossFolio} conciliado exitosamente con la orden de viaje.`);
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al conciliar cruce.');
    }
  };

  const handleAssociateUuid = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCross) return;
    try {
      await api.associateSatInvoiceUuid(selectedCross.id, associateUuidDto, companyId);
      setShowAssociateUuidModal(false);
      showNotification(`Factura CFDI asociada al cruce ${selectedCross.crossFolio}.`);
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al asociar UUID fiscal.');
    }
  };

  const handleApproveCross = async (cross: TollCrossRecordDto) => {
    try {
      await api.approveTollCrossForSettlement(cross.id, companyId);
      showNotification(`Cruce ${cross.crossFolio} aprobado para dispersión en liquidación.`);
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al aprobar cruce para liquidación.');
    }
  };

  const handleCreateDispute = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTollDisputeClaim(createDisputeDto, companyId);
      setShowCreateDisputeModal(false);
      showNotification('Reclamación por cobro indebido registrada.');
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al crear aclaración.');
    }
  };

  const handleResolveDispute = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDispute) return;
    try {
      await api.resolveTollDisputeClaim(selectedDispute.id, resolveDisputeDto, companyId);
      setShowResolveDisputeModal(false);
      showNotification(`Reclamación ${selectedDispute.claimFolio} resuelta satisfactoriamente.`);
      loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al resolver reclamación.');
    }
  };

  return {
    loadData,
    showNotification,
    handleCreateBooth,
    handleCreateTag,
    handleCreateRoute,
    handleCreateCross,
    handleReconcileCross,
    handleAssociateUuid,
    handleApproveCross,
    handleCreateDispute,
    handleResolveDispute
  };
};
