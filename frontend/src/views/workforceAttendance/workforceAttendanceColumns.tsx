import { CheckCircle, XCircle } from 'lucide-react';
import {
  OvertimeWorkDto,
  TeleworkHomeOfficeDto,
  TimeOffRequestDto,
  BiometricAttendanceLogDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn
} from '../../components/vortex';

export * from './workforceCatalogsColumns';

export const getOvertimeColumns = (
  onAuthorize: (id: number, approved: boolean) => void
): VortexDataTableColumn<OvertimeWorkDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (ot) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{ot.folio}</span>
  },
  {
    key: 'employee',
    header: 'Colaborador',
    render: (ot) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{ot.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{ot.employeeNumber}</div>
      </div>
    )
  },
  { key: 'department', header: 'Departamento', render: (ot) => ot.department },
  { key: 'shiftDate', header: 'Fecha Turno', render: (ot) => new Date(ot.shiftDate).toLocaleDateString() },
  {
    key: 'hours',
    header: 'Horas',
    render: (ot) => <span className="font-semibold">{ot.hoursRequested} hrs</span>
  },
  {
    key: 'type',
    header: 'Tipo',
    render: (ot) => (
      <span className={`px-2 py-0.5 rounded text-xs font-semibold ${ot.overtimeType === 'TRIPLE' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'}`}>
        {ot.overtimeType}
      </span>
    )
  },
  {
    key: 'total',
    header: 'Total (MXN)',
    render: (ot) => <span className="font-mono">${ot.totalAmountMxn.toFixed(2)}</span>
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (ot) => (
      <VortexStatusBadge
        status={ot.approvalStatus === 'APPROVED' ? 'active' : ot.approvalStatus === 'PENDING' ? 'warning' : 'inactive'}
        labelOverride={ot.approvalStatus}
      />
    )
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (ot) => ot.approvalStatus === 'PENDING' ? (
      <div className="flex gap-2">
        <VortexButton variant="cryo" onClick={() => onAuthorize(ot.id, true)}>
          <CheckCircle className="w-3.5 h-3.5 mr-1" /> Aprobar
        </VortexButton>
        <VortexButton variant="danger" onClick={() => onAuthorize(ot.id, false)}>
          <XCircle className="w-3.5 h-3.5 mr-1" /> Rechazar
        </VortexButton>
      </div>
    ) : null
  }
];

export const getHomeOfficeColumns = (
  onAuthorize: (id: number, approved: boolean) => void
): VortexDataTableColumn<TeleworkHomeOfficeDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (ho) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{ho.folio}</span>
  },
  {
    key: 'employee',
    header: 'Colaborador',
    render: (ho) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{ho.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{ho.employeeNumber}</div>
      </div>
    )
  },
  { key: 'department', header: 'Departamento', render: (ho) => ho.department },
  { key: 'workDate', header: 'Fecha Trabajo', render: (ho) => new Date(ho.workDate).toLocaleDateString() },
  {
    key: 'ip',
    header: 'IP / VPN',
    render: (ho) => <span className="font-mono text-xs">{ho.ipAddress || 'Sin auditoría IP'}</span>
  },
  {
    key: 'agreement',
    header: 'Convenio',
    render: (ho) => ho.hasSignedAgreement ? (
      <span className="text-[var(--vtx-semanticOkText)] text-xs font-semibold">Firmado</span>
    ) : (
      <span className="text-[var(--vtx-semanticWarnText)] text-xs font-semibold">Pendiente</span>
    )
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (ho) => (
      <VortexStatusBadge
        status={ho.approvalStatus === 'APPROVED' ? 'active' : ho.approvalStatus === 'PENDING' ? 'warning' : 'inactive'}
        labelOverride={ho.approvalStatus}
      />
    )
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (ho) => ho.approvalStatus === 'PENDING' ? (
      <div className="flex gap-2">
        <VortexButton variant="cryo" onClick={() => onAuthorize(ho.id, true)}>
          <CheckCircle className="w-3.5 h-3.5 mr-1" /> Autorizar
        </VortexButton>
        <VortexButton variant="danger" onClick={() => onAuthorize(ho.id, false)}>
          <XCircle className="w-3.5 h-3.5 mr-1" /> Denegar
        </VortexButton>
      </div>
    ) : null
  }
];

export const getTimeOffColumns = (
  onAuthorize: (id: number, approved: boolean) => void
): VortexDataTableColumn<TimeOffRequestDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (to) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{to.folio}</span>
  },
  {
    key: 'employee',
    header: 'Colaborador',
    render: (to) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{to.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{to.employeeNumber}</div>
      </div>
    )
  },
  {
    key: 'leaveType',
    header: 'Tipo Licencia',
    render: (to) => (
      <span className="font-semibold text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
        {to.leaveType}
      </span>
    )
  },
  {
    key: 'period',
    header: 'Periodo',
    render: (to) => <span className="text-xs">{new Date(to.startDate).toLocaleDateString()} al {new Date(to.endDate).toLocaleDateString()}</span>
  },
  {
    key: 'days',
    header: 'Días',
    render: (to) => <span className="font-semibold">{to.totalDays} días</span>
  },
  {
    key: 'paid',
    header: 'Goce Sueldo',
    render: (to) => to.isPaid ? (
      <span className="text-[var(--vtx-semanticOkText)] font-semibold text-xs">Con goce</span>
    ) : (
      <span className="text-[var(--vtx-semanticCritText)] font-semibold text-xs">Sin goce</span>
    )
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (to) => (
      <VortexStatusBadge
        status={to.approvalStatus === 'APPROVED' ? 'active' : to.approvalStatus === 'PENDING' ? 'warning' : 'inactive'}
        labelOverride={to.approvalStatus}
      />
    )
  },
  {
    key: 'actions',
    header: 'Acciones',
    render: (to) => to.approvalStatus === 'PENDING' ? (
      <div className="flex gap-2">
        <VortexButton variant="cryo" onClick={() => onAuthorize(to.id, true)}>
          <CheckCircle className="w-3.5 h-3.5 mr-1" /> Aprobar
        </VortexButton>
        <VortexButton variant="danger" onClick={() => onAuthorize(to.id, false)}>
          <XCircle className="w-3.5 h-3.5 mr-1" /> Rechazar
        </VortexButton>
      </div>
    ) : null
  }
];

export const punchesColumns: VortexDataTableColumn<BiometricAttendanceLogDto>[] = [
  {
    key: 'timestamp',
    header: 'Fecha / Hora',
    render: (p) => <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">{new Date(p.checkTimestampUtc).toLocaleString()}</span>
  },
  {
    key: 'device',
    header: 'Dispositivo',
    render: (p) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{p.deviceName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{p.deviceId}</div>
      </div>
    )
  },
  {
    key: 'employee',
    header: 'Colaborador',
    render: (p) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{p.employeeFullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{p.employeeNumber}</div>
      </div>
    )
  },
  {
    key: 'type',
    header: 'Tipo Checada',
    render: (p) => (
      <span className={`px-2 py-0.5 rounded text-xs font-semibold ${p.checkType === 'IN' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
        {p.checkType}
      </span>
    )
  },
  {
    key: 'method',
    header: 'Método Verificación',
    render: (p) => <span className="font-mono text-xs">{p.verificationMethod}</span>
  },
  {
    key: 'mode',
    header: 'Modo',
    render: (p) => p.isManualOverride ? (
      <span className="text-[var(--vtx-semanticWarnText)] text-xs font-semibold">Manual (Auditado)</span>
    ) : (
      <span className="text-[var(--vtx-semanticOkText)] text-xs font-semibold">Automático Biométrico</span>
    )
  }
];
