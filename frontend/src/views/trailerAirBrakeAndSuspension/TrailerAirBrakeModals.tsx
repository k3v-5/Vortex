import { useTrailerAirBrakeState } from './useTrailerAirBrakeState';
import { useTrailerAirBrakeOperations } from './useTrailerAirBrakeOperations';
import { TrailerAirBrakeOrderModal } from './TrailerAirBrakeOrderModal';
import { TrailerAirBrakeInspectionModal } from './TrailerAirBrakeInspectionModal';
import { TrailerAirBrakeSuspensionModal } from './TrailerAirBrakeSuspensionModal';
import { TrailerAirBrakeValveAndCertModals } from './TrailerAirBrakeValveAndCertModals';

interface TrailerAirBrakeModalsProps {
  state: ReturnType<typeof useTrailerAirBrakeState>;
  ops: ReturnType<typeof useTrailerAirBrakeOperations>;
}

export function TrailerAirBrakeModals({ state, ops }: TrailerAirBrakeModalsProps) {
  return (
    <>
      <TrailerAirBrakeOrderModal
        isOpen={state.showOrderModal}
        onClose={() => state.setShowOrderModal(false)}
        orderForm={state.orderForm}
        setOrderForm={state.setOrderForm}
        handleCreateOrder={ops.handleCreateOrder}
        loading={state.loading}
      />
      <TrailerAirBrakeInspectionModal
        isOpen={state.showInspectionModal}
        onClose={() => state.setShowInspectionModal(false)}
        inspectionForm={state.inspectionForm}
        setInspectionForm={state.setInspectionForm}
        handleCreateInspection={ops.handleCreateInspection}
        loading={state.loading}
      />
      <TrailerAirBrakeSuspensionModal
        isOpen={state.showSuspensionModal}
        onClose={() => state.setShowSuspensionModal(false)}
        suspensionForm={state.suspensionForm}
        setSuspensionForm={state.setSuspensionForm}
        handleCreateSuspension={ops.handleCreateSuspension}
        loading={state.loading}
      />
      <TrailerAirBrakeValveAndCertModals
        showValveModal={state.showValveModal}
        setShowValveModal={state.setShowValveModal}
        valveForm={state.valveForm}
        setValveForm={state.setValveForm}
        handleCreateValve={ops.handleCreateValve}
        showCertModal={state.showCertModal}
        setShowCertModal={state.setShowCertModal}
        certForm={state.certForm}
        setCertForm={state.setCertForm}
        handleCreateCert={ops.handleCreateCert}
        loading={state.loading}
      />
    </>
  );
}
