import {
  UserCheck,
  CheckCircle2,
  X
} from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  EmployeeVacationBalanceResponseDto,
  EmployeeVacationRequestResponseDto,
  EmployeeLaborIncidentResponseDto
} from './humanResourcesTypes';

export function getVacationColumns(): VortexDataTableColumn<EmployeeVacationBalanceResponseDto>[] {
  return [
    {
      key: 'employeeNumber',
      header: 'No. Empleado',
      render: (b: EmployeeVacationBalanceResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.employeeNumber}</span>,
    },
    {
      key: 'employeeFullName',
      header: 'Colaborador',
      render: (b: EmployeeVacationBalanceResponseDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.employeeFullName}</span>,
    },
    {
      key: 'position',
      header: 'Puesto / Depto',
      render: (b: EmployeeVacationBalanceResponseDto) => (
        <div>
          <div>{b.jobPosition}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{b.department}</div>
        </div>
      ),
    },
    {
      key: 'hireDate',
      header: 'Ingreso / Antigüedad',
      render: (b: EmployeeVacationBalanceResponseDto) => (
        <div>
          <div>{new Date(b.hireDateUtc).toLocaleDateString()}</div>
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
            {b.seniorityYears} años
          </span>
        </div>
      ),
    },
    {
      key: 'entitled',
      header: 'Días Derecho',
      align: 'center',
      render: (b: EmployeeVacationBalanceResponseDto) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{b.entitledVacationDays}</span>,
    },
    {
      key: 'enjoyed',
      header: 'Disfrutados',
      align: 'center',
      render: (b: EmployeeVacationBalanceResponseDto) => <span className="text-[var(--vtx-textSecondary)]">{b.daysEnjoyed}</span>,
    },
    {
      key: 'pending',
      header: 'Pendientes',
      align: 'center',
      render: (b: EmployeeVacationBalanceResponseDto) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{b.daysPendingEnjoyment}</span>,
    },
    {
      key: 'salary',
      header: 'Salario Diario',
      align: 'right',
      render: (b: EmployeeVacationBalanceResponseDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${b.dailyBaseSalary?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'bonus',
      header: 'Prima Vacacional',
      align: 'right',
      render: (b: EmployeeVacationBalanceResponseDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">
            ${b.vacationBonusAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div className="text-xs text-[var(--vtx-textMuted)]">({b.vacationBonusPercentage}%)</div>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center',
      render: () => <VortexStatusBadge status="ACTIVO" labelOverride="Activo" />,
    },
  ];
}

export function getRequestColumns(
  handleApproveRequest: (requestId: number, approverRole: 'MANAGER' | 'HR', action: 'APROBAR' | 'RECHAZAR') => void
): VortexDataTableColumn<EmployeeVacationRequestResponseDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio Solicitud',
      render: (r: EmployeeVacationRequestResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.requestFolio}</span>,
    },
    {
      key: 'employeeFullName',
      header: 'Colaborador',
      render: (r: EmployeeVacationRequestResponseDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.employeeFullName}</span>,
    },
    {
      key: 'period',
      header: 'Periodo Vacacional',
      render: (r: EmployeeVacationRequestResponseDto) => (
        <div>
          <div>Del {new Date(r.startDateUtc).toLocaleDateString()} al {new Date(r.endDateUtc).toLocaleDateString()}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Regreso: {new Date(r.returnToWorkDateUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      key: 'days',
      header: 'Días',
      align: 'center',
      render: (r: EmployeeVacationRequestResponseDto) => <span className="font-bold text-[var(--vtx-semanticCryoText)]">{r.daysRequested}</span>,
    },
    {
      key: 'substitute',
      header: 'Sustituto / Backup',
      render: (r: EmployeeVacationRequestResponseDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-xs">
          {r.substituteEmployeeName ? (
            <span className="inline-flex items-center gap-1 text-[var(--vtx-textSecondary)] font-medium">
              <UserCheck className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" />
              {r.substituteEmployeeName}
            </span>
          ) : (
            <span className="text-[var(--vtx-textMuted)] italic">Sin sustituto asignado</span>
          )}
        </span>
      ),
    },
    {
      key: 'salaryBonus',
      header: 'Sueldo / Prima',
      align: 'right',
      render: (r: EmployeeVacationRequestResponseDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">
            ${r.vacationSalaryAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div className="text-xs text-[var(--vtx-semanticOkText)] font-medium">
            +${r.vacationBonusCalculated?.toLocaleString('es-MX', { minimumFractionDigits: 2 })} prima
          </div>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (r: EmployeeVacationRequestResponseDto) => (
        <VortexStatusBadge
          status={r.status === 'AutorizadaRH' ? 'ACTIVO' : r.status === 'AprobadaJefe' ? 'INFO' : r.status === 'Rechazada' ? 'INACTIVO' : 'PENDIENTE'}
          labelOverride={r.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones de Aprobación',
      align: 'center',
      render: (r: EmployeeVacationRequestResponseDto) => (
        <div className="flex items-center justify-center gap-1.5">
          {r.status === 'Solicitada' && (
            <>
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => handleApproveRequest(r.id, 'MANAGER', 'APROBAR')}
                title="Vo.Bo. Jefe Inmediato"
              >
                Vo.Bo. Jefe
              </VortexButton>
              <VortexButton
                size="sm"
                variant="danger"
                icon={X}
                onClick={() => handleApproveRequest(r.id, 'MANAGER', 'RECHAZAR')}
                title="Rechazar solicitud"
              />
            </>
          )}

          {r.status === 'AprobadaJefe' && (
            <>
              <VortexButton
                size="sm"
                variant="success"
                onClick={() => handleApproveRequest(r.id, 'HR', 'APROBAR')}
                title="Autorizar Nómina RH"
              >
                Autorizar RH
              </VortexButton>
              <VortexButton
                size="sm"
                variant="danger"
                icon={X}
                onClick={() => handleApproveRequest(r.id, 'HR', 'RECHAZAR')}
                title="Rechazar"
              />
            </>
          )}

          {r.status === 'AutorizadaRH' && (
            <span className="text-xs text-[var(--vtx-semanticOkText)] flex items-center gap-1 font-medium">
              <CheckCircle2 className="w-3.5 h-3.5" /> Aprobada
            </span>
          )}
        </div>
      ),
    },
  ];
}

export function getIncidentColumns(
  handleAuthorizeIncident: (incidentId: number, action: 'AUTORIZAR' | 'RECHAZAR') => void
): VortexDataTableColumn<EmployeeLaborIncidentResponseDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio Incidencia',
      render: (i: EmployeeLaborIncidentResponseDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{i.incidentFolio}</span>,
    },
    {
      key: 'employeeFullName',
      header: 'Colaborador',
      render: (i: EmployeeLaborIncidentResponseDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{i.employeeFullName}</span>,
    },
    {
      key: 'incidentType',
      header: 'Tipo Incidencia',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        <VortexStatusBadge
          status={i.incidentType === 'FaltaInjustificada' ? 'INACTIVO' : i.incidentType === 'PermisoConGoce' ? 'ACTIVO' : 'WARN'}
          labelOverride={i.incidentType}
        />
      ),
    },
    {
      key: 'date',
      header: 'Fecha',
      render: (i: EmployeeLaborIncidentResponseDto) => <span className="text-[var(--vtx-textSecondary)]">{new Date(i.incidentDateUtc).toLocaleDateString()}</span>,
    },
    {
      key: 'duration',
      header: 'Días / Horas',
      align: 'center',
      render: (i: EmployeeLaborIncidentResponseDto) => <span className="text-[var(--vtx-textSecondary)]">{i.totalDays}d / {i.totalHours}h</span>,
    },
    {
      key: 'reason',
      header: 'Motivo / Causa',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        <span className="text-[var(--vtx-textSecondary)] text-xs max-w-xs truncate block" title={i.reasonOrCause}>
          {i.reasonOrCause}
        </span>
      ),
    },
    {
      key: 'satImss',
      header: 'SAT / IMSS',
      align: 'center',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        <span className="text-xs font-mono text-[var(--vtx-textMuted)]">
          SAT:{i.satAbsenceCode} / {i.imssAbsenceCode}
        </span>
      ),
    },
    {
      key: 'deduction',
      header: 'Deducción / Monto',
      align: 'right',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${i.deductionOrBonusAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        <VortexStatusBadge
          status={i.status === 'Autorizada' ? 'ACTIVO' : i.status === 'Rechazada' ? 'INACTIVO' : 'WARN'}
          labelOverride={i.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (i: EmployeeLaborIncidentResponseDto) => (
        i.status === 'Pendiente' ? (
          <div className="flex items-center justify-center gap-1">
            <VortexButton
              size="sm"
              variant="success"
              onClick={() => handleAuthorizeIncident(i.id, 'AUTORIZAR')}
            >
              Autorizar
            </VortexButton>
            <VortexButton
              size="sm"
              variant="danger"
              onClick={() => handleAuthorizeIncident(i.id, 'RECHAZAR')}
            >
              Rechazar
            </VortexButton>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)] font-mono">Resuelto</span>
        )
      ),
    },
  ];
}
