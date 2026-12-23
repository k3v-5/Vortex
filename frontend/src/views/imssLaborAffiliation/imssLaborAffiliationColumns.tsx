import { useMemo } from 'react';
import {
  ImssAffiliationMovementDto,
  EmployeeMedicalDisabilityDto,
} from '../../types/modular-engine';
import {
  VortexCheckbox,
  VortexStatusBadge,
  VortexButton,
  type VortexDataTableColumn,
} from '../../components/vortex';
import { CheckCircle2, AlertTriangle } from 'lucide-react';

export function useMovementColumns(
  selectedMovementIds: number[],
  setSelectedMovementIds: React.Dispatch<React.SetStateAction<number[]>>,
  filteredMovements: ImssAffiliationMovementDto[]
) {
  return useMemo<VortexDataTableColumn<ImssAffiliationMovementDto>[]>(() => [
    {
      key: 'select',
      header: (
        <VortexCheckbox
          checked={selectedMovementIds.length > 0 && selectedMovementIds.length === filteredMovements.length}
          onChange={(checked) => {
            if (checked) {
              setSelectedMovementIds(filteredMovements.map((x) => x.id));
            } else {
              setSelectedMovementIds([]);
            }
          }}
        />
      ),
      align: 'center',
      render: (m: ImssAffiliationMovementDto) => (
        <VortexCheckbox
          checked={selectedMovementIds.includes(m.id)}
          onChange={(checked) => {
            if (checked) {
              setSelectedMovementIds((prev) => [...prev, m.id]);
            } else {
              setSelectedMovementIds((prev) => prev.filter((id) => id !== m.id));
            }
          }}
        />
      ),
    },
    {
      key: 'employee',
      header: 'Código / Trabajador',
      render: (m: ImssAffiliationMovementDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{m.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{m.employeeCode}</div>
        </div>
      ),
    },
    {
      key: 'nssCurp',
      header: 'NSS / CURP',
      render: (m: ImssAffiliationMovementDto) => (
        <div className="font-mono text-xs text-[var(--vtx-textSecondary)]">
          <div>{m.nss}</div>
          <div className="text-[var(--vtx-textMuted)]">{m.curp}</div>
        </div>
      ),
    },
    {
      key: 'movementType',
      header: 'Tipo Movimiento',
      render: (m: ImssAffiliationMovementDto) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {m.movementType}
        </span>
      ),
    },
    {
      key: 'date',
      header: 'Fecha',
      render: (m: ImssAffiliationMovementDto) => (
        <span className="text-[var(--vtx-textSecondary)]">{new Date(m.movementDate).toLocaleDateString()}</span>
      ),
    },
    {
      key: 'sdi',
      header: 'SDI ($)',
      align: 'right',
      render: (m: ImssAffiliationMovementDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">${m.dailyIntegratedSalary.toFixed(2)}</span>
      ),
    },
    {
      key: 'batch',
      header: 'Lote IDSE',
      render: (m: ImssAffiliationMovementDto) => (
        <span className="text-xs font-mono">
          {m.idseBatchFolio ? (
            <span className="text-[var(--vtx-semanticCryoText)]">{m.idseBatchFolio}</span>
          ) : (
            <span className="text-[var(--vtx-textSecondary)]">Sin lote</span>
          )}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (m: ImssAffiliationMovementDto) => (
        <VortexStatusBadge
          status={m.status === 'APROBADO_IMSS' ? 'ok' : m.status === 'ENVIADO_IDSE' ? 'cryo' : 'warn'}
          labelOverride={m.status}
        />
      ),
    },
  ], [selectedMovementIds, setSelectedMovementIds, filteredMovements]);
}

export function useDisabilityColumns(onAudit: (d: EmployeeMedicalDisabilityDto) => void) {
  return useMemo<VortexDataTableColumn<EmployeeMedicalDisabilityDto>[]>(() => [
    {
      key: 'folio',
      header: 'Folio Certificado',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <span className="font-mono text-[var(--vtx-semanticCryoText)] font-medium">{d.certificateFolio}</span>
      ),
    },
    {
      key: 'employee',
      header: 'Trabajador',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{d.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{d.employeeCode}</div>
        </div>
      ),
    },
    {
      key: 'branch',
      header: 'Rama Incapacidad',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <span className={`px-2 py-0.5 rounded text-xs font-semibold ${
          d.disabilityBranch === 'RIESGO_TRABAJO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
        }`}>
          {d.disabilityBranch}
        </span>
      ),
    },
    {
      key: 'period',
      header: 'Período / Días',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <div className="text-[var(--vtx-textSecondary)]">
          <div>{new Date(d.startDate).toLocaleDateString()} al {new Date(d.endDate).toLocaleDateString()}</div>
          <div className="text-xs font-semibold text-[var(--vtx-semanticWarnText)]">{d.daysSubsidized} días subsidiados</div>
        </div>
      ),
    },
    {
      key: 'st7',
      header: 'Dictamen ST-7',
      render: (d: EmployeeMedicalDisabilityDto) => (
        d.isSt7Approved ? (
          <span className="flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)]">
            <CheckCircle2 className="w-3.5 h-3.5" /> ST-7 Calificado
          </span>
        ) : (
          <span className="flex items-center gap-1 text-xs text-[var(--vtx-semanticWarnText)]">
            <AlertTriangle className="w-3.5 h-3.5" /> Pendiente ST-7
          </span>
        )
      ),
    },
    {
      key: 'medicalUnit',
      header: 'Unidad Médica',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">{d.medicalUnit}</span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <VortexStatusBadge
          status={d.status === 'AUDITADA' ? 'ok' : 'warn'}
          labelOverride={d.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (d: EmployeeMedicalDisabilityDto) => (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => onAudit(d)}
        >
          Auditar
        </VortexButton>
      ),
    },
  ], [onAudit]);
}
