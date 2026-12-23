import React from 'react';
import { useTireLifecycleState } from './useTireLifecycleState';
import { useTireLifecycleOperations } from './useTireLifecycleOperations';
import { TireLifecycleSpecModal } from './TireLifecycleSpecModal';
import { TireLifecycleMountModals } from './TireLifecycleMountModals';
import { TireLifecycleDiagnosisAndServiceModals } from './TireLifecycleDiagnosisAndServiceModals';

interface TireLifecycleModalsProps {
  state: ReturnType<typeof useTireLifecycleState>;
  ops: ReturnType<typeof useTireLifecycleOperations>;
}

export const TireLifecycleModals: React.FC<TireLifecycleModalsProps> = ({ state, ops }) => {
  return (
    <>
      <TireLifecycleSpecModal
        showSpecModal={state.showSpecModal}
        setShowSpecModal={state.setShowSpecModal}
        specForm={state.specForm}
        setSpecForm={state.setSpecForm}
        modelDesigns={state.modelDesigns}
        loading={state.loading}
        onSaveSpec={ops.handleCreateSpecification}
      />

      <TireLifecycleMountModals
        showMountModal={state.showMountModal}
        setShowMountModal={state.setShowMountModal}
        showDismountModal={state.showDismountModal}
        setShowDismountModal={state.setShowDismountModal}
        mountForm={state.mountForm}
        setMountForm={state.setMountForm}
        dismountForm={state.dismountForm}
        setDismountForm={state.setDismountForm}
        selectedTire={state.selectedTire}
        loading={state.loading}
        onMountTire={ops.handleMountTire}
        onDismountTire={ops.handleDismountTire}
      />

      <TireLifecycleDiagnosisAndServiceModals
        showDamageModal={state.showDamageModal}
        setShowDamageModal={state.setShowDamageModal}
        showRoadsideModal={state.showRoadsideModal}
        setShowRoadsideModal={state.setShowRoadsideModal}
        showRetreadModal={state.showRetreadModal}
        setShowRetreadModal={state.setShowRetreadModal}
        damageForm={state.damageForm}
        setDamageForm={state.setDamageForm}
        roadsideForm={state.roadsideForm}
        setRoadsideForm={state.setRoadsideForm}
        retreadForm={state.retreadForm}
        setRetreadForm={state.setRetreadForm}
        loading={state.loading}
        onSaveDamage={ops.handleCreateDamageDiagnosis}
        onSaveRoadside={ops.handleCreateRoadsideService}
        onSaveRetread={ops.handleCreateRetreadBatch}
      />
    </>
  );
};
