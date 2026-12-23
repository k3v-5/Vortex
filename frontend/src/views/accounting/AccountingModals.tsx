import React from 'react';
import { AccountingVoucherModal } from './AccountingVoucherModal';
import { AccountingPeriodAndAccountModals } from './AccountingPeriodAndAccountModals';
import {
  CreateAccountingVoucherPayload,
  CreateChartOfAccountPayload,
  ClosePeriodPayload,
  ReopenPeriodPayload,
} from '../../types/modular-engine';

interface AccountingModalsProps {
  showVoucherModal: boolean;
  setShowVoucherModal: (v: boolean) => void;
  voucherPayload: CreateAccountingVoucherPayload;
  setVoucherPayload: React.Dispatch<React.SetStateAction<CreateAccountingVoucherPayload>>;
  supportType: string;
  setSupportType: (val: string) => void;
  supportUuid: string;
  setSupportUuid: (val: string) => void;
  supportRfc: string;
  setSupportRfc: (val: string) => void;
  supportAmount: number;
  setSupportAmount: (val: number) => void;
  sourceBank: string;
  setSourceBank: (val: string) => void;
  sourceAccount: string;
  setSourceAccount: (val: string) => void;
  targetBank: string;
  setTargetBank: (val: string) => void;
  targetAccount: string;
  setTargetAccount: (val: string) => void;
  beneficiaryName: string;
  setBeneficiaryName: (val: string) => void;
  handleCreateVoucher: (e: React.FormEvent) => void;

  showAccountModal: boolean;
  setShowAccountModal: (v: boolean) => void;
  accountPayload: CreateChartOfAccountPayload;
  setAccountPayload: React.Dispatch<React.SetStateAction<CreateChartOfAccountPayload>>;
  handleCreateAccount: (e: React.FormEvent) => void;

  showCloseModal: boolean;
  setShowCloseModal: (v: boolean) => void;
  closePayload: ClosePeriodPayload;
  setClosePayload: React.Dispatch<React.SetStateAction<ClosePeriodPayload>>;
  handleClosePeriod: (e: React.FormEvent) => void;

  showReopenModal: boolean;
  setShowReopenModal: (v: boolean) => void;
  reopenPayload: ReopenPeriodPayload;
  setReopenPayload: React.Dispatch<React.SetStateAction<ReopenPeriodPayload>>;
  reopenUserRole: string;
  setReopenUserRole: (val: string) => void;
  handleReopenPeriod: (e: React.FormEvent) => void;
}

export const AccountingModals: React.FC<AccountingModalsProps> = (props) => {
  return (
    <>
      <AccountingVoucherModal
        isOpen={props.showVoucherModal}
        onClose={() => props.setShowVoucherModal(false)}
        onSubmit={props.handleCreateVoucher}
        voucherPayload={props.voucherPayload}
        setVoucherPayload={props.setVoucherPayload}
        supportType={props.supportType}
        setSupportType={props.setSupportType}
        supportUuid={props.supportUuid}
        setSupportUuid={props.setSupportUuid}
        supportRfc={props.supportRfc}
        setSupportRfc={props.setSupportRfc}
        supportAmount={props.supportAmount}
        setSupportAmount={props.setSupportAmount}
        sourceBank={props.sourceBank}
        setSourceBank={props.setSourceBank}
        sourceAccount={props.sourceAccount}
        setSourceAccount={props.setSourceAccount}
        targetBank={props.targetBank}
        setTargetBank={props.setTargetBank}
        targetAccount={props.targetAccount}
        setTargetAccount={props.setTargetAccount}
        beneficiaryName={props.beneficiaryName}
        setBeneficiaryName={props.setBeneficiaryName}
      />

      <AccountingPeriodAndAccountModals
        showAccountModal={props.showAccountModal}
        setShowAccountModal={props.setShowAccountModal}
        accountPayload={props.accountPayload}
        setAccountPayload={props.setAccountPayload}
        handleCreateAccount={props.handleCreateAccount}
        showCloseModal={props.showCloseModal}
        setShowCloseModal={props.setShowCloseModal}
        closePayload={props.closePayload}
        setClosePayload={props.setClosePayload}
        handleClosePeriod={props.handleClosePeriod}
        showReopenModal={props.showReopenModal}
        setShowReopenModal={props.setShowReopenModal}
        reopenPayload={props.reopenPayload}
        setReopenPayload={props.setReopenPayload}
        reopenUserRole={props.reopenUserRole}
        setReopenUserRole={props.setReopenUserRole}
        handleReopenPeriod={props.handleReopenPeriod}
      />
    </>
  );
};
