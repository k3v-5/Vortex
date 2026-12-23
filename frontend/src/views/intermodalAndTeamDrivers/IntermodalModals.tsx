import React from 'react';
import { IntermodalPrimaryModals } from './IntermodalPrimaryModals';
import { IntermodalSecondaryModals } from './IntermodalSecondaryModals';
import {
  CreateOrUpdateContainerPayload,
  CreateOrUpdateForeignUnitPayload,
  RegisterForeignBoxMovementPayload,
  CreateOrUpdateTeamCrewPayload,
  CreateOrUpdateDollyLinkPayload,
  ForeignUnitInterchangeDto,
} from './types';

interface IntermodalModalsProps {
  showContainerModal: boolean;
  setShowContainerModal: (show: boolean) => void;
  containerForm: CreateOrUpdateContainerPayload;
  setContainerForm: React.Dispatch<React.SetStateAction<CreateOrUpdateContainerPayload>>;
  handleContainerSubmit: (e: React.FormEvent) => Promise<void>;

  showForeignUnitModal: boolean;
  setShowForeignUnitModal: (show: boolean) => void;
  foreignUnitForm: CreateOrUpdateForeignUnitPayload;
  setForeignUnitForm: React.Dispatch<React.SetStateAction<CreateOrUpdateForeignUnitPayload>>;
  handleForeignUnitSubmit: (e: React.FormEvent) => Promise<void>;

  showMovementModal: boolean;
  setShowMovementModal: (show: boolean) => void;
  movementForm: RegisterForeignBoxMovementPayload;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterForeignBoxMovementPayload>>;
  handleMovementSubmit: (e: React.FormEvent) => Promise<void>;
  foreignUnits: ForeignUnitInterchangeDto[];

  showTeamCrewModal: boolean;
  setShowTeamCrewModal: (show: boolean) => void;
  teamCrewForm: CreateOrUpdateTeamCrewPayload;
  setTeamCrewForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTeamCrewPayload>>;
  handleTeamCrewSubmit: (e: React.FormEvent) => Promise<void>;

  showDollyModal: boolean;
  setShowDollyModal: (show: boolean) => void;
  dollyLinkForm: CreateOrUpdateDollyLinkPayload;
  setDollyLinkForm: React.Dispatch<React.SetStateAction<CreateOrUpdateDollyLinkPayload>>;
  handleDollyLinkSubmit: (e: React.FormEvent) => Promise<void>;
}

export const IntermodalModals: React.FC<IntermodalModalsProps> = (props) => {
  return (
    <>
      <IntermodalPrimaryModals
        showContainerModal={props.showContainerModal}
        setShowContainerModal={props.setShowContainerModal}
        containerForm={props.containerForm}
        setContainerForm={props.setContainerForm}
        handleContainerSubmit={props.handleContainerSubmit}
        showForeignUnitModal={props.showForeignUnitModal}
        setShowForeignUnitModal={props.setShowForeignUnitModal}
        foreignUnitForm={props.foreignUnitForm}
        setForeignUnitForm={props.setForeignUnitForm}
        handleForeignUnitSubmit={props.handleForeignUnitSubmit}
        showMovementModal={props.showMovementModal}
        setShowMovementModal={props.setShowMovementModal}
        movementForm={props.movementForm}
        setMovementForm={props.setMovementForm}
        handleMovementSubmit={props.handleMovementSubmit}
        foreignUnits={props.foreignUnits}
      />
      <IntermodalSecondaryModals
        showTeamCrewModal={props.showTeamCrewModal}
        setShowTeamCrewModal={props.setShowTeamCrewModal}
        teamCrewForm={props.teamCrewForm}
        setTeamCrewForm={props.setTeamCrewForm}
        handleTeamCrewSubmit={props.handleTeamCrewSubmit}
        showDollyModal={props.showDollyModal}
        setShowDollyModal={props.setShowDollyModal}
        dollyLinkForm={props.dollyLinkForm}
        setDollyLinkForm={props.setDollyLinkForm}
        handleDollyLinkSubmit={props.handleDollyLinkSubmit}
      />
    </>
  );
};
