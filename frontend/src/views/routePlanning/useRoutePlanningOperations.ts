import React from 'react';
import { api } from '../../api/client';
import { RoutePlanningState } from './useRoutePlanningState';
import {
  MasterRouteDto,
  ConfigureRouteLegsSequenceCommand,
  RouteExecutionStatus,
} from '../../types/modular-engine';

export const useRoutePlanningOperations = (state: RoutePlanningState) => {
  const {
    setLoading, setErrorMsg, setSuccessMsg,
    setKpis, setRoutes, setLegs, setCommercialRoutes, setExecutionLogs,
    selectedRouteId, setSelectedRouteId,
    setRouteSequence, routeSequence,
    setShowRouteModal, editingRoute, setEditingRoute, routeForm,
    setShowApproveModal, approvingRoute, setApprovingRoute, approveUser, approveComments,
    setShowLegModal, editingLeg, setEditingLeg, legForm,
    setShowCommercialModal, editingCommercial, setEditingCommercial, commercialForm,
    setShowSequenceModal,
    setShowExecutionModal, executionForm,
    paramForm, setParamForm,
  } = state;

  const loadAllData = async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [kpiRes, routesRes, legsRes, commercialRes, logsRes] = await Promise.all([
        api.getRoutePlanningKpis(),
        api.getPlannedMasterRoutes(),
        api.getRoutePlanningLegs(),
        api.getClientCommercialRoutes(),
        api.getRouteLegExecutionLogs()
      ]);

      setKpis(kpiRes);
      setRoutes(routesRes);
      setLegs(legsRes);
      setCommercialRoutes(commercialRes);
      setExecutionLogs(logsRes);

      if (routesRes.length > 0 && !selectedRouteId) {
        setSelectedRouteId(routesRes[0].id);
        await loadRouteDetails(routesRes[0].id);
      }
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar información de rutas y tramos.');
    } finally {
      setLoading(false);
    }
  };

  const loadRouteDetails = async (routeId: number) => {
    try {
      const [seqRes, paramRes] = await Promise.all([
        api.getRouteLegsSequence(routeId),
        api.getRouteOperationalParameters(routeId)
      ]);
      setRouteSequence(seqRes);
      if (paramRes) {
        setParamForm({
          masterRouteId: paramRes.masterRouteId,
          parameterType: paramRes.parameterType,
          vehicleAssetType: paramRes.vehicleAssetType,
          isHazardousMaterialAllowed: paramRes.isHazardousMaterialAllowed,
          maxAllowedStops: paramRes.maxAllowedStops,
          gpsGeofenceRadiusMeters: paramRes.gpsGeofenceRadiusMeters,
          allowNightDriving: paramRes.allowNightDriving,
          mandatoryCheckpointsCount: paramRes.mandatoryCheckpointsCount
        });
      }
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar detalles de la ruta');
    }
  };

  const handleCreateOrUpdateRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      if (editingRoute) {
        await api.updatePlannedMasterRoute(editingRoute.id, {
          id: editingRoute.id,
          routeName: routeForm.routeName,
          originLocationId: routeForm.originLocationId,
          originLocationName: routeForm.originLocationName,
          destinationLocationId: routeForm.destinationLocationId,
          destinationLocationName: routeForm.destinationLocationName,
          totalDistanceKm: routeForm.totalDistanceKm,
          estimatedDurationMinutes: routeForm.estimatedDurationMinutes,
          tollBoothsCount: routeForm.tollBoothsCount,
          estimatedTollCostSingle: routeForm.estimatedTollCostSingle,
          estimatedTollCostFull: routeForm.estimatedTollCostFull,
          routeType: routeForm.routeType,
          isCriticalRoute: routeForm.isCriticalRoute,
          isActive: true,
          comments: routeForm.comments
        });
        setSuccessMsg(`Ruta maestra '${routeForm.routeName}' actualizada con éxito.`);
      } else {
        await api.createPlannedMasterRoute(routeForm);
        setSuccessMsg(`Ruta maestra '${routeForm.routeName}' creada exitosamente.`);
      }
      setShowRouteModal(false);
      setEditingRoute(null);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al guardar ruta maestra.');
    } finally {
      setLoading(false);
    }
  };

  const handleApproveRoute = async () => {
    if (!approvingRoute) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.approvePlannedMasterRoute(approvingRoute.id, {
        routeId: approvingRoute.id,
        approvedByUser: approveUser,
        comments: approveComments
      });
      setSuccessMsg(`Ruta '${approvingRoute.routeCode}' aprobada exitosamente por ${approveUser}.`);
      setShowApproveModal(false);
      setApprovingRoute(null);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al aprobar ruta maestra.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrUpdateLeg = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      if (editingLeg) {
        await api.updateRoutePlanningLeg(editingLeg.id, {
          id: editingLeg.id,
          legName: legForm.legName,
          originLocationId: legForm.originLocationId,
          originLocationName: legForm.originLocationName,
          destinationLocationId: legForm.destinationLocationId,
          destinationLocationName: legForm.destinationLocationName,
          distanceKm: legForm.distanceKm,
          standardTimeMinutes: legForm.standardTimeMinutes,
          fullTimeMinutes: legForm.fullTimeMinutes,
          singleFuelEfficiencyKmpl: legForm.singleFuelEfficiencyKmpl,
          fullFuelEfficiencyKmpl: legForm.fullFuelEfficiencyKmpl,
          isCriticalLeg: legForm.isCriticalLeg,
          isAuthorized: true,
          roadType: legForm.roadType,
          maxSpeedLimitKmH: legForm.maxSpeedLimitKmH,
          comments: legForm.comments
        });
        setSuccessMsg(`Tramo '${legForm.legName}' actualizado con éxito.`);
      } else {
        await api.createRoutePlanningLeg(legForm);
        setSuccessMsg(`Tramo '${legForm.legName}' registrado correctamente.`);
      }
      setShowLegModal(false);
      setEditingLeg(null);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al guardar tramo carretero.');
    } finally {
      setLoading(false);
    }
  };

  const handleSaveParameters = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRouteId) {
      setErrorMsg('Seleccione primero una ruta maestra.');
      return;
    }
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.saveRouteOperationalParameters(selectedRouteId, {
        ...paramForm,
        masterRouteId: selectedRouteId
      });
      setSuccessMsg('Parámetros operativos y geocercas guardados correctamente.');
      await loadRouteDetails(selectedRouteId);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al guardar parámetros operativos.');
    } finally {
      setLoading(false);
    }
  };

  const handleRecordExecution = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      const res = await api.recordRouteLegExecution(executionForm);
      if (res.executionStatus === RouteExecutionStatus.CompletedWithDeviation) {
        setSuccessMsg(`Ejecución registrada con DESVIACIÓN DETECTADA (Firma: ${res.logSignatureSha256.substring(0, 10)}...).`);
      } else {
        setSuccessMsg(`Ejecución de tramo registrada con éxito (Firma: ${res.logSignatureSha256.substring(0, 10)}...).`);
      }
      setShowExecutionModal(false);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar ejecución de tramo.');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenSequenceModal = (route: MasterRouteDto) => {
    setSelectedRouteId(route.id);
    loadRouteDetails(route.id);
    setShowSequenceModal(true);
  };

  const handleSaveSequence = async () => {
    if (!selectedRouteId) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const payload: ConfigureRouteLegsSequenceCommand = {
        masterRouteId: selectedRouteId,
        legs: routeSequence.map((s, idx) => ({
          routeLegId: s.routeLegId,
          sequenceOrder: idx + 1,
          cumulativeDistanceKm: s.cumulativeDistanceKm,
          estimatedLegDurationMinutes: s.estimatedLegDurationMinutes,
          isMandatoryLeg: s.isMandatoryLeg
        }))
      };
      await api.configureRouteLegsSequence(selectedRouteId, payload);
      setSuccessMsg('Itinerario y secuencia de tramos reconfigurada exitosamente.');
      setShowSequenceModal(false);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al reconfigurar secuencia de tramos.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrUpdateCommercial = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      if (editingCommercial) {
        await api.updateClientCommercialRoute(editingCommercial.id, {
          id: editingCommercial.id,
          billingType: commercialForm.billingType,
          ratePerKm: commercialForm.ratePerKm,
          ratePerTrip: commercialForm.ratePerTrip,
          ratePerPassenger: commercialForm.ratePerPassenger,
          additionalChargeAmount: commercialForm.additionalChargeAmount,
          effectiveStartDateUtc: commercialForm.effectiveStartDateUtc,
          effectiveEndDateUtc: commercialForm.effectiveEndDateUtc,
          isActive: true,
          comments: commercialForm.comments
        });
        setSuccessMsg('Convenio comercial actualizado correctamente.');
      } else {
        await api.createClientCommercialRoute(commercialForm);
        setSuccessMsg('Convenio comercial creado exitosamente.');
      }
      setShowCommercialModal(false);
      setEditingCommercial(null);
      await loadAllData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al guardar convenio comercial.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadAllData,
    loadRouteDetails,
    handleCreateOrUpdateRoute,
    handleApproveRoute,
    handleCreateOrUpdateLeg,
    handleSaveParameters,
    handleRecordExecution,
    handleOpenSequenceModal,
    handleSaveSequence,
    handleCreateOrUpdateCommercial,
  };
};
