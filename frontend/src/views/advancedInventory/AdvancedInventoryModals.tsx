import React from 'react';
import { AdvancedInventoryAuditAndTransferModals } from './AdvancedInventoryAuditAndTransferModals';
import { AdvancedInventoryUreaValuationKitModals } from './AdvancedInventoryUreaValuationKitModals';
import {
  CreatePhysicalInventoryAuditRequest,
  RecordPhysicalCountItemRequest,
  CreateStockTransferRequest,
  WarehouseStockTransferDto,
  DispatchUreaRequest,
  RunInventoryValuationRequest,
  CreateProductKitRequest,
} from '../../types/modular-engine';

interface AdvancedInventoryModalsProps {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  // Audit & Transfer
  isAuditModalOpen: boolean;
  setIsAuditModalOpen: (open: boolean) => void;
  auditForm: CreatePhysicalInventoryAuditRequest;
  setAuditForm: React.Dispatch<React.SetStateAction<CreatePhysicalInventoryAuditRequest>>;
  handleCreateAudit: (e: React.FormEvent) => Promise<void>;
  isCountModalOpen: boolean;
  setIsCountModalOpen: (open: boolean) => void;
  countForm: RecordPhysicalCountItemRequest;
  setCountForm: React.Dispatch<React.SetStateAction<RecordPhysicalCountItemRequest>>;
  handleRecordCount: (e: React.FormEvent) => Promise<void>;
  isTransferModalOpen: boolean;
  setIsTransferModalOpen: (open: boolean) => void;
  transferForm: CreateStockTransferRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<CreateStockTransferRequest>>;
  handleCreateTransfer: (e: React.FormEvent) => Promise<void>;
  isReceiveModalOpen: boolean;
  setIsReceiveModalOpen: (open: boolean) => void;
  selectedTransferToReceive: WarehouseStockTransferDto | null;
  receiveQuantity: number;
  setReceiveQuantity: (qty: number) => void;
  handleReceiveTransfer: (e: React.FormEvent) => Promise<void>;
  // Urea, Valuation, Kit
  isUreaModalOpen: boolean;
  setIsUreaModalOpen: (open: boolean) => void;
  ureaForm: DispatchUreaRequest;
  setUreaForm: React.Dispatch<React.SetStateAction<DispatchUreaRequest>>;
  handleDispatchUrea: (e: React.FormEvent) => Promise<void>;
  isValuationModalOpen: boolean;
  setIsValuationModalOpen: (open: boolean) => void;
  valuationForm: RunInventoryValuationRequest;
  setValuationForm: React.Dispatch<React.SetStateAction<RunInventoryValuationRequest>>;
  handleRunValuation: (e: React.FormEvent) => Promise<void>;
  isKitModalOpen: boolean;
  setIsKitModalOpen: (open: boolean) => void;
  kitForm: CreateProductKitRequest;
  setKitForm: React.Dispatch<React.SetStateAction<CreateProductKitRequest>>;
  handleCreateKit: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedInventoryModals: React.FC<AdvancedInventoryModalsProps> = (props) => {
  return (
    <>
      <AdvancedInventoryAuditAndTransferModals
        isSubmitting={props.isSubmitting}
        isAuditModalOpen={props.isAuditModalOpen}
        setIsAuditModalOpen={props.setIsAuditModalOpen}
        auditForm={props.auditForm}
        setAuditForm={props.setAuditForm}
        handleCreateAudit={props.handleCreateAudit}
        isCountModalOpen={props.isCountModalOpen}
        setIsCountModalOpen={props.setIsCountModalOpen}
        countForm={props.countForm}
        setCountForm={props.setCountForm}
        handleRecordCount={props.handleRecordCount}
        isTransferModalOpen={props.isTransferModalOpen}
        setIsTransferModalOpen={props.setIsTransferModalOpen}
        transferForm={props.transferForm}
        setTransferForm={props.setTransferForm}
        handleCreateTransfer={props.handleCreateTransfer}
        isReceiveModalOpen={props.isReceiveModalOpen}
        setIsReceiveModalOpen={props.setIsReceiveModalOpen}
        selectedTransferToReceive={props.selectedTransferToReceive}
        receiveQuantity={props.receiveQuantity}
        setReceiveQuantity={props.setReceiveQuantity}
        handleReceiveTransfer={props.handleReceiveTransfer}
      />
      <AdvancedInventoryUreaValuationKitModals
        selectedCompanyId={props.selectedCompanyId}
        isSubmitting={props.isSubmitting}
        modalError={props.modalError}
        onClearError={props.onClearError}
        isUreaModalOpen={props.isUreaModalOpen}
        setIsUreaModalOpen={props.setIsUreaModalOpen}
        ureaForm={props.ureaForm}
        setUreaForm={props.setUreaForm}
        handleDispatchUrea={props.handleDispatchUrea}
        isValuationModalOpen={props.isValuationModalOpen}
        setIsValuationModalOpen={props.setIsValuationModalOpen}
        valuationForm={props.valuationForm}
        setValuationForm={props.setValuationForm}
        handleRunValuation={props.handleRunValuation}
        isKitModalOpen={props.isKitModalOpen}
        setIsKitModalOpen={props.setIsKitModalOpen}
        kitForm={props.kitForm}
        setKitForm={props.setKitForm}
        handleCreateKit={props.handleCreateKit}
      />
    </>
  );
};
