import { Play, Check, Clock } from 'lucide-react';
import {
  EdiTransactionBatchDto,
  EdiTransactionErrorDto,
  FreightOrderPlanHeaderDto,
  FreightOrderPlanItemDto,
  CustomerFreightOrderDto
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn
} from '../../components/vortex';

export const getPendingDispatchColumns = (): VortexDataTableColumn<CustomerFreightOrderDto>[] => [
  {
    id: 'folio',
    header: 'Folio Pedido',
    render: (row) => <VortexCopyChip value={row.folio} />
  },
  {
    id: 'client',
    header: 'Cliente',
    render: (row) => <span className="font-semibold text-xs">{row.customerName}</span>
  },
  {
    id: 'route',
    header: 'Origen → Destino',
    render: (row) => <span className="text-xs">{row.originLocationName} → {row.destinationLocationName}</span>
  },
  {
    id: 'weight',
    header: 'Peso (Kg)',
    align: 'right',
    render: (row) => <span className="font-mono text-xs">{row.totalWeightKg.toLocaleString('es-MX')} Kg</span>
  },
  {
    id: 'appt',
    header: 'Cita Programada',
    render: (row) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(row.scheduledLoadingDateUtc).toLocaleString('es-MX')}</span>
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (row) => <VortexStatusBadge status="neutral" labelOverride={String(row.status)} />
  }
];

export const getBatchColumns = (
  onSelectBatch: (batchId: number) => void
): VortexDataTableColumn<EdiTransactionBatchDto>[] => [
  {
    id: 'batchFolio',
    header: 'Folio Lote',
    render: (batch) => <VortexCopyChip value={batch.batchFolio} />
  },
  {
    id: 'tradingPartner',
    header: 'Socio Comercial EDI',
    render: (batch) => (
      <div>
        <div className="font-semibold text-xs">{batch.tradingPartnerCode}</div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">{batch.tradingPartnerName}</div>
      </div>
    )
  },
  {
    id: 'transactionType',
    header: 'Tipo Transacción',
    render: (batch) => (
      <span className="px-2 py-0.5 rounded text-xs font-mono bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
        {batch.transactionType === 204 && 'EDI 204 Tender'}
        {batch.transactionType === 214 && 'EDI 214 Status'}
        {batch.transactionType === 210 && 'EDI 210 Invoice'}
        {batch.transactionType === 900 && 'SOIS Intercambio'}
        {batch.transactionType !== 204 && batch.transactionType !== 214 && batch.transactionType !== 210 && batch.transactionType !== 900 && `EDI ${batch.transactionType}`}
      </span>
    )
  },
  {
    id: 'originalFileName',
    header: 'Archivo Original',
    render: (batch) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
        {batch.originalFileName}
      </span>
    )
  },
  {
    id: 'totalRecordsCount',
    header: 'Registros',
    align: 'center',
    render: (batch) => <span className="font-semibold">{batch.totalRecordsCount}</span>
  },
  {
    id: 'successfulOrdersGeneratedCount',
    header: 'Exitosos',
    align: 'center',
    render: (batch) => <span className="text-[var(--vtx-semanticOkText)] font-semibold">{batch.successfulOrdersGeneratedCount}</span>
  },
  {
    id: 'errorRecordsCount',
    header: 'Errores',
    align: 'center',
    render: (batch) => <span className="text-[var(--vtx-semanticCritText)] font-semibold">{batch.errorRecordsCount}</span>
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (batch) => (
      <>
        {batch.status === 2 && <VortexStatusBadge status="ok" labelOverride="Procesado OK" />}
        {batch.status === 3 && <VortexStatusBadge status="warn" labelOverride="Con Observaciones" />}
        {batch.status === 4 && <VortexStatusBadge status="crit" labelOverride="Rechazado" />}
        {batch.status === 1 && <VortexStatusBadge status="neutral" labelOverride="Recibido" />}
      </>
    )
  },
  {
    id: 'ingestionTimestampUtc',
    header: 'Fecha Ingestión',
    render: (batch) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(batch.ingestionTimestampUtc).toLocaleString('es-MX')}
      </span>
    )
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (batch) => (
      <VortexButton
        variant="secondary"
        size="sm"
        onClick={() => onSelectBatch(batch.id)}
      >
        Ver Errores ({batch.errorRecordsCount})
      </VortexButton>
    )
  }
];

export const getErrorColumns = (
  onResolveError: (error: EdiTransactionErrorDto) => void
): VortexDataTableColumn<EdiTransactionErrorDto>[] => [
  {
    id: 'recordLineNumber',
    header: 'Línea',
    render: (err) => <span className="font-mono text-xs">{err.recordLineNumber}</span>
  },
  {
    id: 'segmentIdentifier',
    header: 'Segmento',
    render: (err) => <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticWarnText)]">{err.segmentIdentifier}</span>
  },
  {
    id: 'errorCode',
    header: 'Código Error',
    render: (err) => <span className="font-mono text-xs text-[var(--vtx-semanticCritText)]">{err.errorCode}</span>
  },
  {
    id: 'errorDescription',
    header: 'Descripción de la Inconsistencia',
    render: (err) => <span className="text-xs">{err.errorDescription}</span>
  },
  {
    id: 'rawSegmentContent',
    header: 'Contenido Raw',
    render: (err) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)] truncate max-w-xs">{err.rawSegmentContent}</span>
  },
  {
    id: 'isResolved',
    header: 'Estatus',
    align: 'center',
    render: (err) => (
      err.isResolved ? (
        <span className="text-[var(--vtx-semanticOkText)] text-xs flex items-center justify-center gap-1">
          <Check className="w-3 h-3" /> Solventado
        </span>
      ) : (
        <span className="text-[var(--vtx-semanticCritText)] text-xs flex items-center justify-center gap-1">
          <Clock className="w-3 h-3" /> Pendiente
        </span>
      )
    )
  },
  {
    id: 'actions',
    header: 'Acción',
    align: 'right',
    render: (err) => (
      !err.isResolved ? (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onResolveError(err)}
        >
          Solventar
        </VortexButton>
      ) : null
    )
  }
];

