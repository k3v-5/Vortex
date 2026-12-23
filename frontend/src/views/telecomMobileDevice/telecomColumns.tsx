import { RotateCcw } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  TelecomAssignmentDto,
  TelecomSimCardDto,
  TelecomAccessoryDto,
  TelecomMobileAppAccessDto,
  TelecomBusinessLineDto,
} from './types';

export function createAssignmentColumns(
  onReturn: (asg: TelecomAssignmentDto) => void
): VortexDataTableColumn<TelecomAssignmentDto>[] {
  return [
    {
      id: 'assignmentFolio',
      header: 'Folio Asignación',
      accessor: (asg: TelecomAssignmentDto) => (
        <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">
          {asg.assignmentFolio}
        </span>
      ),
    },
    {
      id: 'workerFullName',
      header: 'Operador / Trabajador',
      accessor: (asg: TelecomAssignmentDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{asg.workerFullName}</div>
          <div className="text-xs text-[var(--vtx-textSecondary)]">{asg.workerJobTitle}</div>
        </div>
      ),
    },
    {
      id: 'unitEconomicNumber',
      header: 'Unidad Asignada',
      accessor: (asg: TelecomAssignmentDto) => (
        <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)]">
          {asg.unitEconomicNumber || 'N/A'}
        </span>
      ),
    },
    {
      id: 'device',
      header: 'Equipo (IMEI)',
      accessor: (asg: TelecomAssignmentDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{asg.deviceModel}</div>
          <div className="text-xs font-mono text-[var(--vtx-textSecondary)]">{asg.deviceImei}</div>
        </div>
      ),
    },
    {
      id: 'simPhoneNumber',
      header: 'Línea (Teléfono)',
      accessor: (asg: TelecomAssignmentDto) => (
        <span className="font-mono text-sm">{asg.simPhoneNumber}</span>
      ),
    },
    {
      id: 'assignmentDateUtc',
      header: 'Fecha Entrega',
      accessor: (asg: TelecomAssignmentDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">
          {new Date(asg.assignmentDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      id: 'accessories',
      header: 'Accesorios',
      accessor: (asg: TelecomAssignmentDto) => (
        <div className="flex gap-1 text-xs">
          {asg.includesVehicleCharger && (
            <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]" title="Cargador Vehicular">
              Cargador
            </span>
          )}
          {asg.includesHeavyDutyCase && (
            <span className="px-1.5 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]" title="Funda Uso Rudo">
              Funda Ruda
            </span>
          )}
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: (asg: TelecomAssignmentDto) => (
        <VortexStatusBadge
          status={asg.status === 'ACTIVA' ? 'ACTIVE' : 'NEUTRAL'}
        >
          {asg.status}
        </VortexStatusBadge>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      accessor: (asg: TelecomAssignmentDto) => (
        asg.status === 'ACTIVA' ? (
          <VortexButton
            variant="ghost"
            size="sm"
            icon={RotateCcw}
            onClick={() => onReturn(asg)}
          >
            Devolver
          </VortexButton>
        ) : null
      ),
    },
  ];
}

export const simColumns: VortexDataTableColumn<TelecomSimCardDto>[] = [
  {
    id: 'phoneNumber',
    header: 'Número Telefónico',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">
        {sim.phoneNumber}
      </span>
    ),
  },
  {
    id: 'iccidSimNumber',
    header: 'ICCID SIM',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">
        {sim.iccidSimNumber}
      </span>
    ),
  },
  {
    id: 'carrierProvider',
    header: 'Operador',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="font-medium">{sim.carrierProvider}</span>
    ),
  },
  {
    id: 'shortVpnExtension',
    header: 'Extensión VPN',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="font-mono text-xs">{sim.shortVpnExtension || '---'}</span>
    ),
  },
  {
    id: 'billingCutDay',
    header: 'Día de Corte',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="text-xs">Día {sim.billingCutDay} de cada mes</span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    accessor: (sim: TelecomSimCardDto) => (
      <VortexStatusBadge
        status={sim.status === 'Active' || sim.status === 'ACTIVE' ? 'ACTIVE' : 'NEUTRAL'}
      >
        {sim.status}
      </VortexStatusBadge>
    ),
  },
  {
    id: 'remarks',
    header: 'Comentarios',
    accessor: (sim: TelecomSimCardDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">{sim.remarks || '---'}</span>
    ),
  },
];

