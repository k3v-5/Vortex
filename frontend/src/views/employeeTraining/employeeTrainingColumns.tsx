import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type { CourseEnrollmentDto } from './employeeTrainingTypes';

export function getEnrollmentColumns(
  onEvaluate: (enr: CourseEnrollmentDto) => void
): VortexDataTableColumn<CourseEnrollmentDto>[] {
  return [
    {
      id: 'employee',
      header: 'Empleado',
      render: (enr) => (
        <div>
          <p className="font-bold text-[var(--vtx-textPrimary)]">{enr.employeeName}</p>
          <span className="text-[11px] font-mono text-[var(--vtx-textMuted)]">{enr.employeeNumber}</span>
        </div>
      ),
    },
    {
      id: 'position',
      header: 'Departamento & Puesto',
      render: (enr) => (
        <div>
          <p className="text-[var(--vtx-textPrimary)]">{enr.jobPosition}</p>
          <span className="text-[11px] text-[var(--vtx-textMuted)]">{enr.department}</span>
        </div>
      ),
    },
    {
      id: 'attendance',
      header: 'Asistencia',
      render: (enr) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{enr.attendancePercentage}%</span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block">({enr.attendedSessionsCount} sesiones)</span>
        </div>
      ),
    },
    {
      id: 'score',
      header: 'Calificación',
      render: (enr) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {enr.evaluationScore !== null && enr.evaluationScore !== undefined
            ? `${enr.evaluationScore} / 100`
            : '-'}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (enr) => (
        <VortexStatusBadge
          status={enr.status === 'Completado' ? 'ON_TIME' : enr.status === 'Reprobado' ? 'DISPATCH_BLOCKED' : 'SLA_WARN'}
          labelOverride={enr.status}
        />
      ),
    },
    {
      id: 'accreditation',
      header: 'Acreditación',
      render: (enr) => (
        enr.hasPassedCourse ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold flex items-center gap-1">✓ Acreditado</span>
        ) : enr.status === 'Reprobado' ? (
          <span className="text-[var(--vtx-semanticCritText)] font-bold flex items-center gap-1">✕ Reprobado</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">En proceso</span>
        )
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (enr) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onEvaluate(enr)}
        >
          Evaluar / Asistencia
        </VortexButton>
      ),
    },
  ];
}
