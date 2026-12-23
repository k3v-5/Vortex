import {
  VortexCheckbox,
  VortexStatusBadge,
  VortexCopyChip,
  VortexButton,
} from '../../components/vortex';
import {
  Search,
  Download,
  Key,
  UserCheck,
  UserX,
  ShieldCheck,
} from 'lucide-react';
import type {
  ImssAfiliatoryMovementDto,
  ImssIdseBatchResultDto,
  AppUserDto,
} from './imssIdseAndUserSecurityTypes';

export function getMovementColumns(
  selectedIds: number[],
  allMovements: ImssAfiliatoryMovementDto[],
  onToggleAll: (checked: boolean) => void,
  onToggleOne: (id: number, checked: boolean) => void
) {
  return [
    {
      key: 'select',
      header: (
        <VortexCheckbox
          checked={selectedIds.length > 0 && selectedIds.length === allMovements.length}
          onChange={onToggleAll}
        />
      ),
      render: (m: ImssAfiliatoryMovementDto) => (
        <VortexCheckbox
          checked={selectedIds.includes(m.id)}
          onChange={(checked) => onToggleOne(m.id, checked)}
        />
      ),
    },
    {
      key: 'worker',
      header: 'Trabajador',
      render: (m: ImssAfiliatoryMovementDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{m.workerFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">ID: #{m.workerId}</div>
        </div>
      ),
    },
    {
      key: 'nss',
      header: 'NSS / RP',
      render: (m: ImssAfiliatoryMovementDto) => (
        <div>
          <div>NSS: <span className="font-mono text-[var(--vtx-textPrimary)]">{m.socialSecurityNumber}-{m.nssCheckDigit}</span></div>
          <div className="text-xs text-[var(--vtx-textMuted)]">RP: {m.employerRegistrationNumber}{m.employerRegistrationCheckDigit}</div>
        </div>
      ),
    },
    {
      key: 'curp',
      header: 'CURP / RFC',
      render: (m: ImssAfiliatoryMovementDto) => (
        <div>
          <div className="font-mono text-xs">{m.curp}</div>
          <div className="font-mono text-xs text-[var(--vtx-textMuted)]">{m.rfc}</div>
        </div>
      ),
    },
    {
      key: 'sdi',
      header: 'SDI ($)',
      align: 'right' as const,
      render: (m: ImssAfiliatoryMovementDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${m.integratedDailySalary.toFixed(2)}
        </span>
      ),
    },
    {
      key: 'movementDate',
      header: 'Fecha Mov.',
      render: (m: ImssAfiliatoryMovementDto) => new Date(m.movementDate).toLocaleDateString(),
    },
    {
      key: 'umf',
      header: 'UMF / Guía',
      render: (m: ImssAfiliatoryMovementDto) => (
        <div className="text-xs">
          <div>UMF: {m.medicalUnitClinic}</div>
          <div className="text-[var(--vtx-textMuted)]">Guía: {m.subdelegationGuide}</div>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      render: (m: ImssAfiliatoryMovementDto) => (
        <VortexStatusBadge
          status={m.status === 'PENDIENTE' ? 'warning' : m.status === 'EN_LOTE' ? 'info' : 'success'}
          labelOverride={m.status}
        />
      ),
    },
    {
      key: 'sha256',
      header: 'Huella Control',
      render: (m: ImssAfiliatoryMovementDto) => (
        <VortexCopyChip value={m.digitalSignatureHash} label={m.digitalSignatureHash.substring(0, 8) + '...'} />
      ),
    },
  ];
}

export function getBatchColumns(
  onView: (batch: ImssIdseBatchResultDto) => void,
  onDownload: (batch: ImssIdseBatchResultDto) => void
) {
  return [
    {
      key: 'batchFolio',
      header: 'Folio de Lote',
      render: (b: ImssIdseBatchResultDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>
      ),
    },
    {
      key: 'batchMovementType',
      header: 'Tipo Movimiento',
      render: (b: ImssIdseBatchResultDto) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
          Tipo {b.batchMovementType}
        </span>
      ),
    },
    {
      key: 'totalRecords',
      header: 'Registros',
      align: 'center' as const,
      render: (b: ImssIdseBatchResultDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{b.totalRecords}</span>
      ),
    },
    {
      key: 'totalSdiSum',
      header: 'Suma SDI',
      align: 'right' as const,
      render: (b: ImssIdseBatchResultDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">${b.totalSdiSum.toFixed(2)}</span>
      ),
    },
    {
      key: 'dispmagFileName',
      header: 'Archivo DISPMAG',
      render: (b: ImssIdseBatchResultDto) => (
        <span className="font-mono text-xs">{b.dispmagFileName}</span>
      ),
    },
    {
      key: 'fileSha256Checksum',
      header: 'Huella Control',
      render: (b: ImssIdseBatchResultDto) => (
        <VortexCopyChip value={b.fileSha256Checksum} label={b.fileSha256Checksum.substring(0, 8) + '...'} />
      ),
    },
    {
      key: 'createdAtUtc',
      header: 'Fecha Generación',
      render: (b: ImssIdseBatchResultDto) => (
        <span className="text-xs">{new Date(b.createdAtUtc).toLocaleString()}</span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      render: (b: ImssIdseBatchResultDto) => (
        <VortexStatusBadge status="success" labelOverride={b.status} />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (b: ImssIdseBatchResultDto) => (
        <div className="flex items-center justify-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onView(b)}
            icon={Search}
          >
            Ver
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => onDownload(b)}
            icon={Download}
          >
            Descargar
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getUserColumns(
  onEdit: (user: AppUserDto) => void,
  onToggle: (id: number) => void
) {
  return [
    {
      key: 'username',
      header: 'Usuario',
      render: (u: AppUserDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{u.username}</span>
      ),
    },
    {
      key: 'fullName',
      header: 'Nombre Completo / Correo',
      render: (u: AppUserDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{u.fullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{u.email}</div>
        </div>
      ),
    },
    {
      key: 'profileRole',
      header: 'Rol',
      render: (u: AppUserDto) => (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {u.profileRole}
        </span>
      ),
    },
    {
      key: 'departmentName',
      header: 'Departamento',
      render: (u: AppUserDto) => <span className="text-xs">{u.departmentName}</span>,
    },
    {
      key: 'requiresTwoFactor',
      header: '2FA',
      render: (u: AppUserDto) =>
        u.requiresTwoFactor ? (
          <span className="text-xs font-semibold text-[var(--vtx-semanticOkText)] flex items-center gap-1">
            <ShieldCheck className="w-3.5 h-3.5" /> Requerido
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Opcional</span>
        ),
    },
    {
      key: 'passwordExpiresAtUtc',
      header: 'Vence Contraseña',
      render: (u: AppUserDto) => (
        <span className="text-xs">{new Date(u.passwordExpiresAtUtc).toLocaleDateString()}</span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      render: (u: AppUserDto) => (
        <VortexStatusBadge status={u.isActive ? 'success' : 'neutral'} labelOverride={u.isActive ? 'ACTIVO' : 'INACTIVO'} />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (u: AppUserDto) => (
        <div className="flex items-center justify-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => onEdit(u)}
            icon={Key}
          >
            Editar
          </VortexButton>
          <VortexButton
            variant={u.isActive ? 'danger' : 'secondary'}
            size="sm"
            onClick={() => onToggle(u.id)}
            icon={u.isActive ? UserX : UserCheck}
          >
            {u.isActive ? 'Desactivar' : 'Activar'}
          </VortexButton>
        </div>
      ),
    },
  ];
}
