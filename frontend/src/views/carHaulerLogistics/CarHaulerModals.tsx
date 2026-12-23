import React from 'react';
import { VehicleVinMasterDto, VinDeliveryPreManifestDto } from '../../types/modular-engine';
import {
  CarrierFormState,
  VinFormState,
  StowFormState,
  DamageFormState,
  ChangeDealerState
} from './types';
import { CarHaulerStowDamageModals } from './CarHaulerStowDamageModals';
import { CarHaulerCarrierVinDeliveryModals } from './CarHaulerCarrierVinDeliveryModals';

interface CarHaulerModalsProps {
  showCarrierModal: boolean;
  setShowCarrierModal: (show: boolean) => void;
  carrierForm: CarrierFormState;
  setCarrierForm: React.Dispatch<React.SetStateAction<CarrierFormState>>;
  handleCreateCarrier: (e?: React.FormEvent) => Promise<void>;

  showVinModal: boolean;
  setShowVinModal: (show: boolean) => void;
  vinForm: VinFormState;
  setVinForm: React.Dispatch<React.SetStateAction<VinFormState>>;
  handleCreateVin: (e?: React.FormEvent) => Promise<void>;

  showStowModal: boolean;
  setShowStowModal: (show: boolean) => void;
  targetStowPosition: number;
  targetStowDeck: 'Upper' | 'Lower';
  stowForm: StowFormState;
  setStowForm: React.Dispatch<React.SetStateAction<StowFormState>>;
  vins: VehicleVinMasterDto[];
  handleStowVin: () => Promise<void>;

  showDamageModal: boolean;
  setShowDamageModal: (show: boolean) => void;
  damageForm: DamageFormState;
  setDamageForm: React.Dispatch<React.SetStateAction<DamageFormState>>;
  fullAiagCodePreview: string;
  handleCreateDamage: (e?: React.FormEvent) => Promise<void>;

  showChangeDealerModal: boolean;
  setShowChangeDealerModal: (show: boolean) => void;
  selectedVinForAction: VehicleVinMasterDto | null;
  changeDealerState: ChangeDealerState;
  setChangeDealerState: React.Dispatch<React.SetStateAction<ChangeDealerState>>;
  handleUpdateDealer: () => Promise<void>;

  showCompleteDeliveryModal: boolean;
  setShowCompleteDeliveryModal: (show: boolean) => void;
  selectedManifestForAction: VinDeliveryPreManifestDto | null;
  podContact: string;
  setPodContact: (contact: string) => void;
  handleCompleteDelivery: () => Promise<void>;
}

export const CarHaulerModals: React.FC<CarHaulerModalsProps> = (props) => {
  return (
    <>
      <CarHaulerStowDamageModals
        showStowModal={props.showStowModal}
        setShowStowModal={props.setShowStowModal}
        targetStowPosition={props.targetStowPosition}
        targetStowDeck={props.targetStowDeck}
        stowForm={props.stowForm}
        setStowForm={props.setStowForm}
        vins={props.vins}
        handleStowVin={props.handleStowVin}
        showDamageModal={props.showDamageModal}
        setShowDamageModal={props.setShowDamageModal}
        damageForm={props.damageForm}
        setDamageForm={props.setDamageForm}
        fullAiagCodePreview={props.fullAiagCodePreview}
        handleCreateDamage={props.handleCreateDamage}
      />
      <CarHaulerCarrierVinDeliveryModals
        showCarrierModal={props.showCarrierModal}
        setShowCarrierModal={props.setShowCarrierModal}
        carrierForm={props.carrierForm}
        setCarrierForm={props.setCarrierForm}
        handleCreateCarrier={props.handleCreateCarrier}
        showVinModal={props.showVinModal}
        setShowVinModal={props.setShowVinModal}
        vinForm={props.vinForm}
        setVinForm={props.setVinForm}
        handleCreateVin={props.handleCreateVin}
        showChangeDealerModal={props.showChangeDealerModal}
        setShowChangeDealerModal={props.setShowChangeDealerModal}
        selectedVinForAction={props.selectedVinForAction}
        changeDealerState={props.changeDealerState}
        setChangeDealerState={props.setChangeDealerState}
        handleUpdateDealer={props.handleUpdateDealer}
        showCompleteDeliveryModal={props.showCompleteDeliveryModal}
        setShowCompleteDeliveryModal={props.setShowCompleteDeliveryModal}
        selectedManifestForAction={props.selectedManifestForAction}
        podContact={props.podContact}
        setPodContact={props.setPodContact}
        handleCompleteDelivery={props.handleCompleteDelivery}
      />
    </>
  );
};
