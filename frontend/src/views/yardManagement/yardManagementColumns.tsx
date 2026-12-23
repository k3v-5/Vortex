import {
  YardTerminalDto,
  YardParkingBaySlotDto,
  YardVehicleStayRecordDto,
  AssignBaySlotRequest,
  RegisterVehicleExitRequest,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataGridColumn,
  VortexCopyChip,
} from '../../components/vortex';
import { MovementVoucherColumnHandlers } from './yardManagementMovementVoucherColumns';

export * from './yardManagementMovementVoucherColumns';

export interface ColumnHandlers extends MovementVoucherColumnHandlers {
  setSelectedSlotForAssign: (slot: YardParkingBaySlotDto) => void;
  setAssignForm: (form: AssignBaySlotRequest) => void;
  setIsAssignSlotModalOpen: (open: boolean) => void;
  handleReleaseSlot: (id: number) => void;
  setSelectedStayForExit: (stay: YardVehicleStayRecordDto) => void;
  setExitForm: (form: RegisterVehicleExitRequest) => void;
  setIsExitModalOpen: (open: boolean) => void;
}

export const getTerminalColumns = (): VortexDataGridColumn<YardTerminalDto>[] => [
  {
    key: 'terminalCode',
    header: 'Código',
    width: 140,
    render: (row) => <VortexCopyChip value={row.terminalCode} />,
  },
  {
    key: 'name',
    header: 'Nombre del Patio / Terminal',
    width: 280,
    render: (row) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{row.name}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.address}</div>
      </div>
    ),
  },
  {
    key: 'city',
    header: 'Ubicación',
    width: 180,
    render: (row) => (
      <span className="text-sm">
        {row.city}, {row.state}
      </span>
    ),
  },
  {
    key: 'capacities',
    header: 'Capacidades (Tracto / Rem / Ref)',
    width: 220,
    render: (row) => (
      <div className="text-xs">
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">Tractos: {row.totalTractorCapacity}</span> |{' '}
        <span className="font-medium text-[var(--vtx-semanticOkText)]">Cajas: {row.totalTrailerCapacity}</span> |{' '}
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">Reefer: {row.totalReeferSlots}</span>
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 130,
    render: (row) => (
      <VortexStatusBadge
        status={row.status === 'ACTIVE' ? 'ACTIVE' : 'INACTIVE'}
        labelOverride={row.status === 'ACTIVE' ? 'Activo' : 'Mantenimiento'}
      />
    ),
  },
];

export const getBayColumns = (handlers: ColumnHandlers): VortexDataGridColumn<YardParkingBaySlotDto>[] => [
  {
    key: 'slotNumber',
    header: 'Cajón / Bahía',
    width: 140,
    render: (row) => (
      <div className="flex items-center space-x-2">
        <span className="font-bold text-[var(--vtx-textPrimary)]">{row.slotNumber}</span>
        {row.isReeferPowered && (
          <span className="px-1.5 py-0.5 text-[10px] bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] rounded font-semibold">
            440V
          </span>
        )}
      </div>
    ),
  },
  {
    key: 'zoneName',
    header: 'Zona / Bloque',
    width: 220,
    render: (row) => (
      <div>
        <div className="text-xs font-medium text-[var(--vtx-textSecondary)]">{row.zoneName}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{row.allowedVehicleType}</div>
      </div>
    ),
  },
  {
    key: 'occupancyStatus',
    header: 'Ocupación',
    width: 150,
    render: (row) => (
      <VortexStatusBadge
        status={row.occupancyStatus === 'OCCUPIED' ? 'REJECTED' : 'APPROVED'}
        labelOverride={row.occupancyStatus === 'OCCUPIED' ? 'Ocupado' : 'Disponible'}
      />
    ),
  },
  {
    key: 'currentVehicle',
    header: 'Unidad Actual',
    width: 200,
    render: (row) =>
      row.currentVehicleEconomicNumber ? (
        <div>
          <div className="font-mono text-sm font-semibold text-[var(--vtx-textPrimary)]">
            {row.currentVehicleEconomicNumber}
          </div>
          {row.currentVehicleVin && <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{row.currentVehicleVin}</div>}
        </div>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)] italic">Libre</span>
      ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    width: 160,
    render: (row) => (
      <div className="flex space-x-1">
        {row.occupancyStatus === 'AVAILABLE' ? (
          <VortexButton
            variant="cryo"
            size="sm"
            onClick={() => {
              handlers.setSelectedSlotForAssign(row);
              handlers.setAssignForm({
                slotId: row.id,
                economicNumber: '',
                vin: '',
                vehicleType: row.allowedVehicleType || 'TRAILER_53',
              });
              handlers.setIsAssignSlotModalOpen(true);
            }}
          >
            Asignar
          </VortexButton>
        ) : (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => handlers.handleReleaseSlot(row.id)}
          >
            Liberar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getStayColumns = (handlers: ColumnHandlers): VortexDataGridColumn<YardVehicleStayRecordDto>[] => [
  {
    key: 'stayFolio',
    header: 'Folio Estancia',
    width: 160,
    render: (row) => <VortexCopyChip value={row.stayFolio} />,
  },
  {
    key: 'economicNumber',
    header: 'Económico / Placas',
    width: 180,
    render: (row) => (
      <div>
        <div className="font-bold text-[var(--vtx-textPrimary)]">{row.economicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.licensePlates} • {row.vehicleType}</div>
      </div>
    ),
  },
  {
    key: 'operatorName',
    header: 'Operador / Transportista',
    width: 220,
    render: (row) => (
      <div>
        <div className="text-sm font-medium text-[var(--vtx-textPrimary)]">{row.operatorName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.carrierName}</div>
      </div>
    ),
  },
  {
    key: 'assignedSlotNumber',
    header: 'Cajón Asignado',
    width: 140,
    render: (row) => (
      <span className="font-semibold text-[var(--vtx-textSecondary)]">
        {row.assignedSlotNumber || 'Sin Asignar'}
      </span>
    ),
  },
  {
    key: 'dwellHours',
    header: 'Estancia / Horas',
    width: 150,
    render: (row) => (
      <div>
        <div className="text-sm font-bold text-[var(--vtx-textPrimary)]">{row.dwellHours} hrs</div>
        <div className="text-[10px] text-[var(--vtx-semanticOkText)]">
          Est. Costo: ${row.estimatedStayCost.toFixed(2)}
        </div>
      </div>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 130,
    render: (row) => (
      <VortexStatusBadge
        status={row.status === 'IN_YARD' ? 'WARNING' : 'APPROVED'}
        labelOverride={row.status === 'IN_YARD' ? 'En Patio' : 'Salida'}
      />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    width: 160,
    render: (row) =>
      row.status === 'IN_YARD' ? (
        <VortexButton
          variant="danger"
          size="sm"
          onClick={() => {
            handlers.setSelectedStayForExit(row);
            handlers.setExitForm({
              stayRecordId: row.id,
              securitySealNumberOut: '',
              fuelLevelPercentageOut: row.fuelLevelPercentageIn || 75,
              odometerReadingOut: (row.odometerReadingIn || 0) + 5,
              remarks: 'Salida autorizada por caseta Seguridad.',
            });
            handlers.setIsExitModalOpen(true);
          }}
        >
          Dar Salida
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)] italic">Despachado</span>
      ),
  },
];
