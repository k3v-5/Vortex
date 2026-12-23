import { useState } from 'react';
import {
  SpecializedPartnerSettlementDto,
  AllyCarrierSettlementDto,
  YardMovementSettlementDto,
  TieDownCrewSettlementDto,
  PartnerSettlementAuditLogDto,
  PartnerSettlementSummaryKpisDto,
  GeneratePartnerTreasuryLayoutResult,
} from '../../types/modular-engine';

export type PartnerSettlementTab = 'partners' | 'allies' | 'yard' | 'tiedown' | 'treasury' | 'audit';

export const usePartnerSettlementState = () => {
  const [activeTab, setActiveTab] = useState<PartnerSettlementTab>('partners');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [kpis, setKpis] = useState<PartnerSettlementSummaryKpisDto | null>(null);
  const [partnerSettlements, setPartnerSettlements] = useState<SpecializedPartnerSettlementDto[]>([]);
  const [allySettlements, setAllySettlements] = useState<AllyCarrierSettlementDto[]>([]);
  const [yardSettlements, setYardSettlements] = useState<YardMovementSettlementDto[]>([]);
  const [tieDownSettlements, setTieDownSettlements] = useState<TieDownCrewSettlementDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<PartnerSettlementAuditLogDto[]>([]);

  const [partnerStatusFilter, setPartnerStatusFilter] = useState<string>('');
  const [searchQuery, setSearchQuery] = useState<string>('');

  const [showCreatePartnerModal, setShowCreatePartnerModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [selectedSettlement, setSelectedSettlement] = useState<SpecializedPartnerSettlementDto | null>(null);
  const [showDeauthorizeModal, setShowDeauthorizeModal] = useState<boolean>(false);
  const [deauthReason, setDeauthReason] = useState<string>('');
  const [showExpenseModal, setShowExpenseModal] = useState<boolean>(false);
  const [expenseForm, setExpenseForm] = useState({
    conceptCode: 'CASETAS',
    description: '',
    amount: 0,
    deductionType: 'CARGO',
    receipt: '',
  });

  const [selectedSettlementIds, setSelectedSettlementIds] = useState<number[]>([]);
  const [bankCode, setBankCode] = useState<string>('BBVA');
  const [treasuryResult, setTreasuryResult] = useState<GeneratePartnerTreasuryLayoutResult | null>(null);

  const [partnerForm, setPartnerForm] = useState({
    partnerId: 0,
    partnerName: '',
    partnerRfc: '',
    tractorId: 0,
    tractorEconomicNumber: '',
    periodStartUtc: '',
    periodEndUtc: '',
    totalFreight: 0,
    fuelDeduction: 0,
    tollDeduction: 0,
    maintenanceDeduction: 0,
    otherExpenses: 0,
    waybillNumber: '',
    routeName: '',
    distanceKm: 0,
    wage: 0,
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedback,
    setFeedback,
    kpis,
    setKpis,
    partnerSettlements,
    setPartnerSettlements,
    allySettlements,
    setAllySettlements,
    yardSettlements,
    setYardSettlements,
    tieDownSettlements,
    setTieDownSettlements,
    auditLogs,
    setAuditLogs,
    partnerStatusFilter,
    setPartnerStatusFilter,
    searchQuery,
    setSearchQuery,
    showCreatePartnerModal,
    setShowCreatePartnerModal,
    showDetailModal,
    setShowDetailModal,
    selectedSettlement,
    setSelectedSettlement,
    showDeauthorizeModal,
    setShowDeauthorizeModal,
    deauthReason,
    setDeauthReason,
    showExpenseModal,
    setShowExpenseModal,
    expenseForm,
    setExpenseForm,
    selectedSettlementIds,
    setSelectedSettlementIds,
    bankCode,
    setBankCode,
    treasuryResult,
    setTreasuryResult,
    partnerForm,
    setPartnerForm,
  };
};

export type PartnerSettlementState = ReturnType<typeof usePartnerSettlementState>;
