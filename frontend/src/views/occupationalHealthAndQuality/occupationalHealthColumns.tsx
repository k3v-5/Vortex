import {
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  WorkerClinicalHistoryDto,
  WorkerMedicalPrescriptionDto,
  WorkerStaffingRequisitionDto,
  WorkerStaffingAssignmentDto,
  WorkerIncidentAgreementDto,
} from '../../types/modular-engine';

export const getAptitudeBadge = (status: number) => {
  switch (status) {
    case 1:
      return (
        <VortexStatusBadge
          status="APROBADO"
          labelOverride="Apto para Conducción"
          codeOverride="APTO"
        />
      );
    case 2:
      return (
        <VortexStatusBadge
          status="PENDIENTE"
          labelOverride="Apto con Restricciones (Lentes)"
          codeOverride="REST"
        />
      );
    case 3:
      return (
        <VortexStatusBadge
          status="RECHAZADO"
          labelOverride="No Apto Temporal"
          codeOverride="NO_APTO"
        />
      );
    case 4:
      return (
        <VortexStatusBadge
          status="RECHAZADO"
          labelOverride="No Apto Definitivo"
          codeOverride="BAJA"
        />
      );
    default:
      return (
        <VortexStatusBadge
          status="PENDIENTE"
          labelOverride="En Evaluación"
          codeOverride="EVAL"
        />
      );
  }
};

export const getToxicologyBadge = (result: number) => {
  switch (result) {
    case 1:
      return (
        <VortexStatusBadge
          status="APROBADO"
          labelOverride="Negativo (Limpio)"
          codeOverride="NEG"
        />
      );
    case 2:
      return (
        <VortexStatusBadge
          status="RECHAZADO"
          labelOverride="Positivo (No Apto)"
          codeOverride="POS"
        />
      );
    case 3:
      return (
        <VortexStatusBadge
          status="PENDIENTE"
          labelOverride="Muestra Inválida"
          codeOverride="INV"
        />
      );
    default:
      return (
        <VortexStatusBadge
          status="PENDIENTE"
          labelOverride="No Aplica"
          codeOverride="N/A"
        />
      );
  }
};

export const evaluationColumns: VortexDataTableColumn<WorkerClinicalHistoryDto>[] = [
  {
    id: 'worker',
    header: 'Colaborador',
    render: (ev) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{ev.workerFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          {ev.workerEmployeeNumber} • {ev.workerJobRole}
        </div>
      </div>
    ),
  },
  {
    id: 'date',
    header: 'Fecha Examen',
    render: (ev) => (
      <span className="whitespace-nowrap">
        {new Date(ev.evaluationDate).toLocaleDateString()}
      </span>
    ),
  },
  {
    id: 'pressure',
    header: 'Presión / Glucosa',
    render: (ev) => (
      <span className="whitespace-nowrap font-mono text-xs">
        {ev.systolicPressure}/{ev.diastolicPressure} mmHg
        <span className="text-[var(--vtx-textMuted)] ml-1">({ev.glucoseMgDl} mg/dL)</span>
      </span>
    ),
  },
  {
    id: 'bmi',
    header: 'IMC',
    render: (ev) => (
      <span className="font-mono text-xs font-semibold">
        {ev.bodyMassIndex ? ev.bodyMassIndex.toFixed(1) : 'N/A'}
      </span>
    ),
  },
  {
    id: 'toxicology',
    header: 'Antidoping',
    render: (ev) => getToxicologyBadge(ev.toxicologyResult),
  },
  {
    id: 'aptitude',
    header: 'Dictamen',
    render: (ev) => getAptitudeBadge(ev.aptitudeStatus),
  },
  {
    id: 'expiration',
    header: 'Vigencia',
    render: (ev) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {ev.nextEvaluationDueDate
          ? new Date(ev.nextEvaluationDueDate).toLocaleDateString()
          : 'N/A'}
      </span>
    ),
  },
];

