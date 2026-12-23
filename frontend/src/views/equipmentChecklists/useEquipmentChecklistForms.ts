import { useState } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import {
  ExecutionFormState,
  ApproveFormState,
  TemplateFormState,
  ActionPlanFormState,
  ResolvePlanFormState,
  TaskMasterFormState,
  ScheduleTaskFormState,
  ToolFormState,
  AssignToolFormState,
  ReturnToolFormState,
  ContainerFormState,
  ServiceRequestFormState,
  AssemblyBundleFormState
} from './equipmentChecklistTypes';

export function useEquipmentChecklistForms() {
  const { user } = useAuth();

  const [executionForm, setExecutionForm] = useState<ExecutionFormState>({
    templateId: 0,
    equipmentEconomicNumber: '',
    equipmentType: 'TRACTOCAMION',
    inspectorName: '',
    locationYardOrBase: '',
    answersJson: '[]',
    scorePercentage: 0,
    totalItemsChecked: 0,
    totalDefectsFound: 0,
    inspectorDigitalSignature: '',
    generalNotes: ''
  });

  const [approveForm, setApproveForm] = useState<ApproveFormState>({
    approvedBy: '',
    supervisorDigitalSignature: '',
    notes: ''
  });

  const [templateForm, setTemplateForm] = useState<TemplateFormState>({
    code: '',
    title: '',
    equipmentType: 'TRACTOCAMION',
    category: 'PREOPERACIONAL',
    description: '',
    sectionsJson: JSON.stringify([
      { name: 'Inspección Visual', items: ['Cabina', 'Carrocería', 'Espejos'] },
      { name: 'Mecánica Básica', items: ['Niveles de fluidos', 'Baterías', 'Bandas'] },
      { name: 'Seguridad Operativa', items: ['Extintor', 'Triángulos', 'Botiquín'] }
    ]),
    requiresSupervisorSign: true,
    estimatedDurationMinutes: 15
  });

  const [actionPlanForm, setActionPlanForm] = useState<ActionPlanFormState>({
    executionId: 0,
    equipmentEconomicNumber: '',
    severity: 'HIGH',
    rootCause: '',
    correctiveAction: '',
    assignedToTechnician: '',
    targetCompletionDateUtc: new Date(Date.now() + 86400000 * 2).toISOString().split('T')[0],
    linkedWorkOrderId: null
  });

  const [resolvePlanForm, setResolvePlanForm] = useState<ResolvePlanFormState>({
    resolutionNotes: '',
    technicianName: ''
  });

  const [taskMasterForm, setTaskMasterForm] = useState<TaskMasterFormState>({
    taskCode: '',
    name: '',
    targetEquipmentType: 'TRACTOCAMION',
    taskClassificationId: null,
    preventativeClassificationId: null,
    standardHours: 0,
    estimatedLaborCostMxn: 0,
    requiresCertification: false,
    blocksVehicleDispatch: false,
    standardOperatingProcedure: ''
  });

  const [scheduleTaskForm, setScheduleTaskForm] = useState<ScheduleTaskFormState>({
    taskMasterId: 0,
    equipmentEconomicNumber: '',
    workOrderId: null,
    assignedTechnician: '',
    scheduledDateUtc: new Date().toISOString().split('T')[0],
    technicianNotes: ''
  });

  const [toolForm, setToolForm] = useState<ToolFormState>({
    toolCode: '',
    name: '',
    serialNumber: '',
    brand: '',
    model: '',
    toolType: 'ESPECIALIZADA',
    acquisitionCostMxn: 0,
    requiresCalibration: false,
    lastCalibrationUtc: new Date().toISOString().split('T')[0],
    currentLocationOrBay: ''
  });

  const [assignToolForm, setAssignToolForm] = useState<AssignToolFormState>({
    assignedToTechnician: '',
    expectedReturnDateUtc: new Date(Date.now() + 86400000 * 3).toISOString().split('T')[0],
    handoverCondition: '',
    supervisedBy: ''
  });

  const [returnToolForm, setReturnToolForm] = useState<ReturnToolFormState>({
    assignmentId: 0,
    returnCondition: '',
    supervisedBy: ''
  });

  const [containerForm, setContainerForm] = useState<ContainerFormState>({
    containerNumber: '',
    containerType: '40HC',
    shippingLineOwner: '',
    entryCondition: 'BUENO',
    hasStructuralDamage: false,
    damageDescription: '',
    yardBayLocation: '',
    inspectedBy: ''
  });

  const [serviceRequestForm, setServiceRequestForm] = useState<ServiceRequestFormState>({
    equipmentEconomicNumber: '',
    serviceCategory: 'ELECTRICO',
    failureDescription: '',
    reportedBy: user?.fullName || user?.username || '',
    priority: 'ALTA',
    currentLocationOrKm: ''
  });

  const [assemblyBundleForm, setAssemblyBundleForm] = useState<AssemblyBundleFormState>({
    bundleCode: '',
    name: '',
    componentType: 'FRENOS',
    totalCostMxn: 0,
    piecesCount: 0,
    preparedByTechnician: '',
    technicalSpecifications: ''
  });

  return {
    executionForm,
    setExecutionForm,
    approveForm,
    setApproveForm,
    templateForm,
    setTemplateForm,
    actionPlanForm,
    setActionPlanForm,
    resolvePlanForm,
    setResolvePlanForm,
    taskMasterForm,
    setTaskMasterForm,
    scheduleTaskForm,
    setScheduleTaskForm,
    toolForm,
    setToolForm,
    assignToolForm,
    setAssignToolForm,
    returnToolForm,
    setReturnToolForm,
    containerForm,
    setContainerForm,
    serviceRequestForm,
    setServiceRequestForm,
    assemblyBundleForm,
    setAssemblyBundleForm
  };
}
