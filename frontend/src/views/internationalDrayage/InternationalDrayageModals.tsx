import React from 'react';
import { InternationalDrayagePrimaryModals } from './InternationalDrayagePrimaryModals';
import { InternationalDrayageSecondaryModals } from './InternationalDrayageSecondaryModals';
import type {
  DrayageTransferTripDto,
  CreateDrayageTransferTripDto,
  UpdateDrayageTransferTripStatusDto,
  CreateInterchangeContractTirDto,
  CreateCustomsPedimentoRegistrationDto,
  CreateCrossBorderBridgeTollRecordDto,
  GenerateInternationalInvoiceDto,
} from '../../types/modular-engine';

interface ModalsProps {
  isTripModalOpen: boolean;
  setIsTripModalOpen: (open: boolean) => void;
  newTrip: CreateDrayageTransferTripDto;
  setNewTrip: React.Dispatch<React.SetStateAction<CreateDrayageTransferTripDto>>;
  handleCreateTrip: (e: React.FormEvent) => void;

  isStatusModalOpen: boolean;
  setIsStatusModalOpen: (open: boolean) => void;
  selectedTrip: DrayageTransferTripDto | null;
  statusUpdate: UpdateDrayageTransferTripStatusDto;
  setStatusUpdate: React.Dispatch<React.SetStateAction<UpdateDrayageTransferTripStatusDto>>;
  handleUpdateStatus: (e: React.FormEvent) => void;

  isTirModalOpen: boolean;
  setIsTirModalOpen: (open: boolean) => void;
  newTir: CreateInterchangeContractTirDto;
  setNewTir: React.Dispatch<React.SetStateAction<CreateInterchangeContractTirDto>>;
  handleCreateTir: (e: React.FormEvent) => void;

  isPedimentoModalOpen: boolean;
  setIsPedimentoModalOpen: (open: boolean) => void;
  newPedimento: CreateCustomsPedimentoRegistrationDto;
  setNewPedimento: React.Dispatch<React.SetStateAction<CreateCustomsPedimentoRegistrationDto>>;
  handleCreatePedimento: (e: React.FormEvent) => void;

  isTollModalOpen: boolean;
  setIsTollModalOpen: (open: boolean) => void;
  newToll: CreateCrossBorderBridgeTollRecordDto;
  setNewToll: React.Dispatch<React.SetStateAction<CreateCrossBorderBridgeTollRecordDto>>;
  handleRegisterToll: (e: React.FormEvent) => void;

  isInvoiceModalOpen: boolean;
  setIsInvoiceModalOpen: (open: boolean) => void;
  newInvoice: GenerateInternationalInvoiceDto;
  setNewInvoice: React.Dispatch<React.SetStateAction<GenerateInternationalInvoiceDto>>;
  handleGenerateInvoice: (e: React.FormEvent) => void;
}

export const InternationalDrayageModals: React.FC<ModalsProps> = (props) => {
  return (
    <>
      <InternationalDrayagePrimaryModals
        isTripModalOpen={props.isTripModalOpen}
        setIsTripModalOpen={props.setIsTripModalOpen}
        newTrip={props.newTrip}
        setNewTrip={props.setNewTrip}
        handleCreateTrip={props.handleCreateTrip}
        isStatusModalOpen={props.isStatusModalOpen}
        setIsStatusModalOpen={props.setIsStatusModalOpen}
        selectedTrip={props.selectedTrip}
        statusUpdate={props.statusUpdate}
        setStatusUpdate={props.setStatusUpdate}
        handleUpdateStatus={props.handleUpdateStatus}
        isTirModalOpen={props.isTirModalOpen}
        setIsTirModalOpen={props.setIsTirModalOpen}
        newTir={props.newTir}
        setNewTir={props.setNewTir}
        handleCreateTir={props.handleCreateTir}
      />
      <InternationalDrayageSecondaryModals
        isPedimentoModalOpen={props.isPedimentoModalOpen}
        setIsPedimentoModalOpen={props.setIsPedimentoModalOpen}
        newPedimento={props.newPedimento}
        setNewPedimento={props.setNewPedimento}
        handleCreatePedimento={props.handleCreatePedimento}
        isTollModalOpen={props.isTollModalOpen}
        setIsTollModalOpen={props.setIsTollModalOpen}
        newToll={props.newToll}
        setNewToll={props.setNewToll}
        handleRegisterToll={props.handleRegisterToll}
        isInvoiceModalOpen={props.isInvoiceModalOpen}
        setIsInvoiceModalOpen={props.setIsInvoiceModalOpen}
        newInvoice={props.newInvoice}
        setNewInvoice={props.setNewInvoice}
        handleGenerateInvoice={props.handleGenerateInvoice}
      />
    </>
  );
};
