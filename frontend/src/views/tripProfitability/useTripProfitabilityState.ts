import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  TripCostParametersDto,
  SaveTripCostParametersDto,
  TripCostMatrixDto,
  SaveTripCostMatrixDto,
  TripClosureTypeDto,
  SaveTripClosureTypeDto,
  TripProfitabilityAnalysisDto,
  CalculateTripProfitabilityRequestDto,
  RegisterTripClosureRequestDto,
  AuditTripFinancialsRequestDto,
  TripHistoricalAuditLogDto,
  TripCostsSummaryDto,
} from '../../types/modular-engine';

export type TripProfitabilityTabKey =
  | 'rentabilidad'
  | 'sin-tarifa'
  | 'matriz-costos'
  | 'parametros'
  | 'tipos-cierre'
  | 'bitacora';

export function useTripProfitabilityState(initialCompanyId: number = getActiveCompanyId()) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<TripProfitabilityTabKey>('rentabilidad');
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const [summary, setSummary] = useState<TripCostsSummaryDto | null>(null);
  const [trips, setTrips] = useState<TripProfitabilityAnalysisDto[]>([]);
  const [pendingTariffTrips, setPendingTariffTrips] = useState<TripProfitabilityAnalysisDto[]>([]);
  const [matrices, setMatrices] = useState<TripCostMatrixDto[]>([]);
  const [closureTypes, setClosureTypes] = useState<TripClosureTypeDto[]>([]);
  const [parameters, setParameters] = useState<TripCostParametersDto | null>(null);
  const [historicalLogs, setHistoricalLogs] = useState<TripHistoricalAuditLogDto[]>([]);
  const [selectedTrip, setSelectedTrip] = useState<TripProfitabilityAnalysisDto | null>(null);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('ALL');

  const [showCalculateModal, setShowCalculateModal] = useState<boolean>(false);
  const [showClosureModal, setShowClosureModal] = useState<boolean>(false);
  const [showAuditModal, setShowAuditModal] = useState<boolean>(false);
  const [showMatrixModal, setShowMatrixModal] = useState<boolean>(false);
  const [showClosureTypeModal, setShowClosureTypeModal] = useState<boolean>(false);

  const [calculateForm, setCalculateForm] = useState<CalculateTripProfitabilityRequestDto>({
    tripFolio: '',
    assignmentOrderId: 0,
    freightOrderId: 0,
    customerName: '',
    origin: '',
    destination: '',
    tractorUnitCode: '',
    driverFullName: '',
    totalDistanceKm: 0,
    freightRevenue: 0,
    dieselFuelCost: 0,
    tollCost: 0,
    driverPayrollCost: 0,
  });

  const [closureForm, setClosureForm] = useState<RegisterTripClosureRequestDto>({
    tripProfitabilityId: 0,
    closureTypeId: 0,
    closureNotes: '',
    supervisorAuthorized: true,
  });

  const [auditForm, setAuditForm] = useState<AuditTripFinancialsRequestDto>({
    tripProfitabilityId: 0,
    auditorNotes: '',
    approved: true,
  });

  const [paramsForm, setParamsForm] = useState<SaveTripCostParametersDto>({
    costDieselBase: 0,
    costMaintenancePerKm: 0,
    costInsurancePerKm: 0,
    administrativeExpensesPercentage: 0,
    systemComments: '',
  });

  const [matrixForm, setMatrixForm] = useState<SaveTripCostMatrixDto>({
    vehicleConfiguration: 'T3S2',
    operatorCategory: '',
    loadedRatePerKm: 0,
    emptyRatePerKm: 0,
    loadedRateFullPerKm: 0,
    emptyRateFullPerKm: 0,
    minKm: 0,
    maxKm: 0,
    localTripFlatRate: 0,
    currency: 'MXN',
    systemComments: '',
  });

  const [closureTypeForm, setClosureTypeForm] = useState<SaveTripClosureTypeDto>({
    code: '',
    name: '',
    description: '',
    requiresSupervisorApproval: true,
    deductsOperatingBonus: false,
    isActive: true,
  });

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    message,
    setMessage,
    summary,
    setSummary,
    trips,
    setTrips,
    pendingTariffTrips,
    setPendingTariffTrips,
    matrices,
    setMatrices,
    closureTypes,
    setClosureTypes,
    parameters,
    setParameters,
    historicalLogs,
    setHistoricalLogs,
    selectedTrip,
    setSelectedTrip,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCalculateModal,
    setShowCalculateModal,
    showClosureModal,
    setShowClosureModal,
    showAuditModal,
    setShowAuditModal,
    showMatrixModal,
    setShowMatrixModal,
    showClosureTypeModal,
    setShowClosureTypeModal,
    calculateForm,
    setCalculateForm,
    closureForm,
    setClosureForm,
    auditForm,
    setAuditForm,
    paramsForm,
    setParamsForm,
    matrixForm,
    setMatrixForm,
    closureTypeForm,
    setClosureTypeForm,
  };
}
