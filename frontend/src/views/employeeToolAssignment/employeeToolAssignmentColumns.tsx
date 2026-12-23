import { Lock, Truck } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  ToolEquipmentAssignmentDto,
  VehicleAccessoryAuditRecordDto,
  ToolEquipmentAssignmentItemDto,
} from './employeeToolAssignmentTypes';

export function getAssignmentColumns(
  onViewDetails: (a: ToolEquipmentAssignmentDto) => void,
  onTransfer: (a: ToolEquipmentAssignmentDto) => void,
  onReturn: (a: ToolEquipmentAssignmentDto) => void
): VortexDataTableColumn<ToolEquipmentAssignmentDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio',
      render: (a) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{a.folio}</span>,
    },
    {
      id: 'custodio',
      header: 'Custodio / Responsable',
      render: (a) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{a.responsibleSignerName || a.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{a.employeePosition || 'Personal Operativo'}</div>
        </div>
      ),
    },
    {
      id: 'unit',
      header: 'Unidad',
      render: (a) =>
        a.unitPlateOrEco ? (
          <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] text-xs">
            <Truck className="w-3 h-3 text-[var(--vtx-textMuted)]" />
            {a.unitPlateOrEco}
          </span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">N/A</span>
        ),
    },
    {
      id: 'type',
      header: 'Tipo',
      align: 'center',
      render: (a) => (
        <span className="text-xs px-2 py-0.5 bg-[var(--vtx-bgElevated)] rounded-full font-medium text-[var(--vtx-textSecondary)]">
          {a.assignmentTypeName}
        </span>
      ),
    },
    {
      id: 'date',
      header: 'Fecha Asignación',
      align: 'center',
      render: (a) => <span className="text-xs text-[var(--vtx-textSecondary)]">{new Date(a.assignmentDate).toLocaleDateString()}</span>,
    },
    {
      id: 'items',
      header: 'Artículos',
      align: 'center',
      render: (a) => <span className="font-bold text-[var(--vtx-textPrimary)]">{a.itemsCount}</span>,
    },
    {
      id: 'totalCost',
      header: 'Valor Total',
      align: 'right',
      render: (a) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${a.totalAssignedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'signature',
      header: 'Firma Digital',
      align: 'center',
      render: (a) =>
        a.digitalSignatureHash ? (
          <span
            title={a.digitalSignatureHash}
            className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded font-mono"
          >
            <Lock className="w-3 h-3" />
            {a.digitalSignatureHash.substring(0, 10)}...
          </span>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Sin firma</span>
        ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (a) => (
        <VortexStatusBadge
          status={a.statusName === 'Vigente' ? 'ACTIVE' : a.statusName === 'Devuelto' ? 'COMPLETED' : 'WARNING'}
          labelOverride={a.statusName}
        />
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (a) => (
        <div className="flex items-center justify-end gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => onViewDetails(a)}
          >
            Ver Detalle
          </VortexButton>
          {a.statusName === 'Vigente' && (
            <>
              <VortexButton
                variant="secondary"
                size="xs"
                onClick={() => onTransfer(a)}
                title="Reasignar custodio o responsable del resguardo"
              >
                Traspasar
              </VortexButton>
              <VortexButton
                variant="success"
                size="xs"
                onClick={() => onReturn(a)}
              >
                Devolver
              </VortexButton>
            </>
          )}
        </div>
      ),
    },
  ];
}

export function getAuditColumns(): VortexDataTableColumn<VehicleAccessoryAuditRecordDto>[] {
  return [
    {
      id: 'date',
      header: 'Fecha',
      render: (a) => <span className="text-[var(--vtx-textSecondary)] text-xs">{new Date(a.auditDate).toLocaleDateString()}</span>,
    },
    {
      id: 'unitEco',
      header: 'Unidad',
      render: (a) => <span className="font-bold text-[var(--vtx-textPrimary)]">{a.unitEco}</span>,
    },
    {
      id: 'operator',
      header: 'Operador / Inspector',
      render: (a) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{a.operatorFullName || 'Sin operador'}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Insp: {a.inspectorFullName}</div>
        </div>
      ),
    },
    {
      id: 'extinguisher',
      header: 'Extintor',
      align: 'center',
      render: (a) =>
        a.hasExtinguisherValid ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">✓ Vigente</span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-bold text-xs">✗ Vencido/Falta</span>
        ),
    },
    {
      id: 'triangles',
      header: 'Triángulos',
      align: 'center',
      render: (a) =>
        a.hasReflectiveTriangles ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">✓ {a.reflectiveTrianglesCount} pzas</span>
        ) : (
          <span className="text-[var(--vtx-semanticCritText)] font-bold text-xs">✗ Falta</span>
        ),
    },
    {
      id: 'gps',
      header: 'Candado GPS',
      align: 'center',
      render: (a) =>
        a.hasSatellitePadlockGps ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">✓ Activo</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">N/A</span>
        ),
    },
    {
      id: 'hazmat',
      header: 'Kit Derrames',
      align: 'center',
      render: (a) =>
        a.hasHazmatSpillKit ? (
          <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">✓ Completo</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)] text-xs">N/A</span>
        ),
    },
    {
      id: 'missing',
      header: 'Faltantes',
      align: 'center',
      render: (a) => (
        <span className={`font-bold text-xs ${a.missingItemsCount > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textMuted)]'}`}>
          {a.missingItemsCount > 0 ? a.missingItemsCount : '-'}
        </span>
      ),
    },
    {
      id: 'deduction',
      header: 'Deducción Nómina',
      align: 'right',
      render: (a) => (
        <span className="font-bold text-[var(--vtx-textPrimary)] text-xs">
          ${a.calculatedPayrollDeduction.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'result',
      header: 'Dictamen',
      align: 'center',
      render: (a) => (
        <VortexStatusBadge
          status={a.resultStatusName === 'Conforme' ? 'ACTIVE' : 'CRITICAL'}
          labelOverride={a.resultStatusName}
        />
      ),
    },
  ];
}

