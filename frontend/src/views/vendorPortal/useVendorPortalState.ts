import { useState } from 'react';
import {
  CreateVendorPortalAccountPayload,
  UploadComplianceDocumentPayload,
  DockAppointmentDto,
  ScheduleDockAppointmentPayload,
  VendorPreInvoiceSubmissionDto,
  SubmitPreInvoicePayload,
  AddSubmissionObservationPayload,
  VendorPortalDashboardSummaryDto,
  VendorComplianceEvaluationResultDto,
} from '../../types/modular-engine';

export type VendorPortalTabKey = 'docks' | 'preinvoices' | 'compliance' | 'accounts';

export interface VendorPortalNotification {
  type: 'success' | 'error' | 'info';
  message: string;
}

export const useVendorPortalState = (companyId: number) => {
  const [activeTab, setActiveTab] = useState<VendorPortalTabKey>('docks');
  const [loading, setLoading] = useState<boolean>(true);
  const [notification, setNotification] = useState<VendorPortalNotification | null>(null);

  const [dashboard, setDashboard] = useState<VendorPortalDashboardSummaryDto | null>(null);
  const [appointments, setAppointments] = useState<DockAppointmentDto[]>([]);
  const [showAppointmentModal, setShowAppointmentModal] = useState<boolean>(false);
  const [appointmentPayload, setAppointmentPayload] = useState<ScheduleDockAppointmentPayload>({
    companyId,
    yardLocationId: 0,
    vendorId: 0,
    appointmentType: '',
    scheduledStartUtc: new Date().toISOString().substring(0, 16),
    scheduledEndUtc: new Date(Date.now() + 60 * 60 * 1000).toISOString().substring(0, 16),
    assignedDockDoor: '',
    vehiclePlates: '',
    driverName: '',
    driverPhone: '',
    cargoDescription: '',
    palletsOrPackagesCount: 0,
    remarks: '',
  });

  const [preInvoices, setPreInvoices] = useState<VendorPreInvoiceSubmissionDto[]>([]);
  const [showPreInvoiceModal, setShowPreInvoiceModal] = useState<boolean>(false);
  const [preInvoicePayload, setPreInvoicePayload] = useState<SubmitPreInvoicePayload>({
    companyId,
    vendorId: 0,
    uuid: '',
    serie: 'FAC',
    folioFactura: '',
    invoiceDateUtc: new Date().toISOString().substring(0, 10),
    subtotal: 0,
    taxAmount: 0,
    retainedTaxAmount: 0,
    total: 0,
    currency: 'MXN',
    xmlContent: '',
    pdfUrl: '',
    podEvidenceUrl: '',
  });

  const [selectedSubmissionForObs, setSelectedSubmissionForObs] =
    useState<VendorPreInvoiceSubmissionDto | null>(null);
  const [observationPayload, setObservationPayload] = useState<AddSubmissionObservationPayload>({
    submissionId: 0,
    subject: '',
    comment: '',
    isInternalOnly: false,
    createdByRole: 'AUDITOR_CXP',
  });

  const [complianceStatus, setComplianceStatus] =
    useState<VendorComplianceEvaluationResultDto | null>(null);
  const [showUploadDocModal, setShowUploadDocModal] = useState<boolean>(false);
  const [docPayload, setDocPayload] = useState<UploadComplianceDocumentPayload>({
    companyId,
    vendorId: 0,
    documentType: 'OPINION_32D',
    documentFolio: '',
    fileName: '',
    fileExtension: '',
    fileUrl: '',
    issueDate: new Date().toISOString().substring(0, 10),
    expiryDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().substring(0, 10),
  });

  const [showAccountModal, setShowAccountModal] = useState<boolean>(false);
  const [accountPayload, setAccountPayload] = useState<CreateVendorPortalAccountPayload>({
    companyId,
    vendorId: 0,
    userName: '',
    password: '',
    contactName: '',
    contactEmail: '',
    contactPhone: '',
    canScheduleDocks: true,
    canSubmitInvoices: true,
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    notification,
    setNotification,
    dashboard,
    setDashboard,
    appointments,
    setAppointments,
    showAppointmentModal,
    setShowAppointmentModal,
    appointmentPayload,
    setAppointmentPayload,
    preInvoices,
    setPreInvoices,
    showPreInvoiceModal,
    setShowPreInvoiceModal,
    preInvoicePayload,
    setPreInvoicePayload,
    selectedSubmissionForObs,
    setSelectedSubmissionForObs,
    observationPayload,
    setObservationPayload,
    complianceStatus,
    setComplianceStatus,
    showUploadDocModal,
    setShowUploadDocModal,
    docPayload,
    setDocPayload,
    showAccountModal,
    setShowAccountModal,
    accountPayload,
    setAccountPayload,
  };
};

export type VendorPortalState = ReturnType<typeof useVendorPortalState>;