export const prescriptionColumns: VortexDataTableColumn<WorkerMedicalPrescriptionDto>[] = [
  {
    id: 'folio',
    header: 'Folio Receta',
    render: (p) => <VortexCopyChip value={p.prescriptionFolio} />,
  },
  {
    id: 'date',
    header: 'Fecha de Emisión',
    render: (p) => (
      <span className="whitespace-nowrap text-xs text-[var(--vtx-textMuted)]">
        {new Date(p.issuedDate).toLocaleDateString()}
      </span>
    ),
  },
  {
    id: 'medication',
    header: 'Medicamento / Fármaco',
    render: (p) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{p.medicationName}</span>,
  },
  {
    id: 'dosage',
    header: 'Dosis y Frecuencia',
    render: (p) => <span className="text-xs font-mono">{p.dosageAndFrequency}</span>,
  },
  {
    id: 'duration',
    header: 'Duración (Días)',
    align: 'center',
    render: (p) => <span className="font-mono">{p.treatmentDurationDays} días</span>,
  },
  {
    id: 'contraindication',
    header: 'Contraindicado Conducción',
    render: (p) =>
      p.contraindicatedForDriving ? (
        <VortexStatusBadge
          status="RECHAZADO"
          labelOverride="Prohibido Conducir"
          codeOverride="ALERTA"
        />
      ) : (
        <VortexStatusBadge
          status="APROBADO"
          labelOverride="Seguro para Operar"
          codeOverride="OK"
        />
      ),
  },
  {
    id: 'instructions',
    header: 'Indicaciones Adicionales',
    render: (p) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">
        {p.instructions || 'Sin observaciones adicionales'}
      </span>
    ),
  },
];

export const requisitionColumns: VortexDataTableColumn<WorkerStaffingRequisitionDto>[] = [
  {
    id: 'folio',
    header: 'Folio',
    render: (r) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{r.requisitionFolio}</span>,
  },
  {
    id: 'title',
    header: 'Puesto Solicitado',
    render: (r) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.jobPositionTitle}</span>,
  },
  {
    id: 'department',
    header: 'Área',
    render: (r) => <span className="text-[var(--vtx-textMuted)]">{r.requestingDepartment}</span>,
  },
  {
    id: 'vacancies',
    header: 'Plazas',
    align: 'center',
    render: (r) => <span className="font-mono font-bold">{r.vacanciesCount}</span>,
  },
  {
    id: 'salary',
    header: 'Sueldo Propuesto',
    render: (r) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        ${r.proposedSalaryRangeMin.toLocaleString()} - ${r.proposedSalaryRangeMax.toLocaleString()}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: () => (
      <VortexStatusBadge status="PENDIENTE" labelOverride="Solicitada" codeOverride="REQ" />
    ),
  },
];

export const assignmentColumns: VortexDataTableColumn<WorkerStaffingAssignmentDto>[] = [
  {
    id: 'worker',
    header: 'Colaborador',
    render: (a) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{a.workerFullName}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{a.workerEmployeeNumber}</div>
      </div>
    ),
  },
  {
    id: 'area',
    header: 'Área Asignada',
    render: (a) => <span className="font-medium text-[var(--vtx-semanticOkText)]">{a.assignmentAreaType}</span>,
  },
  {
    id: 'location',
    header: 'Ubicación',
    render: (a) => <span className="text-[var(--vtx-textMuted)]">{a.assignmentSpecificLocation}</span>,
  },
  {
    id: 'start',
    header: 'Inicio',
    render: (a) => (
      <span className="whitespace-nowrap text-[var(--vtx-textMuted)]">
        {new Date(a.effectiveStartDate).toLocaleDateString()}
      </span>
    ),
  },
  {
    id: 'supervisor',
    header: 'Supervisor',
    render: (a) => <span className="text-[var(--vtx-textSecondary)]">{a.supervisorWorkerName}</span>,
  },
];

export const agreementColumns: VortexDataTableColumn<WorkerIncidentAgreementDto>[] = [
  {
    id: 'folio',
    header: 'Folio de Acta',
    render: (ag) => <VortexCopyChip value={ag.agreementFolio} />,
  },
  {
    id: 'worker',
    header: 'Colaborador',
    render: (ag) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{ag.workerFullName}</span>,
  },
  {
    id: 'date',
    header: 'Fecha Incidencia',
    render: (ag) => (
      <span className="whitespace-nowrap text-xs text-[var(--vtx-textMuted)]">
        {new Date(ag.incidentDate).toLocaleDateString()}
      </span>
    ),
  },
  {
    id: 'category',
    header: 'Categoría del Hecho',
    render: (ag) => <span className="font-medium text-[var(--vtx-semanticWarnText)]">{ag.incidentCategory}</span>,
  },
  {
    id: 'terms',
    header: 'Términos del Acuerdo',
    render: (ag) => <span className="text-xs text-[var(--vtx-textSecondary)] line-clamp-2">{ag.settlementTerms}</span>,
  },
  {
    id: 'hr',
    header: 'Representante RH',
    render: (ag) => <span className="text-xs text-[var(--vtx-textMuted)]">{ag.humanResourcesRepresentative}</span>,
  },
  {
    id: 'union',
    header: 'Representante Sindical',
    render: (ag) => <span className="text-xs text-[var(--vtx-textMuted)]">{ag.unionRepresentative}</span>,
  },
  {
    id: 'status',
    header: 'Estatus',
    render: () => (
      <VortexStatusBadge status="APROBADO" labelOverride="Formalizado" codeOverride="ACTA" />
    ),
  },
];
