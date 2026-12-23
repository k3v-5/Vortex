import React from 'react';
import {
  ElectronicAccountingAccountModal,
} from './ElectronicAccountingAccountModal';
import {
  ElectronicAccountingVoucherModal,
} from './ElectronicAccountingVoucherModal';
import {
  ElectronicAccountingVoucherDetailModal,
  ElectronicAccountingSatXmlModal,
} from './ElectronicAccountingXmlAndDetailModals';
import {
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  CreateElectronicAccountPayload,
  GenerateElectronicSatXmlPayload,
  VoucherFormState,
} from './types';

interface ModalsProps {
  isAccountModalOpen: boolean;
  setIsAccountModalOpen: (open: boolean) => void;
  isVoucherModalOpen: boolean;
  setIsVoucherModalOpen: (open: boolean) => void;
  isXmlModalOpen: boolean;
  setIsXmlModalOpen: (open: boolean) => void;
  selectedVoucherDetail: ElectronicJournalVoucherDto | null;
  setSelectedVoucherDetail: (voucher: ElectronicJournalVoucherDto | null) => void;
  accountForm: CreateElectronicAccountPayload;
  setAccountForm: React.Dispatch<React.SetStateAction<CreateElectronicAccountPayload>>;
  voucherForm: VoucherFormState;
  setVoucherForm: React.Dispatch<React.SetStateAction<VoucherFormState>>;
  xmlForm: GenerateElectronicSatXmlPayload;
  setXmlForm: React.Dispatch<React.SetStateAction<GenerateElectronicSatXmlPayload>>;
  accounts: ElectronicAccountDto[];
  fiscalYear: number;
  periodNumber: number;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;
  handleCreateVoucher: (e: React.FormEvent) => Promise<void>;
  handleGenerateSatXml: (e: React.FormEvent) => Promise<void>;
}

export const ElectronicAccountingModals: React.FC<ModalsProps> = ({
  isAccountModalOpen,
  setIsAccountModalOpen,
  isVoucherModalOpen,
  setIsVoucherModalOpen,
  isXmlModalOpen,
  setIsXmlModalOpen,
  selectedVoucherDetail,
  setSelectedVoucherDetail,
  accountForm,
  setAccountForm,
  voucherForm,
  setVoucherForm,
  xmlForm,
  setXmlForm,
  accounts,
  fiscalYear,
  periodNumber,
  handleCreateAccount,
  handleCreateVoucher,
  handleGenerateSatXml,
}) => {
  return (
    <>
      <ElectronicAccountingAccountModal
        isOpen={isAccountModalOpen}
        onClose={() => setIsAccountModalOpen(false)}
        accountForm={accountForm}
        setAccountForm={setAccountForm}
        onSubmit={handleCreateAccount}
      />

      <ElectronicAccountingVoucherModal
        isOpen={isVoucherModalOpen}
        onClose={() => setIsVoucherModalOpen(false)}
        voucherForm={voucherForm}
        setVoucherForm={setVoucherForm}
        accounts={accounts}
        onSubmit={handleCreateVoucher}
      />

      <ElectronicAccountingVoucherDetailModal
        selectedVoucherDetail={selectedVoucherDetail}
        onClose={() => setSelectedVoucherDetail(null)}
      />

      <ElectronicAccountingSatXmlModal
        isOpen={isXmlModalOpen}
        onClose={() => setIsXmlModalOpen(false)}
        xmlForm={xmlForm}
        setXmlForm={setXmlForm}
        fiscalYear={fiscalYear}
        periodNumber={periodNumber}
        onSubmit={handleGenerateSatXml}
      />
    </>
  );
};
