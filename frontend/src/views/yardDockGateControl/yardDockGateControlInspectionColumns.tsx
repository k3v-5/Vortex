import { CheckCircle, AlertTriangle, Camera } from 'lucide-react';
import {
  SecuritySealInspectionDto,
  YardManeuverDto,
  EquipmentToolInspectionDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn
} from '../../components/vortex';
import { YardDockGateControlColumnCallbacks } from './yardDockGateControlColumns';

export function createSealColumns(callbacks: YardDockGateControlColumnCallbacks): VortexDataTableColumn<SecuritySealInspectionDto>[] {
  return [
    {
      key: 'folio',
      header: 'Folio / Fecha',
      render: (s) => (
        <div className="font-mono text-xs">
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{s.gateAccessFolio}</div>
          <div className="text-[var(--vtx-textMuted)]">{new Date(s.createdAtUtc).toLocaleDateString()}</div>
        </div>
      )
    },
    {
      key: 'trailer',
      header: 'Remolque',
      render: (s) => <span className="font-mono font-medium">{s.trailerNumber}</span>
    },
    {
      key: 'seal1',
      header: 'Sello Principal',
      render: (s) => (
        <div className="font-mono font-bold text-[var(--vtx-accentPrimary)]">
          {s.sealNumber1}
          {s.sealNumber2 && <div className="text-xs font-normal text-[var(--vtx-textMuted)]">2: {s.sealNumber2}</div>}
        </div>
      )
    },
    {
      key: 'authority',
      header: 'Origen Autoridad',
      render: (s) => <span className="text-xs font-semibold">{s.fiscalAuthorityOrigin}</span>
    },
    {
      key: 'status',
      header: 'Estado Físico',
      render: (s) => (
        <VortexStatusBadge
          status={
            s.sealStatus === 'INTACTO'
              ? 'APROBADO'
              : s.sealStatus === 'VIOLADO'
              ? 'CANCELADO'
              : 'ALERTA'
          }
        />
      )
    },
    {
      key: 'inspector',
      header: 'Inspector / Evidencia',
      render: (s) => (
        <div className="text-xs">
          <div>{s.inspectorName}</div>
          {s.photoEvidenceUrl && (
            <a
              href={s.photoEvidenceUrl}
              target="_blank"
              rel="noreferrer"
              className="text-[var(--vtx-accentPrimary)] flex items-center gap-1 hover:underline mt-0.5"
            >
              <Camera className="w-3 h-3" /> Ver Foto
            </a>
          )}
        </div>
      )
    },
    {
      key: 'audit',
      header: 'Auditoría Mesa Control',
      render: (s) => s.isAuditedByMesaControl ? (
        <div className="text-xs text-[var(--vtx-semanticOkText)] font-semibold flex items-center gap-1">
          <CheckCircle className="w-3.5 h-3.5" /> Validado: {s.auditedBy}
        </div>
      ) : (
        <div className="text-xs text-[var(--vtx-semanticWarnText)] font-semibold flex items-center gap-1">
          <AlertTriangle className="w-3.5 h-3.5" /> Pendiente Auditoría
        </div>
      )
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (s) => !s.isAuditedByMesaControl ? (
        <VortexButton
          variant="secondary"
          icon={CheckCircle}
          onClick={() => callbacks.onOpenAuditSealModal(s)}
        >
          Auditar
        </VortexButton>
      ) : null
    }
  ];
}

