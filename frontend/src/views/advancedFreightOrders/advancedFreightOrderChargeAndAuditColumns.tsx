import { Check, X } from 'lucide-react';
import {
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn
} from '../../components/vortex';

export const getExtraChargeColumns = (
  onEvaluateCharge: (charge: FreightOrderAdditionalChargeRequestDto) => void
): VortexDataTableColumn<FreightOrderAdditionalChargeRequestDto>[] => [
  {
    id: 'folio',
    header: 'Folio Solicitud',
    render: (charge) => <VortexCopyChip value={charge.folio} />
  },
  {
    id: 'freightOrderFolio',
    header: 'Pedido Asociado',
    render: (charge) => <span className="font-mono text-xs">{charge.freightOrderFolio}</span>
  },
  {
    id: 'commercialAccountName',
    header: 'Cliente',
    render: (charge) => <span className="text-xs font-semibold">{charge.commercialAccountName}</span>
  },
  {
    id: 'chargeConcept',
    header: 'Concepto Accesorio',
    render: (charge) => (
      <div>
        <div className="text-xs font-medium">{charge.chargeConceptName}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)] truncate max-w-xs">{charge.justificationReason}</div>
      </div>
    )
  },
  {
    id: 'requestedAmount',
    header: 'Monto Solicitado',
    align: 'right',
    render: (charge) => (
      <span className="font-mono text-xs font-bold text-[var(--vtx-semanticWarnText)]">
        ${charge.requestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {charge.currency}
      </span>
    )
  },
  {
    id: 'requestedBy',
    header: 'Solicitante',
    render: (charge) => <span className="text-xs text-[var(--vtx-textSecondary)]">{charge.requestedBy}</span>
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (charge) => (
      <>
        {charge.status === 1 && <VortexStatusBadge status="warn" labelOverride="Solicitado" />}
        {charge.status === 2 && <VortexStatusBadge status="ok" labelOverride="Autorizado" />}
        {charge.status === 3 && <VortexStatusBadge status="crit" labelOverride="Rechazado" />}
        {charge.status === 4 && <VortexStatusBadge status="ok" labelOverride={`Facturado (${charge.generatedInvoiceFolio})`} />}
      </>
    )
  },
  {
    id: 'authorizedBy',
    header: 'Autorización',
    render: (charge) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {charge.authorizedBy ? `${charge.authorizedBy} (${new Date(charge.authorizedAtUtc!).toLocaleDateString('es-MX')})` : '—'}
      </span>
    )
  },
  {
    id: 'actions',
    header: 'Acción',
    align: 'right',
    render: (charge) => (
      charge.status === 1 ? (
        <VortexButton
          variant="primary"
          size="sm"
          onClick={() => onEvaluateCharge(charge)}
        >
          Evaluar
        </VortexButton>
      ) : null
    )
  }
];

export const getAuditItemColumns = (
  onRegularizeAudit: (item: FreightOrderDispatchAuditItemDto) => void
): VortexDataTableColumn<FreightOrderDispatchAuditItemDto>[] => [
  {
    id: 'freightOrderFolio',
    header: 'Folio Pedido',
    render: (item) => <VortexCopyChip value={item.freightOrderFolio} />
  },
  {
    id: 'auditCategory',
    header: 'Categoría Auditoría',
    render: (item) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {item.auditCategory}
      </span>
    )
  },
  {
    id: 'commercialAccountName',
    header: 'Cliente Comercial',
    render: (item) => <span className="text-xs font-semibold">{item.commercialAccountName}</span>
  },
  {
    id: 'dispatchUnitOperator',
    header: 'Unidad / Operador',
    render: (item) => (
      <div className="text-xs">
        <div className="font-mono text-[var(--vtx-semanticCryoText)]">{item.dispatchTractorUnitNumber}</div>
        <div className="text-[var(--vtx-textSecondary)]">{item.operatorFullName}</div>
      </div>
    )
  },
  {
    id: 'freightTotalAmount',
    header: 'Monto Flete',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-xs font-bold">
        ${item.freightTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {item.currency}
      </span>
    )
  },
  {
    id: 'detectionFindings',
    header: 'Hallazgos Detectados',
    render: (item) => <span className="text-xs text-[var(--vtx-semanticCritText)] max-w-xs">{item.detectionFindings}</span>
  },
  {
    id: 'riskLevel',
    header: 'Nivel Riesgo',
    align: 'center',
    render: (item) => (
      <span className={`px-2 py-0.5 rounded text-xs font-bold ${item.riskLevel === 'ALTO' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]' : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'}`}>
        {item.riskLevel}
      </span>
    )
  },
  {
    id: 'isRegularized',
    header: 'Regularizado',
    align: 'center',
    render: (item) => (
      item.isRegularized ? (
        <span className="text-[var(--vtx-semanticOkText)] text-xs flex items-center justify-center gap-1">
          <Check className="w-3 h-3" /> Sí
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticCritText)] text-xs flex items-center justify-center gap-1">
          <X className="w-3 h-3" /> No
        </span>
      )
    )
  },
  {
    id: 'actions',
    header: 'Acción',
    align: 'right',
    render: (item) => (
      !item.isRegularized ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onRegularizeAudit(item)}
        >
          Regularizar
        </VortexButton>
      ) : null
    )
  }
];
