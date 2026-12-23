import React from 'react';
import { useGeographicTerritoryForms } from './useGeographicTerritoryForms';
import { useGeographicTerritoryOperations } from './useGeographicTerritoryOperations';
import {
  CountryModal,
  StateModal,
  SettlementModal,
} from './CountryAndStateModals';
import {
  CoordinatesModal,
  CorridorModal,
  SwitchModal,
} from './CorridorAndSwitchModals';
import {
  SoilModal,
  AddressModal,
} from './SoilAndAddressModals';

interface GeographicTerritoryModalsProps {
  forms: ReturnType<typeof useGeographicTerritoryForms>;
  ops: ReturnType<typeof useGeographicTerritoryOperations>;
}

export const GeographicTerritoryModals: React.FC<GeographicTerritoryModalsProps> = ({
  forms,
  ops,
}) => {
  return (
    <>
      <CountryModal
        isOpen={forms.showCountryModal}
        onClose={() => forms.setShowCountryModal(false)}
        countryForm={forms.countryForm}
        setCountryForm={forms.setCountryForm}
        onSubmit={ops.handleCreateCountry}
      />

      <StateModal
        isOpen={forms.showStateModal}
        onClose={() => forms.setShowStateModal(false)}
        stateForm={forms.stateForm}
        setStateForm={forms.setStateForm}
        countries={ops.countries}
        onSubmit={ops.handleCreateState}
      />

      <SettlementModal
        isOpen={forms.showSettlementModal}
        onClose={() => forms.setShowSettlementModal(false)}
        settlementForm={forms.settlementForm}
        setSettlementForm={forms.setSettlementForm}
        onSubmit={ops.handleCreateSettlement}
      />

      <CoordinatesModal
        isOpen={forms.showCoordinatesModal}
        onClose={() => forms.setShowCoordinatesModal(false)}
        coordinatesForm={forms.coordinatesForm}
        setCoordinatesForm={forms.setCoordinatesForm}
        onSubmit={ops.handleRegisterCoordinates}
      />

      <CorridorModal
        isOpen={forms.showCorridorModal}
        onClose={() => forms.setShowCorridorModal(false)}
        corridorForm={forms.corridorForm}
        setCorridorForm={forms.setCorridorForm}
        onSubmit={ops.handleCreateCorridor}
      />

      <SwitchModal
        isOpen={forms.showSwitchModal}
        onClose={() => forms.setShowSwitchModal(false)}
        selectedCorridorToSwitch={forms.selectedCorridorToSwitch}
        switchReason={forms.switchReason}
        setSwitchReason={forms.setSwitchReason}
        switchSupervisorNotes={forms.switchSupervisorNotes}
        setSwitchSupervisorNotes={forms.setSwitchSupervisorNotes}
        onSubmit={ops.handleSwitchCorridor}
      />

      <SoilModal
        isOpen={forms.showSoilModal}
        onClose={() => forms.setShowSoilModal(false)}
        soilForm={forms.soilForm}
        setSoilForm={forms.setSoilForm}
        onSubmit={ops.handleCreateSoil}
      />

      <AddressModal
        isOpen={forms.showAddressModal}
        onClose={() => forms.setShowAddressModal(false)}
        addressForm={forms.addressForm}
        setAddressForm={forms.setAddressForm}
        onSubmit={ops.handleCreateAddress}
      />
    </>
  );
};
