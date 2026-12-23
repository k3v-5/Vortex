import React, { useState } from 'react';
import { api } from '../../api/client';
import {
  IssueMealVoucherDto,
  RedeemMealVoucherDto,
  CreateIndustrialDiningFacilityDto,
  GenerateCateringSettlementDto,
  ApproveCateringSettlementDto,
  CateringVendorSettlementResponseDto
} from './employeeDiningTypes';

interface UseEmployeeDiningOperationsParams {
  selectedCompanyId: number;
  onSuccess: () => void;
  setNotification: (notif: { message: string; type: 'success' | 'error' } | null) => void;
}

export function useEmployeeDiningOperations({
  selectedCompanyId,
  onSuccess,
  setNotification
}: UseEmployeeDiningOperationsParams) {
  const [showIssueModal, setShowIssueModal] = useState<boolean>(false);
  const [showRedeemModal, setShowRedeemModal] = useState<boolean>(false);
  const [showFacilityModal, setShowFacilityModal] = useState<boolean>(false);
  const [showSettlementModal, setShowSettlementModal] = useState<boolean>(false);
  const [showApproveModal, setShowApproveModal] = useState<boolean>(false);
  const [selectedSettlement, setSelectedSettlement] = useState<CateringVendorSettlementResponseDto | null>(null);

  const [issueForm, setIssueForm] = useState<IssueMealVoucherDto>({
    companyId: selectedCompanyId,
    employeeId: 0,
    employeeNumber: '',
    employeeFullName: '',
    jobPosition: '',
    isLongHaulDriver: true,
    diningFacilityId: 0,
    serviceType: 2,
    validDateUtc: new Date(Date.now() + 86400000).toISOString().split('T')[0],
    mealPrice: 0,
    rfidBadgeTag: '',
    notes: ''
  });

  const [redeemForm, setRedeemForm] = useState<RedeemMealVoucherDto>({
    qrSecurityToken: '',
    diningFacilityId: 0,
    redeemedFacilityName: '',
    notes: ''
  });

  const [facilityForm, setFacilityForm] = useState<CreateIndustrialDiningFacilityDto>({
    companyId: selectedCompanyId,
    facilityCode: '',
    facilityName: '',
    operatingYardLocation: '',
    seatingCapacity: 0,
    cateringVendorId: 0,
    cateringVendorName: '',
    cateringVendorRfc: '',
    contactPhone: '',
    notes: ''
  });

  const [settlementForm, setSettlementForm] = useState<GenerateCateringSettlementDto>({
    companyId: selectedCompanyId,
    diningFacilityId: 0,
    cateringVendorId: 0,
    cateringVendorName: '',
    fiscalYear: 2026,
    fiscalMonth: 4,
    totalMealsInvoicedByVendor: 0,
    vendorInvoicedAmount: 0,
    vendorInvoiceUuid: '',
    notes: ''
  });

  const [approveForm, setApproveForm] = useState<ApproveCateringSettlementDto>({
    settlementId: 0,
    approverUser: '',
    bankDisbursementReference: '',
    notes: ''
  });

  const handleIssueVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: IssueMealVoucherDto = {
        ...issueForm,
        companyId: selectedCompanyId,
        validDateUtc: new Date(issueForm.validDateUtc).toISOString()
      };
      const res = await api.issueDiningVoucher(payload);
      setNotification({
        message: `Cupón emitido exitosamente con folio ${res.voucherFolio} y token QR.`,
        type: 'success'
      });
      setShowIssueModal(false);
      onSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al emitir cupón: ${msg}`, type: 'error' });
    }
  };

  const handleRedeemVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.redeemDiningVoucher(redeemForm, selectedCompanyId);
      if (res.isFraudSuspect) {
        setNotification({
          message: `¡ALERTA DE FRAUDE! Vale canjeado con advertencia: ${res.fraudAlertReason}`,
          type: 'error'
        });
      } else {
        setNotification({
          message: `Vale canjeado correctamente con folio de consumo ${res.consumptionFolio}.`,
          type: 'success'
        });
      }
      setShowRedeemModal(false);
      setRedeemForm({ qrSecurityToken: '', diningFacilityId: 1, redeemedFacilityName: '', notes: '' });
      onSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al canjear vale: ${msg}`, type: 'error' });
    }
  };

  const handleCreateFacility = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.createDiningFacility({
        ...facilityForm,
        companyId: selectedCompanyId
      });
      setNotification({
        message: `Comedor industrial '${res.facilityName}' registrado con código ${res.facilityCode}.`,
        type: 'success'
      });
      setShowFacilityModal(false);
      onSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al registrar comedor: ${msg}`, type: 'error' });
    }
  };

  const handleGenerateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.generateCateringSettlement({
        ...settlementForm,
        companyId: selectedCompanyId
      });
      setNotification({
        message: `Expediente de conciliación ${res.settlementFolio} generado con estatus: ${res.status}.`,
        type: 'success'
      });
      setShowSettlementModal(false);
      onSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al generar conciliación: ${msg}`, type: 'error' });
    }
  };

  const handleApproveSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      const res = await api.approveCateringSettlement(selectedSettlement.id, approveForm, selectedCompanyId);
      setNotification({
        message: `Conciliación ${res.settlementFolio} autorizada con referencia bancaria ${res.bankDisbursementReference}.`,
        type: 'success'
      });
      setShowApproveModal(false);
      setSelectedSettlement(null);
      onSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al aprobar conciliación: ${msg}`, type: 'error' });
    }
  };

  const openApproveModal = (s: CateringVendorSettlementResponseDto) => {
    setSelectedSettlement(s);
    setApproveForm(prev => ({ ...prev, settlementId: s.id }));
    setShowApproveModal(true);
  };

  return {
    showIssueModal,
    setShowIssueModal,
    showRedeemModal,
    setShowRedeemModal,
    showFacilityModal,
    setShowFacilityModal,
    showSettlementModal,
    setShowSettlementModal,
    showApproveModal,
    setShowApproveModal,
    selectedSettlement,
    setSelectedSettlement,
    issueForm,
    setIssueForm,
    redeemForm,
    setRedeemForm,
    facilityForm,
    setFacilityForm,
    settlementForm,
    setSettlementForm,
    approveForm,
    setApproveForm,
    handleIssueVoucher,
    handleRedeemVoucher,
    handleCreateFacility,
    handleGenerateSettlement,
    handleApproveSettlement,
    openApproveModal
  };
}
