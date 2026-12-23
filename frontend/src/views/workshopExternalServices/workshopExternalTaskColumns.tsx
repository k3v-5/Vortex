import { useMemo } from 'react';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import {
  PreventativeMaintenanceScheduleDto,
  MaintenanceTaskStandardDto,
  MaintenanceTaskRequiredSupplyDto,
} from '../../types/modular-engine';
import { AlertTriangle } from 'lucide-react';

interface TaskColumnsProps {
  onUpdateOdometer: (sched: PreventativeMaintenanceScheduleDto) => void;
  onSelectTaskForSupplies: (taskId: number) => void;
}

export const useWorkshopExternalTaskColumns = ({
  onUpdateOdometer,
  onSelectTaskForSupplies,
}: TaskColumnsProps) => {
  const preventativeColumns: VortexDataTableColumn<PreventativeMaintenanceScheduleDto>[] = useMemo(() => [
    {
      id: 'tractor',
      header: 'Tracto / Placas',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{sched.tractorEconomicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Placas: {sched.tractorPlate}</div>
        </div>
      ),
    },
    {
      id: 'plan',
      header: 'Plan Preventivo',
      accessor: 'maintenancePlanName',
      render: (sched: PreventativeMaintenanceScheduleDto) => <span className="font-medium text-[var(--vtx-textSecondary)]">{sched.maintenancePlanName}</span>,
    },
    {
      id: 'interval',
      header: 'Intervalo',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{sched.serviceIntervalKm.toLocaleString()} km</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{sched.serviceIntervalDays} días</div>
        </div>
      ),
    },
    {
      id: 'lastService',
      header: 'Último Servicio',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{sched.lastMaintenanceOdometerKm.toLocaleString()} km</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(sched.lastMaintenanceDateUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      id: 'nextDue',
      header: 'Próximo Vencimiento',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{sched.nextMaintenanceOdometerKm.toLocaleString()} km</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{new Date(sched.nextMaintenanceDueDateUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      id: 'odometerRemaining',
      header: 'Odómetro Actual / Km Restantes',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{sched.currentOdometerKm.toLocaleString()} km</div>
          <div className={`text-xs font-bold ${sched.remainingKm < 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textMuted)]'}`}>
            {sched.remainingKm.toLocaleString()} km restantes
          </div>
        </div>
      ),
    },
    {
      id: 'health',
      header: 'Salud Preventiva',
      render: (sched: PreventativeMaintenanceScheduleDto) => {
        const variant = sched.status === 'VENCIDO_CRITICO'
          ? 'danger'
          : sched.status === 'PROXIMO_A_VENCER'
          ? 'warning'
          : 'success';
        return <VortexStatusBadge status={variant} labelOverride={sched.status} />;
      },
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (sched: PreventativeMaintenanceScheduleDto) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => onUpdateOdometer(sched)}
        >
          Sincronizar Km
        </VortexButton>
      ),
    },
  ], [onUpdateOdometer]);

  const taskColumns: VortexDataTableColumn<MaintenanceTaskStandardDto>[] = useMemo(() => [
    {
      id: 'taskCode',
      header: 'Código',
      accessor: 'taskCode',
      render: (t: MaintenanceTaskStandardDto) => <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">{t.taskCode}</span>,
    },
    {
      id: 'taskName',
      header: 'Nombre de Tarea',
      render: (t: MaintenanceTaskStandardDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{t.taskName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{t.description}</div>
        </div>
      ),
    },
    {
      id: 'system',
      header: 'Sistema',
      render: (t: MaintenanceTaskStandardDto) => (
        <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded-md text-xs font-semibold">
          {t.vehicleSystemCode}
        </span>
      ),
    },
    {
      id: 'standardTime',
      header: 'Tiempo Estándar',
      render: (t: MaintenanceTaskStandardDto) => <span className="font-medium">{t.standardHours}h {t.standardMinutes}m</span>,
    },
    {
      id: 'interval',
      header: 'Intervalo Disparo',
      render: (t: MaintenanceTaskStandardDto) => (
        <span className="font-medium text-[var(--vtx-textSecondary)]">
          {t.triggerIntervalKm > 0 ? `${t.triggerIntervalKm.toLocaleString()} km` : 'N/A'}
        </span>
      ),
    },
    {
      id: 'blocksDispatch',
      header: 'Bloquea Despacho',
      render: (t: MaintenanceTaskStandardDto) => t.blocksUnitDispatch ? (
        <span className="text-xs text-[var(--vtx-semanticCritText)] font-bold flex items-center gap-1">
          <AlertTriangle className="w-3.5 h-3.5" /> SÍ
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">NO</span>
      ),
    },
    {
      id: 'actions',
      header: 'Insumos',
      align: 'center',
      render: (t: MaintenanceTaskStandardDto) => (
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onSelectTaskForSupplies(t.id)}
        >
          Ver Insumos
        </VortexButton>
      ),
    },
  ], [onSelectTaskForSupplies]);

  const supplyColumns: VortexDataTableColumn<MaintenanceTaskRequiredSupplyDto>[] = useMemo(() => [
    {
      id: 'partCode',
      header: 'Código Parte',
      accessor: 'partItemCode',
      render: (s: MaintenanceTaskRequiredSupplyDto) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{s.partItemCode}</span>,
    },
    {
      id: 'description',
      header: 'Descripción de Insumo / Refacción',
      accessor: 'partDescription',
      render: (s: MaintenanceTaskRequiredSupplyDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{s.partDescription}</span>,
    },
    {
      id: 'quantity',
      header: 'Cantidad Estándar',
      accessor: 'standardQuantity',
      render: (s: MaintenanceTaskRequiredSupplyDto) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{s.standardQuantity}</span>,
    },
    {
      id: 'uom',
      header: 'Unidad Medida',
      accessor: 'unitOfMeasure',
      render: (s: MaintenanceTaskRequiredSupplyDto) => <span>{s.unitOfMeasure}</span>,
    },
    {
      id: 'cost',
      header: 'Costo Estimado Unitario',
      render: (s: MaintenanceTaskRequiredSupplyDto) => <span className="font-medium">${s.estimatedUnitCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>,
    },
    {
      id: 'mandatory',
      header: 'Reemplazo Mandatorio',
      render: (s: MaintenanceTaskRequiredSupplyDto) => s.isMandatoryReplacement ? (
        <span className="px-2 py-0.5 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] rounded text-xs font-semibold">OBLIGATORIO</span>
      ) : (
        <span className="px-2 py-0.5 bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] rounded text-xs">OPCIONAL / SEGÚN DIAGNÓSTICO</span>
      ),
    },
  ], []);

  return {
    preventativeColumns,
    taskColumns,
    supplyColumns,
  };
};
