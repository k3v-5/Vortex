import { VaultModal, IssueCopyModal, GrantPermModal } from './IsoQualityPrimaryModals';
import { EstimateModal, VolumetricModal, LocationModal } from './IsoQualitySecondaryModals';
import type {
  CreateArchiveLocationPayload,
  IssueUncontrolledCopyPayload,
  GrantDocumentPermissionPayload,
  EstimateDeliveryDatePayload,
  CreateVolumetricParameterPayload,
  CreateDeliveryLocationQualityPayload,
} from '../../types/modular-engine';

interface IsoQualityModalsProps {
  showNewVaultModal: boolean;
  setShowNewVaultModal: (show: boolean) => void;
  vaultForm: CreateArchiveLocationPayload;
  setVaultForm: (form: CreateArchiveLocationPayload) => void;
  handleCreateVault: (e: React.FormEvent) => Promise<void>;

  showIssueCopyModal: boolean;
  setShowIssueCopyModal: (show: boolean) => void;
  copyForm: IssueUncontrolledCopyPayload;
  setCopyForm: (form: IssueUncontrolledCopyPayload) => void;
  handleIssueCopy: (e: React.FormEvent) => Promise<void>;

  showGrantPermModal: boolean;
  setShowGrantPermModal: (show: boolean) => void;
  permForm: GrantDocumentPermissionPayload;
  setPermForm: (form: GrantDocumentPermissionPayload) => void;
  handleGrantPermission: (e: React.FormEvent) => Promise<void>;

  showEstimateModal: boolean;
  setShowEstimateModal: (show: boolean) => void;
  estimateForm: EstimateDeliveryDatePayload;
  setEstimateForm: (form: EstimateDeliveryDatePayload) => void;
  handleEstimateDelivery: (e: React.FormEvent) => Promise<void>;

  showVolumetricModal: boolean;
  setShowVolumetricModal: (show: boolean) => void;
  volumetricForm: CreateVolumetricParameterPayload;
  setVolumetricForm: (form: CreateVolumetricParameterPayload) => void;
  handleCreateVolumetricParam: (e: React.FormEvent) => Promise<void>;

  showLocationModal: boolean;
  setShowLocationModal: (show: boolean) => void;
  locationForm: CreateDeliveryLocationQualityPayload;
  setLocationForm: (form: CreateDeliveryLocationQualityPayload) => void;
  handleCreateLocation: (e: React.FormEvent) => Promise<void>;
}

export function IsoQualityModals(props: IsoQualityModalsProps) {
  return (
    <>
      <VaultModal
        isOpen={props.showNewVaultModal}
        onClose={() => props.setShowNewVaultModal(false)}
        form={props.vaultForm}
        onChange={props.setVaultForm}
        onSubmit={props.handleCreateVault}
      />
      <IssueCopyModal
        isOpen={props.showIssueCopyModal}
        onClose={() => props.setShowIssueCopyModal(false)}
        form={props.copyForm}
        onChange={props.setCopyForm}
        onSubmit={props.handleIssueCopy}
      />
      <GrantPermModal
        isOpen={props.showGrantPermModal}
        onClose={() => props.setShowGrantPermModal(false)}
        form={props.permForm}
        onChange={props.setPermForm}
        onSubmit={props.handleGrantPermission}
      />
      <EstimateModal
        isOpen={props.showEstimateModal}
        onClose={() => props.setShowEstimateModal(false)}
        form={props.estimateForm}
        onChange={props.setEstimateForm}
        onSubmit={props.handleEstimateDelivery}
      />
      <VolumetricModal
        isOpen={props.showVolumetricModal}
        onClose={() => props.setShowVolumetricModal(false)}
        form={props.volumetricForm}
        onChange={props.setVolumetricForm}
        onSubmit={props.handleCreateVolumetricParam}
      />
      <LocationModal
        isOpen={props.showLocationModal}
        onClose={() => props.setShowLocationModal(false)}
        form={props.locationForm}
        onChange={props.setLocationForm}
        onSubmit={props.handleCreateLocation}
      />
    </>
  );
}