export function getReportItemColumns(): VortexDataTableColumn<ToolEquipmentAssignmentItemDto>[] {
  return [
    {
      id: 'code',
      header: 'Código',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textSecondary)] text-xs">{d.itemCode}</span>,
    },
    {
      id: 'name',
      header: 'Descripción del Activo',
      render: (d) => <span className="text-[var(--vtx-textPrimary)] text-xs">{d.itemName}</span>,
    },
    {
      id: 'serialNumber',
      header: 'No. Serie / IMEI',
      render: (d) => <span className="font-mono text-[var(--vtx-textMuted)] text-xs">{d.serialNumber || 'N/A'}</span>,
    },
    {
      id: 'qty',
      header: 'Cant.',
      align: 'center',
      render: (d) => <span className="font-bold text-xs">{d.quantityAssigned}</span>,
    },
    {
      id: 'cost',
      header: 'Costo Reposición',
      align: 'right',
      render: (d) => (
        <span className="font-medium text-xs">
          ${(d.quantityAssigned * d.unitCost).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      align: 'center',
      render: (d) => <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-semibold text-xs">{d.status}</span>,
    },
  ];
}

export function getModalDetailColumns(): VortexDataTableColumn<ToolEquipmentAssignmentItemDto>[] {
  return [
    {
      id: 'code',
      header: 'Código',
      render: (d) => <span className="font-mono font-bold text-[var(--vtx-textSecondary)] text-xs">{d.itemCode}</span>,
    },
    {
      id: 'name',
      header: 'Artículo',
      render: (d) => <span className="text-[var(--vtx-textPrimary)] text-xs">{d.itemName}</span>,
    },
    {
      id: 'serialNumber',
      header: 'No. Serie',
      render: (d) => <span className="font-mono text-[var(--vtx-textMuted)] text-xs">{d.serialNumber || 'N/A'}</span>,
    },
    {
      id: 'qty',
      header: 'Cant.',
      align: 'center',
      render: (d) => <span className="font-bold text-xs">{d.quantityAssigned}</span>,
    },
    {
      id: 'cost',
      header: 'Costo Reposición',
      align: 'right',
      render: (d) => (
        <span className="font-medium text-xs">
          ${(d.quantityAssigned * d.unitCost).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (d) => <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-semibold text-xs">{d.status}</span>,
    },
  ];
}
