import React, { useState } from 'react';
import { FileText, Plus, RefreshCw, Building, Truck, ShieldAlert, Layers, Search } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useCfdiCartaPorteData } from './useCfdiCartaPorteData';
import { useCfdiCartaPorteOperations } from './useCfdiCartaPorteOperations';
import {
  getDocumentColumns,
  getInstructionColumns,
  getDamageColumns,
} from './cfdiCartaPorteColumns';
import { CfdiCartaPorteSummaryCards } from './CfdiCartaPorteSummaryCards';
import { CfdiCartaPorteDocumentsTab } from './CfdiCartaPorteDocumentsTab';
import { CfdiCartaPorteSecondaryTabs } from './CfdiCartaPorteSecondaryTabs';
import { CfdiCartaPorteModals } from './CfdiCartaPorteModals';
import type { CfdiCartaPorteViewProps, CfdiCartaPorteTab } from './types';

export const CfdiCartaPorteView: React.FC<CfdiCartaPorteViewProps> = ({ companyId }) => {
  const { tokens } = useVortexTheme();
  const { user } = useAuth();
  const { t } = useVortexI18n();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [activeTab, setActiveTab] = useState<CfdiCartaPorteTab>('documents');

  const {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    documents,
    instructions,
    damages,
    damageCodes,
    loading,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    loadData,
    error,
    setError,
    totalStamped,
    totalAmountBilled,
    totalInstructions,
    totalDamages,
  } = useCfdiCartaPorteData(companyId);

  const operations = useCfdiCartaPorteOperations(selectedCompanyId, loadData, setError);

  const docColumns = getDocumentColumns({
    tokens,
    actionLoading: operations.actionLoading,
    onStamp: operations.handleStamp,
    onOpenCancel: operations.handleOpenCancel,
    onPrint: operations.handlePrint,
  });

  const instructionColumns = getInstructionColumns(tokens);
  const damageColumns = getDamageColumns(tokens);

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Billing.Cartaporte31comprobanteManagement">
      <VortexBlockShell
        blockId="blk-cfdicartaporte"
        code="BIL-CP-01"
        title={t('cfdiCartaPorte.title', 'CFDI 4.0 con Complemento Carta Porte')}
        subtitle={t(
          'cfdiCartaPorte.subtitle',
          'Emisión fiscal de Ingreso y Traslado, timbrado PAC, representaciones digitales con QR y directivas de ruta.'
        )}
        businessRulesKey="Billing.CfdiCartaPorte"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => operations.setIsNewDocModalOpen(true)}
            >
              {t('cfdiCartaPorte.btn.new', 'Nueva Carta Porte')}
            </VortexButton>

            <VortexButton
              tokens={tokens}
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading} disabled={loading}
            >
              {t('common.refresh', 'Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Carta Porte')}
              message={error}
              onRetry={loadData}
            />
          )}

          <CfdiCartaPorteSummaryCards
            tokens={tokens}
            totalStamped={totalStamped}
            totalAmountBilled={totalAmountBilled}
            totalInstructions={totalInstructions}
            totalDamages={totalDamages}
          />

          <VortexTabs
            tokens={tokens}
            activeTab={activeTab}
            onChange={(k) => setActiveTab(k as CfdiCartaPorteTab)}
            tabs={[
              { id: 'documents', label: 'Documentos Carta Porte', icon: FileText },
              { id: 'instructions', label: 'Cartas de Instrucciones', icon: Truck },
              { id: 'damages', label: 'Daños y Siniestros', icon: ShieldAlert },
              { id: 'browsers', label: 'Consultas Especializadas', icon: Layers },
              { id: 'lookups', label: 'Selectores y Ayudas', icon: Search },
            ]}
          />

          {activeTab === 'documents' && (
            <CfdiCartaPorteDocumentsTab
              tokens={tokens}
              documents={documents}
              columns={docColumns}
              loading={loading}
              searchFilter={searchFilter}
              setSearchFilter={setSearchFilter}
              statusFilter={statusFilter}
              setStatusFilter={setStatusFilter}
              onOpenNewDoc={() => operations.setIsNewDocModalOpen(true)}
            />
          )}

          <CfdiCartaPorteSecondaryTabs
            tokens={tokens}
            activeTab={activeTab}
            loading={loading}
            instructions={instructions}
            instructionColumns={instructionColumns}
            onOpenNewInstruction={() => operations.setIsNewInstructionModalOpen(true)}
            damages={damages}
            damageColumns={damageColumns}
            onOpenNewDamage={() => operations.setIsNewDamageModalOpen(true)}
            selectedBrowserKey={operations.selectedBrowserKey}
            setSelectedBrowserKey={operations.setSelectedBrowserKey}
            selectedLookupKey={operations.selectedLookupKey}
            setSelectedLookupKey={operations.setSelectedLookupKey}
            selectedLookupItem={operations.selectedLookupItem}
            setSelectedLookupItem={operations.setSelectedLookupItem}
          />

          <CfdiCartaPorteModals
            tokens={tokens}
            isNewDocModalOpen={operations.isNewDocModalOpen}
            setIsNewDocModalOpen={operations.setIsNewDocModalOpen}
            newDocForm={operations.newDocForm}
            setNewDocForm={operations.setNewDocForm}
            handleCreateDocument={operations.handleCreateDocument}
            isCancelModalOpen={operations.isCancelModalOpen}
            setIsCancelModalOpen={operations.setIsCancelModalOpen}
            cancelForm={operations.cancelForm}
            setCancelForm={operations.setCancelForm}
            selectedDoc={operations.selectedDoc}
            handleConfirmCancel={operations.handleConfirmCancel}
            isPrintModalOpen={operations.isPrintModalOpen}
            setIsPrintModalOpen={operations.setIsPrintModalOpen}
            printPayload={operations.printPayload}
            isNewInstructionModalOpen={operations.isNewInstructionModalOpen}
            setIsNewInstructionModalOpen={operations.setIsNewInstructionModalOpen}
            newInstructionForm={operations.newInstructionForm}
            setNewInstructionForm={operations.setNewInstructionForm}
            handleCreateInstruction={operations.handleCreateInstruction}
            isNewDamageModalOpen={operations.isNewDamageModalOpen}
            setIsNewDamageModalOpen={operations.setIsNewDamageModalOpen}
            newDamageForm={operations.newDamageForm}
            setNewDamageForm={operations.setNewDamageForm}
            damageCodes={damageCodes}
            handleCreateDamage={operations.handleCreateDamage}
            actionLoading={operations.actionLoading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
