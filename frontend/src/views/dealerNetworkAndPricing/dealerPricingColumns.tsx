import {
  FreightOrderPricingDto,
  CommercialAgreementPricingDto,
  DirectPaymentAgreementDto,
  LogisticsProjectDto,
  DistributionPlacementOrderDto,
  FreightOrderPricingHistoryDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { Edit3, History } from 'lucide-react';

export const getOrderPricingColumns = (
  onModifyPricing: (p: FreightOrderPricingDto) => void,
  onOpenHistories: (orderId: number) => void
): VortexDataTableColumn<FreightOrderPricingDto>[] => [
  {
    id: 'orderFolio',
    header: 'Folio Pedido',
    render: (p: FreightOrderPricingDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        <VortexCopyChip value={p.orderFolio} />
      </span>
    ),
  },
  {
    id: 'concept',
    header: 'Concepto Facturación',
    render: (p: FreightOrderPricingDto) => (
      <span>
        {p.billingConceptName} ({p.billingConceptCode})
      </span>
    ),
  },
  {
    id: 'subtotalMxn',
    header: 'Subtotal',
    align: 'right',
    render: (p: FreightOrderPricingDto) => (
      <span className="font-mono">${p.subtotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    id: 'vatAmountMxn',
    header: 'IVA (16%)',
    align: 'right',
    render: (p: FreightOrderPricingDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        +${p.vatAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'retentionVatAmountMxn',
    header: 'Ret. IVA (4%)',
    align: 'right',
    render: (p: FreightOrderPricingDto) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">
        -${p.retentionVatAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'totalAmountMxn',
    header: 'Total Facturable',
    align: 'right',
    render: (p: FreightOrderPricingDto) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        ${p.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {p.currencyCode}
      </span>
    ),
  },
  {
    id: 'pricingStatus',
    header: 'Estatus',
    render: (p: FreightOrderPricingDto) => <VortexStatusBadge status={p.pricingStatus} />,
  },
  {
    id: 'authorizedBy',
    header: 'Autorizado Por',
    render: (p: FreightOrderPricingDto) => (
      <span className="text-xs text-[var(--vtx-textMuted)]">{p.authorizedBy || 'Operaciones'}</span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    render: (p: FreightOrderPricingDto) => (
      <div className="flex items-center gap-1">
        <VortexButton
          variant="ghost"
          size="sm"
          icon={Edit3}
          onClick={() => onModifyPricing(p)}
        >
          Modificar
        </VortexButton>
        <VortexButton
          variant="ghost"
          size="sm"
          icon={History}
          onClick={() => onOpenHistories(p.orderId)}
        >
          Historial
        </VortexButton>
      </div>
    ),
  },
];

export const agreementColumns: VortexDataTableColumn<CommercialAgreementPricingDto>[] = [
  {
    id: 'agreementFolio',
    header: 'Folio Convenio',
    render: (a: CommercialAgreementPricingDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        <VortexCopyChip value={a.agreementFolio} />
      </span>
    ),
  },
  {
    id: 'clientName',
    header: 'Cliente Beneficiario',
    render: (a: CommercialAgreementPricingDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{a.clientName}</span>
    ),
  },
  {
    id: 'routeDescription',
    header: 'Ruta Pactada',
    render: (a: CommercialAgreementPricingDto) => a.routeDescription,
  },
  {
    id: 'pricingScheme',
    header: 'Esquema',
    render: (a: CommercialAgreementPricingDto) => <span className="font-mono text-xs">{a.pricingScheme}</span>,
  },
  {
    id: 'agreedBaseRateMxn',
    header: 'Tarifa Base',
    align: 'right',
    render: (a: CommercialAgreementPricingDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
        ${a.agreedBaseRateMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'b1Bonus',
    header: 'Bono B1',
    render: (a: CommercialAgreementPricingDto) =>
      a.hasB1Bonus ? (
        <span className="text-xs text-[var(--vtx-semanticWarnText)] font-semibold bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded">
          +{a.b1BonusPercentage}%
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sin bono</span>
      ),
  },
  {
    id: 'authorizedOverheadExpensesMxn',
    header: 'Gastos Variables',
    align: 'right',
    render: (a: CommercialAgreementPricingDto) => (
      <span className="font-mono">
        ${a.authorizedOverheadExpensesMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'validity',
    header: 'Vigencia',
    render: (a: CommercialAgreementPricingDto) => (
      <span className="text-xs">
        {new Date(a.validFromUtc).toLocaleDateString('es-MX')} al{' '}
        {a.validUntilUtc ? new Date(a.validUntilUtc).toLocaleDateString('es-MX') : 'Indefinida'}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (a: CommercialAgreementPricingDto) => <VortexStatusBadge status={a.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const directPaymentColumns: VortexDataTableColumn<DirectPaymentAgreementDto>[] = [
  {
    id: 'agreementFolio',
    header: 'Folio',
    render: (dp: DirectPaymentAgreementDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        <VortexCopyChip value={dp.agreementFolio} />
      </span>
    ),
  },
  {
    id: 'clientName',
    header: 'Cliente Beneficiario',
    render: (dp: DirectPaymentAgreementDto) => (
      <span className="font-medium text-[var(--vtx-textPrimary)]">{dp.clientName}</span>
    ),
  },
  {
    id: 'payorEntityName',
    header: 'Razón Social Pagadora',
    render: (dp: DirectPaymentAgreementDto) => dp.payorEntityName,
  },
  {
    id: 'payorRfc',
    header: 'RFC',
    render: (dp: DirectPaymentAgreementDto) => <span className="font-mono text-xs">{dp.payorRfc}</span>,
  },
  {
    id: 'paymentTermsDays',
    header: 'Días Crédito',
    render: (dp: DirectPaymentAgreementDto) => <span className="font-semibold">{dp.paymentTermsDays} días</span>,
  },
  {
    id: 'authorizedCreditLimitMxn',
    header: 'Límite Autorizado',
    align: 'right',
    render: (dp: DirectPaymentAgreementDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        ${dp.authorizedCreditLimitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'isDirectSettlementEnabled',
    header: 'Liquidación Directa',
    render: (dp: DirectPaymentAgreementDto) =>
      dp.isDirectSettlementEnabled ? (
        <span className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded">
          Habilitada
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Deshabilitada</span>
      ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (dp: DirectPaymentAgreementDto) => <VortexStatusBadge status={dp.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const projectColumns: VortexDataTableColumn<LogisticsProjectDto>[] = [
  {
    id: 'projectCode',
    header: 'Código Proyecto',
    render: (p: LogisticsProjectDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{p.projectCode}</span>
    ),
  },
  {
    id: 'name',
    header: 'Nombre del Proyecto',
    render: (p: LogisticsProjectDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{p.name}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{p.description}</div>
      </div>
    ),
  },
  {
    id: 'clientName',
    header: 'Cliente',
    render: (p: LogisticsProjectDto) => p.clientName,
  },
  {
    id: 'allocatedBudgetMxn',
    header: 'Presupuesto Asignado',
    align: 'right',
    render: (p: LogisticsProjectDto) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">
        ${p.allocatedBudgetMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'projectManagerName',
    header: 'Líder de Proyecto',
    render: (p: LogisticsProjectDto) => <span className="text-xs">{p.projectManagerName}</span>,
  },
  {
    id: 'startDateUtc',
    header: 'Vigencia',
    render: (p: LogisticsProjectDto) => <span className="text-xs">{new Date(p.startDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    id: 'projectStatus',
    header: 'Estatus',
    render: (p: LogisticsProjectDto) => <VortexStatusBadge status={p.projectStatus} />,
  },
];

export const placementColumns: VortexDataTableColumn<DistributionPlacementOrderDto>[] = [
  {
    id: 'placementFolio',
    header: 'Folio Colocación',
    render: (plc: DistributionPlacementOrderDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{plc.placementFolio}</span>
    ),
  },
  {
    id: 'orderFolio',
    header: 'Pedido Asociado',
    render: (plc: DistributionPlacementOrderDto) => <span className="font-mono">{plc.orderFolio}</span>,
  },
  {
    id: 'dealerId',
    header: 'ID Concesionario',
    render: (plc: DistributionPlacementOrderDto) => <span className="font-mono">DLR-{plc.dealerId}</span>,
  },
  {
    id: 'vehiclePlate',
    header: 'Placas / Unidad',
    render: (plc: DistributionPlacementOrderDto) => <span className="font-mono font-semibold">{plc.vehiclePlate}</span>,
  },
  {
    id: 'placedDateUtc',
    header: 'Fecha Colocación',
    render: (plc: DistributionPlacementOrderDto) => <span className="text-xs">{new Date(plc.placedDateUtc).toLocaleString('es-MX')}</span>,
  },
  {
    id: 'assignedDispatcher',
    header: 'Despachador',
    render: (plc: DistributionPlacementOrderDto) => plc.assignedDispatcher,
  },
  {
    id: 'placementStatus',
    header: 'Estatus',
    render: (plc: DistributionPlacementOrderDto) => <VortexStatusBadge status={plc.placementStatus} />,
  },
];

export const pricingHistoryColumns: VortexDataTableColumn<FreightOrderPricingHistoryDto>[] = [
  {
    id: 'modificationVersion',
    header: 'Ver.',
    render: (h: FreightOrderPricingHistoryDto) => <span className="font-mono">v{h.modificationVersion}</span>,
  },
  {
    id: 'changeDateUtc',
    header: 'Fecha UTC',
    render: (h: FreightOrderPricingHistoryDto) => new Date(h.changeDateUtc).toLocaleString('es-MX'),
  },
  {
    id: 'oldSubtotalMxn',
    header: 'Subtotal Ant.',
    align: 'right',
    render: (h: FreightOrderPricingHistoryDto) => (
      <span className="font-mono">${h.oldSubtotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    id: 'newSubtotalMxn',
    header: 'Subtotal Nvo.',
    align: 'right',
    render: (h: FreightOrderPricingHistoryDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">
        ${h.newSubtotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'newTotalAmountMxn',
    header: 'Total Nvo.',
    align: 'right',
    render: (h: FreightOrderPricingHistoryDto) => (
      <span className="font-mono font-bold">
        ${h.newTotalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'changedBy',
    header: 'Autorizó',
    render: (h: FreightOrderPricingHistoryDto) => h.changedBy,
  },
  {
    id: 'reasonForChange',
    header: 'Justificación',
    render: (h: FreightOrderPricingHistoryDto) => <span className="text-[var(--vtx-textMuted)] italic">{h.reasonForChange}</span>,
  },
];
