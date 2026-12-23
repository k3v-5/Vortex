import React from 'react';
import { VerificationAndSmartWayModals } from './VerificationAndSmartWayModals';
import { CarbonAndOffsetModals } from './CarbonAndOffsetModals';
import type {
  CreateEnvironmentalVerificationDto,
  CreateSmartWayAssessmentDto,
  CalculateTripCarbonFootprintDto,
  CreateEnvironmentalInsuranceOffsetDto,
} from '../../types/modular-engine';

interface EnvironmentalEmissionsModalsProps {
  showCreateVerifModal: boolean;
  onCloseVerifModal: () => void;
  verifForm: CreateEnvironmentalVerificationDto;
  setVerifForm: React.Dispatch<React.SetStateAction<CreateEnvironmentalVerificationDto>>;
  onSubmitVerif: (e: React.FormEvent) => Promise<void>;

  showCreateSmartWayModal: boolean;
  onCloseSmartWayModal: () => void;
  smartWayForm: CreateSmartWayAssessmentDto;
  setSmartWayForm: React.Dispatch<React.SetStateAction<CreateSmartWayAssessmentDto>>;
  onSubmitSmartWay: (e: React.FormEvent) => Promise<void>;

  showCarbonModal: boolean;
  onCloseCarbonModal: () => void;
  carbonForm: CalculateTripCarbonFootprintDto;
  setCarbonForm: React.Dispatch<React.SetStateAction<CalculateTripCarbonFootprintDto>>;
  onSubmitCarbon: (e: React.FormEvent) => Promise<void>;

  showOffsetModal: boolean;
  onCloseOffsetModal: () => void;
  offsetForm: CreateEnvironmentalInsuranceOffsetDto;
  setOffsetForm: React.Dispatch<React.SetStateAction<CreateEnvironmentalInsuranceOffsetDto>>;
  onSubmitOffset: (e: React.FormEvent) => Promise<void>;
}

export const EnvironmentalEmissionsModals: React.FC<EnvironmentalEmissionsModalsProps> = (props) => (
  <>
    <VerificationAndSmartWayModals
      showCreateVerifModal={props.showCreateVerifModal}
      onCloseVerifModal={props.onCloseVerifModal}
      verifForm={props.verifForm}
      setVerifForm={props.setVerifForm}
      onSubmitVerif={props.onSubmitVerif}
      showCreateSmartWayModal={props.showCreateSmartWayModal}
      onCloseSmartWayModal={props.onCloseSmartWayModal}
      smartWayForm={props.smartWayForm}
      setSmartWayForm={props.setSmartWayForm}
      onSubmitSmartWay={props.onSubmitSmartWay}
    />
    <CarbonAndOffsetModals
      showCarbonModal={props.showCarbonModal}
      onCloseCarbonModal={props.onCloseCarbonModal}
      carbonForm={props.carbonForm}
      setCarbonForm={props.setCarbonForm}
      onSubmitCarbon={props.onSubmitCarbon}
      showOffsetModal={props.showOffsetModal}
      onCloseOffsetModal={props.onCloseOffsetModal}
      offsetForm={props.offsetForm}
      setOffsetForm={props.setOffsetForm}
      onSubmitOffset={props.onSubmitOffset}
    />
  </>
);
