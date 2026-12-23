import {
  DepositReturnRecordDto,
  AdditionalViaticoDepositDto,
  PettyCashTreasuryDisbursementDto,
  DirectDepositAuditLogDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

export function getReturnColumns(): VortexDataTableColumn<DepositReturnRecordDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio / Beneficiario',
      render: (ret) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{ret.folio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {ret.beneficiaryName} ({ret.entityType})
          </div>
        </div>
      ),
    },
    {
      id: 'original',
      header: 'Original',
      align: 'right',
      render: (ret) => `$${ret.originalDepositAmount.toLocaleString()}`,
    },
    {
      id: 'returned',
      header: 'Devuelto',
      align: 'right',
      render: (ret) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${ret.returnedAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'remaining',
      header: 'Saldo',
      align: 'right',
      render: (ret) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${ret.remainingBalance.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      align: 'center',
      render: (ret) => <VortexStatusBadge status={ret.status} />,
    },
  ];
}

export function getViaticoColumns(
  handleAuthorizeViatico: (id: number, amount: number) => void
): VortexDataTableColumn<AdditionalViaticoDepositDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio / Viaje',
      render: (viat) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{viat.folio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {viat.waybillNumber} ({viat.tractorUnitCode})
          </div>
        </div>
      ),
    },
    {
      id: 'operator',
      header: 'Operador / Motivo',
      render: (viat) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{viat.operatorName}</div>
          <div className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold">{viat.contingencyReason}</div>
        </div>
      ),
    },
    {
      id: 'requested',
      header: 'Solicitado',
      align: 'right',
      render: (viat) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${viat.requestedAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (viat) => <VortexStatusBadge status={viat.status} />,
    },
    {
      id: 'action',
      header: 'Acción',
      align: 'center',
      render: (viat) =>
        viat.status === 'PENDIENTE_AUTORIZACION' ? (
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => handleAuthorizeViatico(viat.id, viat.requestedAmount)}
          >
            Autorizar
          </VortexButton>
        ) : null,
    },
  ];
}

export function getPettyCashColumns(
  handleGenerateLayout: (id: number) => void
): VortexDataTableColumn<PettyCashTreasuryDisbursementDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (pc) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{pc.folio}</span>,
    },
    {
      id: 'box',
      header: 'Caja Chica / Custodio',
      render: (pc) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{pc.pettyCashBoxName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Custodio: {pc.custodianName}</div>
        </div>
      ),
    },
    {
      id: 'bank',
      header: 'Banco / Formato Layout',
      render: (pc) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)]">{pc.bankName}</div>
          <span className="text-xs font-mono px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
            {pc.bankLayoutFormat}
          </span>
        </div>
      ),
    },
    {
      id: 'amount',
      header: 'Importe',
      align: 'right',
      render: (pc) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${pc.disbursementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'token',
      header: 'Token / Referencia',
      align: 'center',
      render: (pc) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
          {pc.bankLayoutToken ? pc.bankLayoutToken.slice(0, 16) : 'Pendiente Token'}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (pc) => <VortexStatusBadge status={pc.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (pc) =>
        pc.status === 'SOLICITADO' ? (
          <VortexButton
            variant="success"
            size="xs"
            onClick={() => handleGenerateLayout(pc.id)}
          >
            Generar Layout
          </VortexButton>
        ) : null,
    },
  ];
}

export function getAuditColumns(): VortexDataTableColumn<DirectDepositAuditLogDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio / Tipo',
      render: (log) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{log.folio}</span>
          <span className="ml-2 text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
            {log.entityType}
          </span>
        </div>
      ),
    },
    {
      id: 'action',
      header: 'Acción',
      render: (log) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{log.actionType}</span>,
    },
    {
      id: 'user',
      header: 'Usuario',
      render: (log) => <span className="font-medium text-[var(--vtx-textPrimary)]">{log.performedByUser}</span>,
    },
    {
      id: 'date',
      header: 'Fecha / Hora',
      render: (log) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">
          {new Date(log.eventTimestampUtc).toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      id: 'seal',
      header: 'Sello Digital Criptográfico',
      render: (log) => (
        <span
          className="font-mono text-[11px] text-[var(--vtx-textMuted)] truncate max-w-xs block"
          title={log.securityVerificationDigest}
        >
          {log.securityVerificationDigest}
        </span>
      ),
    },
  ];
}
