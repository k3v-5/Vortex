// Vortex ERP - API domainsPart86
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart86 = {
industrialMachineryWeighing: {
    getKpiSummary: async (): Promise<import('../../types/modular-engine').IndustrialMachineryKpiSummaryDto> => {
      return request<import('../../types/modular-engine').IndustrialMachineryKpiSummaryDto>('/industrial-machinery/kpi-summary');
    },
    getWeighingTickets: async (limit?: number): Promise<import('../../types/modular-engine').WeighingScaleTicketDto[]> => {
      const q = limit ? `?limit=${limit}` : '';
      return request<import('../../types/modular-engine').WeighingScaleTicketDto[]>(`/industrial-machinery/weighing-tickets${q}`);
    },
    createWeighingTicket: async (payload: import('../../types/modular-engine').CreateWeighingScaleTicketRequest): Promise<import('../../types/modular-engine').WeighingScaleTicketDto> => {
      return request<import('../../types/modular-engine').WeighingScaleTicketDto>('/industrial-machinery/weighing-tickets', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getWeighingTicketById: async (id: number): Promise<import('../../types/modular-engine').WeighingScaleTicketDto> => {
      return request<import('../../types/modular-engine').WeighingScaleTicketDto>(`/industrial-machinery/weighing-tickets/${id}`);
    },
    getPendingCollections: async (): Promise<import('../../types/modular-engine').MaterialCollectionOrderDto[]> => {
      return request<import('../../types/modular-engine').MaterialCollectionOrderDto[]>('/industrial-machinery/collections');
    },
    createCollectionOrder: async (payload: import('../../types/modular-engine').CreateMaterialCollectionOrderRequest): Promise<import('../../types/modular-engine').MaterialCollectionOrderDto> => {
      return request<import('../../types/modular-engine').MaterialCollectionOrderDto>('/industrial-machinery/collections', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCollectionOrderById: async (id: number): Promise<import('../../types/modular-engine').MaterialCollectionOrderDto> => {
      return request<import('../../types/modular-engine').MaterialCollectionOrderDto>(`/industrial-machinery/collections/${id}`);
    },
    addCollectionItem: async (id: number, payload: import('../../types/modular-engine').CreateCollectionItemRequest): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/industrial-machinery/collections/${id}/items`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMachineryUnits: async (status?: string): Promise<import('../../types/modular-engine').IndustrialMachineryUnitDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').IndustrialMachineryUnitDto[]>(`/industrial-machinery/units${q}`);
    },
    registerMachineryUnit: async (payload: import('../../types/modular-engine').RegisterMachineryUnitRequest): Promise<import('../../types/modular-engine').IndustrialMachineryUnitDto> => {
      return request<import('../../types/modular-engine').IndustrialMachineryUnitDto>('/industrial-machinery/units', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMachineryTasks: async (unitId?: number): Promise<import('../../types/modular-engine').MachineryWorkOrderTaskDto[]> => {
      const q = unitId ? `?unitId=${unitId}` : '';
      return request<import('../../types/modular-engine').MachineryWorkOrderTaskDto[]>(`/industrial-machinery/tasks${q}`);
    },
    logMachineryTask: async (payload: import('../../types/modular-engine').LogMachineryWorkTaskRequest): Promise<import('../../types/modular-engine').MachineryWorkOrderTaskDto> => {
      return request<import('../../types/modular-engine').MachineryWorkOrderTaskDto>('/industrial-machinery/tasks', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFerryCrossings: async (): Promise<import('../../types/modular-engine').FerryCrossingTransitRecordDto[]> => {
      return request<import('../../types/modular-engine').FerryCrossingTransitRecordDto[]>('/industrial-machinery/ferry-crossings');
    },
    registerFerryCrossing: async (payload: import('../../types/modular-engine').RegisterFerryCrossingRequest): Promise<import('../../types/modular-engine').FerryCrossingTransitRecordDto> => {
      return request<import('../../types/modular-engine').FerryCrossingTransitRecordDto>('/industrial-machinery/ferry-crossings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLandfillUnits: async (): Promise<import('../../types/modular-engine').SanitaryLandfillHaulageUnitDto[]> => {
      return request<import('../../types/modular-engine').SanitaryLandfillHaulageUnitDto[]>('/industrial-machinery/landfill-units');
    },
    registerLandfillUnit: async (payload: import('../../types/modular-engine').RegisterLandfillUnitRequest): Promise<import('../../types/modular-engine').SanitaryLandfillHaulageUnitDto> => {
      return request<import('../../types/modular-engine').SanitaryLandfillHaulageUnitDto>('/industrial-machinery/landfill-units', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCofeprisProfile: async (orderId: number): Promise<import('../../types/modular-engine').CofeprisSanitaryRegulatoryProfileDto> => {
      return request<import('../../types/modular-engine').CofeprisSanitaryRegulatoryProfileDto>(`/industrial-machinery/cofepris/${orderId}`);
    },
    setCofeprisProfile: async (payload: import('../../types/modular-engine').SetCofeprisProfileRequest): Promise<import('../../types/modular-engine').CofeprisSanitaryRegulatoryProfileDto> => {
      return request<import('../../types/modular-engine').CofeprisSanitaryRegulatoryProfileDto>('/industrial-machinery/cofepris', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    assignSpecializedTanker: async (payload: import('../../types/modular-engine').AssignSpecializedTankerRequest): Promise<import('../../types/modular-engine').SpecializedTankerOrderDto> => {
      return request<import('../../types/modular-engine').SpecializedTankerOrderDto>('/industrial-machinery/tankers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBeneficiaryTypes: async (): Promise<import('../../types/modular-engine').MachineryOperationBeneficiaryTypeDto[]> => {
      return request<import('../../types/modular-engine').MachineryOperationBeneficiaryTypeDto[]>('/industrial-machinery/beneficiary-types');
    },
    createBeneficiaryType: async (payload: import('../../types/modular-engine').CreateBeneficiaryTypeRequest): Promise<import('../../types/modular-engine').MachineryOperationBeneficiaryTypeDto> => {
      return request<import('../../types/modular-engine').MachineryOperationBeneficiaryTypeDto>('/industrial-machinery/beneficiary-types', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

commercialChannels: {
    getKpiSummary: async (): Promise<import('../../types/modular-engine').CommercialChannelsKpiSummaryDto> => {
      return request<import('../../types/modular-engine').CommercialChannelsKpiSummaryDto>('/commercial-channels/kpi-summary');
    },
    getChannels: async (): Promise<import('../../types/modular-engine').CommercialSalesChannelDto[]> => {
      return request<import('../../types/modular-engine').CommercialSalesChannelDto[]>('/commercial-channels/channels');
    },
    createChannel: async (payload: import('../../types/modular-engine').CreateCommercialSalesChannelRequest): Promise<import('../../types/modular-engine').CommercialSalesChannelDto> => {
      return request<import('../../types/modular-engine').CommercialSalesChannelDto>('/commercial-channels/channels', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReturnReasons: async (): Promise<import('../../types/modular-engine').CommercialReturnReasonDto[]> => {
      return request<import('../../types/modular-engine').CommercialReturnReasonDto[]>('/commercial-channels/returns');
    },
    createReturnReason: async (payload: import('../../types/modular-engine').CreateCommercialReturnReasonRequest): Promise<import('../../types/modular-engine').CommercialReturnReasonDto> => {
      return request<import('../../types/modular-engine').CommercialReturnReasonDto>('/commercial-channels/returns', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getExecutives: async (): Promise<import('../../types/modular-engine').AccountExecutiveRelationshipDto[]> => {
      return request<import('../../types/modular-engine').AccountExecutiveRelationshipDto[]>('/commercial-channels/executives');
    },
    assignExecutive: async (payload: import('../../types/modular-engine').AssignAccountExecutiveRequest): Promise<import('../../types/modular-engine').AccountExecutiveRelationshipDto> => {
      return request<import('../../types/modular-engine').AccountExecutiveRelationshipDto>('/commercial-channels/executives', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCommissionAgents: async (): Promise<import('../../types/modular-engine').ExternalCommissionAgentRecordDto[]> => {
      return request<import('../../types/modular-engine').ExternalCommissionAgentRecordDto[]>('/commercial-channels/commission-agents');
    },
    registerCommissionAgent: async (payload: import('../../types/modular-engine').RegisterCommissionAgentRequest): Promise<import('../../types/modular-engine').ExternalCommissionAgentRecordDto> => {
      return request<import('../../types/modular-engine').ExternalCommissionAgentRecordDto>('/commercial-channels/commission-agents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRemittances: async (): Promise<import('../../types/modular-engine').OperationalRemittanceAuditDto[]> => {
      return request<import('../../types/modular-engine').OperationalRemittanceAuditDto[]>('/commercial-channels/remittances');
    },
    createRemittance: async (payload: import('../../types/modular-engine').CreateRemittanceRequest): Promise<import('../../types/modular-engine').OperationalRemittanceAuditDto> => {
      return request<import('../../types/modular-engine').OperationalRemittanceAuditDto>('/commercial-channels/remittances', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFuelCards: async (): Promise<import('../../types/modular-engine').FleetFuelElectronicCardDto[]> => {
      return request<import('../../types/modular-engine').FleetFuelElectronicCardDto[]>('/commercial-channels/fuel-cards');
    },
    assignFuelCard: async (payload: import('../../types/modular-engine').AssignFleetFuelCardRequest): Promise<import('../../types/modular-engine').FleetFuelElectronicCardDto> => {
      return request<import('../../types/modular-engine').FleetFuelElectronicCardDto>('/commercial-channels/fuel-cards', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getWeeklyKilometers: async (): Promise<import('../../types/modular-engine').WeeklyKilometerLogDto[]> => {
      return request<import('../../types/modular-engine').WeeklyKilometerLogDto[]>('/commercial-channels/weekly-kilometers');
    },
    logWeeklyKilometers: async (payload: import('../../types/modular-engine').LogWeeklyKilometersRequest): Promise<import('../../types/modular-engine').WeeklyKilometerLogDto> => {
      return request<import('../../types/modular-engine').WeeklyKilometerLogDto>('/commercial-channels/weekly-kilometers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOperatorDailySales: async (): Promise<import('../../types/modular-engine').OperatorDailySalesSummaryDto[]> => {
      return request<import('../../types/modular-engine').OperatorDailySalesSummaryDto[]>('/commercial-channels/operator-daily-sales');
    },
    getBusinessUnits: async (): Promise<import('../../types/modular-engine').BusinessUnitPerformanceSummaryDto[]> => {
      return request<import('../../types/modular-engine').BusinessUnitPerformanceSummaryDto[]>('/commercial-channels/business-units');
    },
    getTraineePayrollPeriods: async (): Promise<import('../../types/modular-engine').TraineeOperatorPayrollPeriodDto[]> => {
      return request<import('../../types/modular-engine').TraineeOperatorPayrollPeriodDto[]>('/commercial-channels/trainee-payroll');
    },
    createTraineePayrollPeriod: async (payload: import('../../types/modular-engine').CreateTraineePayrollPeriodRequest): Promise<import('../../types/modular-engine').TraineeOperatorPayrollPeriodDto> => {
      return request<import('../../types/modular-engine').TraineeOperatorPayrollPeriodDto>('/commercial-channels/trainee-payroll', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
