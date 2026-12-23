import { useState } from 'react';
import type {
  CreateExtraordinaryExpenseDto,
  CreateManeuverVoucherDto,
  CreateManeuverReconciliationDto,
  ExtraordinaryExpenseDto,
} from './types';

export const useExtraordinaryExpensesForms = (selectedCompanyId: number, actorName: string) => {
  const [showNewExpenseModal, setShowNewExpenseModal] = useState<boolean>(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [showNewVoucherModal, setShowNewVoucherModal] = useState<boolean>(false);
  const [showGenerateReceiptModal, setShowGenerateReceiptModal] = useState<boolean>(false);
  const [showNewReconciliationModal, setShowNewReconciliationModal] = useState<boolean>(false);
  const [showExpenseDetailModal, setShowExpenseDetailModal] = useState<boolean>(false);

  const [expenseToAuthorize, setExpenseToAuthorize] = useState<ExtraordinaryExpenseDto | null>(null);
  const [authApproved, setAuthApproved] = useState<boolean>(true);
  const [authNotes, setAuthNotes] = useState<string>('');
  const [selectedExpenseDetail, setSelectedExpenseDetail] = useState<ExtraordinaryExpenseDto | null>(null);

  const [selectedDriverForReceipt, setSelectedDriverForReceipt] = useState<string>('');
  const [receiptNotes, setReceiptNotes] = useState<string>('');

  const [newExpenseForm, setNewExpenseForm] = useState<CreateExtraordinaryExpenseDto>({
    companyId: selectedCompanyId,
    conceptId: 0,
    conceptName: '',
    driverEmployeeId: 0,
    driverFullName: '',
    tractorUnitCode: '',
    tripFolio: '',
    amount: 0,
    expenseDateUtc: new Date().toISOString().split('T')[0],
    notes: '',
    expenseType: 1,
    proofTicketReference: '',
  });

  const [newVoucherForm, setNewVoucherForm] = useState<CreateManeuverVoucherDto>({
    companyId: selectedCompanyId,
    vendorId: 0,
    vendorName: '',
    relatedToTrip: true,
    tripFolio: '',
    tractorUnitCode: '',
    driverEmployeeId: 0,
    driverFullName: '',
    voucherDateUtc: new Date().toISOString().split('T')[0],
    amount: 0,
    comments: '',
    baseLocationCode: '',
  });

  const [newReconciliationForm, setNewReconciliationForm] = useState<CreateManeuverReconciliationDto>({
    companyId: selectedCompanyId,
    vendorInvoiceId: 0,
    invoiceFolio: '',
    invoiceFiscalUuid: '',
    vendorId: 0,
    vendorName: '',
    maneuverVoucherId: 0,
    maneuverVoucherFolio: '',
    invoiceTotalAmount: 0,
    voucherAmount: 0,
    reconciledAmount: 0,
    reconciledByUser: actorName,
    notes: '',
  });

  return {
    showNewExpenseModal,
    setShowNewExpenseModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    showNewVoucherModal,
    setShowNewVoucherModal,
    showGenerateReceiptModal,
    setShowGenerateReceiptModal,
    showNewReconciliationModal,
    setShowNewReconciliationModal,
    showExpenseDetailModal,
    setShowExpenseDetailModal,
    expenseToAuthorize,
    setExpenseToAuthorize,
    authApproved,
    setAuthApproved,
    authNotes,
    setAuthNotes,
    selectedExpenseDetail,
    setSelectedExpenseDetail,
    selectedDriverForReceipt,
    setSelectedDriverForReceipt,
    receiptNotes,
    setReceiptNotes,
    newExpenseForm,
    setNewExpenseForm,
    newVoucherForm,
    setNewVoucherForm,
    newReconciliationForm,
    setNewReconciliationForm,
  };
};
