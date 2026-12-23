import React from 'react';
import { AdvancedInventoryCoreTabs } from './AdvancedInventoryCoreTabs';
import { AdvancedInventoryValuationTabs } from './AdvancedInventoryValuationTabs';
import {
  AdvancedPhysicalInventoryAuditDto,
  WarehouseStockTransferDto,
  UreaTransferDispersionDto,
  PhysicalInventoryDetailDto,
  InventoryValuationBatchDto,
  InventoryValuationItemDto,
  WarehouseProductKitDto,
  StockReorderSimulationResult,
} from '../../types/modular-engine';
import { VortexDataGridColumn } from '../../components/vortex';
import { AdvancedInventoryTabId } from './types';

interface AdvancedInventoryTabsContentProps {
  activeTab: AdvancedInventoryTabId;
  selectedCompanyId: number;
  isLoadingData: boolean;
  isSubmitting: boolean;
  // Core Tabs
  audits: AdvancedPhysicalInventoryAuditDto[];
  auditColumns: VortexDataGridColumn<AdvancedPhysicalInventoryAuditDto>[];
  selectedAuditForDetails: AdvancedPhysicalInventoryAuditDto | null;
  setSelectedAuditForDetails: (audit: AdvancedPhysicalInventoryAuditDto | null) => void;
  auditDetails: PhysicalInventoryDetailDto[];
  onOpenAuditModal: () => void;
  transfers: WarehouseStockTransferDto[];
  transferColumns: VortexDataGridColumn<WarehouseStockTransferDto>[];
  onOpenTransferModal: () => void;
  ureaDispersions: UreaTransferDispersionDto[];
  ureaColumns: VortexDataGridColumn<UreaTransferDispersionDto>[];
  onOpenUreaModal: () => void;
  // Valuation Tabs
  valuations: InventoryValuationBatchDto[];
  criticalItems: InventoryValuationItemDto[];
  criticalItemsColumns: VortexDataGridColumn<InventoryValuationItemDto>[];
  onOpenValuationModal: () => void;
  kits: WarehouseProductKitDto[];
  kitColumns: VortexDataGridColumn<WarehouseProductKitDto>[];
  onOpenKitModal: () => void;
  simCurrentStock: number;
  setSimCurrentStock: (val: number) => void;
  simMinStock: number;
  setSimMinStock: (val: number) => void;
  simMaxStock: number;
  setSimMaxStock: (val: number) => void;
  simDailyConsumption: number;
  setSimDailyConsumption: (val: number) => void;
  simLeadTimeDays: number;
  setSimLeadTimeDays: (val: number) => void;
  simResult: StockReorderSimulationResult | null;
  handleSimulateReorder: () => Promise<void>;
  activeBrowserKey: string | null;
  setActiveBrowserKey: (key: string) => void;
}

export const AdvancedInventoryTabsContent: React.FC<AdvancedInventoryTabsContentProps> = (
  props
) => {
  if (
    props.activeTab === 'audits' ||
    props.activeTab === 'transfers' ||
    props.activeTab === 'urea'
  ) {
    return (
      <AdvancedInventoryCoreTabs
        activeTab={props.activeTab}
        isLoadingData={props.isLoadingData}
        audits={props.audits}
        auditColumns={props.auditColumns}
        selectedAuditForDetails={props.selectedAuditForDetails}
        setSelectedAuditForDetails={props.setSelectedAuditForDetails}
        auditDetails={props.auditDetails}
        onOpenAuditModal={props.onOpenAuditModal}
        transfers={props.transfers}
        transferColumns={props.transferColumns}
        onOpenTransferModal={props.onOpenTransferModal}
        ureaDispersions={props.ureaDispersions}
        ureaColumns={props.ureaColumns}
        onOpenUreaModal={props.onOpenUreaModal}
      />
    );
  }

  return (
    <AdvancedInventoryValuationTabs
      activeTab={props.activeTab}
      selectedCompanyId={props.selectedCompanyId}
      isLoadingData={props.isLoadingData}
      isSubmitting={props.isSubmitting}
      valuations={props.valuations}
      criticalItems={props.criticalItems}
      criticalItemsColumns={props.criticalItemsColumns}
      onOpenValuationModal={props.onOpenValuationModal}
      kits={props.kits}
      kitColumns={props.kitColumns}
      onOpenKitModal={props.onOpenKitModal}
      simCurrentStock={props.simCurrentStock}
      setSimCurrentStock={props.setSimCurrentStock}
      simMinStock={props.simMinStock}
      setSimMinStock={props.setSimMinStock}
      simMaxStock={props.simMaxStock}
      setSimMaxStock={props.setSimMaxStock}
      simDailyConsumption={props.simDailyConsumption}
      setSimDailyConsumption={props.setSimDailyConsumption}
      simLeadTimeDays={props.simLeadTimeDays}
      setSimLeadTimeDays={props.setSimLeadTimeDays}
      simResult={props.simResult}
      handleSimulateReorder={props.handleSimulateReorder}
      activeBrowserKey={props.activeBrowserKey}
      setActiveBrowserKey={props.setActiveBrowserKey}
    />
  );
};
