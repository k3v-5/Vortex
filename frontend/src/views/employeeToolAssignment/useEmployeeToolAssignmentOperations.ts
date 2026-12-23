import React, { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  ToolEquipmentAssignmentDto,
  CreateToolEquipmentItemRequest,
  CreateToolEquipmentCategoryRequest,
  TransferCustodyRequest,
  CreateVehicleAccessoryAuditRequest,
  CreateToolEquipmentAssignmentRequest,
  ReturnToolEquipmentAssignmentRequest,
  CustodyTransferHistoryDto,
  AssignmentFormState,
  StatusNotification,
} from './employeeToolAssignmentTypes';

interface OperationsProps {
  selectedCompanyId: number;
  loadAllData: () => Promise<void>;
  setStatusMessage: (msg: StatusNotification | null) => void;
}

export function useEmployeeToolAssignmentOperations({
  selectedCompanyId,
  loadAllData,
  setStatusMessage,
}: OperationsProps) {
  const [showNewAssignmentModal, setShowNewAssignmentModal] = useState<boolean>(false);
  const [showNewItemModal, setShowNewItemModal] = useState<boolean>(false);
  const [showNewCategoryModal, setShowNewCategoryModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showNewAuditModal, setShowNewAuditModal] = useState<boolean>(false);
  const [showViewDetailsModal, setShowViewDetailsModal] = useState<boolean>(false);

  const [selectedAssignment, setSelectedAssignment] = useState<ToolEquipmentAssignmentDto | null>(null);
  const [transferHistory, setTransferHistory] = useState<CustodyTransferHistoryDto[]>([]);

  const [assignmentForm, setAssignmentForm] = useState<AssignmentFormState>({
    assignmentType: 1,
    employeeId: 0,
    employeeFullName: '',
    employeePosition: '',
    unitId: 0,
    unitPlateOrEco: '',
    notes: '',
    responsibleSignerName: '',
    selectedItems: [],
  });

  const [itemForm, setItemForm] = useState<CreateToolEquipmentItemRequest>({
    companyId: selectedCompanyId,
    categoryId: 0,
    itemCode: '',
    name: '',
    serialNumber: '',
    brand: '',
    model: '',
    description: '',
    imeiNumber: '',
    simCardNumber: '',
    phoneNumber: '',
    macAddress: '',
    commercialValue: 0,
    replacementCost: 0,
    status: 1,
    currentCondition: 2,
    warehouseLocation: '',
  });

  const [categoryForm, setCategoryForm] = useState<CreateToolEquipmentCategoryRequest>({
    companyId: selectedCompanyId,
    code: '',
    name: '',
    description: '',
    categoryType: 1,
    requiresSerialNumber: true,
    requiresNom068Inspection: false,
    inspectionFrequencyDays: 0,
  });

  const [transferForm, setTransferForm] = useState<TransferCustodyRequest>({
    assignmentId: 0,
    companyId: selectedCompanyId,
    newEmployeeId: 0,
    newEmployeeName: '',
    newUnitId: 0,
    newUnitEco: '',
    reason: '',
    authorizedBy: '',
  });

  const [auditForm, setAuditForm] = useState<CreateVehicleAccessoryAuditRequest>({
    companyId: selectedCompanyId,
    unitId: 0,
    unitEco: '',
    operatorEmployeeId: 0,
    operatorFullName: '',
    inspectorEmployeeId: 0,
    inspectorFullName: '',
    auditDate: new Date().toISOString().substring(0, 10),
    hasExtinguisherValid: true,
    extinguisherExpirationDate: new Date(Date.now() + 180 * 24 * 60 * 60 * 1000).toISOString().substring(0, 10),
    hasReflectiveTriangles: true,
    reflectiveTrianglesCount: 0,
    hasJumperCables: true,
    hasHydraulicJack: true,
    hasSatellitePadlockGps: true,
    hasHazmatSpillKit: true,
    missingItemsCount: 0,
    totalMissingCost: 0,
    isGrossNegligence: false,
    correctiveActionNotes: '',
  });

  useEffect(() => {
    setItemForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setCategoryForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setTransferForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setAuditForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateCategory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createToolEquipmentCategory({ ...categoryForm, companyId: selectedCompanyId });
      setStatusMessage({ type: 'success', text: 'Categoría de herramientas registrada exitosamente.' });
      setShowNewCategoryModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al guardar categoría.' });
    }
  };

  const handleCreateItem = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createToolEquipmentItem({ ...itemForm, companyId: selectedCompanyId });
      setStatusMessage({ type: 'success', text: 'Activo / herramienta registrada exitosamente en catálogo.' });
      setShowNewItemModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al registrar artículo.' });
    }
  };

  const handleCreateAssignment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (assignmentForm.selectedItems.length === 0) {
      setStatusMessage({ type: 'error', text: 'Debe agregar al menos un artículo para asignar en la responsiva.' });
      return;
    }

    try {
      const payload: CreateToolEquipmentAssignmentRequest = {
        companyId: selectedCompanyId,
        assignmentType: Number(assignmentForm.assignmentType),
        employeeId: assignmentForm.employeeId,
        employeeFullName: assignmentForm.employeeFullName,
        employeePosition: assignmentForm.employeePosition,
        unitId: assignmentForm.unitId,
        unitPlateOrEco: assignmentForm.unitPlateOrEco,
        assignmentDate: new Date().toISOString(),
        expectedReturnDate: new Date(Date.now() + 60 * 24 * 60 * 60 * 1000).toISOString(),
        notes: assignmentForm.notes,
        responsibleSignerName: assignmentForm.responsibleSignerName,
        items: assignmentForm.selectedItems.map((i) => ({
          toolEquipmentItemId: i.toolEquipmentItemId,
          quantityAssigned: i.quantity,
          unitCost: i.unitCost,
          conditionAtDelivery: i.condition,
          observations: i.obs,
        })),
      };

      await api.createToolEquipmentAssignment(payload);
      setStatusMessage({ type: 'success', text: 'Acta responsiva generada exitosamente con firma digital Control.' });
      setShowNewAssignmentModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al generar acta de asignación.' });
    }
  };

  const handleTransferCustody = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAssignment) return;

    try {
      await api.transferCustody(selectedAssignment.id, {
        ...transferForm,
        assignmentId: selectedAssignment.id,
        companyId: selectedCompanyId,
      });
      setStatusMessage({ type: 'success', text: 'Traspaso de custodia y reasignación completado con éxito.' });
      setShowTransferModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al traspasar custodia.' });
    }
  };

  const handleProcessReturn = async (withMissing: boolean) => {
    if (!selectedAssignment) return;

    try {
      const returnedItems = selectedAssignment.details.map((d) => ({
        assignmentItemId: d.id,
        quantityReturned: withMissing ? 0 : d.quantityAssigned,
        conditionAtReturn: withMissing ? 4 : 2,
        isChargeableToEmployee: withMissing,
        penaltyChargeAmount: 0,
        chargePayrollNotes: withMissing ? 'Cobro automático por faltante en devolución' : 'Devolución completa conforme',
      }));

      const payload: ReturnToolEquipmentAssignmentRequest = {
        assignmentId: selectedAssignment.id,
        companyId: selectedCompanyId,
        actualReturnDate: new Date().toISOString(),
        returnedItems,
        generalNotes: withMissing ? 'Devolución cerrada con faltantes detectados.' : 'Devolución total en buen estado.',
      };

      await api.returnToolEquipmentAssignment(selectedAssignment.id, payload);
      setStatusMessage({
        type: 'success',
        text: withMissing
          ? 'Devolución procesada con cobro en nómina calculado según política de resguardo.'
          : 'Devolución de resguardo completada exitosamente.',
      });
      setShowReturnModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al procesar devolución.' });
    }
  };

  const handleCreateAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createVehicleAccessoryAudit({ ...auditForm, companyId: selectedCompanyId });
      setStatusMessage({ type: 'success', text: 'Auditoría física de cabina registrada exitosamente.' });
      setShowNewAuditModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err.message || 'Error al guardar auditoría.' });
    }
  };

  const handleViewDetails = async (assignment: ToolEquipmentAssignmentDto) => {
    setSelectedAssignment(assignment);
    try {
      const history = await api.getTransferHistory(assignment.id, selectedCompanyId);
      setTransferHistory(history || []);
    } catch {
      setTransferHistory([]);
    }
    setShowViewDetailsModal(true);
  };

  return {
    showNewAssignmentModal,
    setShowNewAssignmentModal,
    showNewItemModal,
    setShowNewItemModal,
    showNewCategoryModal,
    setShowNewCategoryModal,
    showTransferModal,
    setShowTransferModal,
    showReturnModal,
    setShowReturnModal,
    showNewAuditModal,
    setShowNewAuditModal,
    showViewDetailsModal,
    setShowViewDetailsModal,
    selectedAssignment,
    setSelectedAssignment,
    transferHistory,
    assignmentForm,
    setAssignmentForm,
    itemForm,
    setItemForm,
    categoryForm,
    setCategoryForm,
    transferForm,
    setTransferForm,
    auditForm,
    setAuditForm,
    handleCreateCategory,
    handleCreateItem,
    handleCreateAssignment,
    handleTransferCustody,
    handleProcessReturn,
    handleCreateAudit,
    handleViewDetails,
  };
}
