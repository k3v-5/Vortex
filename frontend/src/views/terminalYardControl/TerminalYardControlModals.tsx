import React from 'react';
import { useTerminalYardControlState } from './useTerminalYardControlState';
import { useTerminalYardControlOperations } from './useTerminalYardControlOperations';
import { TerminalYardControlFacilityModals } from './TerminalYardControlFacilityModals';
import { TerminalYardControlGateModals } from './TerminalYardControlGateModals';
import { TerminalYardControlSpottingModals } from './TerminalYardControlSpottingModals';

export interface TerminalYardControlModalsProps {
  state: ReturnType<typeof useTerminalYardControlState>;
  operations: ReturnType<typeof useTerminalYardControlOperations>;
}

export const TerminalYardControlModals: React.FC<TerminalYardControlModalsProps> = ({
  state,
  operations,
}) => {
  return (
    <>
      <TerminalYardControlFacilityModals
        showFacilityModal={state.showFacilityModal}
        onCloseFacilityModal={() => state.setShowFacilityModal(false)}
        facilityForm={state.facilityForm}
        setFacilityForm={state.setFacilityForm}
        handleCreateFacility={operations.handleCreateFacility}
        showSpotModal={state.showSpotModal}
        onCloseSpotModal={() => state.setShowSpotModal(false)}
        spotForm={state.spotForm}
        setSpotForm={state.setSpotForm}
        handleCreateSpot={operations.handleCreateSpot}
        loading={state.loading}
      />

      <TerminalYardControlGateModals
        showGateModal={state.showGateModal}
        onCloseGateModal={() => state.setShowGateModal(false)}
        gateForm={state.gateForm}
        setGateForm={state.setGateForm}
        handleRegisterGateAccess={operations.handleRegisterGateAccess}
        handleChecklistToggle={operations.handleChecklistToggle}
        parkingSpots={state.parkingSpots}
        showChecklistDetailModal={state.showChecklistDetailModal}
        onCloseChecklistDetailModal={() => state.setShowChecklistDetailModal(false)}
        selectedGateEventForDetail={state.selectedGateEventForDetail}
        loading={state.loading}
      />

      <TerminalYardControlSpottingModals
        parkingSpots={state.parkingSpots}
        showSpottingModal={state.showSpottingModal}
        onCloseSpottingModal={() => state.setShowSpottingModal(false)}
        spottingForm={state.spottingForm}
        setSpottingForm={state.setSpottingForm}
        handleCreateSpotting={operations.handleCreateSpotting}
        showCompleteModal={state.showCompleteModal}
        onCloseCompleteModal={() => state.setShowCompleteModal(false)}
        selectedMovementForCompletion={state.selectedMovementForCompletion}
        completionForm={state.completionForm}
        setCompletionForm={state.setCompletionForm}
        handleCompleteSpotting={operations.handleCompleteSpotting}
        showExpenseModal={state.showExpenseModal}
        onCloseExpenseModal={() => state.setShowExpenseModal(false)}
        expenseForm={state.expenseForm}
        setExpenseForm={state.setExpenseForm}
        handleRegisterExpense={operations.handleRegisterExpense}
        spottingMovements={state.spottingMovements}
        loading={state.loading}
      />
    </>
  );
};
