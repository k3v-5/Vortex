import {
  VortexButton,
  VortexCopyChip,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  DriverMedicalExamDto,
  DrugAlcoholTestRecordDto,
  OccupationalDisabilityRecordDto,
  DriverFatigueAssessmentNOM087Dto,
  OccupationalConsultationPrescriptionDto,
} from '../../types/modular-engine';

export const buildExamColumns = (
  onSelectExamForCriterion: (exam: DriverMedicalExamDto) => void
): VortexDataTableColumn<DriverMedicalExamDto>[] => [
  { id: 'folio', header: 'Folio', render: (item) => <VortexCopyChip value={item.examFolio} /> },
  {
    id: 'employee',
    header: 'Operador / RFC',
    render: (item) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{item.employeeRfc}</div>
      </div>
    ),
  },
  {
    id: 'ageGender',
    header: 'Edad/Sexo',
    render: (item) => <span className="text-[var(--vtx-textSecondary)]">{item.age} años / {item.gender}</span>,
  },
  {
    id: 'examType',
    header: 'Tipo Examen',
    render: (item) => <span className="text-[var(--vtx-textPrimary)] font-medium">{item.examType}</span>,
  },
  {
    id: 'dates',
    header: 'Fecha & Vigencia',
    render: (item) => (
      <div className="text-xs">
        <div className="text-[var(--vtx-textPrimary)]">{new Date(item.examDateUtc).toLocaleDateString()}</div>
        <div className="text-[var(--vtx-textMuted)]">Vence: {new Date(item.expirationDateUtc).toLocaleDateString()}</div>
      </div>
    ),
  },
  {
    id: 'pressure',
    header: 'P. Arterial',
    align: 'center',
    render: (item) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        {item.systolicBloodPressure}/{item.diastolicBloodPressure}
      </span>
    ),
  },
  {
    id: 'bmi',
    header: 'IMC',
    align: 'center',
    render: (item) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-semibold ${
          item.bodyMassIndex >= 30
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
            : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}
      >
        {item.bodyMassIndex.toFixed(1)}
      </span>
    ),
  },
  {
    id: 'fitness',
    header: 'Dictamen Aptitud',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge
        status={
          item.medicalFitnessResult === 'FitForDuty'
            ? 'APROBADO'
            : item.medicalFitnessResult === 'ConditionallyFitWithGlasses'
            ? 'PENDIENTE'
            : 'RECHAZADO'
        }
        labelOverride={item.medicalFitnessResult}
      />
    ),
  },
  {
    id: 'criteria',
    header: 'Criterios',
    align: 'center',
    render: (item) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{item.criteriaCount}</span>,
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (item) => (
      <VortexButton variant="ghost" size="xs" onClick={() => onSelectExamForCriterion(item)}>
        + Criterio
      </VortexButton>
    ),
  },
];

