import { useState, useMemo } from 'react';
import { RefreshCw, Building, CheckCircle, AlertTriangle } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type {
  EmployeeToolAssignmentViewProps,
  ToolAssignmentTabType,
  ToolEquipmentAssignmentDto,
} from './employeeToolAssignmentTypes';
import { useEmployeeToolAssignmentData } from './useEmployeeToolAssignmentData';
import { useEmployeeToolAssignmentOperations } from './useEmployeeToolAssignmentOperations';
import {
  getAssignmentColumns,
  getAuditColumns,
  getReportItemColumns,
  getModalDetailColumns,
} from './employeeToolAssignmentColumns';
import { EmployeeToolAssignmentSummaryCards } from './EmployeeToolAssignmentSummaryCards';
import { EmployeeToolAssignmentTabs } from './EmployeeToolAssignmentTabs';
import { EmployeeToolAssignmentNewModal } from './EmployeeToolAssignmentNewModal';
import { NewItemModal, NewCategoryModal } from './EmployeeToolAssignmentItemAndCategoryModals';
import { TransferModal, ReturnModal, ViewDetailsModal } from './EmployeeToolAssignmentCustodyModals';
import { EmployeeToolAssignmentAuditModal } from './EmployeeToolAssignmentAuditModal';

export function EmployeeToolAssignmentView({ companyId }: EmployeeToolAssignmentViewProps) {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => {
    if (companyId) return companyId;
    const active = getActiveCompanyId();
    if (active) return active;
    if (availableCompanies && availableCompanies.length > 0) return availableCompanies[0].id;
    return 1;
  });

  const [activeTab, setActiveTab] = useState<ToolAssignmentTabType>('assignments');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companySelectOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const activeCompanyName = useMemo(() => {
    const match = companySelectOptions.find((c) => c.value === String(selectedCompanyId));
    return match ? match.label : `Empresa ${selectedCompanyId}`;
  }, [companySelectOptions, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const {
    loading,
    statusMessage,
    setStatusMessage,
    kpis,
    assignments,
    items,
    categories,
    audits,
    loadAllData,
  } = useEmployeeToolAssignmentData(selectedCompanyId, searchTerm);

  const ops = useEmployeeToolAssignmentOperations({
    selectedCompanyId,
    loadAllData,
    setStatusMessage,
  });

  const assignmentColumns = useMemo(
    () =>
      getAssignmentColumns(
        (a: ToolEquipmentAssignmentDto) => ops.handleViewDetails(a),
        (a: ToolEquipmentAssignmentDto) => {
          ops.setSelectedAssignment(a);
          ops.setShowTransferModal(true);
        },
        (a: ToolEquipmentAssignmentDto) => {
          ops.setSelectedAssignment(a);
          ops.setShowReturnModal(true);
        }
      ),
    [ops]
  );

  const auditColumns = useMemo(() => getAuditColumns(), []);
  const reportItemColumns = useMemo(() => getReportItemColumns(), []);
  const modalDetailColumns = useMemo(() => getModalDetailColumns(), []);

  return (
    <PermissionGuard screenKey="Master.ToolequipmentassignmentBrowser">
      <VortexBlockShell
        blockId="blk-employeetoolassignment"
        code="PAY-08"
        title="Resguardo de Herramientas, Telefonía y Equipos"
        subtitle={t('Capital Humano y Almacén · Responsivas de cabina, herramientas operativas, dispositivos móviles y control de custodias')}
        businessRulesKey="Payroll.EmployeeToolAssignment"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-4">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              onClick={loadAllData}
              disabled={loading}
              loading={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {statusMessage && (
            <div
              className={`p-4 rounded-xl border flex items-center gap-3 ${
                statusMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              {statusMessage.type === 'success' ? (
                <CheckCircle className="w-5 h-5 shrink-0" />
              ) : (
                <AlertTriangle className="w-5 h-5 shrink-0" />
              )}
              <span className="text-sm font-medium">{statusMessage.text}</span>
            </div>
          )}

          <EmployeeToolAssignmentSummaryCards kpis={kpis} />

          <EmployeeToolAssignmentTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            assignments={assignments}
            assignmentColumns={assignmentColumns}
            items={items}
            categories={categories}
            audits={audits}
            auditColumns={auditColumns}
            reportItemColumns={reportItemColumns}
            onOpenNewAssignment={() => {
              const available = items.filter((i) => i.status === 1 || i.statusName === 'Disponible');
              if (available.length > 0) {
                ops.setAssignmentForm((prev) => ({
                  ...prev,
                  selectedItems: [
                    {
                      toolEquipmentItemId: available[0].id,
                      quantity: 1,
                      unitCost: available[0].replacementCost,
                      condition: 1,
                      obs: '',
                    },
                  ],
                }));
              }
              ops.setShowNewAssignmentModal(true);
            }}
            onOpenNewItem={() => ops.setShowNewItemModal(true)}
            onOpenNewCategory={() => ops.setShowNewCategoryModal(true)}
            onOpenNewAudit={() => ops.setShowNewAuditModal(true)}
          />

          <EmployeeToolAssignmentNewModal
            isOpen={ops.showNewAssignmentModal}
            onClose={() => ops.setShowNewAssignmentModal(false)}
            onSubmit={ops.handleCreateAssignment}
            items={items}
            assignmentForm={ops.assignmentForm}
            setAssignmentForm={ops.setAssignmentForm}
          />

          <NewItemModal
            isOpen={ops.showNewItemModal}
            onClose={() => ops.setShowNewItemModal(false)}
            onSubmit={ops.handleCreateItem}
            itemForm={ops.itemForm}
            setItemForm={ops.setItemForm}
            categories={categories}
          />

          <NewCategoryModal
            isOpen={ops.showNewCategoryModal}
            onClose={() => ops.setShowNewCategoryModal(false)}
            onSubmit={ops.handleCreateCategory}
            categoryForm={ops.categoryForm}
            setCategoryForm={ops.setCategoryForm}
          />

          <TransferModal
            isOpen={ops.showTransferModal}
            onClose={() => ops.setShowTransferModal(false)}
            onSubmit={ops.handleTransferCustody}
            selectedAssignment={ops.selectedAssignment}
            transferForm={ops.transferForm}
            setTransferForm={ops.setTransferForm}
          />

          <ReturnModal
            isOpen={ops.showReturnModal}
            onClose={() => ops.setShowReturnModal(false)}
            onProcessReturn={ops.handleProcessReturn}
            selectedAssignment={ops.selectedAssignment}
          />

          <ViewDetailsModal
            isOpen={ops.showViewDetailsModal}
            onClose={() => ops.setShowViewDetailsModal(false)}
            selectedAssignment={ops.selectedAssignment}
            transferHistory={ops.transferHistory}
            modalDetailColumns={modalDetailColumns}
          />

          <EmployeeToolAssignmentAuditModal
            isOpen={ops.showNewAuditModal}
            onClose={() => ops.setShowNewAuditModal(false)}
            onSubmit={ops.handleCreateAudit}
            auditForm={ops.auditForm}
            setAuditForm={ops.setAuditForm}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
}
