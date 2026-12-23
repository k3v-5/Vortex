import {
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
  PreventativeMaintenanceScheduleDto,
} from '../../types/modular-engine';
import { useWorkshopExternalOrderColumns } from './workshopExternalOrderColumns';
import { useWorkshopExternalTaskColumns } from './workshopExternalTaskColumns';

interface ColumnsProps {
  onAuthorizeOrder: (order: ExternalRepairWorkOrderDto) => void;
  onCompleteOrder: (order: ExternalRepairWorkOrderDto) => void;
  onConfirmAppt: (appt: ShopBayAppointmentCalendarDto) => void;
  onReceiveUnit: (appt: ShopBayAppointmentCalendarDto) => void;
  onUpdateOdometer: (sched: PreventativeMaintenanceScheduleDto) => void;
  onSelectTaskForSupplies: (taskId: number) => void;
}

export const useWorkshopExternalColumns = ({
  onAuthorizeOrder,
  onCompleteOrder,
  onConfirmAppt,
  onReceiveUnit,
  onUpdateOdometer,
  onSelectTaskForSupplies,
}: ColumnsProps) => {
  const { orderColumns, appointmentColumns } = useWorkshopExternalOrderColumns({
    onAuthorizeOrder,
    onCompleteOrder,
    onConfirmAppt,
    onReceiveUnit,
  });

  const { preventativeColumns, taskColumns, supplyColumns } = useWorkshopExternalTaskColumns({
    onUpdateOdometer,
    onSelectTaskForSupplies,
  });

  return {
    orderColumns,
    appointmentColumns,
    preventativeColumns,
    taskColumns,
    supplyColumns,
  };
};
