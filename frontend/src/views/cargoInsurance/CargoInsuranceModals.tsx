import React from 'react';
import { CargoInsurancePolicyAndIncidentModals } from './CargoInsurancePolicyAndIncidentModals';
import { CargoInsuranceClaimAndRecoveryModals } from './CargoInsuranceClaimAndRecoveryModals';
import {
  CreateVehicleCargoInsurancePolicyDto,
  CreateAccidentSiniestroRecordDto,
  RegisterAdjusterAssessmentDto,
  CreateCargoDamageClaimRecordDto,
  RegisterIndemnificationRecoveryDto,
} from '../../types/modular-engine';

interface CargoInsuranceModalsProps {
  isPolicyModalOpen: boolean;
  setIsPolicyModalOpen: (open: boolean) => void;
  newPolicy: CreateVehicleCargoInsurancePolicyDto;
  setNewPolicy: React.Dispatch<React.SetStateAction<CreateVehicleCargoInsurancePolicyDto>>;
  handleCreatePolicy: () => void;

  isSiniestroModalOpen: boolean;
  setIsSiniestroModalOpen: (open: boolean) => void;
  newSiniestro: CreateAccidentSiniestroRecordDto;
  setNewSiniestro: React.Dispatch<React.SetStateAction<CreateAccidentSiniestroRecordDto>>;
  handleCreateSiniestro: () => void;

  isAssessmentModalOpen: boolean;
  setIsAssessmentModalOpen: (open: boolean) => void;
  selectedSiniestroId: number | null;
  newAssessment: RegisterAdjusterAssessmentDto;
  setNewAssessment: React.Dispatch<React.SetStateAction<RegisterAdjusterAssessmentDto>>;
  handleRegisterAssessment: () => void;

  isClaimModalOpen: boolean;
  setIsClaimModalOpen: (open: boolean) => void;
  newClaim: CreateCargoDamageClaimRecordDto;
  setNewClaim: React.Dispatch<React.SetStateAction<CreateCargoDamageClaimRecordDto>>;
  handleCreateClaim: () => void;

  isRecoveryModalOpen: boolean;
  setIsRecoveryModalOpen: (open: boolean) => void;
  newRecovery: RegisterIndemnificationRecoveryDto;
  setNewRecovery: React.Dispatch<React.SetStateAction<RegisterIndemnificationRecoveryDto>>;
  handleRegisterRecovery: () => void;

  loading: boolean;
}

export const CargoInsuranceModals: React.FC<CargoInsuranceModalsProps> = (props) => {
  return (
    <>
      <CargoInsurancePolicyAndIncidentModals
        isPolicyModalOpen={props.isPolicyModalOpen}
        setIsPolicyModalOpen={props.setIsPolicyModalOpen}
        newPolicy={props.newPolicy}
        setNewPolicy={props.setNewPolicy}
        handleCreatePolicy={props.handleCreatePolicy}
        isSiniestroModalOpen={props.isSiniestroModalOpen}
        setIsSiniestroModalOpen={props.setIsSiniestroModalOpen}
        newSiniestro={props.newSiniestro}
        setNewSiniestro={props.setNewSiniestro}
        handleCreateSiniestro={props.handleCreateSiniestro}
        isAssessmentModalOpen={props.isAssessmentModalOpen}
        setIsAssessmentModalOpen={props.setIsAssessmentModalOpen}
        selectedSiniestroId={props.selectedSiniestroId}
        newAssessment={props.newAssessment}
        setNewAssessment={props.setNewAssessment}
        handleRegisterAssessment={props.handleRegisterAssessment}
        loading={props.loading}
      />
      <CargoInsuranceClaimAndRecoveryModals
        isClaimModalOpen={props.isClaimModalOpen}
        setIsClaimModalOpen={props.setIsClaimModalOpen}
        newClaim={props.newClaim}
        setNewClaim={props.setNewClaim}
        handleCreateClaim={props.handleCreateClaim}
        isRecoveryModalOpen={props.isRecoveryModalOpen}
        setIsRecoveryModalOpen={props.setIsRecoveryModalOpen}
        newRecovery={props.newRecovery}
        setNewRecovery={props.setNewRecovery}
        handleRegisterRecovery={props.handleRegisterRecovery}
        loading={props.loading}
      />
    </>
  );
};
