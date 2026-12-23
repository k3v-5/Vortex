import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton
} from '../../components/vortex';
import {
  DriverDailyAvailabilityRecord,
  DriverRestCycleNom087,
  DriverAbsenceIncident,
  DriverCellAssignment,
  DriverWeeklyShiftSchedule
} from '../../types/modular-engine';

export function getDailyColumns(): VortexDataTableColumn<DriverDailyAvailabilityRecord>[] {
  return [
    {
      id: 'date',
      header: 'Fecha',
      render: (r) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{new Date(r.availabilityDateUtc).toLocaleDateString()}</span>
    },
    {
      id: 'driver',
      header: 'Operador',
      render: (r) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{r.driverName}</span>
    },
    {
      id: 'employeeNo',
      header: 'Nómina',
      render: (r) => <span className="font-mono text-[color:var(--vtx-textPrimary)]">{r.driverEmployeeNumber}</span>
    },
    {
      id: 'equipment',
      header: 'Tracto / Remolque',
      render: (r) => (
        <div>
          <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{r.tractorEconomicNumber || 'S/A'}</span>
          {r.trailerEconomicNumber && <span className="text-[color:var(--vtx-textMuted)]"> / {r.trailerEconomicNumber}</span>}
        </div>
      )
    },
    {
      id: 'cell',
      header: 'Célula',
      render: (r) => <span className="text-[color:var(--vtx-textMuted)]">{r.operationalCellName || 'Sin Célula'}</span>
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (r) => <VortexStatusBadge status={r.availabilityStatus} />
    },
    {
      id: 'drivingHours',
      header: 'Horas Cond.',
      align: 'right',
      render: (r) => <span className="font-mono font-medium">{r.drivingHoursAccumulated}h</span>
    },
    {
      id: 'restHours',
      header: 'Horas Desc.',
      align: 'right',
      render: (r) => <span className="font-mono font-medium">{r.restHoursAccumulated}h</span>
    },
    {
      id: 'roles',
      header: 'Roles',
      render: (r) => (
        <div className="flex gap-1">
          {r.isOnCallGuard && (
            <span className="px-1.5 py-0.5 bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] rounded text-[10px] font-semibold border border-[color:var(--vtx-semanticOkBorder)]">
              Posturero
            </span>
          )}
          {r.isTeamDrivingEligible && (
            <span className="px-1.5 py-0.5 bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] rounded text-[10px] font-semibold border border-[color:var(--vtx-semanticCryoBorder)]">
              Team
            </span>
          )}
        </div>
      )
    },
    {
      id: 'seal',
      header: 'Folio de Control',
      render: (r) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)] truncate max-w-[120px] block" title={r.digitalSignatureSha256 || undefined}>
          {r.digitalSignatureSha256 || 'N/A'}
        </span>
      )
    }
  ];
}

export function getRestColumns(): VortexDataTableColumn<DriverRestCycleNom087>[] {
  return [
    {
      id: 'shiftDate',
      header: 'Fecha Turno',
      render: (c) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{new Date(c.shiftDateUtc).toLocaleDateString()}</span>
    },
    {
      id: 'driver',
      header: 'Operador',
      render: (c) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{c.driverName}</span>
    },
    {
      id: 'drivingHours',
      header: 'Horas Cond.',
      align: 'right',
      render: (c) => <span className="font-mono font-medium">{c.drivingHoursAccumulated}h</span>
    },
    {
      id: 'restHours',
      header: 'Horas Desc.',
      align: 'right',
      render: (c) => <span className="font-mono font-medium">{c.restHoursAccumulated}h</span>
    },
    {
      id: 'continuous',
      header: 'Horas Sin Pausa',
      align: 'right',
      render: (c) => <span className="font-mono text-[color:var(--vtx-semanticWarnText)]">{c.continuousDrivingHoursWithoutBreak}h</span>
    },
    {
      id: 'lastBreak',
      header: 'Última Pausa (min)',
      align: 'right',
      render: (c) => <span className="font-mono">{c.lastBreakDurationMinutes} min</span>
    },
    {
      id: 'compliance',
      header: 'Dictamen Normativo',
      align: 'center',
      render: (c) => <VortexStatusBadge status={c.isNom087Compliant ? 'CUMPLE NORMA' : 'INFRACCION FATIGA'} />
    },
    {
      id: 'violation',
      header: 'Código Infracción',
      render: (c) => <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)]">{c.violationCode || 'N/A'}</span>
    },
    {
      id: 'notes',
      header: 'Detalle / Notas',
      render: (c) => <span className="text-[color:var(--vtx-textMuted)] max-w-[200px] truncate block">{c.violationNotes || 'Sin observaciones'}</span>
    },
    {
      id: 'auditSeal',
      header: 'Sello Criptográfico',
      render: (c) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)] truncate max-w-[120px] block" title={c.digitalAuditSealSha256 || undefined}>
          {c.digitalAuditSealSha256 || 'N/A'}
        </span>
      )
    }
  ];
}

