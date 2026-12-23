import React from 'react';
import { useReeferColdChainState } from './useReeferColdChainState';
import { useReeferColdChainOperations } from './useReeferColdChainOperations';
import { ReeferColdChainTripModal } from './ReeferColdChainTripModal';
import { ReeferColdChainAssetModal } from './ReeferColdChainAssetModal';
import { ReeferColdChainTelemetryModal } from './ReeferColdChainTelemetryModal';
import { ReeferColdChainFuelModal } from './ReeferColdChainFuelModal';
import { ReeferColdChainPreCoolModal } from './ReeferColdChainPreCoolModal';

interface ReeferColdChainModalsProps {
  state: ReturnType<typeof useReeferColdChainState>;
  operations: ReturnType<typeof useReeferColdChainOperations>;
}

export const ReeferColdChainModals: React.FC<ReeferColdChainModalsProps> = ({
  state,
  operations,
}) => {
  const {
    isTripModalOpen,
    setIsTripModalOpen,
    isAssetModalOpen,
    setIsAssetModalOpen,
    isTelemetryModalOpen,
    setIsTelemetryModalOpen,
    isFuelModalOpen,
    setIsFuelModalOpen,
    isPreCoolModalOpen,
    setIsPreCoolModalOpen,
    newTrip,
    setNewTrip,
    newAsset,
    setNewAsset,
    newTelemetry,
    setNewTelemetry,
    newFuelVoucher,
    setNewFuelVoucher,
    newPreCooling,
    setNewPreCooling,
  } = state;

  const {
    handleCreateTrip,
    handleCreateAsset,
    handleIngestTelemetry,
    handleRegisterFuel,
    handleCreatePreCooling,
  } = operations;

  return (
    <>
      <ReeferColdChainTripModal
        isOpen={isTripModalOpen}
        onClose={() => setIsTripModalOpen(false)}
        onSubmit={handleCreateTrip}
        newTrip={newTrip}
        setNewTrip={setNewTrip}
      />

      <ReeferColdChainAssetModal
        isOpen={isAssetModalOpen}
        onClose={() => setIsAssetModalOpen(false)}
        onSubmit={handleCreateAsset}
        newAsset={newAsset}
        setNewAsset={setNewAsset}
      />

      <ReeferColdChainTelemetryModal
        isOpen={isTelemetryModalOpen}
        onClose={() => setIsTelemetryModalOpen(false)}
        onSubmit={handleIngestTelemetry}
        newTelemetry={newTelemetry}
        setNewTelemetry={setNewTelemetry}
      />

      <ReeferColdChainFuelModal
        isOpen={isFuelModalOpen}
        onClose={() => setIsFuelModalOpen(false)}
        onSubmit={handleRegisterFuel}
        newFuelVoucher={newFuelVoucher}
        setNewFuelVoucher={setNewFuelVoucher}
      />

      <ReeferColdChainPreCoolModal
        isOpen={isPreCoolModalOpen}
        onClose={() => setIsPreCoolModalOpen(false)}
        onSubmit={handleCreatePreCooling}
        newPreCooling={newPreCooling}
        setNewPreCooling={setNewPreCooling}
      />
    </>
  );
};
