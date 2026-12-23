import { ArrowRightLeft, RotateCcw } from 'lucide-react';
import {
  FleetAccessorySummaryDto,
  VehicleAccessoryAssignmentDto,
  AccessoryInspectionComplianceDto,
  AccessoryTransferLogDto,
} from '../../types/modular-engine';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';

export const getCategoryBadge = (cat: number) => {
  switch (cat) {
    case 1:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Tractocamión</span>;
    case 2:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Caja / Semirremolque</span>;
    case 3:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">Cómputo Móvil</span>;
    case 4:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Telefonía / Radio</span>;
    case 5:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Seguridad Físico-Mecánica</span>;
    default:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">Herramientas</span>;
  }
};

export const getConditionBadge = (cond: number) => {
  switch (cond) {
    case 1:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Óptimo / Bueno</span>;
    case 2:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Regular</span>;
    case 3:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Dañado</span>;
    default:
      return <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]">Calibración Pendiente</span>;
  }
};

export const getStatusBadge = (status: number) => {
  switch (status) {
    case 1:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">Activo</span>;
    case 2:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">En Traspaso</span>;
    case 3:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">En Almacén</span>;
    case 4:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Baja / Desincorporado</span>;
    default:
      return <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">Extraviado</span>;
  }
};

export function getCatalogColumns(): VortexDataTableColumn<FleetAccessorySummaryDto>[] {
  return [
    {
      id: 'code',
      header: 'Clave',
      render: (item) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{item.code}</span>,
    },
    {
      id: 'name',
      header: 'Descripción / Nombre',
      render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.name}</span>,
    },
    {
      id: 'category',
      header: 'Categoría',
      render: (item) => getCategoryBadge(item.category),
    },
    {
      id: 'defaultLocation',
      header: 'Ubicación Típica',
      render: (item) => item.defaultLocation || 'N/A',
    },
    {
      id: 'isMandatoryNom068',
      header: 'Físico-Mecánica',
      align: 'center',
      render: (item) =>
        item.isMandatoryNom068 ? (
          <span className="text-[var(--vtx-semanticOkText)] font-semibold">Mandatorio</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">Opcional</span>
        ),
    },
    {
      id: 'isMandatoryCtpat',
      header: 'Seguridad',
      align: 'center',
      render: (item) =>
        item.isMandatoryCtpat ? (
          <span className="text-[var(--vtx-semanticCritText)] font-semibold">Mandatorio</span>
        ) : (
          <span className="text-[var(--vtx-textMuted)]">-</span>
        ),
    },
    {
      id: 'estimatedValueMxn',
      header: 'Valor Est. MXN',
      align: 'right',
      render: (item) => `$${item.estimatedValueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (item) => getStatusBadge(item.status),
    },
  ];
}

export function getAssignmentsColumns(
  onTransfer: (item: VehicleAccessoryAssignmentDto) => void,
  onReturn: (item: VehicleAccessoryAssignmentDto) => void
): VortexDataTableColumn<VehicleAccessoryAssignmentDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Resguardo',
      render: (item) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.folio}</span>,
    },
    {
      id: 'vehicleEcoNumber',
      header: 'Unidad / Destino',
      render: (item) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          {item.vehicleEcoNumber || item.custodianEmployeeName || 'N/A'}
        </span>
      ),
    },
    {
      id: 'accessoryName',
      header: 'Accesorio',
      render: (item) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{item.accessoryName}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{item.accessoryCode}</div>
        </div>
      ),
    },
    {
      id: 'serialNumber',
      header: 'Número de Serie',
      render: (item) => <span className="font-mono text-[var(--vtx-textSecondary)]">{item.serialNumber || 'S/N'}</span>,
    },
    {
      id: 'custodian',
      header: 'Custodio',
      render: (item) => item.custodianEmployeeName || item.operatorName || 'OPERADOR',
    },
    {
      id: 'physicalCondition',
      header: 'Condición',
      render: (item) => getConditionBadge(item.physicalCondition),
    },
    {
      id: 'acquisitionCostMxn',
      header: 'Valor Asignado',
      align: 'right',
      render: (item) => `$${item.acquisitionCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (item) => getStatusBadge(item.status),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (item) => (
        <div className="flex items-center justify-center gap-1.5">
          {item.status === 1 && (
            <>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => onTransfer(item)}
                icon={ArrowRightLeft}
                title="Traspasar accesorio"
              />
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => onReturn(item)}
                icon={RotateCcw}
                title="Devolver a almacén"
              />
            </>
          )}
        </div>
      ),
    },
  ];
}

