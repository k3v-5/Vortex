import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import {
  PhysicalInspectionFormatDto,
  Nom068PhysicalInspectionDto,
  PreTripInspectionRecordDto,
  PhysicalInspectionDashboardSummaryDto,
  VerifyTirePressureResult,
} from '../../types/modular-engine';

export type PhysicalInspectionTab = 'inspections' | 'pretrip' | 'checklist54' | 'trailers' | 'tireVerifier';

export function usePhysicalInspectionState(companyId: number = getActiveCompanyId()) {
  const [activeTab, setActiveTab] = useState<PhysicalInspectionTab>('inspections');
  const [kpis, setKpis] = useState<PhysicalInspectionDashboardSummaryDto | null>(null);
  const [inspections, setInspections] = useState<Nom068PhysicalInspectionDto[]>([]);
  const [preTrips, setPreTrips] = useState<PreTripInspectionRecordDto[]>([]);
  const [formats, setFormats] = useState<PhysicalInspectionFormatDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showNewInspectionModal, setShowNewInspectionModal] = useState<boolean>(false);
  const [showNewPreTripModal, setShowNewPreTripModal] = useState<boolean>(false);
  const [selectedInspectionDetail, setSelectedInspectionDetail] = useState<Nom068PhysicalInspectionDto | null>(null);

  // New Inspection form fields
  const [inspUnitId, setInspUnitId] = useState<number>(0);
  const [inspEconomic, setInspEconomic] = useState<string>('');
  const [inspPlates, setInspPlates] = useState<string>('');
  const [inspInspectorUserId, setInspInspectorUserId] = useState<number>(0);
  const [inspInspector, setInspInspector] = useState<string>('');
  const [inspOdometer, setInspOdometer] = useState<number>(0);
  const [inspCriticalDefects, setInspCriticalDefects] = useState<number>(0);
  const [inspMinorDefects, setInspMinorDefects] = useState<number>(0);
  const [inspNotes, setInspNotes] = useState<string>('');

  // Pre-Trip form fields
  const [preTripUnitId, setPreTripUnitId] = useState<number>(0);
  const [preTripEconomic, setPreTripEconomic] = useState<string>('');
  const [preTripOperatorId, setPreTripOperatorId] = useState<number>(0);
  const [preTripOperator, setPreTripOperator] = useState<string>('');
  const [preTripOdometer, setPreTripOdometer] = useState<number>(0);
  const [preTripHasCritical, setPreTripHasCritical] = useState<boolean>(false);
  const [preTripComments, setPreTripComments] = useState<string>('');

  // Tire Pressure fields
  const [tireUnitId, setTireUnitId] = useState<number>(0);
  const [tireUnit, setTireUnit] = useState<string>('');
  const [tirePos, setTirePos] = useState<number>(0);
  const [tireMeasured, setTireMeasured] = useState<number>(0);
  const [tireStandard, setTireStandard] = useState<number>(0);
  const [tireResult, setTireResult] = useState<VerifyTirePressureResult | null>(null);
  const [tireVerifying, setTireVerifying] = useState<boolean>(false);

  return {
    companyId,
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    inspections,
    setInspections,
    preTrips,
    setPreTrips,
    formats,
    setFormats,
    loading,
    setLoading,
    error,
    setError,
    searchTerm,
    setSearchTerm,
    showNewInspectionModal,
    setShowNewInspectionModal,
    showNewPreTripModal,
    setShowNewPreTripModal,
    selectedInspectionDetail,
    setSelectedInspectionDetail,
    inspUnitId,
    setInspUnitId,
    inspEconomic,
    setInspEconomic,
    inspPlates,
    setInspPlates,
    inspInspectorUserId,
    setInspInspectorUserId,
    inspInspector,
    setInspInspector,
    inspOdometer,
    setInspOdometer,
    inspCriticalDefects,
    setInspCriticalDefects,
    inspMinorDefects,
    setInspMinorDefects,
    inspNotes,
    setInspNotes,
    preTripUnitId,
    setPreTripUnitId,
    preTripEconomic,
    setPreTripEconomic,
    preTripOperatorId,
    setPreTripOperatorId,
    preTripOperator,
    setPreTripOperator,
    preTripOdometer,
    setPreTripOdometer,
    preTripHasCritical,
    setPreTripHasCritical,
    preTripComments,
    setPreTripComments,
    tireUnitId,
    setTireUnitId,
    tireUnit,
    setTireUnit,
    tirePos,
    setTirePos,
    tireMeasured,
    setTireMeasured,
    tireStandard,
    setTireStandard,
    tireResult,
    setTireResult,
    tireVerifying,
    setTireVerifying,
  };
}

export type PhysicalInspectionState = ReturnType<typeof usePhysicalInspectionState>;
