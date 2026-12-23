import { useMemo } from 'react';
import {
  BatteryCharging,
  Globe,
  RotateCcw,
  ShieldAlert,
} from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTableColumn,
} from '../../components/vortex';
import type {
  MobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  MobileTelephonyAssignmentDto,
  MobileTelephonyAccessoryDto,
} from '../../types/modular-engine';

interface MobileTelephonyColumnsProps {
  setSelectedAssignment: (assignment: MobileTelephonyAssignmentDto) => void;
  setShowReturnModal: (show: boolean) => void;
  setShowLossDamageModal: (show: boolean) => void;
}

export function useMobileTelephonyColumns({
  setSelectedAssignment,
  setShowReturnModal,
  setShowLossDamageModal,
}: MobileTelephonyColumnsProps) {
  const deviceColumns = useMemo<VortexDataTableColumn<MobileTelephonyDeviceDto>[]>(() => [
    {
      id: 'device',
      header: 'Dispositivo / Modelo',
      render: (dev) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{dev.brand} {dev.model}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Proveedor: {dev.supplier || 'N/A'}</div>
        </div>
      ),
    },
    {
      id: 'imei',
      header: 'IMEI / Serie',
      render: (dev) => (
        <div className="font-mono text-xs">
          <div className="text-[var(--vtx-textPrimary)] font-semibold">IMEI: {dev.imei}</div>
          <div className="text-[var(--vtx-textMuted)]">S/N: {dev.serialNumber}</div>
        </div>
      ),
    },
    {
      id: 'type',
      header: 'Tipo / Memoria',
      render: (dev) => (
        <div>
          <span className="inline-block text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-medium px-2 py-0.5 rounded">
            {dev.deviceType}
          </span>
          <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{dev.internalStorage} {dev.hasSdSlot ? '(SD Slot)' : ''}</div>
        </div>
      ),
    },
    {
      id: 'battery',
      header: 'Batería & MDM',
      render: (dev) => (
        <div>
          <div className="flex items-center gap-1.5">
            <BatteryCharging className={`w-3.5 h-3.5 ${dev.batteryHealthPercentage >= 80 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticWarnText)]'}`} />
            <span className="text-xs font-semibold">{dev.batteryHealthPercentage}%</span>
          </div>
          <div className="text-[11px] mt-0.5">
            {dev.mdmEnrolled ? (
              <span className="text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-1.5 py-0.5 rounded font-mono">MDM Activo</span>
            ) : (
              <span className="text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] px-1.5 py-0.5 rounded">Sin MDM</span>
            )}
          </div>
        </div>
      ),
    },
    {
      id: 'rugged',
      header: 'Rugerizado / SO',
      render: (dev) => (
        <div>
          {dev.deviceType === 'RUGGED_TERMINAL' ? (
            <span className="inline-flex items-center gap-1 text-xs font-bold text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded-full">
              <ShieldAlert className="w-3 h-3 text-[var(--vtx-semanticWarnText)]" />
              IP68 / MIL-STD
            </span>
          ) : (
            <span className="text-xs text-[var(--vtx-textMuted)]">Estándar Comercial</span>
          )}
          <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">{dev.operatingSystem}</div>
        </div>
      ),
    },
    {
      id: 'value',
      header: 'Valor Comercial',
      render: (dev) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${dev.commercialValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (dev) => <VortexStatusBadge status={dev.status} />,
    },
  ], []);

  const chipColumns = useMemo<VortexDataTableColumn<MobileTelephonySimChipDto>[]>(() => [
    {
      id: 'phone',
      header: 'Línea Telefónica (10 Dig.)',
      render: (chip) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{chip.phoneNumber}</span>
      ),
    },
    {
      id: 'iccid',
      header: 'ICCID (Chip)',
      render: (chip) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{chip.simCardIccid}</span>
      ),
    },
    {
      id: 'carrier',
      header: 'Carrier / Cuenta',
      render: (chip) => (
        <div>
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{chip.carrierCompany}</span>
          <div className="text-xs text-[var(--vtx-textMuted)]">Cta: {chip.corporateAccountNumber || 'General'}</div>
        </div>
      ),
    },
    {
      id: 'roaming',
      header: 'Roaming Internacional',
      render: (chip) => chip.roamingEnabled ? (
        <span className="inline-flex items-center gap-1 text-xs font-semibold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded-full">
          <Globe className="w-3 h-3 text-[var(--vtx-semanticOkText)]" />
          Habilitado (US/CAN)
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sólo Nacional</span>
      ),
    },
    {
      id: 'billing',
      header: 'Día de Corte',
      render: (chip) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">Día {chip.billingCutoffDay} de c/mes</span>
      ),
    },
    {
      id: 'plan',
      header: 'Plan Asociado',
      render: (chip) => (
        <span className="text-xs text-[var(--vtx-textSecondary)] font-medium">{chip.planName || 'Plan Estándar'}</span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (chip) => <VortexStatusBadge status={chip.status} />,
    },
  ], []);

  const assignmentColumns = useMemo<VortexDataTableColumn<MobileTelephonyAssignmentDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio / Fecha',
      render: (a) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)] font-mono text-xs">{a.assignmentFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(a.assignmentDateUtc).toLocaleDateString('es-MX')}</div>
        </div>
      ),
    },
    {
      id: 'employee',
      header: 'Operador / Unidad',
      render: (a) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{a.employeeFullName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Unidad: {a.utilityVehicleEconomicNumber || 'Sin unidad fija'}</div>
        </div>
      ),
    },
    {
      id: 'device',
      header: 'Dispositivo Asignado',
      render: (a) => (
        <div className="font-medium text-[var(--vtx-textPrimary)]">{a.deviceModelAndImei || 'N/A'}</div>
      ),
    },
    {
      id: 'sim',
      header: 'Línea SIM',
      render: (a) => (
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{a.simChipPhoneNumber || 'Sin SIM'}</div>
      ),
    },
    {
      id: 'deduction',
      header: 'Deducción LFT',
      render: (a) => (a.deductionAmountPayroll ?? 0) > 0 ? (
        <span className="text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 rounded text-xs font-bold">
          -${(a.deductionAmountPayroll ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">$0.00</span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (a) => <VortexStatusBadge status={a.status} />,
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (a) => (
        a.status === 'ACTIVO' ? (
          <div className="flex items-center justify-end gap-2">
            <VortexButton
              variant="secondary"
              size="xs"
              icon={RotateCcw}
              onClick={() => {
                setSelectedAssignment(a);
                setShowReturnModal(true);
              }}
              title="Recibir devolución del equipo"
            >
              Devolver
            </VortexButton>
            <VortexButton
              variant="danger"
              size="xs"
              icon={ShieldAlert}
              onClick={() => {
                setSelectedAssignment(a);
                setShowLossDamageModal(true);
              }}
              title="Reportar daño o extravío"
            >
              Daño/Robo
            </VortexButton>
          </div>
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)] italic">Concluido</span>
        )
      ),
    },
  ], [setSelectedAssignment, setShowReturnModal, setShowLossDamageModal]);

  const accessoryColumns = useMemo<VortexDataTableColumn<MobileTelephonyAccessoryDto>[]>(() => [
    {
      id: 'type',
      header: 'Tipo de Accesorio',
      render: (acc) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{acc.accessoryType}</span>,
    },
    {
      id: 'brand',
      header: 'Marca',
      render: (acc) => <span className="font-medium text-[var(--vtx-textSecondary)]">{acc.brand}</span>,
    },
    {
      id: 'serial',
      header: 'Serie / Condición',
      render: (acc) => (
        <div className="font-mono text-xs">
          <div>S/N: {acc.serialNumber || 'N/A'}</div>
          <div className="text-[var(--vtx-textMuted)]">{acc.conditionState}</div>
        </div>
      ),
    },
    {
      id: 'description',
      header: 'Descripción',
      render: (acc) => <span className="text-xs text-[var(--vtx-textSecondary)]">{acc.description}</span>,
    },
    {
      id: 'value',
      header: 'Valor Comercial',
      render: (acc) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          ${acc.commercialValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      render: (acc) => <VortexStatusBadge status={acc.status} />,
    },
  ], []);

  return {
    deviceColumns,
    chipColumns,
    assignmentColumns,
    accessoryColumns,
  };
}
