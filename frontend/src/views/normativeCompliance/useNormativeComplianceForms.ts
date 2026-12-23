import { useState } from 'react';
import type {
  CreateInspectionRequest,
  CreateWeightDimensionAuditRequest,
  RegisterDriverDutyStatusRequest,
  RegisterSctPermitRequest,
  PhysicalMechanicalInspectionDto,
} from './types';

export const useNormativeComplianceForms = () => {
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showWeightModal, setShowWeightModal] = useState<boolean>(false);
  const [showEldModal, setShowEldModal] = useState<boolean>(false);
  const [showPermitModal, setShowPermitModal] = useState<boolean>(false);
  const [showDetailInspectionModal, setShowDetailInspectionModal] = useState<boolean>(false);
  const [selectedInspection, setSelectedInspection] = useState<PhysicalMechanicalInspectionDto | null>(null);
  const [showAcknowledgeModal, setShowAcknowledgeModal] = useState<boolean>(false);
  const [selectedLogId, setSelectedLogId] = useState<number | null>(null);
  const [ackNotes, setAckNotes] = useState<string>('');

  const [inspectionForm, setInspectionForm] = useState<CreateInspectionRequest>({
    unitId: 0,
    economicNumber: '',
    operatorId: 0,
    operatorName: '',
    inspectorName: '',
    inspectionDateUtc: new Date().toISOString().substring(0, 16),
    odometerKm: 0,
    inspectionType: 'PRE_VIAJE_PATIO',
    comments: '',
    items: [
      { systemCategory: 'FRENOS', itemConcept: 'Compresor y mangueras neumáticas', conditionStatus: 'OK' },
      { systemCategory: 'DIRECCION', itemConcept: 'Terminales y caja de dirección', conditionStatus: 'OK' },
      { systemCategory: 'SUSPENSION', itemConcept: 'Muelles y bolsas de aire', conditionStatus: 'OK' },
      { systemCategory: 'LLANTAS_RINES', itemConcept: 'Profundidad de dibujo y torque de birlos', conditionStatus: 'OK' },
      { systemCategory: 'SISTEMA_ELECTRICO_LUCES', itemConcept: 'Faros, cuartos y calaveras', conditionStatus: 'OK' },
      { systemCategory: 'QUINTA_RUEDA_ACOPLAMIENTO', itemConcept: 'Mordazas y perno rey', conditionStatus: 'OK' },
      { systemCategory: 'SEGURIDAD_EMERGENCIA', itemConcept: 'Extintor vigente y triángulos', conditionStatus: 'OK' },
    ],
  });

  const [weightForm, setWeightForm] = useState<CreateWeightDimensionAuditRequest>({
    unitId: 0,
    economicNumber: '',
    configurationCode: '',
    roadClassification: 'ET',
    maximumAuthorizedWeightKg: 0,
    actualGrossWeightKg: 0,
    tareWeightKg: 0,
    payloadWeightKg: 0,
    totalLengthMeters: 0,
    maxAuthorizedLengthMeters: 16.5,
    totalWidthMeters: 0,
    totalHeightMeters: 0,
    hasConnectivityAuthorization: false,
    scaleTicketFolio: '',
    originLocation: '',
    destinationLocation: '',
  });

  const [eldForm, setEldForm] = useState<RegisterDriverDutyStatusRequest>({
    operatorId: 0,
    operatorName: '',
    unitId: 0,
    economicNumber: '',
    tripAssignmentFolio: '',
    dutyStatus: 'DRIVING',
    startTimeUtc: new Date().toISOString(),
    durationMinutes: 120,
    continuousDrivingMinutes: 120,
    accumulated24hDrivingMinutes: 300,
    restPeriodMinutes: 480,
    weeklyAccumulatedHours: 0,
    locationName: '',
    latitude: 21.156,
    longitude: -100.932,
  });

  const [permitForm, setPermitForm] = useState<RegisterSctPermitRequest>({
    permitFolio: '',
    permitType: '',
    unitId: 0,
    economicNumber: '',
    issuedByAuthority: 'SICT',
    issuedDateUtc: new Date().toISOString().substring(0, 10),
    expirationDateUtc: new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().substring(0, 10),
    notes: '',
  });

  return {
    showInspectionModal,
    setShowInspectionModal,
    showWeightModal,
    setShowWeightModal,
    showEldModal,
    setShowEldModal,
    showPermitModal,
    setShowPermitModal,
    showDetailInspectionModal,
    setShowDetailInspectionModal,
    selectedInspection,
    setSelectedInspection,
    showAcknowledgeModal,
    setShowAcknowledgeModal,
    selectedLogId,
    setSelectedLogId,
    ackNotes,
    setAckNotes,
    inspectionForm,
    setInspectionForm,
    weightForm,
    setWeightForm,
    eldForm,
    setEldForm,
    permitForm,
    setPermitForm,
  };
};