export const maneuverColumns: VortexDataTableColumn<YardManeuverDto>[] = [
  {
    key: 'folio',
    header: 'Folio / Tipo',
    render: (m) => (
      <div>
        <div className="font-bold">{m.folio}</div>
        <div className="text-xs text-[var(--vtx-accentPrimary)] font-semibold">{m.maneuverType}</div>
      </div>
    )
  },
  {
    key: 'unit',
    header: 'Unidad / Remolque',
    render: (m) => (
      <div className="font-mono font-medium">
        {m.unitEconomicNumber}
        {m.trailerNumber && <span className="text-xs text-[var(--vtx-textMuted)] ml-1">({m.trailerNumber})</span>}
      </div>
    )
  },
  {
    key: 'bay',
    header: 'Andén Asignado',
    render: (m) => <span className="font-medium">{m.bayNumber || 'Patio General'}</span>
  },
  {
    key: 'crew',
    header: 'Cuadrilla / Operador',
    render: (m) => (
      <div className="text-xs">
        <div className="font-semibold">{m.assignedCrewTeamName}</div>
        <div className="text-[var(--vtx-textMuted)]">{m.maneuverOperatorName}</div>
      </div>
    )
  },
  {
    key: 'schedule',
    header: 'Horarios / Duración',
    render: (m) => (
      <div className="text-xs">
        <div>Prog: {new Date(m.scheduledStartUtc).toLocaleTimeString()}</div>
        {m.durationMinutes > 0 && <div className="text-[var(--vtx-textMuted)] font-mono">{m.durationMinutes} minutos</div>}
      </div>
    )
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (m) => (
      <VortexStatusBadge
        status={
          m.status === 'COMPLETADA'
            ? 'APROBADO'
            : m.status === 'EN_CURSO'
            ? 'ALERTA'
            : 'PENDIENTE'
        }
      />
    )
  },
  {
    key: 'cost',
    header: 'Costo / Demora',
    align: 'right',
    render: (m) => (
      <div className="text-right">
        <div className="font-mono font-bold">${m.costAmount.toFixed(2)}</div>
        {m.demurrageMinutes > 0 && (
          <div className="text-xs text-[var(--vtx-semanticCritText)] font-bold">
            {m.demurrageMinutes}m demora
          </div>
        )}
      </div>
    )
  }
];

export const toolColumns: VortexDataTableColumn<EquipmentToolInspectionDto>[] = [
  {
    key: 'unit',
    header: 'Fecha / Unidad',
    render: (insp) => (
      <div>
        <div className="font-mono font-bold">{insp.unitEconomicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          {new Date(insp.inspectionDateUtc).toLocaleDateString()}
        </div>
      </div>
    )
  },
  {
    key: 'operator',
    header: 'Operador',
    render: (insp) => <span className="font-medium">{insp.operatorName}</span>
  },
  {
    key: 'tarpaulins',
    header: 'Lonas',
    render: (insp) => <span className="text-xs font-mono">{insp.hasTarpaulins ? `${insp.tarpaulinsCount} piezas` : 'NO'}</span>
  },
  {
    key: 'chains',
    header: 'Cadenas / Gatas',
    render: (insp) => (
      <div className="text-xs font-mono">
        <div>{insp.hasChains ? `${insp.chainsCount} cadenas` : '0 cadenas'}</div>
        <div>{insp.hasBinders ? `${insp.bindersCount} gatas` : '0 gatas'}</div>
      </div>
    )
  },
  {
    key: 'extinguisher',
    header: 'Extintor',
    render: (insp) => insp.hasExtinguisher ? (
      <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">VIGENTE</span>
    ) : (
      <span className="text-[var(--vtx-semanticCritText)] font-bold text-xs">FALTANTE</span>
    )
  },
  {
    key: 'triangles',
    header: 'Triángulos',
    render: (insp) => insp.hasReflectiveTriangles ? (
      <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">SI</span>
    ) : (
      <span className="text-[var(--vtx-semanticCritText)] font-bold text-xs">NO</span>
    )
  },
  {
    key: 'result',
    header: 'Resultado',
    render: (insp) => (
      <VortexStatusBadge
        status={
          insp.inspectionResult === 'APROBADO'
            ? 'APROBADO'
            : insp.inspectionResult === 'APROBADO_CON_OBSERVACIONES'
            ? 'ALERTA'
            : 'CANCELADO'
        }
      />
    )
  },
  {
    key: 'observations',
    header: 'Observaciones',
    render: (insp) => <span className="text-xs text-[var(--vtx-textSecondary)]">{insp.observations || '-'}</span>
  }
];
