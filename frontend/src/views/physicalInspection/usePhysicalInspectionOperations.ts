import React, { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  InspectionComponentCategory,
  InspectionDefectSeverity,
  CreateNom068PhysicalInspectionCommand,
  CreatePreTripInspectionRecordCommand,
} from '../../types/modular-engine';
import { PhysicalInspectionState } from './usePhysicalInspectionState';

export function usePhysicalInspectionOperations(state: PhysicalInspectionState) {
  const {
    companyId,
    searchTerm,
    setKpis,
    setInspections,
    setPreTrips,
    setFormats,
    setLoading,
    setError,
    setShowNewInspectionModal,
    setShowNewPreTripModal,
    formats,
    inspUnitId,
    inspEconomic,
    inspPlates,
    inspInspectorUserId,
    inspInspector,
    inspOdometer,
    inspCriticalDefects,
    inspMinorDefects,
    inspNotes,
    preTripUnitId,
    preTripEconomic,
    preTripOperatorId,
    preTripOperator,
    preTripOdometer,
    preTripHasCritical,
    preTripComments,
    tireUnitId,
    tireUnit,
    tirePos,
    tireMeasured,
    tireStandard,
    setTireResult,
    setTireVerifying,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [summaryRes, inspRes, preTripRes, fmtRes] = await Promise.all([
        api.getNom068DashboardSummary(companyId),
        api.getNom068Inspections(companyId, 1, 20, searchTerm),
        api.getNom068PreTrips(companyId, 1, 20, searchTerm),
        api.getNom068Formats(companyId),
      ]);

      setKpis(summaryRes);
      setInspections(inspRes?.items || []);
      setPreTrips(preTripRes?.items || []);
      setFormats(fmtRes || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando módulo de inspecciones físico-mecánicas');
    } finally {
      setLoading(false);
    }
  }, [companyId, searchTerm, setKpis, setInspections, setPreTrips, setFormats, setLoading, setError]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreateInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const itemsList = [];
      if (inspCriticalDefects > 0) {
        itemsList.push({
          category: InspectionComponentCategory.Brakes,
          itemNumber: 12,
          itemName: 'Defecto crítico reportado',
          standardSpecification: '',
          isCompliant: false,
          defectSeverity: InspectionDefectSeverity.CriticalTypeA,
          defectDescription: inspNotes || 'Reportado por el inspector',
          correctiveActionTaken: '',
        });
      }
      if (inspMinorDefects > 0) {
        itemsList.push({
          category: InspectionComponentCategory.LightingAndElectrical,
          itemNumber: 34,
          itemName: 'Defecto menor reportado',
          standardSpecification: '',
          isCompliant: false,
          defectSeverity: InspectionDefectSeverity.MinorTypeB,
          defectDescription: inspNotes || 'Reportado por el inspector',
          correctiveActionTaken: '',
        });
      }

      const cmd: CreateNom068PhysicalInspectionCommand = {
        inspectionFormatId: formats[0]?.id || 0,
        unitId: inspUnitId,
        unitEconomicNumber: inspEconomic,
        licensePlate: inspPlates,
        inspectorUserId: inspInspectorUserId,
        inspectorName: inspInspector,
        inspectionDateUtc: new Date().toISOString(),
        odometerKm: inspOdometer,
        observations: inspNotes,
        items: itemsList,
      };

      await api.createNom068Inspection(cmd, companyId);
      setShowNewInspectionModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando dictamen Físico-Mecánica');
    }
  };

  const handleCreatePreTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      const itemsList = [
        {
          activitySequence: 1,
          activityName: 'Revisión niveles de aceite, anticongelante y dirección',
          isOk: true,
          isNotGoodNg: false,
          comments: preTripComments,
        },
        {
          activitySequence: 2,
          activityName: 'Frenos de aire y acoplamientos neumáticos',
          isOk: !preTripHasCritical,
          isNotGoodNg: preTripHasCritical,
          comments: preTripComments,
        },
      ];

      const cmd: CreatePreTripInspectionRecordCommand = {
        unitId: preTripUnitId,
        unitEconomicNumber: preTripEconomic,
        operatorId: preTripOperatorId,
        operatorName: preTripOperator,
        odometerKm: preTripOdometer,
        comments: preTripComments,
        items: itemsList,
      };

      await api.createNom068PreTrip(cmd, companyId);
      setShowNewPreTripModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando checklist pre-viaje');
    }
  };

  const handleVerifyTirePressure = async (e: React.FormEvent) => {
    e.preventDefault();
    setTireVerifying(true);
    try {
      setError(null);
      const res = await api.verifyNom068TirePressure(
        {
          unitId: tireUnitId,
          unitEconomicNumber: tireUnit,
          tirePosition: tirePos,
          measuredPsi: Number(tireMeasured),
          standardPsi: Number(tireStandard),
        },
        companyId
      );
      setTireResult(res);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error verificando presión de llantas');
    } finally {
      setTireVerifying(false);
    }
  };

  return {
    loadData,
    handleCreateInspection,
    handleCreatePreTrip,
    handleVerifyTirePressure,
  };
}