export function getInspectionsColumns(): VortexDataTableColumn<AccessoryInspectionComplianceDto>[] {
  return [
    {
      id: 'inspectionFolio',
      header: 'Folio',
      render: (item) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.inspectionFolio}</span>,
    },
    {
      id: 'vehicleEcoNumber',
      header: 'Unidad',
      render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.vehicleEcoNumber}</span>,
    },
    {
      id: 'inspectionType',
      header: 'Tipo Inspección',
      render: (item) => item.inspectionType,
    },
    {
      id: 'accessoryName',
      header: 'Accesorio Verificado',
      render: (item) => <span className="font-medium text-[var(--vtx-textPrimary)]">{item.accessoryName}</span>,
    },
    {
      id: 'isPresent',
      header: 'Presente',
      align: 'center',
      render: (item) =>
        item.isPresent ? <span className="text-[var(--vtx-semanticOkText)] font-bold">SÍ</span> : <span className="text-[var(--vtx-semanticCritText)] font-bold">NO</span>,
    },
    {
      id: 'isCalibratedOrCompliant',
      header: 'Calibrado / OK',
      align: 'center',
      render: (item) =>
        item.isCalibratedOrCompliant ? <span className="text-[var(--vtx-semanticOkText)] font-bold">OK</span> : <span className="text-[var(--vtx-semanticWarnText)] font-bold">FALLA</span>,
    },
    {
      id: 'inspectorName',
      header: 'Inspector',
      render: (item) => item.inspectorName,
    },
    {
      id: 'status',
      header: 'Dictamen',
      align: 'center',
      render: (item) =>
        item.status === 'Compliant' ? (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
            Conforme
          </span>
        ) : (
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            No Conforme
          </span>
        ),
    },
  ];
}

export function getTransfersColumns(): VortexDataTableColumn<AccessoryTransferLogDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Movimiento',
      render: (item) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.folio}</span>,
    },
    {
      id: 'transferType',
      header: 'Tipo Movimiento',
      render: (item) => {
        switch (item.transferType) {
          case 1:
            return <span className="text-[var(--vtx-semanticOkText)] font-semibold">Montaje Inicial</span>;
          case 2:
            return <span className="text-[var(--vtx-semanticCryoText)] font-semibold">Traspaso Entre Unidades</span>;
          case 3:
            return <span className="text-[var(--vtx-semanticCritText)] font-semibold">Cambio de Custodio</span>;
          case 4:
            return <span className="text-[var(--vtx-semanticWarnText)] font-semibold">Devolución a Almacén</span>;
          case 5:
            return <span className="text-[var(--vtx-semanticCritText)] font-semibold">Baja por Daño</span>;
          case 6:
            return <span className="text-[var(--vtx-semanticCritText)] font-semibold">Reporte de Robo/Extravío</span>;
          default:
            return <span>Desconocido</span>;
        }
      },
    },
    {
      id: 'accessoryCode',
      header: 'Clave Accesorio',
      render: (item) => <span className="font-mono font-medium">{item.accessoryCode}</span>,
    },
    {
      id: 'originIdentifier',
      header: 'Origen',
      render: (item) => item.originIdentifier || 'ALMACEN',
    },
    {
      id: 'destinationIdentifier',
      header: 'Destino',
      render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.destinationIdentifier}</span>,
    },
    {
      id: 'newCustodianName',
      header: 'Custodio Nuevo',
      render: (item) => item.newCustodianName,
    },
    {
      id: 'authorizedBy',
      header: 'Autorizado Por',
      render: (item) => <span className="font-medium text-[var(--vtx-textSecondary)]">{item.authorizedBy}</span>,
    },
    {
      id: 'reason',
      header: 'Motivo / Justificación',
      render: (item) => <span className="text-[var(--vtx-textMuted)]">{item.reason}</span>,
    },
    {
      id: 'transferDateUtc',
      header: 'Fecha Evento',
      render: (item) => new Date(item.transferDateUtc).toLocaleString('es-MX'),
    },
  ];
}
