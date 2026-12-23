// Vortex ERP - API domainsPart78
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart78 = {
corporateGovernance: {
    getKpis: async (): Promise<import('../../types/modular-engine').CorporateGovernanceKpisDto> => {
      return request<import('../../types/modular-engine').CorporateGovernanceKpisDto>('/corporate-governance/kpis');
    },
    getShareholders: async (): Promise<import('../../types/modular-engine').CorporateShareholderDto[]> => {
      return request<import('../../types/modular-engine').CorporateShareholderDto[]>('/corporate-governance/shareholders');
    },
    createShareholder: async (payload: import('../../types/modular-engine').CreateCorporateShareholderRequest): Promise<import('../../types/modular-engine').CorporateShareholderDto> => {
      return request<import('../../types/modular-engine').CorporateShareholderDto>('/corporate-governance/shareholders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCompanyGroups: async (): Promise<import('../../types/modular-engine').CorporateCompanyGroupDto[]> => {
      return request<import('../../types/modular-engine').CorporateCompanyGroupDto[]>('/corporate-governance/company-groups');
    },
    createCompanyGroup: async (payload: import('../../types/modular-engine').CreateCorporateCompanyGroupRequest): Promise<import('../../types/modular-engine').CorporateCompanyGroupDto> => {
      return request<import('../../types/modular-engine').CorporateCompanyGroupDto>('/corporate-governance/company-groups', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCompanyParameters: async (): Promise<import('../../types/modular-engine').CompanyParameterSettingDto[]> => {
      return request<import('../../types/modular-engine').CompanyParameterSettingDto[]>('/corporate-governance/company-parameters');
    },
    saveCompanyParameter: async (payload: import('../../types/modular-engine').SaveCompanyParameterSettingRequest): Promise<import('../../types/modular-engine').CompanyParameterSettingDto> => {
      return request<import('../../types/modular-engine').CompanyParameterSettingDto>('/corporate-governance/company-parameters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBaseParameters: async (baseId?: number): Promise<import('../../types/modular-engine').OperatingBaseParameterDto[]> => {
      const q = baseId ? `?baseId=${baseId}` : '';
      return request<import('../../types/modular-engine').OperatingBaseParameterDto[]>(`/corporate-governance/base-parameters${q}`);
    },
    saveBaseParameter: async (payload: import('../../types/modular-engine').SaveOperatingBaseParameterRequest): Promise<import('../../types/modular-engine').OperatingBaseParameterDto> => {
      return request<import('../../types/modular-engine').OperatingBaseParameterDto>('/corporate-governance/base-parameters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOperatingBases: async (): Promise<import('../../types/modular-engine').OperatingBaseDto[]> => {
      return request<import('../../types/modular-engine').OperatingBaseDto[]>('/corporate-governance/operating-bases');
    },
    createOperatingBase: async (payload: import('../../types/modular-engine').CreateOperatingBaseRequest): Promise<import('../../types/modular-engine').OperatingBaseDto> => {
      return request<import('../../types/modular-engine').OperatingBaseDto>('/corporate-governance/operating-bases', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDepartments: async (): Promise<import('../../types/modular-engine').CorporateDepartmentDto[]> => {
      return request<import('../../types/modular-engine').CorporateDepartmentDto[]>('/corporate-governance/departments');
    },
    createDepartment: async (payload: import('../../types/modular-engine').CreateCorporateDepartmentRequest): Promise<import('../../types/modular-engine').CorporateDepartmentDto> => {
      return request<import('../../types/modular-engine').CorporateDepartmentDto>('/corporate-governance/departments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getJobPositions: async (departmentId?: number): Promise<import('../../types/modular-engine').CorporateJobPositionDto[]> => {
      const q = departmentId ? `?departmentId=${departmentId}` : '';
      return request<import('../../types/modular-engine').CorporateJobPositionDto[]>(`/corporate-governance/job-positions${q}`);
    },
    createJobPosition: async (payload: import('../../types/modular-engine').CreateCorporateJobPositionRequest): Promise<import('../../types/modular-engine').CorporateJobPositionDto> => {
      return request<import('../../types/modular-engine').CorporateJobPositionDto>('/corporate-governance/job-positions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRequisitions: async (status?: string): Promise<import('../../types/modular-engine').PersonnelRequisitionDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').PersonnelRequisitionDto[]>(`/corporate-governance/requisitions${q}`);
    },
    createRequisition: async (payload: import('../../types/modular-engine').CreatePersonnelRequisitionRequest): Promise<import('../../types/modular-engine').PersonnelRequisitionDto> => {
      return request<import('../../types/modular-engine').PersonnelRequisitionDto>('/corporate-governance/requisitions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveByHr: async (id: number, payload: import('../../types/modular-engine').ApproveRequisitionByHrRequest): Promise<import('../../types/modular-engine').PersonnelRequisitionDto> => {
      return request<import('../../types/modular-engine').PersonnelRequisitionDto>(`/corporate-governance/requisitions/${id}/approve-hr`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveByDirector: async (id: number, payload: import('../../types/modular-engine').ApproveRequisitionByDirectorRequest): Promise<import('../../types/modular-engine').PersonnelRequisitionDto> => {
      return request<import('../../types/modular-engine').PersonnelRequisitionDto>(`/corporate-governance/requisitions/${id}/approve-dir`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    rejectRequisition: async (id: number, payload: import('../../types/modular-engine').RejectRequisitionRequest): Promise<import('../../types/modular-engine').PersonnelRequisitionDto> => {
      return request<import('../../types/modular-engine').PersonnelRequisitionDto>(`/corporate-governance/requisitions/${id}/reject`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getChecklists: async (): Promise<import('../../types/modular-engine').PersonnelChecklistSectionDto[]> => {
      return request<import('../../types/modular-engine').PersonnelChecklistSectionDto[]>('/corporate-governance/checklists');
    },
    createChecklistSection: async (payload: import('../../types/modular-engine').CreatePersonnelChecklistSectionRequest): Promise<import('../../types/modular-engine').PersonnelChecklistSectionDto> => {
      return request<import('../../types/modular-engine').PersonnelChecklistSectionDto>('/corporate-governance/checklists/sections', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    createChecklistItem: async (payload: import('../../types/modular-engine').CreatePersonnelChecklistItemRequest): Promise<import('../../types/modular-engine').PersonnelChecklistItemDto> => {
      return request<import('../../types/modular-engine').PersonnelChecklistItemDto>('/corporate-governance/checklists/items', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    attachEvidence: async (requisitionId: number, payload: import('../../types/modular-engine').AttachRequisitionEvidenceRequest): Promise<import('../../types/modular-engine').PersonnelRequisitionDocumentEvidenceDto> => {
      return request<import('../../types/modular-engine').PersonnelRequisitionDocumentEvidenceDto>(`/corporate-governance/requisitions/${requisitionId}/evidences`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

freightCommercial: {
    getKpis: async (): Promise<import('../../types/modular-engine').FreightCommercialKpis> => {
      return request<import('../../types/modular-engine').FreightCommercialKpis>('/freight-commercial/kpis');
    },
    getAgreementProducts: async (agreementId: number): Promise<import('../../types/modular-engine').CommercialAgreementProductDto[]> => {
      return request<import('../../types/modular-engine').CommercialAgreementProductDto[]>(`/freight-commercial/agreements/${agreementId}/products`);
    },
    createAgreementProduct: async (agreementId: number, payload: import('../../types/modular-engine').CreateCommercialAgreementProductRequest): Promise<import('../../types/modular-engine').CommercialAgreementProductDto> => {
      return request<import('../../types/modular-engine').CommercialAgreementProductDto>(`/freight-commercial/agreements/${agreementId}/products`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreementAddendums: async (agreementId: number): Promise<import('../../types/modular-engine').CommercialAgreementAddendumFolioDto[]> => {
      return request<import('../../types/modular-engine').CommercialAgreementAddendumFolioDto[]>(`/freight-commercial/agreements/${agreementId}/addendums`);
    },
    createAgreementAddendum: async (agreementId: number, payload: import('../../types/modular-engine').CreateCommercialAgreementAddendumFolioRequest): Promise<import('../../types/modular-engine').CommercialAgreementAddendumFolioDto> => {
      return request<import('../../types/modular-engine').CommercialAgreementAddendumFolioDto>(`/freight-commercial/agreements/${agreementId}/addendums`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreementApprovals: async (agreementId?: number): Promise<import('../../types/modular-engine').CommercialAgreementApprovalLogDto[]> => {
      const q = agreementId ? `?agreementId=${agreementId}` : '';
      return request<import('../../types/modular-engine').CommercialAgreementApprovalLogDto[]>(`/freight-commercial/agreements/approvals${q}`);
    },
    evaluateAgreementApproval: async (payload: import('../../types/modular-engine').EvaluateAgreementApprovalRequest): Promise<import('../../types/modular-engine').CommercialAgreementApprovalLogDto> => {
      return request<import('../../types/modular-engine').CommercialAgreementApprovalLogDto>('/freight-commercial/agreements/approvals/evaluate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDeposits: async (customerId?: number): Promise<import('../../types/modular-engine').CustomerFreightDepositDto[]> => {
      const q = customerId ? `?customerId=${customerId}` : '';
      return request<import('../../types/modular-engine').CustomerFreightDepositDto[]>(`/freight-commercial/deposits${q}`);
    },
    createDeposit: async (payload: import('../../types/modular-engine').CreateCustomerFreightDepositRequest): Promise<import('../../types/modular-engine').CustomerFreightDepositDto> => {
      return request<import('../../types/modular-engine').CustomerFreightDepositDto>('/freight-commercial/deposits', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDepositRefunds: async (depositId?: number): Promise<import('../../types/modular-engine').CustomerFreightDepositRefundDto[]> => {
      const q = depositId ? `?depositId=${depositId}` : '';
      return request<import('../../types/modular-engine').CustomerFreightDepositRefundDto[]>(`/freight-commercial/deposits/refunds${q}`);
    },
    createDepositRefund: async (payload: import('../../types/modular-engine').CreateCustomerFreightDepositRefundRequest): Promise<import('../../types/modular-engine').CustomerFreightDepositRefundDto> => {
      return request<import('../../types/modular-engine').CustomerFreightDepositRefundDto>('/freight-commercial/deposits/refunds', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCreditNoteReasons: async (): Promise<import('../../types/modular-engine').CommercialCreditNoteReasonDto[]> => {
      return request<import('../../types/modular-engine').CommercialCreditNoteReasonDto[]>('/freight-commercial/credit-notes/reasons');
    },
    createCreditNoteReason: async (payload: import('../../types/modular-engine').CreateCommercialCreditNoteReasonRequest): Promise<import('../../types/modular-engine').CommercialCreditNoteReasonDto> => {
      return request<import('../../types/modular-engine').CommercialCreditNoteReasonDto>('/freight-commercial/credit-notes/reasons', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCreditNotes: async (customerId?: number): Promise<import('../../types/modular-engine').CommercialFreightCreditNoteDto[]> => {
      const q = customerId ? `?customerId=${customerId}` : '';
      return request<import('../../types/modular-engine').CommercialFreightCreditNoteDto[]>(`/freight-commercial/credit-notes${q}`);
    },
    createCreditNote: async (payload: import('../../types/modular-engine').CreateCommercialFreightCreditNoteRequest): Promise<import('../../types/modular-engine').CommercialFreightCreditNoteDto> => {
      return request<import('../../types/modular-engine').CommercialFreightCreditNoteDto>('/freight-commercial/credit-notes', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPaymentApplications: async (customerId?: number): Promise<import('../../types/modular-engine').FreightInvoicePaymentApplicationDto[]> => {
      const q = customerId ? `?customerId=${customerId}` : '';
      return request<import('../../types/modular-engine').FreightInvoicePaymentApplicationDto[]>(`/freight-commercial/payment-applications${q}`);
    },
    createPaymentApplication: async (payload: import('../../types/modular-engine').CreateFreightInvoicePaymentApplicationRequest): Promise<import('../../types/modular-engine').FreightInvoicePaymentApplicationDto> => {
      return request<import('../../types/modular-engine').FreightInvoicePaymentApplicationDto>('/freight-commercial/payment-applications', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
