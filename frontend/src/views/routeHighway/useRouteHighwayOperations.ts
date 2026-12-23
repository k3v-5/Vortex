import React from 'react';
import { api } from '../../api/client';
import { RouteHighwayState } from './useRouteHighwayState';

export const useRouteHighwayOperations = (state: RouteHighwayState) => {
  const {
    setLoading, setError,
    setSummary, setSegments, setLocalities, setMovements, setTrajectories, setCheckpoints,
    editingSegment, setEditingSegment, segmentForm, setShowSegmentModal,
    editingLocality, setEditingLocality, localityForm, setShowLocalityModal,
    movementForm, setMovementForm, setShowMovementModal,
    trajectoryForm, setShowTrajectoryModal,
    checkpointForm, setShowCheckpointModal,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);

      const [summaryRes, segmentsRes, localitiesRes, movementsRes, trajectoriesRes, checkpointsRes] = await Promise.all([
        api.routePlanning.getSummary(),
        api.routePlanning.getSegments(),
        api.routePlanning.getLocalities(),
        api.routePlanning.getMovementClassifications(),
        api.routePlanning.getTrajectories(),
        api.routePlanning.getCheckpoints()
      ]);

      if (summaryRes) setSummary(summaryRes);
      setSegments(segmentsRes || []);
      setLocalities(localitiesRes || []);
      setMovements(movementsRes || []);
      setTrajectories(trajectoriesRes || []);
      setCheckpoints(checkpointsRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido al cargar datos de rutas';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleSaveSegment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingSegment) {
        await api.routePlanning.updateSegment(editingSegment.id, segmentForm);
      } else {
        await api.routePlanning.createSegment(segmentForm);
      }
      setShowSegmentModal(false);
      setEditingSegment(null);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al guardar tramo carretero');
    }
  };

  const handleSaveLocality = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingLocality) {
        await api.routePlanning.updateLocality(editingLocality.id, localityForm);
      } else {
        await api.routePlanning.createLocality(localityForm);
      }
      setShowLocalityModal(false);
      setEditingLocality(null);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al guardar localidad');
    }
  };

  const handleSaveMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.routePlanning.createMovementClassification(movementForm);
      setShowMovementModal(false);
      setMovementForm({
        classificationCode: '',
        description: '',
        movementType: 'CARGADO',
        driverPayRateMultiplier: 1.0,
        fuelAllowanceFactor: 1.0,
        requiresAuthorizedSecurityEscort: false
      });
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar clasificación de movimiento');
    }
  };

  const handleSaveTrajectory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.routePlanning.registerTrajectory(trajectoryForm);
      setShowTrajectoryModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar trayectoria geométrica');
    }
  };

  const handleSaveCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.routePlanning.createCheckpoint(checkpointForm);
      setShowCheckpointModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar punto de control');
    }
  };

  return {
    loadData,
    handleSaveSegment,
    handleSaveLocality,
    handleSaveMovement,
    handleSaveTrajectory,
    handleSaveCheckpoint,
  };
};
