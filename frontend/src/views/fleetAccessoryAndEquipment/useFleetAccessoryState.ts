import { useState } from 'react';
import {
  FleetAccessorySummaryDto,
  CreateFleetAccessoryRequest,
  VehicleAccessoryAssignmentDto,
  AssignAccessoryRequest,
  TransferAccessoryRequest,
  ReturnAccessoryRequest,
  AccessoryInspectionComplianceDto,
  RecordInspectionComplianceRequest,
  AccessoryTransferLogDto,
  AccessoryDashboardKpiDto,
  VehicleDispatchCheckResultDto,
} from '../../types/modular-engine';

export function useFleetAccessoryState() {
  const [activeTab, setActiveTab] = useState<'catalog' | 'assignments' | 'inspections' | 'transfers' | 'browsers'>('catalog');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-asignacion-accesorios-herramientas');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [kpis, setKpis] = useState<AccessoryDashboardKpiDto | null>(null);
  const [catalog, setCatalog] = useState<FleetAccessorySummaryDto[]>([]);
  const [assignments, setAssignments] = useState<VehicleAccessoryAssignmentDto[]>([]);
  const [inspections, setInspections] = useState<AccessoryInspectionComplianceDto[]>([]);
  const [transfers, setTransfers] = useState<AccessoryTransferLogDto[]>([]);

  const [catalogSearch, setCatalogSearch] = useState<string>('');
  const [selectedCategory, setSelectedCategory] = useState<number | undefined>(undefined);
  const [assignmentSearch, setAssignmentSearch] = useState<string>('');
  const [assignmentTargetFilter, setAssignmentTargetFilter] = useState<number | undefined>(undefined);

  const [showCreateCatalogModal, setShowCreateCatalogModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);

  const [newAccessory, setNewAccessory] = useState<CreateFleetAccessoryRequest>({
    code: '',
    name: '',
    category: 1,
    familyClassification: 'Tractocamión',
    subClassification: 'Seguridad',
    isLightOrElectrical: false,
    defaultLocation: '',
    requiredQuantityInspection: 0,
    inspectionOrder: 1,
    isMandatoryNom068: true,
    isMandatoryCtpat: false,
    estimatedValueMxn: 0,
    observations: '',
  });

  const [newAssignment, setNewAssignment] = useState<AssignAccessoryRequest>({
    accessoryId: 0,
    targetType: 1,
    vehicleUnitId: 0,
    vehicleEcoNumber: '',
    operatorId: 0,
    operatorName: '',
    custodianEmployeeId: 0,
    custodianEmployeeName: '',
    serialNumber: '',
    brandModel: '',
    installedKilometers: 0,
    physicalCondition: 1,
    assignedQuantity: 0,
    acquisitionCostMxn: 0,
    notes: '',
  });

  const [selectedAssignmentForTransfer, setSelectedAssignmentForTransfer] = useState<VehicleAccessoryAssignmentDto | null>(null);
  const [transferForm, setTransferForm] = useState<TransferAccessoryRequest>({
    assignmentId: 0,
    newTargetType: 1,
    newVehicleUnitId: 0,
    newVehicleEcoNumber: '',
    newCustodianEmployeeId: 0,
    newCustodianEmployeeName: '',
    reason: '',
    authorizedBy: '',
  });

  const [selectedAssignmentForReturn, setSelectedAssignmentForReturn] = useState<VehicleAccessoryAssignmentDto | null>(null);
  const [returnForm, setReturnForm] = useState<ReturnAccessoryRequest>({
    assignmentId: 0,
    reason: '',
    receivedByWarehouseEmployee: '',
  });

  const [newInspection, setNewInspection] = useState<RecordInspectionComplianceRequest>({
    inspectionFolio: `INS-${Date.now().toString().slice(-6)}`,
    vehicleUnitId: 0,
    vehicleEcoNumber: '',
    inspectionType: '',
    accessoryId: 0,
    isMandatory: true,
    isPresent: true,
    isCalibratedOrCompliant: true,
    hasDocumentationInCab: true,
    discrepancyReason: '',
    inspectorId: 0,
    inspectorName: '',
  });

  const [checkUnitId, setCheckUnitId] = useState<number>(101);
  const [checkIsRefrigerated, setCheckIsRefrigerated] = useState<boolean>(false);
  const [checkIsHazardous, setCheckIsHazardous] = useState<boolean>(false);
  const [checkIsCrossBorder, setCheckIsCrossBorder] = useState<boolean>(true);
  const [dispatchResult, setDispatchResult] = useState<VehicleDispatchCheckResultDto | null>(null);
  const [checkingDispatch, setCheckingDispatch] = useState<boolean>(false);

  return {
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    kpis,
    setKpis,
    catalog,
    setCatalog,
    assignments,
    setAssignments,
    inspections,
    setInspections,
    transfers,
    setTransfers,
    catalogSearch,
    setCatalogSearch,
    selectedCategory,
    setSelectedCategory,
    assignmentSearch,
    setAssignmentSearch,
    assignmentTargetFilter,
    setAssignmentTargetFilter,
    showCreateCatalogModal,
    setShowCreateCatalogModal,
    showAssignModal,
    setShowAssignModal,
    showTransferModal,
    setShowTransferModal,
    showReturnModal,
    setShowReturnModal,
    showInspectionModal,
    setShowInspectionModal,
    newAccessory,
    setNewAccessory,
    newAssignment,
    setNewAssignment,
    selectedAssignmentForTransfer,
    setSelectedAssignmentForTransfer,
    transferForm,
    setTransferForm,
    selectedAssignmentForReturn,
    setSelectedAssignmentForReturn,
    returnForm,
    setReturnForm,
    newInspection,
    setNewInspection,
    checkUnitId,
    setCheckUnitId,
    checkIsRefrigerated,
    setCheckIsRefrigerated,
    checkIsHazardous,
    setCheckIsHazardous,
    checkIsCrossBorder,
    setCheckIsCrossBorder,
    dispatchResult,
    setDispatchResult,
    checkingDispatch,
    setCheckingDispatch,
  };
}

export type FleetAccessoryState = ReturnType<typeof useFleetAccessoryState>;