export const getLoadPlanColumns = (
  onShowDetails: (plan: FreightOrderPlanHeaderDto) => void,
  onExecutePlan: (planId: number) => void
): VortexDataTableColumn<FreightOrderPlanHeaderDto>[] => [
  {
    id: 'planFolio',
    header: 'Folio Plan',
    render: (plan) => <VortexCopyChip value={plan.planFolio} />
  },
  {
    id: 'planName',
    header: 'Nombre del Plan',
    render: (plan) => (
      <div>
        <div className="font-semibold text-xs">{plan.planName}</div>
        {plan.specialOperatingInstructions && (
          <div className="text-xs text-[var(--vtx-textSecondary)] truncate max-w-xs">{plan.specialOperatingInstructions}</div>
        )}
      </div>
    )
  },
  {
    id: 'commercialAccountName',
    header: 'Cliente Comercial',
    render: (plan) => <span className="font-medium text-xs">{plan.commercialAccountName}</span>
  },
  {
    id: 'originDestination',
    header: 'Hub Origen → Hub Destino',
    render: (plan) => <span className="text-xs">{plan.originHubName} → {plan.destinationHubName}</span>
  },
  {
    id: 'validity',
    header: 'Vigencia Programada',
    render: (plan) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(plan.programmedStartDateUtc).toLocaleDateString('es-MX')} - {new Date(plan.programmedEndDateUtc).toLocaleDateString('es-MX')}
      </span>
    )
  },
  {
    id: 'shipments',
    header: 'Embarques',
    align: 'center',
    render: (plan) => <span className="font-semibold">{plan.generatedOrdersCount} / {plan.totalTargetShipments}</span>
  },
  {
    id: 'weight',
    header: 'Peso Estimado',
    align: 'right',
    render: (plan) => <span className="font-mono text-xs">{plan.estimatedTotalWeightTons.toFixed(2)} Ton</span>
  },
  {
    id: 'revenue',
    header: 'Ingreso Flete ($)',
    align: 'right',
    render: (plan) => (
      <span className="font-mono text-xs font-semibold">
        ${plan.estimatedTotalFreightRevenue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    )
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (plan) => (
      <>
        {plan.status === 1 && <VortexStatusBadge status="neutral" labelOverride="Borrador" />}
        {plan.status === 2 && <VortexStatusBadge status="warn" labelOverride="En Ejecución" />}
        {plan.status === 3 && <VortexStatusBadge status="ok" labelOverride="Completado" />}
        {plan.status === 4 && <VortexStatusBadge status="crit" labelOverride="Cancelado" />}
      </>
    )
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (plan) => (
      <div className="flex items-center justify-end gap-2">
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onShowDetails(plan)}
        >
          Partidas ({plan.items.length})
        </VortexButton>
        {plan.status !== 3 && plan.status !== 4 && (
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => onExecutePlan(plan.id)}
          >
            <Play className="w-3 h-3 mr-1" />
            Ejecutar
          </VortexButton>
        )}
      </div>
    )
  }
];

export const planItemColumns: VortexDataTableColumn<FreightOrderPlanItemDto>[] = [
  {
    id: 'sequenceOrder',
    header: 'Sec.',
    render: (item) => <span className="font-mono">{item.sequenceOrder}</span>
  },
  {
    id: 'product',
    header: 'Producto / SKU',
    render: (item) => (
      <div>
        <div className="font-semibold">{item.productDescription}</div>
        <div className="font-mono text-[var(--vtx-textSecondary)]">{item.productSkuCode}</div>
      </div>
    )
  },
  {
    id: 'cargoWeightKg',
    header: 'Peso (Kg)',
    align: 'right',
    render: (item) => <span className="font-mono">{item.cargoWeightKg.toLocaleString()}</span>
  },
  {
    id: 'packaging',
    header: 'Embalaje',
    render: (item) => <span>{item.packageCount} {item.packagingType}</span>
  },
  {
    id: 'customerPurchaseOrderNumber',
    header: 'Orden Compra',
    render: (item) => <span className="font-mono">{item.customerPurchaseOrderNumber || '—'}</span>
  },
  {
    id: 'generatedFreightOrderFolio',
    header: 'Pedido Generado',
    render: (item) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{item.generatedFreightOrderFolio || 'Pendiente'}</span>
  },
  {
    id: 'isOrderGenerated',
    header: 'Estatus',
    align: 'center',
    render: (item) => (
      item.isOrderGenerated ? (
        <span className="text-[var(--vtx-semanticOkText)] font-semibold">Generado</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">En Plan</span>
      )
    )
  }
];
