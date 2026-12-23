import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  ExpenseVoucherAuditDetailDto,
  ExpenseConsolidatedBatchDto,
  ExtraordinaryExpenseAuthorizationDto,
} from '../../types/modular-engine';

export function getHeaderDetailsColumns(
  onAuditDetail: (d: ExpenseVoucherAuditDetailDto) => void
): VortexDataTableColumn<ExpenseVoucherAuditDetailDto>[] {
  return [
    {
      header: '#',
      render: (_d, idx) => <span className="font-medium text-[var(--vtx-textPrimary)]">{(idx || 0) + 1}</span>,
    },
    {
      header: 'Tipo Docto',
      render: (d) => <span className="font-mono text-xs">{d.documentType}</span>,
    },
    {
      header: 'Folio / UUID',
      render: (d) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{d.documentFolio}</div>
          {d.fiscalUuid && (
            <div className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[140px]" title={d.fiscalUuid}>
              {d.fiscalUuid}
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Proveedor / RFC',
      render: (d) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)]">{d.supplierName || 'Varios'}</div>
          <div className="text-[10px] font-mono text-[var(--vtx-textMuted)]">{d.supplierRfc || 'N/A'}</div>
        </div>
      ),
    },
    {
      header: 'Categoría',
      render: (d) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)] text-xs">
          {d.expenseCategory}
        </span>
      ),
    },
    {
      header: 'Monto Neto',
      align: 'right',
      render: (d) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${d.netTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Dictamen Fiscal',
      render: (d) => (
        <VortexStatusBadge
          status={
            d.status === 'AUDITADO_CONTABILIDAD'
              ? 'OK'
              : d.status === 'RECHAZADO'
              ? 'CRIT'
              : 'WARN'
          }
          labelOverride={d.status ? d.status.replace(/_/g, ' ') : 'PENDIENTE'}
        />
      ),
    },
    {
      header: 'Acción',
      align: 'center',
      render: (d) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onAuditDetail(d)}
        >
          Dictaminar
        </VortexButton>
      ),
    },
  ];
}

export function getAuditQueueColumns(
  onAuditDetail: (d: ExpenseVoucherAuditDetailDto) => void
): VortexDataTableColumn<ExpenseVoucherAuditDetailDto>[] {
  return [
    {
      header: 'ID Cabecera',
      render: (d) => <span className="font-bold text-[var(--vtx-textPrimary)]">VIAT-ID #{d.expenseHeaderId}</span>,
    },
    {
      header: 'Comprobante',
      render: (d) => <span className="font-semibold">{d.documentFolio} ({d.documentType})</span>,
    },
    {
      header: 'Proveedor / RFC',
      render: (d) => (
        <div>
          <div>{d.supplierName || 'Varios'}</div>
          <div className="font-mono text-[10px] text-[var(--vtx-textMuted)]">{d.supplierRfc}</div>
        </div>
      ),
    },
    {
      header: 'UUID Fiscal',
      render: (d) => (
        <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)]">
          {d.fiscalUuid || <span className="text-[var(--vtx-semanticWarnText)] italic">Sin CFDI</span>}
        </span>
      ),
    },
    {
      header: 'Importe',
      align: 'right',
      render: (d) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${d.netTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Deducible',
      render: (d) => (
        <VortexStatusBadge
          status={d.isTaxDeductible ? 'OK' : 'DEFAULT'}
          labelOverride={d.isTaxDeductible ? 'Deducible' : 'No Deducible'}
        />
      ),
    },
    {
      header: 'Estado Auditoría',
      render: (d) => (
        <VortexStatusBadge
          status={
            d.status === 'AUDITADO_CONTABILIDAD'
              ? 'OK'
              : d.status === 'RECHAZADO'
              ? 'CRIT'
              : 'WARN'
          }
          labelOverride={d.status ? d.status.replace(/_/g, ' ') : 'EN REVISIÓN'}
        />
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (d) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onAuditDetail(d)}
        >
          Auditar
        </VortexButton>
      ),
    },
  ];
}