export const accessoryColumns: VortexDataTableColumn<TelecomAccessoryDto>[] = [
  {
    id: 'accessoryCode',
    header: 'Código',
    accessor: (acc: TelecomAccessoryDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">{acc.accessoryCode}</span>
    ),
  },
  {
    id: 'accessoryType',
    header: 'Tipo Accesorio',
    accessor: (acc: TelecomAccessoryDto) => (
      <span className="font-medium">{acc.accessoryType}</span>
    ),
  },
  {
    id: 'brandModel',
    header: 'Marca / Parte',
    accessor: (acc: TelecomAccessoryDto) => (
      <span className="text-xs">{acc.brand} - {acc.modelOrPartNumber}</span>
    ),
  },
  {
    id: 'commercialValue',
    header: 'Valor Comercial',
    accessor: (acc: TelecomAccessoryDto) => (
      <span className="font-mono text-xs">${acc.commercialValue.toFixed(2)} MXN</span>
    ),
  },
  {
    id: 'physicalCondition',
    header: 'Condición',
    accessor: (acc: TelecomAccessoryDto) => (
      <span className="text-xs">{acc.physicalCondition}</span>
    ),
  },
  {
    id: 'isAvailable',
    header: 'Disponibilidad',
    accessor: (acc: TelecomAccessoryDto) => (
      <VortexStatusBadge
        status={acc.isAvailable ? 'ACTIVE' : 'NEUTRAL'}
      >
        {acc.isAvailable ? 'EN STOCK' : 'ASIGNADO'}
      </VortexStatusBadge>
    ),
  },
];

export const appAccessColumns: VortexDataTableColumn<TelecomMobileAppAccessDto>[] = [
  {
    id: 'worker',
    header: 'Trabajador',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{app.workerFullName}</div>
        <div className="text-xs font-mono text-[var(--vtx-textSecondary)]">{app.workerNumber}</div>
      </div>
    ),
  },
  {
    id: 'appUsername',
    header: 'Usuario App',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">
        {app.appUsername}
      </span>
    ),
  },
  {
    id: 'registeredImei',
    header: 'IMEI Bloqueado & Autorizado',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] text-[var(--vtx-semanticWarnText)]">
        {app.registeredImei}
      </span>
    ),
  },
  {
    id: 'appVersionInstalled',
    header: 'Versión App',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <span className="text-xs font-mono text-[var(--vtx-textSecondary)]">
        {app.appVersionInstalled}
      </span>
    ),
  },
  {
    id: 'lastLoginUtc',
    header: 'Último Login',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {app.lastLoginUtc ? new Date(app.lastLoginUtc).toLocaleString() : 'Sin registros'}
      </span>
    ),
  },
  {
    id: 'isAccessGranted',
    header: 'Acceso Concedido',
    accessor: (app: TelecomMobileAppAccessDto) => (
      <VortexStatusBadge
        status={app.isAccessGranted ? 'ACTIVE' : 'WARNING'}
      >
        {app.isAccessGranted ? 'AUTORIZADO' : 'REVOCADO'}
      </VortexStatusBadge>
    ),
  },
];

export const businessLineColumns: VortexDataTableColumn<TelecomBusinessLineDto>[] = [
  {
    id: 'lineCode',
    header: 'Código Línea',
    accessor: (bl: TelecomBusinessLineDto) => (
      <span className="font-mono font-medium text-[var(--vtx-accentPrimary)]">{bl.lineCode}</span>
    ),
  },
  {
    id: 'lineName',
    header: 'Nombre Línea',
    accessor: (bl: TelecomBusinessLineDto) => (
      <span className="font-medium">{bl.lineName}</span>
    ),
  },
  {
    id: 'subLine',
    header: 'Sub-línea',
    accessor: (bl: TelecomBusinessLineDto) => (
      <span className="text-xs">{bl.subLineCode} - {bl.subLineName}</span>
    ),
  },
  {
    id: 'costCenterCode',
    header: 'Centro de Costos',
    accessor: (bl: TelecomBusinessLineDto) => (
      <span className="font-mono text-xs">{bl.costCenterCode || '---'}</span>
    ),
  },
  {
    id: 'isActive',
    header: 'Estatus',
    accessor: (bl: TelecomBusinessLineDto) => (
      <VortexStatusBadge
        status={bl.isActive ? 'ACTIVE' : 'NEUTRAL'}
      >
        {bl.isActive ? 'ACTIVO' : 'INACTIVO'}
      </VortexStatusBadge>
    ),
  },
];
