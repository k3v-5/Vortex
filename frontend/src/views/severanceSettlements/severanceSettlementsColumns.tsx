import {
  type VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  PayrollEmployeeSeveranceDto,
  EmployeeTerminationRequestDto,
  EmployeeTerminationCauseDto,
} from '../../types/modular-engine';
import { Eye, ShieldCheck, DollarSign, Send, FileCheck } from 'lucide-react';

export function getSettlementColumns(
  tokens: any,
  handleViewDetail: (s: PayrollEmployeeSeveranceDto) => void,
  openAuthModal: (s: PayrollEmployeeSeveranceDto) => void,
  openDisburseModal: (s: PayrollEmployeeSeveranceDto) => void,
  handleStampCfdi: (id: number) => void
): VortexDataTableColumn<PayrollEmployeeSeveranceDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      id: 'folio',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div>
          <div className="font-bold" style={{ color: tokens.textPrimary }}>{s.folio}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>Baja: {s.terminationDate.slice(0, 10)}</div>
        </div>
      ),
    },
    {
      header: 'Trabajador',
      id: 'employee',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>{s.employeeFullName}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{s.employeeCode} • {s.yearsOfService} años serv.</div>
        </div>
      ),
    },
    {
      header: 'Departamento / Puesto',
      id: 'dept',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div>
          <div style={{ color: tokens.textPrimary }}>{s.departmentName}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{s.positionTitle}</div>
        </div>
      ),
    },
    {
      header: 'Causa / Tipo',
      id: 'cause',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div>
          <span
            className={`inline-block px-2 py-0.5 rounded text-xs font-semibold ${
              s.isFullSeveranceIndemnity
                ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            }`}
          >
            {s.isFullSeveranceIndemnity ? 'Liquidación Indemnizatoria' : 'Finiquito Ordinario'}
          </span>
          <div className="text-xs mt-0.5" style={{ color: tokens.textSecondary }}>{s.terminationCauseName}</div>
        </div>
      ),
    },
    {
      header: 'Percepciones',
      id: 'perceptions',
      align: 'right',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          ${s.totalGrossPerceptions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Deducciones (ISR)',
      id: 'deductions',
      align: 'right',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <span className="font-medium text-[var(--vtx-semanticCritText)]">
          -${s.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Neto a Pagar',
      id: 'net',
      align: 'right',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${s.totalNetPayable.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div>
          <VortexStatusBadge
            status={
              s.settlementStatus === 'Disbursed' ? 'COMPLETADO' :
              s.settlementStatus === 'Authorized' ? 'ACTIVO' : 'PENDIENTE'
            }
          />
          {s.isStampedCfdi && (
            <div className="mt-1">
              <span className="inline-flex items-center gap-1 text-[11px] font-semibold text-[var(--vtx-semanticCryoText)]">
                <FileCheck className="w-3 h-3" /> CFDI SAT
              </span>
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Acciones',
      id: 'actions',
      align: 'center',
      render: (s: PayrollEmployeeSeveranceDto) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => handleViewDetail(s)}
            title="Ver desglose y partidas"
          >
            <Eye className="w-4 h-4" />
          </VortexButton>
          {s.settlementStatus === 'Calculated' && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => openAuthModal(s)}
              title="Autorizar conforme a directrices de gobernanza"
            >
              <ShieldCheck className="w-3.5 h-3.5 mr-1" /> Autorizar
            </VortexButton>
          )}
          {s.settlementStatus === 'Authorized' && (
            <VortexButton
              variant="primary"
              size="xs"
              onClick={() => openDisburseModal(s)}
              title="Dispersar en Tesorería SPEI"
            >
              <DollarSign className="w-3.5 h-3.5 mr-1" /> Dispersar
            </VortexButton>
          )}
          {(s.settlementStatus === 'Authorized' || s.settlementStatus === 'Disbursed') && !s.isStampedCfdi && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => handleStampCfdi(s.id)}
              title="Timbrar Recibo CFDI SAT"
            >
              <Send className="w-3.5 h-3.5 mr-1" /> Timbrar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getRequestColumns(
  tokens: any,
  handleAuthorizeRequest: (id: number) => void
): VortexDataTableColumn<EmployeeTerminationRequestDto>[] {
  return [
    {
      header: 'Folio / Fecha',
      id: 'folio',
      render: (r: EmployeeTerminationRequestDto) => (
        <div>
          <div className="font-bold" style={{ color: tokens.textPrimary }}>{r.folio}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>Baja: {r.terminationDate.slice(0, 10)}</div>
        </div>
      ),
    },
    {
      header: 'Trabajador',
      id: 'employee',
      render: (r: EmployeeTerminationRequestDto) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>{r.employeeFullName}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{r.employeeCode}</div>
        </div>
      ),
    },
    {
      header: 'Departamento / Puesto',
      id: 'dept',
      render: (r: EmployeeTerminationRequestDto) => (
        <div>
          <div style={{ color: tokens.textPrimary }}>{r.departmentName}</div>
          <div className="text-xs" style={{ color: tokens.textSecondary }}>{r.positionTitle}</div>
        </div>
      ),
    },
    {
      header: 'Causa',
      id: 'cause',
      render: (r: EmployeeTerminationRequestDto) => (
        <span style={{ color: tokens.textPrimary }}>{r.terminationCauseName}</span>
      ),
    },
    {
      header: 'Entrega de Activos',
      id: 'assets',
      render: (r: EmployeeTerminationRequestDto) => (
        <div>
          <span
            className={`inline-flex items-center gap-1 text-xs font-semibold px-2 py-0.5 rounded ${
              r.assetsReturned
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            }`}
          >
            {r.assetsReturned ? '✓ Entregados' : '⚠ Pendiente'}
          </span>
          <div className="text-xs mt-0.5 max-w-xs truncate" style={{ color: tokens.textSecondary }}>
            {r.assetsChecklistNotes}
          </div>
        </div>
      ),
    },
    {
      header: 'Aprobación RRHH',
      id: 'approval',
      render: (r: EmployeeTerminationRequestDto) => (
        <div>
          <span
            className={`px-2 py-0.5 rounded text-xs font-bold ${
              r.hrApprovalStatus === 'Approved'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            }`}
          >
            {r.hrApprovalStatus}
          </span>
          {r.hrApprovedBy && <div className="text-xs mt-0.5" style={{ color: tokens.textSecondary }}>{r.hrApprovedBy}</div>}
        </div>
      ),
    },
    {
      header: 'Acciones',
      id: 'actions',
      align: 'center',
      render: (r: EmployeeTerminationRequestDto) => (
        r.status === 'PendingSettlement' && r.hrApprovalStatus !== 'Approved' ? (
          <VortexButton
            size="xs"
            variant="primary"
            onClick={() => handleAuthorizeRequest(r.id)}
          >
            Aprobar Baja
          </VortexButton>
        ) : (
          <span className="text-xs" style={{ color: tokens.textSecondary }}>Listo para finiquito</span>
        )
      ),
    },
  ];
}

export function getCauseColumns(tokens: any): VortexDataTableColumn<EmployeeTerminationCauseDto>[] {
  return [
    {
      header: 'Código',
      id: 'code',
      render: (c: EmployeeTerminationCauseDto) => (
        <span className="font-bold" style={{ color: tokens.textPrimary }}>{c.code}</span>
      ),
    },
    {
      header: 'Descripción',
      id: 'description',
      render: (c: EmployeeTerminationCauseDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>{c.description}</span>
      ),
    },
    {
      header: 'Fundamento LFT',
      id: 'legalBasis',
      render: (c: EmployeeTerminationCauseDto) => (
        <span style={{ color: tokens.textSecondary }}>{c.legalBasisLft}</span>
      ),
    },
    {
      header: 'Renuncia Voluntaria',
      id: 'voluntary',
      align: 'center',
      render: (c: EmployeeTerminationCauseDto) => (
        <span className={`px-2 py-0.5 rounded text-xs font-semibold ${c.isVoluntaryResignation ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'}`}>
          {c.isVoluntaryResignation ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Indemnización (Art. 48/50)',
      id: 'indemnity',
      align: 'center',
      render: (c: EmployeeTerminationCauseDto) => (
        <span className={`px-2 py-0.5 rounded text-xs font-semibold ${c.requiresSeveranceIndemnity ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'}`}>
          {c.requiresSeveranceIndemnity ? '90d + 20d/año' : 'Solo proporcionales'}
        </span>
      ),
    },
    {
      header: 'Prima Antigüedad',
      id: 'seniority',
      align: 'center',
      render: (c: EmployeeTerminationCauseDto) => (
        <span className={`px-2 py-0.5 rounded text-xs font-semibold ${c.requiresSeniorityPremium ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'}`}>
          {c.requiresSeniorityPremium ? 'Mandatoria' : 'Regla 15 años'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      id: 'status',
      align: 'center',
      render: (c: EmployeeTerminationCauseDto) => (
        <VortexStatusBadge status={c.status === 'Activo' ? 'ACTIVO' : 'INACTIVO'} />
      ),
    },
  ];
}
