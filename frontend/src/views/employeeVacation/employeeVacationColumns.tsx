import { FileText } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  VacationLeaveBalanceDto,
  VacationLeaveRequestDto,
  VacationNonTakenSettlementDto,
  EmployeeWorkIncidentDto,
  OfficialHolidayCalendarDto,
  VacationLeaveStatus,
} from './types';

export const getStatusBadge = (status: VacationLeaveStatus) => {
  switch (status) {
    case 1:
      return <VortexStatusBadge status="warning" labelOverride="Pendiente Jefe" />;
    case 2:
      return <VortexStatusBadge status="info" labelOverride="Aprobado Jefe (Req. RH)" />;
    case 3:
      return <VortexStatusBadge status="success" labelOverride="Autorizado RH" />;
    case 4:
      return <VortexStatusBadge status="danger" labelOverride="Rechazado" />;
    case 5:
      return <VortexStatusBadge status="cryo" labelOverride="En Goce" />;
    case 6:
      return <VortexStatusBadge status="neutral" labelOverride="Cancelado" />;
    default:
      return null;
  }
};

export const createRequestsColumns = (
  onApprove: (r: VacationLeaveRequestDto) => void,
  onReject: (r: VacationLeaveRequestDto) => void
): VortexDataTableColumn<VacationLeaveRequestDto>[] => [
  {
    header: 'Folio',
    render: (r) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{r.folio}</span>,
  },
  {
    header: 'Colaborador',
    render: (r) => (
      <div>
        <p className="font-semibold text-[var(--vtx-textPrimary)]">{r.employeeFullName}</p>
        <span className="text-xs text-[var(--vtx-textMuted)]">{r.employeeNumber}</span>
      </div>
    ),
  },
  {
    header: 'Puesto',
    render: (r) => <span className="text-xs">{r.employeePosition || 'N/A'}</span>,
  },
  {
    header: 'Periodo',
    align: 'center',
    render: (r) => (
      <div className="text-xs">
        {new Date(r.startDate).toLocaleDateString('es-MX')} al {new Date(r.endDate).toLocaleDateString('es-MX')}
        <div className="text-[var(--vtx-textMuted)]">Retorno: {new Date(r.returnToWorkDate).toLocaleDateString('es-MX')}</div>
      </div>
    ),
  },
  {
    header: 'Días',
    align: 'center',
    render: (r) => <span className="font-bold text-[var(--vtx-textPrimary)]">{r.requestedDays} d</span>,
  },
  {
    header: 'Prima Vacacional',
    align: 'right',
    render: (r) =>
      r.includeVacationBonusPayment ? (
        <span className="text-[var(--vtx-semanticCryoText)] font-semibold">
          ${r.vacationBonusPaymentAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No solicitada</span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (r) => getStatusBadge(r.status),
  },
  {
    header: 'Firma Control',
    align: 'center',
    render: (r) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
        {r.digitalSignatureHash ? `${r.digitalSignatureHash.substring(0, 8)}...` : 'N/A'}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'right',
    render: (r) =>
      r.status === 1 || r.status === 2 ? (
        <div className="flex justify-end gap-1">
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => onApprove(r)}
          >
            Autorizar
          </VortexButton>
          <VortexButton
            variant="danger"
            size="xs"
            onClick={() => onReject(r)}
          >
            Rechazar
          </VortexButton>
        </div>
      ) : null,
  },
];

export const balancesColumns: VortexDataTableColumn<VacationLeaveBalanceDto>[] = [
  {
    header: 'No. Empleado',
    render: (b) => <span className="font-mono font-medium text-[var(--vtx-textSecondary)]">{b.employeeNumber}</span>,
  },
  {
    header: 'Colaborador',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.employeeFullName}</span>,
  },
  {
    header: 'Puesto',
    render: (b) => <span className="text-xs">{b.jobPosition || 'N/A'}</span>,
  },
  {
    header: 'Antigüedad',
    align: 'center',
    render: (b) => (
      <span className="text-xs">
        {b.seniorityYears} {b.seniorityYears === 1 ? 'año' : 'años'}
      </span>
    ),
  },
  {
    header: 'Días Devengados LFT',
    align: 'center',
    render: (b) => <span className="font-bold text-[var(--vtx-textPrimary)]">{b.totalEarnedDays} d</span>,
  },
  {
    header: 'Gozados',
    align: 'center',
    render: (b) => <span className="text-[var(--vtx-semanticOkText)] font-semibold">{b.daysTaken} d</span>,
  },
  {
    header: 'Prog.',
    align: 'center',
    render: (b) => <span className="text-[var(--vtx-semanticWarnText)] font-semibold">{b.daysPending} d</span>,
  },
  {
    header: 'Saldo Disponible',
    align: 'center',
    render: (b) => <VortexStatusBadge status="info" labelOverride={`${b.remainingDaysBalance} días`} />,
  },
  {
    header: 'Salario Diario',
    align: 'right',
    render: (b) => `$${b.dailySalary.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    header: 'Prima (LFT)',
    align: 'right',
    render: (b) => (
      <span className="font-bold text-[var(--vtx-semanticCryoText)]">
        ${b.vacationBonusAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        <span className="text-xs text-[var(--vtx-textMuted)] ml-1">({(b.vacationBonusRate * 100).toFixed(0)}%)</span>
      </span>
    ),
  },
];

export const settlementsColumns: VortexDataTableColumn<VacationNonTakenSettlementDto>[] = [
  {
    header: 'Folio',
    render: (s) => <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">{s.settlementFolio}</span>,
  },
  {
    header: 'Colaborador',
    render: (s) => (
      <div>
        <p className="font-semibold text-[var(--vtx-textPrimary)]">{s.employeeFullName}</p>
        <span className="text-xs text-[var(--vtx-textMuted)]">{s.employeeNumber}</span>
      </div>
    ),
  },
  {
    header: 'Días Compensados',
    align: 'center',
    render: (s) => <span className="font-bold text-[var(--vtx-textPrimary)]">{s.daysSettledCount} d</span>,
  },
  {
    header: 'Salario Diario',
    align: 'right',
    render: (s) => `$${s.dailySalaryRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    header: 'Compensación Días',
    align: 'right',
    render: (s) => `$${s.totalCompensationAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    header: 'Prima Vacacional',
    align: 'right',
    render: (s) => (
      <span className="text-[var(--vtx-semanticCryoText)]">
        ${s.vacationBonusCompensationAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Total Liquidado',
    align: 'right',
    render: (s) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${s.grandTotalSettlement.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Motivo / Causa',
    render: (s) => <span className="text-xs">{s.reason}</span>,
  },
  {
    header: 'Estatus Pago',
    align: 'center',
    render: (s) => <VortexStatusBadge status="success" labelOverride={s.paymentStatus} />,
  },
];

export const incidentsColumns: VortexDataTableColumn<EmployeeWorkIncidentDto>[] = [
  {
    header: 'Folio',
    render: (i) => <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">{i.folio}</span>,
  },
  {
    header: 'Colaborador',
    render: (i) => (
      <div>
        <p className="font-semibold text-[var(--vtx-textPrimary)]">{i.employeeFullName}</p>
        <span className="text-xs text-[var(--vtx-textMuted)]">{i.employeeNumber}</span>
      </div>
    ),
  },
  {
    header: 'Tipo Incidencia',
    render: (i) => <VortexStatusBadge status="neutral" labelOverride={i.incidentTypeName} />,
  },
  {
    header: 'Fecha',
    align: 'center',
    render: (i) => <span className="text-xs">{new Date(i.incidentDate).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Días',
    align: 'center',
    render: (i) => <span className="font-bold text-[var(--vtx-textPrimary)]">{i.daysCount} d</span>,
  },
  {
    header: 'Motivo / Causa',
    render: (i) => <span className="text-xs">{i.supervisorNotes || 'Sin observaciones'}</span>,
  },
  {
    header: 'Evidencia',
    align: 'center',
    render: (i) =>
      i.justificationEvidenceUrl ? (
        <a
          href={i.justificationEvidenceUrl}
          target="_blank"
          rel="noreferrer"
          className="text-xs text-[var(--vtx-semanticCryoText)] hover:underline flex items-center justify-center gap-1"
        >
          <FileText className="w-3.5 h-3.5" />
          Ver Doc
        </a>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">N/A</span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (i) =>
      i.status === 2 ? (
        <VortexStatusBadge status="success" labelOverride="Aprobada" />
      ) : (
        <VortexStatusBadge status="warning" labelOverride="Registrada" />
      ),
  },
  {
    header: 'Autorizado Por',
    render: (i) => <span className="text-xs text-[var(--vtx-textSecondary)]">{i.authorizedBy || 'Pendiente'}</span>,
  },
];

export const holidaysColumns: VortexDataTableColumn<OfficialHolidayCalendarDto>[] = [
  {
    header: 'Año',
    render: (h) => <span className="font-mono font-medium">{h.fiscalYear}</span>,
  },
  {
    header: 'Fecha Festiva',
    render: (h) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">
        {new Date(h.holidayDate).toLocaleDateString('es-MX', {
          weekday: 'long',
          year: 'numeric',
          month: 'long',
          day: 'numeric',
        })}
      </span>
    ),
  },
  {
    header: 'Conmemoración / Nombre Oficial',
    render: (h) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{h.name}</span>,
  },
  {
    header: 'Fundamento Jurídico',
    render: (h) => <span className="text-xs text-[var(--vtx-textMuted)]">{h.description || 'N/A'}</span>,
  },
  {
    header: 'LFT Art. 74',
    align: 'center',
    render: (h) =>
      h.isMandatoryLftArt74 ? (
        <VortexStatusBadge status="success" labelOverride="Descanso Legal" />
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      ),
  },
  {
    header: 'Contractual',
    align: 'center',
    render: (h) =>
      h.isContractualUnionDay ? (
        <VortexStatusBadge status="info" labelOverride="CCT / Empresa" />
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      ),
  },
  {
    header: 'Multiplicador Pago',
    align: 'center',
    render: (h) => (
      <VortexStatusBadge status="cryo" labelOverride={`${h.overtimePremiumMultiplier.toFixed(1)}x Salario`} />
    ),
  },
];
