import React from 'react';
import {
  IssueMealVoucherDto,
  RedeemMealVoucherDto,
  CreateIndustrialDiningFacilityDto,
  GenerateCateringSettlementDto,
  ApproveCateringSettlementDto,
  IndustrialDiningFacilityResponseDto,
  CateringVendorSettlementResponseDto
} from './employeeDiningTypes';
import { EmployeeDiningVoucherModals } from './EmployeeDiningVoucherModals';
import { EmployeeDiningFacilitySettlementModals } from './EmployeeDiningFacilitySettlementModals';

interface EmployeeDiningModalsProps {
  showIssueModal: boolean;
  setShowIssueModal: (show: boolean) => void;
  showRedeemModal: boolean;
  setShowRedeemModal: (show: boolean) => void;
  showFacilityModal: boolean;
  setShowFacilityModal: (show: boolean) => void;
  showSettlementModal: boolean;
  setShowSettlementModal: (show: boolean) => void;
  showApproveModal: boolean;
  setShowApproveModal: (show: boolean) => void;
  selectedSettlement: CateringVendorSettlementResponseDto | null;
  facilities: IndustrialDiningFacilityResponseDto[];
  issueForm: IssueMealVoucherDto;
  setIssueForm: React.Dispatch<React.SetStateAction<IssueMealVoucherDto>>;
  redeemForm: RedeemMealVoucherDto;
  setRedeemForm: React.Dispatch<React.SetStateAction<RedeemMealVoucherDto>>;
  facilityForm: CreateIndustrialDiningFacilityDto;
  setFacilityForm: React.Dispatch<React.SetStateAction<CreateIndustrialDiningFacilityDto>>;
  settlementForm: GenerateCateringSettlementDto;
  setSettlementForm: React.Dispatch<React.SetStateAction<GenerateCateringSettlementDto>>;
  approveForm: ApproveCateringSettlementDto;
  setApproveForm: React.Dispatch<React.SetStateAction<ApproveCateringSettlementDto>>;
  handleIssueVoucher: (e: React.FormEvent) => Promise<void>;
  handleRedeemVoucher: (e: React.FormEvent) => Promise<void>;
  handleCreateFacility: (e: React.FormEvent) => Promise<void>;
  handleGenerateSettlement: (e: React.FormEvent) => Promise<void>;
  handleApproveSettlement: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeDiningModals: React.FC<EmployeeDiningModalsProps> = (props) => {
  return (
    <>
      <EmployeeDiningVoucherModals
        showIssueModal={props.showIssueModal}
        setShowIssueModal={props.setShowIssueModal}
        showRedeemModal={props.showRedeemModal}
        setShowRedeemModal={props.setShowRedeemModal}
        facilities={props.facilities}
        issueForm={props.issueForm}
        setIssueForm={props.setIssueForm}
        redeemForm={props.redeemForm}
        setRedeemForm={props.setRedeemForm}
        handleIssueVoucher={props.handleIssueVoucher}
        handleRedeemVoucher={props.handleRedeemVoucher}
      />
      <EmployeeDiningFacilitySettlementModals
        showFacilityModal={props.showFacilityModal}
        setShowFacilityModal={props.setShowFacilityModal}
        showSettlementModal={props.showSettlementModal}
        setShowSettlementModal={props.setShowSettlementModal}
        showApproveModal={props.showApproveModal}
        setShowApproveModal={props.setShowApproveModal}
        selectedSettlement={props.selectedSettlement}
        facilityForm={props.facilityForm}
        setFacilityForm={props.setFacilityForm}
        settlementForm={props.settlementForm}
        setSettlementForm={props.setSettlementForm}
        approveForm={props.approveForm}
        setApproveForm={props.setApproveForm}
        handleCreateFacility={props.handleCreateFacility}
        handleGenerateSettlement={props.handleGenerateSettlement}
        handleApproveSettlement={props.handleApproveSettlement}
      />
    </>
  );
};
