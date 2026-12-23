import React from 'react';
import { api } from '../../api/client';
import { RouteOperationsState } from './useRouteOperationsState';
import { OperationalRouteDto } from '../../types/modular-engine';

export const useRouteOperationsOperations = (state: RouteOperationsState) => {
  const {
    setLoading, setError, setSuccessMsg,
    setKpis, setRoutes, selectedRoute, setSelectedRoute,
    setSubsegments, setCheckpoints, setGeofences, setTransitTimes, setRestrictions,
    searchTerm, filterSecurityCorridor,
    setShowCreateRouteModal, setShowSubsegmentModal, setShowCheckpointModal,
    setShowGeofenceModal, setShowTransitModal, setShowRestrictionModal,
    setComplianceResult,
    newRouteForm, newSubsegmentForm, newCheckpointForm, newGeofenceForm,
    newTransitForm, newRestrictionForm, complianceForm,
    setNewSubsegmentForm, setNewCheckpointForm, setNewGeofenceForm,
    setNewTransitForm, setNewRestrictionForm, setComplianceForm,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const summary = await api.routeOperations.getAuditSummary();
      setKpis(summary);

      const paged = await api.routeOperations.getAllPaged({
        page: 1,
        pageSize: 50,
        searchTerm: searchTerm || undefined,
        isSecurityCorridor: filterSecurityCorridor,
      });
      setRoutes(paged.items);

      if (paged.items.length > 0 && !selectedRoute) {
        await selectRoute(paged.items[0]);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar las operaciones de ruta.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const selectRoute = async (route: OperationalRouteDto) => {
    setSelectedRoute(route);
    setNewSubsegmentForm((prev) => ({ ...prev, routeId: route.id }));
    setNewCheckpointForm((prev) => ({ ...prev, routeId: route.id }));
    setNewGeofenceForm((prev) => ({ ...prev, routeId: route.id }));
    setNewTransitForm((prev) => ({ ...prev, routeId: route.id }));
    setNewRestrictionForm((prev) => ({ ...prev, routeId: route.id }));
    setComplianceForm((prev) => ({ ...prev, routeId: route.id }));

    try {
      const [subs, cps, geos, times, rests] = await Promise.all([
        api.routeOperations.getSubSegments(route.id),
        api.routeOperations.getCheckpoints(route.id),
        api.routeOperations.getGeofences(route.id),
        api.routeOperations.getTransitTimes(route.id),
        api.routeOperations.getSafetyRestrictions(route.id),
      ]);
      setSubsegments(subs);
      setCheckpoints(cps);
      setGeofences(geos);
      setTransitTimes(times);
      setRestrictions(rests);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar satélites de ruta.';
      setError(msg);
    }
  };

  const handleCreateRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const created = await api.routeOperations.create(newRouteForm);
      setSuccessMsg(`Ruta maestra ${created.routeCode} creada exitosamente con sello digital.`);
      setShowCreateRouteModal(false);
      await loadData();
      await selectRoute(created);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear ruta.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCertifyRoute = async () => {
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      const certified = await api.routeOperations.certify(selectedRoute.id);
      setSuccessMsg(`Ruta ${certified.routeCode} certificada con sello de seguridad.`);
      await loadData();
      await selectRoute(certified);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al certificar ruta.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddSubsegment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      await api.routeOperations.addSubSegment(selectedRoute.id, newSubsegmentForm);
      setSuccessMsg('Sub-tramo carretero agregado exitosamente.');
      setShowSubsegmentModal(false);
      const subs = await api.routeOperations.getSubSegments(selectedRoute.id);
      setSubsegments(subs);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al agregar sub-tramo.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      await api.routeOperations.addCheckpoint(selectedRoute.id, newCheckpointForm);
      setSuccessMsg('Punto de control / paradero seguro agregado exitosamente.');
      setShowCheckpointModal(false);
      const cps = await api.routeOperations.getCheckpoints(selectedRoute.id);
      setCheckpoints(cps);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al agregar punto de control.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddGeofence = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      await api.routeOperations.addGeofence(selectedRoute.id, newGeofenceForm);
      setSuccessMsg('Geocerca satelital GPS configurada exitosamente.');
      setShowGeofenceModal(false);
      const geos = await api.routeOperations.getGeofences(selectedRoute.id);
      setGeofences(geos);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al configurar geocerca.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddTransitTime = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      await api.routeOperations.addTransitTime(selectedRoute.id, newTransitForm);
      setSuccessMsg('Matriz de tiempos de tránsito registrada exitosamente.');
      setShowTransitModal(false);
      const times = await api.routeOperations.getTransitTimes(selectedRoute.id);
      setTransitTimes(times);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar tiempos de tránsito.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddRestriction = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRoute) return;
    setLoading(true);
    setError(null);
    try {
      await api.routeOperations.addSafetyRestriction(selectedRoute.id, newRestrictionForm);
      setSuccessMsg('Restricción de seguridad vial guardada exitosamente.');
      setShowRestrictionModal(false);
      const rests = await api.routeOperations.getSafetyRestrictions(selectedRoute.id);
      setRestrictions(rests);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar restricción.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleVerifyCompliance = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const result = await api.routeOperations.verifyCompliance(complianceForm);
      setComplianceResult(result);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error en la verificación de telemetría.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    selectRoute,
    handleCreateRoute,
    handleCertifyRoute,
    handleAddSubsegment,
    handleAddCheckpoint,
    handleAddGeofence,
    handleAddTransitTime,
    handleAddRestriction,
    handleVerifyCompliance,
  };
};
