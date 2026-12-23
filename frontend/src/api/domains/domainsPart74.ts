// Vortex ERP - API domainsPart74
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart74 = {
fiscalConfronta: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').FiscalAuditKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalAuditKpisDto>(`/fiscal-confronta/kpis${q}`);
    },
    getBatches: async (companyId?: number): Promise<import('../../types/modular-engine').ImssConfrontaBatchDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssConfrontaBatchDto[]>(`/fiscal-confronta/batches${q}`);
    },
    createBatch: async (payload: import('../../types/modular-engine').CreateImssConfrontaBatchRequest, companyId?: number): Promise<import('../../types/modular-engine').ImssConfrontaBatchDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssConfrontaBatchDto>(`/fiscal-confronta/batches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDiscrepancies: async (companyId?: number, batchId?: number): Promise<import('../../types/modular-engine').ImssConfrontaDiscrepancyDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (batchId) params.append('batchId', batchId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ImssConfrontaDiscrepancyDto[]>(`/fiscal-confronta/discrepancies${q}`);
    },
    resolveDiscrepancy: async (payload: import('../../types/modular-engine').ResolveDiscrepancyRequest, companyId?: number): Promise<import('../../types/modular-engine').ImssConfrontaDiscrepancyDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssConfrontaDiscrepancyDto>(`/fiscal-confronta/discrepancies/resolve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCedulas: async (companyId?: number): Promise<import('../../types/modular-engine').ImssDeterminationCedulaDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssDeterminationCedulaDto[]>(`/fiscal-confronta/cedulas${q}`);
    },
    createCedula: async (payload: import('../../types/modular-engine').CreateImssDeterminationCedulaRequest, companyId?: number): Promise<import('../../types/modular-engine').ImssDeterminationCedulaDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssDeterminationCedulaDto>(`/fiscal-confronta/cedulas${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    registerCedulaPayment: async (payload: import('../../types/modular-engine').RegisterCedulaPaymentRequest, companyId?: number): Promise<import('../../types/modular-engine').ImssDeterminationCedulaDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssDeterminationCedulaDto>(`/fiscal-confronta/cedulas/pay${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAnnualAdjustments: async (companyId?: number, fiscalYear?: number): Promise<import('../../types/modular-engine').AnnualTaxAdjustmentRecordDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').AnnualTaxAdjustmentRecordDto[]>(`/fiscal-confronta/annual-adjustments${q}`);
    },
    createAnnualAdjustment: async (payload: import('../../types/modular-engine').CreateAnnualTaxAdjustmentRequest, companyId?: number): Promise<import('../../types/modular-engine').AnnualTaxAdjustmentRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualTaxAdjustmentRecordDto>(`/fiscal-confronta/annual-adjustments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLayouts: async (companyId?: number): Promise<import('../../types/modular-engine').GenericLayoutMasterDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GenericLayoutMasterDto[]>(`/fiscal-confronta/layouts${q}`);
    },
    createLayout: async (payload: import('../../types/modular-engine').CreateGenericLayoutMasterRequest, companyId?: number): Promise<import('../../types/modular-engine').GenericLayoutMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GenericLayoutMasterDto>(`/fiscal-confronta/layouts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLayoutMappings: async (layoutMasterId: number, companyId?: number): Promise<import('../../types/modular-engine').GenericLayoutFieldMappingDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GenericLayoutFieldMappingDto[]>(`/fiscal-confronta/layouts/${layoutMasterId}/mappings${q}`);
    },
    createLayoutMapping: async (payload: import('../../types/modular-engine').CreateGenericLayoutFieldMappingRequest, companyId?: number): Promise<import('../../types/modular-engine').GenericLayoutFieldMappingDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GenericLayoutFieldMappingDto>(`/fiscal-confronta/layouts/mappings${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVoucherConcepts: async (companyId?: number): Promise<import('../../types/modular-engine').FiscalVoucherConceptDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalVoucherConceptDto[]>(`/fiscal-confronta/voucher-concepts${q}`);
    },
    createVoucherConcept: async (payload: import('../../types/modular-engine').CreateFiscalVoucherConceptRequest, companyId?: number): Promise<import('../../types/modular-engine').FiscalVoucherConceptDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalVoucherConceptDto>(`/fiscal-confronta/voucher-concepts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getXmlCfdiAudits: async (companyId?: number): Promise<import('../../types/modular-engine').XmlCfdiAuditRecordDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').XmlCfdiAuditRecordDto[]>(`/fiscal-confronta/xml-cfdi-audits${q}`);
    },
    ingestXmlCfdiAudit: async (payload: import('../../types/modular-engine').IngestXmlCfdiAuditRequest, companyId?: number): Promise<import('../../types/modular-engine').XmlCfdiAuditRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').XmlCfdiAuditRecordDto>(`/fiscal-confronta/xml-cfdi-audits/ingest${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    reconcileSatCancellation: async (payload: import('../../types/modular-engine').ReconcileSatCancellationRequest, companyId?: number): Promise<import('../../types/modular-engine').XmlCfdiAuditRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').XmlCfdiAuditRecordDto>(`/fiscal-confronta/xml-cfdi-audits/reconcile-cancellation${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTaxes: async (companyId?: number): Promise<import('../../types/modular-engine').FiscalTaxMasterDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalTaxMasterDto[]>(`/fiscal-confronta/taxes${q}`);
    },
    createTax: async (payload: import('../../types/modular-engine').CreateFiscalTaxMasterRequest, companyId?: number): Promise<import('../../types/modular-engine').FiscalTaxMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalTaxMasterDto>(`/fiscal-confronta/taxes${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
