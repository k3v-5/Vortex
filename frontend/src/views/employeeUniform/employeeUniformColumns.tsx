import { Check, Eye } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  UniformIssuanceOrderDto,
  UniformPpeItemDto,
  EmployeeUniformProfileDto,
  UniformInventoryItemDto,
  UniformReturnRecordDto,
  UniformPayrollChargeReportDto,
} from './employeeUniformTypes';

export function getOrderColumns(
  onViewDetails: (order: UniformIssuanceOrderDto) => void
): VortexDataTableColumn<UniformIssuanceOrderDto>[] {
  return [
    {
      header: 'Folio',
      key: 'folio',
      render: (order) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{order.folio}</span>,
    },
    {
      header: 'Colaborador',
      render: (order) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{order.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{order.employeeNumber}</div>
        </div>
      ),
    },
    {
      header: 'Fecha',
      render: (order) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(order.issuanceDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      header: 'Tipo Dotación',
      render: (order) => <VortexStatusBadge status={order.issuanceType} labelOverride={order.issuanceType} />,
    },
    {
      header: 'Patio Entrega',
      key: 'deliveryYard',
    },
    {
      header: 'Prendas',
      align: 'center',
      render: (order) => <span className="font-bold text-[var(--vtx-textPrimary)]">{order.totalPieces}</span>,
    },
    {
      header: 'Valor Total',
      align: 'right',
      render: (order) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">
          ${order.totalValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Acuse de Firma',
      align: 'center',
      render: (order) => (
        <span className="inline-flex items-center gap-1 font-mono text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] px-2 py-0.5 rounded border border-[var(--vtx-borderDefault)]">
          <Check className="h-3 w-3 text-[var(--vtx-semanticOkText)]" />
          {order.employeeSignatureAcuse.substring(0, 12)}...
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (order) => (
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onViewDetails(order)}
          title="Ver Detalle de Prendas"
          icon={Eye}
        />
      ),
    },
  ];
}

export function getCatalogColumns(
  onEdit: (item: UniformPpeItemDto) => void
): VortexDataTableColumn<UniformPpeItemDto>[] {
  return [
    {
      header: 'Código',
      render: (item) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{item.itemCode}</span>,
    },
    {
      header: 'Descripción / Prenda',
      key: 'name',
    },
    {
      header: 'Categoría',
      key: 'category',
    },
    {
      header: 'Norma STPS / Seguridad',
      render: (item) => <VortexStatusBadge status="info" labelOverride={item.standardNorm} />,
    },
    {
      header: 'Costo Unit.',
      align: 'right',
      render: (item) => `$${item.unitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      header: 'Ciclo Renovación',
      align: 'center',
      render: (item) => `${item.replacementCycleMonths} meses`,
    },
    {
      header: 'Devolución Baja',
      align: 'center',
      render: (item) =>
        item.isMandatoryReturnOnSeparation ? (
          <VortexStatusBadge status="danger" labelOverride="Obligatoria" />
        ) : (
          <VortexStatusBadge status="neutral" labelOverride="Opcional" />
        ),
    },
    {
      header: 'Stock Patio',
      align: 'center',
      render: (item) => (
        <span className={item.stockQuantity <= item.reorderPoint ? 'text-[var(--vtx-semanticWarnText)] font-bold' : 'text-[var(--vtx-semanticOkText)] font-bold'}>
          {item.stockQuantity} pzas
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (item) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onEdit(item)}
        >
          Editar
        </VortexButton>
      ),
    },
  ];
}

export function getProfileColumns(): VortexDataTableColumn<EmployeeUniformProfileDto>[] {
  return [
    {
      header: 'Nómina',
      render: (p) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{p.employeeNumber}</span>,
    },
    {
      header: 'Colaborador',
      key: 'employeeName',
    },
    {
      header: 'Departamento',
      key: 'department',
    },
    {
      header: 'Camisa',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.shirtSize}</span>,
    },
    {
      header: 'Pantalón',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.pantsSize}</span>,
    },
    {
      header: 'Calzado',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.shoeSize}</span>,
    },
    {
      header: 'Chaleco',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.reflectiveVestSize}</span>,
    },
    {
      header: 'Chamarra',
      align: 'center',
      render: (p) => <span className="font-bold text-[var(--vtx-textPrimary)]">{p.jacketSize}</span>,
    },
    {
      header: 'Última Dotación',
      render: (p) => (p.lastIssuanceDate ? new Date(p.lastIssuanceDate).toLocaleDateString('es-MX') : 'Sin historial'),
    },
    {
      header: 'Próxima Renovación',
      render: (p) =>
        p.nextScheduledIssuanceDate ? (
          <VortexStatusBadge status="success" labelOverride={new Date(p.nextScheduledIssuanceDate).toLocaleDateString('es-MX')} />
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Por programar</span>
        ),
    },
  ];
}

export function getInventoryColumns(): VortexDataTableColumn<UniformInventoryItemDto>[] {
  return [
    {
      header: 'Código',
      render: (inv) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{inv.itemCode}</span>,
    },
    {
      header: 'Artículo / Prenda',
      key: 'name',
    },
    {
      header: 'Categoría',
      key: 'category',
    },
    {
      header: 'Ubicación Patio',
      key: 'yardLocation',
    },
    {
      header: 'Stock Actual',
      align: 'center',
      render: (inv) => <span className="font-bold text-[var(--vtx-textPrimary)]">{inv.stockQuantity} pzas</span>,
    },
    {
      header: 'Punto Reorden',
      align: 'center',
      render: (inv) => <span className="text-[var(--vtx-textSecondary)]">{inv.reorderPoint} pzas</span>,
    },
    {
      header: 'Estatus Stock',
      align: 'center',
      render: (inv) =>
        inv.needsReorder ? (
          <VortexStatusBadge status="warning" labelOverride="Bajo Reorden" />
        ) : (
          <VortexStatusBadge status="success" labelOverride="Óptimo" />
        ),
    },
    {
      header: 'Costo Unit.',
      align: 'right',
      render: (inv) => `$${inv.unitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      header: 'Valuación Almacén',
      align: 'right',
      render: (inv) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${inv.totalValuation.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
  ];
}

export function getReturnColumns(): VortexDataTableColumn<UniformReturnRecordDto>[] {
  return [
    {
      header: 'Folio Acta',
      render: (ret) => <span className="font-semibold text-[var(--vtx-semanticCritText)]">{ret.folio}</span>,
    },
    {
      header: 'Colaborador',
      render: (ret) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ret.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{ret.employeeNumber}</div>
        </div>
      ),
    },
    {
      header: 'Fecha',
      render: (ret) => <span className="text-[var(--vtx-textSecondary)]">{new Date(ret.returnDate).toLocaleDateString('es-MX')}</span>,
    },
    {
      header: 'Motivo Devolución',
      key: 'reason',
    },
    {
      header: 'Esperadas',
      align: 'center',
      key: 'totalItemsExpected',
    },
    {
      header: 'Devueltas',
      align: 'center',
      render: (ret) => <span className="font-bold text-[var(--vtx-semanticOkText)]">{ret.totalItemsReturned}</span>,
    },
    {
      header: 'Faltantes / Daño',
      align: 'center',
      render: (ret) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{ret.totalItemsMissingOrDamaged}</span>,
    },
    {
      header: 'Descuento Finiquito',
      align: 'right',
      render: (ret) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${ret.penaltyDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Disposición Seguridad',
      render: (ret) => <VortexStatusBadge status="neutral" labelOverride={ret.securityDisposition} />,
    },
  ];
}

export function getPayrollChargeColumns(): VortexDataTableColumn<UniformPayrollChargeReportDto>[] {
  return [
    {
      header: 'Acta',
      render: (ch) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{ch.folio}</span>,
    },
    {
      header: 'Colaborador',
      render: (ch) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ch.employeeName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{ch.employeeNumber}</div>
        </div>
      ),
    },
    {
      header: 'Prendas Faltantes',
      align: 'center',
      render: (ch) => <span className="font-bold text-[var(--vtx-semanticCritText)]">{ch.missingItemsCount}</span>,
    },
    {
      header: 'Monto a Descontar',
      align: 'right',
      render: (ch) => (
        <span className="font-bold text-[var(--vtx-semanticCritText)]">
          ${ch.penaltyDeductionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Autorizado Nómina',
      align: 'center',
      render: (ch) =>
        ch.isPayrollDeductionAuthorized ? (
          <VortexStatusBadge status="success" labelOverride="Sí, Aplicar" />
        ) : (
          <VortexStatusBadge status="warning" labelOverride="Pendiente" />
        ),
    },
    {
      header: 'Inspector',
      key: 'inspectorUserId',
    },
    {
      header: 'Observaciones',
      key: 'remarks',
    },
  ];
}

export function getModalDetailColumns(): VortexDataTableColumn<UniformIssuanceOrderDto['items'][0]>[] {
  return [
    {
      header: 'Prenda',
      render: (it) => `${it.itemName} (${it.standardNorm})`,
    },
    {
      header: 'Talla',
      align: 'center',
      key: 'size',
    },
    {
      header: 'Cant.',
      align: 'center',
      key: 'quantity',
    },
    {
      header: 'Costo',
      align: 'right',
      render: (it) => `$${it.totalCost.toFixed(2)}`,
    },
    {
      header: 'Vigencia Ciclo',
      render: (it) => new Date(it.lifecycleExpiryDate).toLocaleDateString('es-MX'),
    },
  ];
}
