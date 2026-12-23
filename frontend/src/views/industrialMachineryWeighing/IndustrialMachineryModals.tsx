import React from 'react';
import { IndustrialMachineryPrimaryModals } from './IndustrialMachineryPrimaryModals';
import { IndustrialMachinerySecondaryModals } from './IndustrialMachinerySecondaryModals';
import type {
  TicketFormState,
  CollectionFormState,
  MachineryFormState,
  FerryFormState,
  LandfillFormState,
  CofeprisFormState,
} from './types';

interface IndustrialMachineryModalsProps {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;

  isNewTicketModalOpen: boolean;
  onCloseTicketModal: () => void;
  ticketForm: TicketFormState;
  setTicketForm: React.Dispatch<React.SetStateAction<TicketFormState>>;
  handleCreateTicket: () => Promise<void>;

  isNewCollectionModalOpen: boolean;
  onCloseCollectionModal: () => void;
  collectionForm: CollectionFormState;
  setCollectionForm: React.Dispatch<React.SetStateAction<CollectionFormState>>;
  handleCreateCollection: () => Promise<void>;

  isNewMachineryModalOpen: boolean;
  onCloseMachineryModal: () => void;
  machineryForm: MachineryFormState;
  setMachineryForm: React.Dispatch<React.SetStateAction<MachineryFormState>>;
  handleRegisterMachinery: () => Promise<void>;

  isNewFerryModalOpen: boolean;
  onCloseFerryModal: () => void;
  ferryForm: FerryFormState;
  setFerryForm: React.Dispatch<React.SetStateAction<FerryFormState>>;
  handleRegisterFerry: () => Promise<void>;

  isNewLandfillModalOpen: boolean;
  onCloseLandfillModal: () => void;
  landfillForm: LandfillFormState;
  setLandfillForm: React.Dispatch<React.SetStateAction<LandfillFormState>>;
  handleRegisterLandfill: () => Promise<void>;

  isCofeprisModalOpen: boolean;
  onCloseCofeprisModal: () => void;
  cofeprisForm: CofeprisFormState;
  setCofeprisForm: React.Dispatch<React.SetStateAction<CofeprisFormState>>;
  handleSetCofepris: () => Promise<void>;
}

export const IndustrialMachineryModals: React.FC<IndustrialMachineryModalsProps> = ({
  selectedCompanyId,
  isSubmitting,
  modalError,
  onClearError,

  isNewTicketModalOpen,
  onCloseTicketModal,
  ticketForm,
  setTicketForm,
  handleCreateTicket,

  isNewCollectionModalOpen,
  onCloseCollectionModal,
  collectionForm,
  setCollectionForm,
  handleCreateCollection,

  isNewMachineryModalOpen,
  onCloseMachineryModal,
  machineryForm,
  setMachineryForm,
  handleRegisterMachinery,

  isNewFerryModalOpen,
  onCloseFerryModal,
  ferryForm,
  setFerryForm,
  handleRegisterFerry,

  isNewLandfillModalOpen,
  onCloseLandfillModal,
  landfillForm,
  setLandfillForm,
  handleRegisterLandfill,

  isCofeprisModalOpen,
  onCloseCofeprisModal,
  cofeprisForm,
  setCofeprisForm,
  handleSetCofepris,
}) => {
  return (
    <>
      <IndustrialMachineryPrimaryModals
        selectedCompanyId={selectedCompanyId}
        isSubmitting={isSubmitting}
        modalError={modalError}
        onClearError={onClearError}
        isNewTicketModalOpen={isNewTicketModalOpen}
        onCloseTicketModal={onCloseTicketModal}
        ticketForm={ticketForm}
        setTicketForm={setTicketForm}
        handleCreateTicket={handleCreateTicket}

        isNewCollectionModalOpen={isNewCollectionModalOpen}
        onCloseCollectionModal={onCloseCollectionModal}
        collectionForm={collectionForm}
        setCollectionForm={setCollectionForm}
        handleCreateCollection={handleCreateCollection}

        isNewMachineryModalOpen={isNewMachineryModalOpen}
        onCloseMachineryModal={onCloseMachineryModal}
        machineryForm={machineryForm}
        setMachineryForm={setMachineryForm}
        handleRegisterMachinery={handleRegisterMachinery}
      />

      <IndustrialMachinerySecondaryModals
        isNewFerryModalOpen={isNewFerryModalOpen}
        onCloseFerryModal={onCloseFerryModal}
        ferryForm={ferryForm}
        setFerryForm={setFerryForm}
        handleRegisterFerry={handleRegisterFerry}

        isNewLandfillModalOpen={isNewLandfillModalOpen}
        onCloseLandfillModal={onCloseLandfillModal}
        landfillForm={landfillForm}
        setLandfillForm={setLandfillForm}
        handleRegisterLandfill={handleRegisterLandfill}

        isCofeprisModalOpen={isCofeprisModalOpen}
        onCloseCofeprisModal={onCloseCofeprisModal}
        cofeprisForm={cofeprisForm}
        setCofeprisForm={setCofeprisForm}
        handleSetCofepris={handleSetCofepris}
      />
    </>
  );
};
