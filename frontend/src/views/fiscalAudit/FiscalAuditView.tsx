import { getActiveCompanyId } from '../../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  ShieldAlert,
  Download,
  Search,
  AlertTriangle,
  FileText,
  RefreshCw,
  Building,
} from 'lucide-react';
import { FiscalAuditViewProps, FiscalAuditTabId } from './types';
import { useFiscalAuditOperations } from './useFiscalAuditOperations';
import { FiscalAuditTabsContent } from './FiscalAuditTabsContent';
import { FiscalAuditModals } from './FiscalAuditModals';

export const FiscalAuditView = ({ companyId = getActiveCompanyId() }: FiscalAuditViewProps) => {
  const { t: vt } = useVortexI18n();
  const ops = useFiscalAuditOperations(companyId);

  const dynamicCompanyOptions = (ops.availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const currentCompanyLabel =
    dynamicCompanyOptions.find((c) => c.value === String(ops.selectedCompanyId))?.label ||
    `Empresa #${ops.selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Executive.FiscalreconciliationBrowser">
      <VortexBlockShell
        blockId="blk-fiscalaudit"
        code="MST-05"
        title={vt('Auditoría Fiscal Integral y Conciliación SAT')}
        subtitle={vt('Gobernanza Maestra e Integridad Fiscal · Descarga Masiva WebService SAT, Conciliación ERP vs CFDI y Monitoreo Art. 69 / 69-B CFF')}
        businessRulesKey="Master.FiscalAudit"
        showBusinessRules={true}
      >
        <div className="p-4 space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-4">
            <div>
              <h1 className="text-xl font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <ShieldAlert className="w-6 h-6 text-[var(--vtx-semanticCryoText)]" />
                Auditoría Fiscal Integral & Conciliación SAT
              </h1>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                Descarga WebService SAT, conciliación ERP vs CFDIs emitidos/recibidos y monitoreo del Art. 69 y 69-B CFF
              </p>
            </div>
            <div className="flex items-center gap-3">
              {ops.isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={String(ops.selectedCompanyId)}
                    onChange={ops.handleCompanyChange}
                    options={dynamicCompanyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentCompanyLabel}</span>
                </div>
              )}
              <VortexButton
                variant="secondary"
                size="sm"
                icon={RefreshCw}
                onClick={ops.loadData}
                loading={ops.isLoading} disabled={ops.isLoading}
              >
                
                {vt('Actualizar')}
              </VortexButton>
            </div>
          </div>

          <VortexTabs
            tabs={[
              { id: 'reconciliation', label: 'Conciliación ERP vs SAT', icon: FileText },
              { id: 'downloads', label: 'Descargas Masivas WebService', icon: Download },
              { id: 'blacklist', label: 'Listas Negras (69 / 69-B CFF)', icon: AlertTriangle },
              { id: 'audit-vendor', label: 'Auditar Proveedor / RFC', icon: Search },
            ]}
            activeTab={ops.activeTab}
            onChangeTab={(t) => ops.setActiveTab(t as FiscalAuditTabId)}
          />

          {ops.error && (
            <VortexErrorState
              title={vt('Error en Auditoría Fiscal & Conciliación SAT')}
              message={ops.error}
              onRetry={ops.loadData}
            />
          )}

          <FiscalAuditTabsContent
            activeTab={ops.activeTab}
            isLoading={ops.isLoading}
            reconciliations={ops.reconciliations}
            activeReconciliation={ops.activeReconciliation}
            setActiveReconciliation={ops.setActiveReconciliation}
            setSelectedItemDetail={ops.setSelectedItemDetail}
            downloadRequests={ops.downloadRequests}
            setIsDownloadModalOpen={ops.setIsDownloadModalOpen}
            blacklistRecords={ops.blacklistRecords}
            setIsBlacklistModalOpen={ops.setIsBlacklistModalOpen}
            auditRfc={ops.auditRfc}
            setAuditRfc={ops.setAuditRfc}
            auditVendorName={ops.auditVendorName}
            setAuditVendorName={ops.setAuditVendorName}
            auditVendorResult={ops.auditVendorResult}
            handleRunReconciliation={ops.handleRunReconciliation}
            handleEvaluatePolicy={ops.handleEvaluatePolicy}
            handleAuditVendor={ops.handleAuditVendor}
          />

          <FiscalAuditModals
            selectedItemDetail={ops.selectedItemDetail}
            setSelectedItemDetail={ops.setSelectedItemDetail}
            isDownloadModalOpen={ops.isDownloadModalOpen}
            setIsDownloadModalOpen={ops.setIsDownloadModalOpen}
            newRequestType={ops.newRequestType}
            setNewRequestType={ops.setNewRequestType}
            newDirection={ops.newDirection}
            setNewDirection={ops.setNewDirection}
            handleCreateDownloadRequest={ops.handleCreateDownloadRequest}
            isBlacklistModalOpen={ops.isBlacklistModalOpen}
            setIsBlacklistModalOpen={ops.setIsBlacklistModalOpen}
            newBlacklistRfc={ops.newBlacklistRfc}
            setNewBlacklistRfc={ops.setNewBlacklistRfc}
            newBlacklistLegalName={ops.newBlacklistLegalName}
            setNewBlacklistLegalName={ops.setNewBlacklistLegalName}
            newBlacklistType={ops.newBlacklistType}
            setNewBlacklistType={ops.setNewBlacklistType}
            newBlacklistSituation={ops.newBlacklistSituation}
            setNewBlacklistSituation={ops.setNewBlacklistSituation}
            handleRegisterBlacklist={ops.handleRegisterBlacklist}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
