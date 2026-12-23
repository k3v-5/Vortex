import React from 'react';
import {
  ComputerModal,
  AccessoryModal,
  AssignModal,
  ReturnModal,
} from './ItAssetsPrimaryModals';
import {
  TokenModal,
  VehicleTechModal,
  InvoiceModal,
  VaultModal,
} from './ItAssetsSecondaryModals';
import {
  ComputerAssetDto,
  ComputerTypeDto,
  CreateComputerAssetRequest,
  CreateComputerAccessoryRequest,
  AssignComputerAssetRequest,
  ReturnComputerAssetRequest,
  ComputerAssignmentDto,
  InstallVehicleTechAccessoryRequest,
  CreateAssetInvoiceRecordRequest,
  RegisterVaultFileRequest,
} from '../../types/modular-engine';

interface ItAssetsModalsProps {
  // Primary modal flags & handlers
  showComputerModal: boolean;
  setShowComputerModal: (show: boolean) => void;
  computerForm: CreateComputerAssetRequest;
  setComputerForm: (form: CreateComputerAssetRequest) => void;
  handleCreateComputer: (e: React.FormEvent) => void;
  computerTypes: ComputerTypeDto[];

  showAccessoryModal: boolean;
  setShowAccessoryModal: (show: boolean) => void;
  accessoryForm: CreateComputerAccessoryRequest;
  setAccessoryForm: (form: CreateComputerAccessoryRequest) => void;
  handleCreateAccessory: (e: React.FormEvent) => void;

  showAssignModal: boolean;
  setShowAssignModal: (show: boolean) => void;
  assignForm: AssignComputerAssetRequest;
  setAssignForm: (form: AssignComputerAssetRequest) => void;
  handleAssignComputer: (e: React.FormEvent) => void;
  computers: ComputerAssetDto[];

  showReturnModal: boolean;
  setShowReturnModal: (show: boolean) => void;
  selectedAssignmentToReturn: ComputerAssignmentDto | null;
  returnForm: ReturnComputerAssetRequest;
  setReturnForm: (form: ReturnComputerAssetRequest) => void;
  handleReturnComputer: (e: React.FormEvent) => void;

  // Secondary modal flags & handlers
  showTokenModal: boolean;
  setShowTokenModal: (show: boolean) => void;
  tokenWorkerId: number;
  setTokenWorkerId: (val: number) => void;
  tokenPurpose: string;
  setTokenPurpose: (val: string) => void;
  handleGenerateSecurityToken: (e: React.FormEvent) => void;

  showVehicleTechModal: boolean;
  setShowVehicleTechModal: (show: boolean) => void;
  vehicleTechForm: InstallVehicleTechAccessoryRequest;
  setVehicleTechForm: (form: InstallVehicleTechAccessoryRequest) => void;
  handleInstallVehicleTech: (e: React.FormEvent) => void;

  showInvoiceModal: boolean;
  setShowInvoiceModal: (show: boolean) => void;
  invoiceForm: CreateAssetInvoiceRecordRequest;
  setInvoiceForm: (form: CreateAssetInvoiceRecordRequest) => void;
  handleCreateInvoice: (e: React.FormEvent) => void;

  showVaultModal: boolean;
  setShowVaultModal: (show: boolean) => void;
  vaultForm: RegisterVaultFileRequest;
  setVaultForm: (form: RegisterVaultFileRequest) => void;
  handleRegisterVaultFile: (e: React.FormEvent) => void;

  loading: boolean;
}

export const ItAssetsModals: React.FC<ItAssetsModalsProps> = ({
  showComputerModal,
  setShowComputerModal,
  computerForm,
  setComputerForm,
  handleCreateComputer,
  computerTypes,
  showAccessoryModal,
  setShowAccessoryModal,
  accessoryForm,
  setAccessoryForm,
  handleCreateAccessory,
  showAssignModal,
  setShowAssignModal,
  assignForm,
  setAssignForm,
  handleAssignComputer,
  computers,
  showReturnModal,
  setShowReturnModal,
  selectedAssignmentToReturn,
  returnForm,
  setReturnForm,
  handleReturnComputer,
  showTokenModal,
  setShowTokenModal,
  tokenWorkerId,
  setTokenWorkerId,
  tokenPurpose,
  setTokenPurpose,
  handleGenerateSecurityToken,
  showVehicleTechModal,
  setShowVehicleTechModal,
  vehicleTechForm,
  setVehicleTechForm,
  handleInstallVehicleTech,
  showInvoiceModal,
  setShowInvoiceModal,
  invoiceForm,
  setInvoiceForm,
  handleCreateInvoice,
  showVaultModal,
  setShowVaultModal,
  vaultForm,
  setVaultForm,
  handleRegisterVaultFile,
  loading,
}) => {
  return (
    <>
      <ComputerModal
        isOpen={showComputerModal}
        onClose={() => setShowComputerModal(false)}
        form={computerForm}
        setForm={setComputerForm}
        onSubmit={handleCreateComputer}
        computerTypes={computerTypes}
        loading={loading}
      />
      <AccessoryModal
        isOpen={showAccessoryModal}
        onClose={() => setShowAccessoryModal(false)}
        form={accessoryForm}
        setForm={setAccessoryForm}
        onSubmit={handleCreateAccessory}
        loading={loading}
      />
      <AssignModal
        isOpen={showAssignModal}
        onClose={() => setShowAssignModal(false)}
        form={assignForm}
        setForm={setAssignForm}
        onSubmit={handleAssignComputer}
        computers={computers}
        loading={loading}
      />
      <ReturnModal
        isOpen={showReturnModal}
        onClose={() => setShowReturnModal(false)}
        assignment={selectedAssignmentToReturn}
        form={returnForm}
        setForm={setReturnForm}
        onSubmit={handleReturnComputer}
        loading={loading}
      />
      <TokenModal
        isOpen={showTokenModal}
        onClose={() => setShowTokenModal(false)}
        workerId={tokenWorkerId}
        setWorkerId={setTokenWorkerId}
        purpose={tokenPurpose}
        setPurpose={setTokenPurpose}
        onSubmit={handleGenerateSecurityToken}
        loading={loading}
      />
      <VehicleTechModal
        isOpen={showVehicleTechModal}
        onClose={() => setShowVehicleTechModal(false)}
        form={vehicleTechForm}
        setForm={setVehicleTechForm}
        onSubmit={handleInstallVehicleTech}
        loading={loading}
      />
      <InvoiceModal
        isOpen={showInvoiceModal}
        onClose={() => setShowInvoiceModal(false)}
        form={invoiceForm}
        setForm={setInvoiceForm}
        onSubmit={handleCreateInvoice}
        loading={loading}
      />
      <VaultModal
        isOpen={showVaultModal}
        onClose={() => setShowVaultModal(false)}
        form={vaultForm}
        setForm={setVaultForm}
        onSubmit={handleRegisterVaultFile}
        loading={loading}
      />
    </>
  );
};