export const drugColumns: VortexDataTableColumn<DrugAlcoholTestRecordDto>[] = [
  { id: 'folio', header: 'Folio', render: (item) => <VortexCopyChip value={item.testFolio} /> },
  {
    id: 'employee',
    header: 'Operador',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</span>,
  },
  { id: 'reason', header: 'Motivo', render: (item) => <span className="text-[var(--vtx-textSecondary)]">{item.reason}</span> },
  {
    id: 'type',
    header: 'Tipo de Prueba',
    render: (item) => <span className="text-[var(--vtx-textPrimary)] font-medium">{item.testType}</span>,
  },
  {
    id: 'date',
    header: 'Fecha',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(item.testDateUtc).toLocaleDateString()}</span>,
  },
  {
    id: 'alcohol',
    header: 'Alcohol (mg/L)',
    align: 'center',
    render: (item) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-bold font-mono ${
          item.breathAlcoholLevel === 0
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
        }`}
      >
        {item.breathAlcoholLevel.toFixed(4)}
      </span>
    ),
  },
  {
    id: 'result',
    header: 'Resultado',
    render: (item) => (
      <VortexStatusBadge
        status={item.resultStatus === 'NegativeClean' ? 'APROBADO' : 'RECHAZADO'}
        labelOverride={item.resultStatus}
      />
    ),
  },
  {
    id: 'lab',
    header: 'Laboratorio / Cadena Custodia',
    render: (item) => (
      <div className="text-xs">
        <div className="font-medium text-[var(--vtx-textPrimary)]">{item.certifiedLaboratoryName}</div>
        <div className="text-[var(--vtx-textMuted)]">Cadena: {item.chainOfCustodyFolio}</div>
      </div>
    ),
  },
  {
    id: 'action',
    header: 'Acción Tomada',
    render: (item) => <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{item.administrativeAction}</span>,
  },
];

export const buildDisabilityColumns = (
  onAuthorizeDisability: (item: OccupationalDisabilityRecordDto) => void
): VortexDataTableColumn<OccupationalDisabilityRecordDto>[] => [
  { id: 'folio', header: 'Folio IMSS', render: (item) => <VortexCopyChip value={item.imssFolio} /> },
  {
    id: 'employee',
    header: 'Empleado',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</span>,
  },
  {
    id: 'type',
    header: 'Tipo Incapacidad',
    render: (item) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-semibold ${
          item.disabilityType === 'WorkAccidentST7'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}
      >
        {item.disabilityType}
      </span>
    ),
  },
  {
    id: 'period',
    header: 'Periodo (Inicio / Fin)',
    render: (item) => (
      <span className="text-xs text-[var(--vtx-textSecondary)] whitespace-nowrap">
        {new Date(item.startDate).toLocaleDateString()} al {new Date(item.endDate).toLocaleDateString()}
      </span>
    ),
  },
  {
    id: 'days',
    header: 'Días',
    align: 'center',
    render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.authorizedDays}</span>,
  },
  {
    id: 'diagnosis',
    header: 'Diagnóstico CIE-10',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{item.medicalDiagnosisCie10}</span>,
  },
  {
    id: 'clinic',
    header: 'Clínica IMSS / Médico',
    render: (item) => (
      <div className="text-xs">
        <div className="text-[var(--vtx-textPrimary)]">{item.imssClinicNumber}</div>
        <div className="text-[var(--vtx-textMuted)]">{item.treatingDoctorName}</div>
      </div>
    ),
  },
  {
    id: 'subsidy',
    header: 'Subsidio',
    align: 'center',
    render: (item) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{item.subsidyPercentage.toFixed(0)}%</span>,
  },
  {
    id: 'status',
    header: 'Estatus RH',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge
        status={
          item.status === 'AuthorizedByHR'
            ? 'APROBADO'
            : item.status === 'PendingApproval'
            ? 'PENDIENTE'
            : 'RECHAZADO'
        }
        labelOverride={item.status}
      />
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (item) =>
      item.status === 'PendingApproval' ? (
        <VortexButton variant="secondary" size="xs" onClick={() => onAuthorizeDisability(item)}>
          Autorizar
        </VortexButton>
      ) : null,
  },
];

export const fatigueColumns: VortexDataTableColumn<DriverFatigueAssessmentNOM087Dto>[] = [
  { id: 'folio', header: 'Folio Filtro', render: (item) => <VortexCopyChip value={item.assessmentFolio} /> },
  {
    id: 'employee',
    header: 'Operador',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</span>,
  },
  {
    id: 'vehicle',
    header: 'Unidad',
    render: (item) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.vehicleEconomicNumber}</span>,
  },
  {
    id: 'date',
    header: 'Fecha / Hora',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(item.assessmentDateUtc).toLocaleString()}</span>,
  },
  {
    id: 'rest',
    header: 'Descanso Previo',
    align: 'center',
    render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.consecutiveRestHours.toFixed(1)} hrs</span>,
  },
  {
    id: 'driving',
    header: 'Conducción 24h',
    align: 'center',
    render: (item) => <span className="font-mono text-[var(--vtx-textSecondary)]">{item.accumulatedDrivingHoursLast24.toFixed(1)} hrs</span>,
  },
  {
    id: 'alcohol',
    header: 'Alcoholemia',
    align: 'center',
    render: (item) => (
      <span
        className={`px-2 py-0.5 rounded text-xs font-bold font-mono ${
          item.breathAlcoholReading === 0
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
        }`}
      >
        {item.breathAlcoholReading.toFixed(4)}
      </span>
    ),
  },
  {
    id: 'fatigue',
    header: 'Escala Fatiga',
    align: 'center',
    render: (item) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{item.fatigueScore}/10</span>,
  },
  {
    id: 'status',
    header: 'Estatus Horas de Servicio',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge
        status={
          item.nom087ComplianceStatus === 'FitToDriveClear'
            ? 'APROBADO'
            : item.nom087ComplianceStatus === 'CautionRestRecommended'
            ? 'PENDIENTE'
            : 'RECHAZADO'
        }
        labelOverride={item.nom087ComplianceStatus}
      />
    ),
  },
  {
    id: 'gatePass',
    header: 'Pase Despacho',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge
        status={item.dispatchGateCleared ? 'APROBADO' : 'RECHAZADO'}
        labelOverride={item.dispatchGateCleared ? 'LIBERADO' : 'RETENIDO'}
      />
    ),
  },
];

export const prescriptionColumns: VortexDataTableColumn<OccupationalConsultationPrescriptionDto>[] = [
  { id: 'folio', header: 'Folio Consulta', render: (item) => <VortexCopyChip value={item.prescriptionFolio} /> },
  {
    id: 'employee',
    header: 'Paciente / Empleado',
    render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.employeeFullName}</span>,
  },
  {
    id: 'date',
    header: 'Fecha',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(item.consultationDateUtc).toLocaleDateString()}</span>,
  },
  {
    id: 'complaint',
    header: 'Motivo Consulta',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{item.chiefComplaint}</span>,
  },
  {
    id: 'diagnosis',
    header: 'Diagnóstico CIE-10',
    render: (item) => <span className="text-xs font-medium text-[var(--vtx-textPrimary)]">{item.diagnosisCie10}</span>,
  },
  {
    id: 'medications',
    header: 'Tratamiento / Receta',
    render: (item) => <span className="text-xs text-[var(--vtx-textSecondary)]">{item.prescribedMedications}</span>,
  },
  {
    id: 'risk',
    header: 'Riesgo Somnolencia',
    align: 'center',
    render: (item) => (
      <VortexStatusBadge
        status={item.isSedativeDrowsinessRisk ? 'RECHAZADO' : 'APROBADO'}
        labelOverride={item.isSedativeDrowsinessRisk ? 'RIESGO SEDANTE' : 'NO SEDANTE'}
      />
    ),
  },
  {
    id: 'restDays',
    header: 'Reposo (Días)',
    align: 'center',
    render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.restDaysGiven}</span>,
  },
  {
    id: 'doctor',
    header: 'Médico Tratante',
    render: (item) => (
      <div className="text-xs">
        <div className="text-[var(--vtx-textPrimary)]">{item.treatingDoctorName}</div>
        <div className="text-[var(--vtx-textMuted)]">Céd: {item.doctorLicenseNumber}</div>
      </div>
    ),
  },
];