export function getAbsenceColumns(onApprove: (a: DriverAbsenceIncident) => void): VortexDataTableColumn<DriverAbsenceIncident>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (a) => <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">{a.incidentFolio}</span>
    },
    {
      id: 'driver',
      header: 'Operador',
      render: (a) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{a.driverName}</span>
    },
    {
      id: 'type',
      header: 'Tipo de Ausencia',
      render: (a) => <span className="text-[color:var(--vtx-textPrimary)]">{a.absenceTypeName}</span>
    },
    {
      id: 'period',
      header: 'Periodo',
      render: (a) => (
        <span className="font-mono text-[color:var(--vtx-textMuted)]">
          {new Date(a.startDateUtc).toLocaleDateString()} al {new Date(a.endDateUtc).toLocaleDateString()}
        </span>
      )
    },
    {
      id: 'days',
      header: 'Días',
      align: 'right',
      render: (a) => <span className="font-mono font-medium">{a.totalDaysCount}</span>
    },
    {
      id: 'advance',
      header: 'Aviso Prev. (h)',
      align: 'right',
      render: (a) => <span className="font-mono text-[color:var(--vtx-semanticOkText)]">{a.noticeAdvanceHours}h</span>
    },
    {
      id: 'doc',
      header: 'Doc. Soporte',
      render: (a) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{a.supportingDocumentFolio || 'N/A'}</span>
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a) => <VortexStatusBadge status={a.status} />
    },
    {
      id: 'approvedBy',
      header: 'Autorizado Por',
      render: (a) => <span className="text-[color:var(--vtx-textMuted)]">{a.approvedByUserName || 'Pendiente'}</span>
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (a) => a.status === 'PENDING' ? (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => onApprove(a)}
        >
          Autorizar
        </VortexButton>
      ) : null
    }
  ];
}

export function getCellAssignmentColumns(): VortexDataTableColumn<DriverCellAssignment>[] {
  return [
    {
      id: 'driver',
      header: 'Operador',
      render: (a) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{a.driverName}</span>
    },
    {
      id: 'category',
      header: 'Categoría',
      render: (a) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{a.driverCategory}</span>
    },
    {
      id: 'equipment',
      header: 'Tracto / Remolque',
      render: (a) => (
        <div>
          <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{a.designatedTractorEconomicNumber || 'S/A'}</span>
          {a.designatedTrailerEconomicNumber && <span className="text-[color:var(--vtx-textMuted)]"> / {a.designatedTrailerEconomicNumber}</span>}
        </div>
      )
    },
    {
      id: 'posturero',
      header: 'Rol Guardia',
      render: (a) => a.isPostureroGuard ? (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)] border border-[color:var(--vtx-semanticOkBorder)]">
          Retén Posturero
        </span>
      ) : (
        <span className="text-[color:var(--vtx-textMuted)]">Titular</span>
      )
    },
    {
      id: 'team',
      header: 'Team Driver',
      render: (a) => a.isTeamDrivingEligible ? (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] border border-[color:var(--vtx-semanticCryoBorder)]">
          Team ({a.teamPartnerDriverName || 'Sin Pareja'})
        </span>
      ) : (
        <span className="text-[color:var(--vtx-textMuted)]">Individual</span>
      )
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a) => <VortexStatusBadge status={a.status} />
    }
  ];
}

export function getScheduleColumns(): VortexDataTableColumn<DriverWeeklyShiftSchedule>[] {
  return [
    {
      id: 'week',
      header: 'Año / Sem',
      render: (s) => <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">{s.year}-W{s.weekNumber}</span>
    },
    {
      id: 'driver',
      header: 'Operador',
      render: (s) => <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{s.driverName}</span>
    },
    {
      id: 'pattern',
      header: 'Esquema',
      render: (s) => <span className="text-[color:var(--vtx-textPrimary)]">{s.shiftPatternName}</span>
    },
    {
      id: 'mon',
      header: 'Lun',
      align: 'center',
      render: (s) => s.mondayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'tue',
      header: 'Mar',
      align: 'center',
      render: (s) => s.tuesdayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'wed',
      header: 'Mié',
      align: 'center',
      render: (s) => s.wednesdayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'thu',
      header: 'Jue',
      align: 'center',
      render: (s) => s.thursdayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'fri',
      header: 'Vie',
      align: 'center',
      render: (s) => s.fridayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'sat',
      header: 'Sáb',
      align: 'center',
      render: (s) => s.saturdayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'sun',
      header: 'Dom',
      align: 'center',
      render: (s) => s.sundayActive ? <span className="text-[color:var(--vtx-semanticOkText)] font-bold">✓</span> : <span className="text-[color:var(--vtx-textSecondary)]">-</span>
    },
    {
      id: 'hours',
      header: 'Total Horas',
      align: 'right',
      render: (s) => <span className="font-mono font-bold text-[color:var(--vtx-semanticCryoText)]">{s.totalScheduledHours}h</span>
    },
    {
      id: 'signature',
      header: 'Firma Control',
      render: (s) => (
        <span className="font-mono text-[10px] text-[color:var(--vtx-textMuted)] truncate max-w-[120px] block" title={s.digitalSignatureSha256 || undefined}>
          {s.digitalSignatureSha256 || 'N/A'}
        </span>
      )
    }
  ];
}