export const batchesColumns: VortexDataTableColumn<ExpenseConsolidatedBatchDto>[] = [
  {
    header: 'Folio Lote',
    render: (b) => <span className="font-bold text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>,
  },
  {
    header: 'Operador',
    render: (b) => <span className="text-[var(--vtx-textPrimary)]">{b.employeeFullName}</span>,
  },
  {
    header: 'Folios Fusionados',
    align: 'center',
    render: (b) => <span className="font-semibold">{b.consolidatedRequestsCount}</span>,
  },
  {
    header: 'Total Anticipado',
    align: 'right',
    render: (b) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">
        ${b.totalRequestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Total Comprobado',
    align: 'right',
    render: (b) => (
      <span className="font-medium text-[var(--vtx-accentPrimary)]">
        ${b.totalVerifiedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Saldo Neto Lote',
    align: 'right',
    render: (b) => (
      <span
        className={`font-bold ${
          b.consolidatedNetBalance < 0
            ? 'text-[var(--vtx-semanticWarnText)]'
            : b.consolidatedNetBalance > 0
            ? 'text-[var(--vtx-semanticCritText)]'
            : 'text-[var(--vtx-textPrimary)]'
        }`}
      >
        ${Math.abs(b.consolidatedNetBalance).toLocaleString('es-MX', { minimumFractionDigits: 2 })}{' '}
        {b.consolidatedNetBalance < 0 ? '(Descuento)' : b.consolidatedNetBalance > 0 ? '(Reembolso)' : '(Neto $0)'}
      </span>
    ),
  },
  {
    header: 'Estado',
    render: (b) => (
      <VortexStatusBadge
        status={b.status === 'CONSOLIDADO' ? 'OK' : 'WARN'}
        labelOverride={b.status.replace(/_/g, ' ')}
      />
    ),
  },
  {
    header: 'Procesado Por',
    render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.processedBy}</span>,
  },
];

export function getExtraordinaryColumns(
  onAuthorize: (ex: ExtraordinaryExpenseAuthorizationDto) => void
): VortexDataTableColumn<ExtraordinaryExpenseAuthorizationDto>[] {
  return [
    {
      header: 'Folio Incidencia',
      render: (ex) => <span className="font-bold text-[var(--vtx-textPrimary)]">{ex.incidentFolio}</span>,
    },
    {
      header: 'Viaje',
      render: (ex) => <span className="font-mono">{ex.tripFolio}</span>,
    },
    {
      header: 'Operador',
      render: (ex) => <span className="text-[var(--vtx-textPrimary)]">{ex.employeeFullName}</span>,
    },
    {
      header: 'Concepto',
      render: (ex) => <span className="font-semibold">{ex.expenseConcept.replace(/_/g, ' ')}</span>,
    },
    {
      header: 'Ubicación / Tramo',
      render: (ex) => <span className="text-[var(--vtx-textSecondary)]">{ex.locationHighway || 'En Ruta'}</span>,
    },
    {
      header: 'Solicitado',
      align: 'right',
      render: (ex) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${ex.amountRequested.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Aprobado',
      align: 'right',
      render: (ex) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${ex.amountApproved.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estado',
      render: (ex) => (
        <VortexStatusBadge
          status={
            ex.approvalStatus === 'APROBADO_GERENCIA'
              ? 'OK'
              : ex.approvalStatus === 'RECHAZADO'
              ? 'CRIT'
              : 'WARN'
          }
          labelOverride={ex.approvalStatus.replace(/_/g, ' ')}
        />
      ),
    },
    {
      header: 'Acción',
      align: 'center',
      render: (ex) =>
        ex.approvalStatus === 'PENDIENTE' ? (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onAuthorize(ex)}
          >
            Autorizar
          </VortexButton>
        ) : (
          <span className="text-[10px] text-[var(--vtx-textMuted)]">Dictaminado</span>
        ),
    },
  ];
}
