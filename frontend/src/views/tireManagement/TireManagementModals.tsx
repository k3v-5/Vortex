import { TireManagementState } from './useTireManagementState';
import { useTireManagementOperations } from './useTireManagementOperations';
import { TireManagementInventoryModal } from './TireManagementInventoryModal';
import { TireManagementMountModal } from './TireManagementMountModal';
import { TireManagementInspectionModal } from './TireManagementInspectionModal';
import { TireManagementRetreadModals } from './TireManagementRetreadModals';

export interface TireManagementModalsProps {
  state: TireManagementState;
  operations: ReturnType<typeof useTireManagementOperations>;
}

export const TireManagementModals = ({
  state,
  operations,
}: TireManagementModalsProps) => {
  return (
    <>
      <TireManagementInventoryModal
        state={state}
        onSubmit={operations.handleCreateTire}
      />
      <TireManagementMountModal
        state={state}
        onSubmit={operations.handleDismountTire}
      />
      <TireManagementInspectionModal
        state={state}
        onSubmit={operations.handleRecordInspection}
      />
      <TireManagementRetreadModals
        state={state}
        onCreateSubmit={operations.handleCreateRetread}
        onReceiveSubmit={operations.handleReceiveRetread}
      />
    </>
  );
};
