import { useState } from 'react';
import {
  PreTripVehicleInspectionResponseDto,
  RegisterPreTripInspectionDto,
  Security17PointInspectionResponseDto,
  RegisterSecurity17PointInspectionDto,
  SafetyChecklistTemplateResponseDto,
  CreateSafetyChecklistTemplateDto,
  OperationalSafetyChecklistResponseDto,
  ExecuteOperationalSafetyChecklistDto,
  VehicleSafetyEquipmentResponseDto,
  CreateVehicleSafetyEquipmentDto,
  PreTripInspectionDashboardSummaryDto,
} from '../../types/modular-engine';

export type PreTripTabId = 'inspections' | 'ctpat' | 'checklists' | 'templates' | 'equipment';

export function usePreTripInspectionState(selectedCompanyId: number) {
  const [activeTab, setActiveTab] = useState<PreTripTabId>('inspections');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [summary, setSummary] = useState<PreTripInspectionDashboardSummaryDto | null>(null);
  const [inspections, setInspections] = useState<PreTripVehicleInspectionResponseDto[]>([]);
  const [securityInspections, setSecurityInspections] = useState<Security17PointInspectionResponseDto[]>([]);
  const [checklists, setChecklists] = useState<OperationalSafetyChecklistResponseDto[]>([]);
  const [templates, setTemplates] = useState<SafetyChecklistTemplateResponseDto[]>([]);
  const [equipmentList, setEquipmentList] = useState<VehicleSafetyEquipmentResponseDto[]>([]);

  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showCtpatModal, setShowCtpatModal] = useState<boolean>(false);
  const [showChecklistModal, setShowChecklistModal] = useState<boolean>(false);
  const [showTemplateModal, setShowTemplateModal] = useState<boolean>(false);
  const [showEquipmentModal, setShowEquipmentModal] = useState<boolean>(false);
  const [selectedInspectionDetail, setSelectedInspectionDetail] = useState<PreTripVehicleInspectionResponseDto | null>(null);

  const [inspForm, setInspForm] = useState<RegisterPreTripInspectionDto>({
    companyId: selectedCompanyId,
    unitId: 0,
    unitEconomicNumber: '',
    trailer1Id: 0,
    trailer1EconomicNumber: '',
    driverId: 0,
    driverFullName: '',
    inspectorId: 0,
    inspectorFullName: '',
    inspectionYardCode: '',
    odometerKm: 0,
    inspectorDigitalSignature: '',
    driverDigitalSignature: '',
    items: [
      { systemCategory: 'FRENOS_NEUMATICOS', itemCode: 'ITEM-FR-01', itemDescription: 'Frenos de servicio y estacionamiento (> 90 PSI sin fuga)', isApproved: true, severity: 'NINGUNA', orderIndex: 1 },
      { systemCategory: 'DIRECCION', itemCode: 'ITEM-DIR-02', itemDescription: 'Juego de volante y terminales de dirección', isApproved: true, severity: 'NINGUNA', orderIndex: 2 },
      { systemCategory: 'LUCES_Y_SENIALIZACION', itemCode: 'ITEM-LUC-03', itemDescription: 'Faros principales, direccionales y calaveras', isApproved: true, severity: 'NINGUNA', orderIndex: 3 },
      { systemCategory: 'ENGANCHE_QUINTA_RUEDA', itemCode: 'ITEM-ENG-04', itemDescription: 'Mecanismo de traba de perno rey y líneas de aire', isApproved: true, severity: 'NINGUNA', orderIndex: 4 },
      { systemCategory: 'LLANTAS_Y_RINES', itemCode: 'ITEM-LL-05', itemDescription: 'Profundidad de dibujo > 3mm y birlos completos', isApproved: true, severity: 'NINGUNA', orderIndex: 5 },
      { systemCategory: 'FUGAS_FLUIDOS', itemCode: 'ITEM-FUG-06', itemDescription: 'Inspección de fugas de aceite, refrigerante y combustible', isApproved: true, severity: 'NINGUNA', orderIndex: 6 },
    ],
    notes: '',
  });

  const [ctpatForm, setCtpatForm] = useState<RegisterSecurity17PointInspectionDto>({
    companyId: selectedCompanyId,
    trailerEconomicNumber: '',
    inspectorName: '',
    securitySealNumber: '',
    securitySealIntact: true,
    frontBumperOk: true,
    engineCompartmentOk: true,
    tiresRimsOk: true,
    floorUnderbodyOk: true,
    fuelTanksOk: true,
    cabInteriorOk: true,
    doorsLocksMechanismsOk: true,
    fifthWheelOk: true,
    frontWallOk: true,
    leftSideOk: true,
    rightSideOk: true,
    roofOk: true,
    insideFloorOk: true,
    insideCeilingOk: true,
    insideWallsOk: true,
    kingPinOk: true,
    hiddenCompartmentsDetected: false,
    sealPhotoEvidenceUrl: '',
    notes: '',
  });

  const [chkForm, setChkForm] = useState<ExecuteOperationalSafetyChecklistDto>({
    companyId: selectedCompanyId,
    templateId: 0,
    unitEconomicNumber: '',
    driverName: '',
    inspectorName: '',
    passedCheckpoints: 25,
    failedCheckpoints: 0,
    complianceScore: 0,
    inspectorSignature: '',
    driverSignature: '',
    responsesJson: '[]',
    notes: '',
  });

  const [tmplForm, setTmplForm] = useState<CreateSafetyChecklistTemplateDto>({
    companyId: selectedCompanyId,
    templateCode: '',
    templateName: '',
    vehicleType: 'TRACTOCAMION',
    version: '',
    totalCheckpoints: 0,
    mandatoryCheckpoints: 15,
    templateSchemaJson: '',
  });

  const [eqForm, setEqForm] = useState<CreateVehicleSafetyEquipmentDto>({
    companyId: selectedCompanyId,
    equipmentCode: '',
    equipmentName: '',
    category: 'CONTRA_INCENDIO',
    isMandatoryForDispatch: true,
    standardQuantityRequired: 0,
    requiresExpirationDate: true,
    normativeReference: '',
    notes: '',
  });

  const updateInspectionItem = (index: number, isApproved: boolean, severity: string, defectDesc?: string) => {
    const updated = [...inspForm.items];
    updated[index] = {
      ...updated[index],
      isApproved,
      severity,
      defectDescription: defectDesc || updated[index].defectDescription,
    };
    setInspForm({ ...inspForm, items: updated });
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    searchTerm,
    setSearchTerm,
    summary,
    setSummary,
    inspections,
    setInspections,
    securityInspections,
    setSecurityInspections,
    checklists,
    setChecklists,
    templates,
    setTemplates,
    equipmentList,
    setEquipmentList,
    showInspectionModal,
    setShowInspectionModal,
    showCtpatModal,
    setShowCtpatModal,
    showChecklistModal,
    setShowChecklistModal,
    showTemplateModal,
    setShowTemplateModal,
    showEquipmentModal,
    setShowEquipmentModal,
    selectedInspectionDetail,
    setSelectedInspectionDetail,
    inspForm,
    setInspForm,
    ctpatForm,
    setCtpatForm,
    chkForm,
    setChkForm,
    tmplForm,
    setTmplForm,
    eqForm,
    setEqForm,
    updateInspectionItem,
    error,
    setError,
    actionError,
    setActionError,
  };
}
