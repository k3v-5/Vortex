import React from 'react';
import {
  PayrollEngineReceiptDto,
  PayrollPeriodType,
} from '../../types/modular-engine';
import { PayrollPeriodAndAuthorizeModals } from './PayrollPeriodAndAuthorizeModals';
import { PayrollReceiptCalculationModal } from './PayrollReceiptCalculationModal';
import { PayrollReceiptDetailModal } from './PayrollReceiptDetailModal';

export interface PayrollManagementModalsProps {
  showNewPeriodModal: boolean;
  setShowNewPeriodModal: (show: boolean) => void;
  newPeriodCode: string;
  setNewPeriodCode: (val: string) => void;
  newPeriodYear: number;
  setNewPeriodYear: (val: number) => void;
  newPeriodNumber: number;
  setNewPeriodNumber: (val: number) => void;
  newPeriodType: PayrollPeriodType;
  setNewPeriodType: (val: PayrollPeriodType) => void;
  newPeriodStart: string;
  setNewPeriodStart: (val: string) => void;
  newPeriodEnd: string;
  setNewPeriodEnd: (val: string) => void;
  newPeriodPayment: string;
  setNewPeriodPayment: (val: string) => void;
  newPeriodNotes: string;
  setNewPeriodNotes: (val: string) => void;
  handleCreatePeriod: (e: React.FormEvent) => void;

  showAuthorizeModal: boolean;
  setShowAuthorizeModal: (show: boolean) => void;
  authFirstUser: string;
  setAuthFirstUser: (val: string) => void;
  authSecondUser: string;
  setAuthSecondUser: (val: string) => void;
  handleAuthorizePeriod: (e: React.FormEvent) => void;

  showNewReceiptModal: boolean;
  setShowNewReceiptModal: (show: boolean) => void;
  recEmpNumber: string;
  setRecEmpNumber: (val: string) => void;
  recEmpName: string;
  setRecEmpName: (val: string) => void;
  recEmpRfc: string;
  setRecEmpRfc: (val: string) => void;
  recEmpCurp: string;
  setRecEmpCurp: (val: string) => void;
  recEmpNss: string;
  setRecEmpNss: (val: string) => void;
  recPosition: string;
  setRecPosition: (val: string) => void;
  recDepartment: string;
  setRecDepartment: (val: string) => void;
  recDailySalary: number;
  setRecDailySalary: (val: number) => void;
  recSeniority: number;
  setRecSeniority: (val: number) => void;
  recDaysWorked: number;
  setRecDaysWorked: (val: number) => void;
  recBonuses: number;
  setRecBonuses: (val: number) => void;
  recOvertime: number;
  setRecOvertime: (val: number) => void;
  recDeductions: number;
  setRecDeductions: (val: number) => void;
  recBank: string;
  setRecBank: (val: string) => void;
  recClabe: string;
  setRecClabe: (val: string) => void;
  handleCreateReceipt: (e: React.FormEvent) => void;

  selectedReceiptDetail: PayrollEngineReceiptDto | null;
  setSelectedReceiptDetail: (receipt: PayrollEngineReceiptDto | null) => void;
}

export const PayrollManagementModals: React.FC<PayrollManagementModalsProps> = (props) => {
  return (
    <>
      <PayrollPeriodAndAuthorizeModals
        showNewPeriodModal={props.showNewPeriodModal}
        setShowNewPeriodModal={props.setShowNewPeriodModal}
        newPeriodCode={props.newPeriodCode}
        setNewPeriodCode={props.setNewPeriodCode}
        newPeriodYear={props.newPeriodYear}
        setNewPeriodYear={props.setNewPeriodYear}
        newPeriodNumber={props.newPeriodNumber}
        setNewPeriodNumber={props.setNewPeriodNumber}
        newPeriodType={props.newPeriodType}
        setNewPeriodType={props.setNewPeriodType}
        newPeriodStart={props.newPeriodStart}
        setNewPeriodStart={props.setNewPeriodStart}
        newPeriodEnd={props.newPeriodEnd}
        setNewPeriodEnd={props.setNewPeriodEnd}
        newPeriodPayment={props.newPeriodPayment}
        setNewPeriodPayment={props.setNewPeriodPayment}
        newPeriodNotes={props.newPeriodNotes}
        setNewPeriodNotes={props.setNewPeriodNotes}
        handleCreatePeriod={props.handleCreatePeriod}
        showAuthorizeModal={props.showAuthorizeModal}
        setShowAuthorizeModal={props.setShowAuthorizeModal}
        authFirstUser={props.authFirstUser}
        setAuthFirstUser={props.setAuthFirstUser}
        authSecondUser={props.authSecondUser}
        setAuthSecondUser={props.setAuthSecondUser}
        handleAuthorizePeriod={props.handleAuthorizePeriod}
      />
      <PayrollReceiptCalculationModal
        showNewReceiptModal={props.showNewReceiptModal}
        setShowNewReceiptModal={props.setShowNewReceiptModal}
        recEmpNumber={props.recEmpNumber}
        setRecEmpNumber={props.setRecEmpNumber}
        recEmpName={props.recEmpName}
        setRecEmpName={props.setRecEmpName}
        recEmpRfc={props.recEmpRfc}
        setRecEmpRfc={props.setRecEmpRfc}
        recEmpCurp={props.recEmpCurp}
        setRecEmpCurp={props.setRecEmpCurp}
        recEmpNss={props.recEmpNss}
        setRecEmpNss={props.setRecEmpNss}
        recPosition={props.recPosition}
        setRecPosition={props.setRecPosition}
        recDepartment={props.recDepartment}
        setRecDepartment={props.setRecDepartment}
        recDailySalary={props.recDailySalary}
        setRecDailySalary={props.setRecDailySalary}
        recSeniority={props.recSeniority}
        setRecSeniority={props.setRecSeniority}
        recDaysWorked={props.recDaysWorked}
        setRecDaysWorked={props.setRecDaysWorked}
        recBonuses={props.recBonuses}
        setRecBonuses={props.setRecBonuses}
        recOvertime={props.recOvertime}
        setRecOvertime={props.setRecOvertime}
        recDeductions={props.recDeductions}
        setRecDeductions={props.setRecDeductions}
        recBank={props.recBank}
        setRecBank={props.setRecBank}
        recClabe={props.recClabe}
        setRecClabe={props.setRecClabe}
        handleCreateReceipt={props.handleCreateReceipt}
      />
      <PayrollReceiptDetailModal
        selectedReceiptDetail={props.selectedReceiptDetail}
        onClose={() => props.setSelectedReceiptDetail(null)}
      />
    </>
  );
};
