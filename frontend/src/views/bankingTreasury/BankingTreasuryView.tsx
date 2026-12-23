import React, { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  Landmark,
  ArrowRightLeft,
  FileCheck2,
  CheckCircle2,
  AlertTriangle,
  Users,
  Search,
  RefreshCw,
  Plus,
  Download,
  Upload,
  Lock,
  Coins,
  Building,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { BankingTreasuryTab, BankingTreasuryViewProps } from './types';
import { useBankingTreasuryData } from './useBankingTreasuryData';
import { useBankingTreasuryOperations } from './useBankingTreasuryOperations';
import { BankingTreasurySummaryCards } from './BankingTreasurySummaryCards';
import { BankingTreasuryAccountsTab } from './BankingTreasuryAccountsTab';
import { BankingTreasuryMovementsTab } from './BankingTreasuryMovementsTab';
import { BankingTreasuryReconciliationTab } from './BankingTreasuryReconciliationTab';
import { BankingTreasuryTransfersTab } from './BankingTreasuryTransfersTab';
import { BankingTreasuryBeneficiariesTab } from './BankingTreasuryBeneficiariesTab';
import { BankingTreasuryModals } from './BankingTreasuryModals';

export const BankingTreasuryView: React.FC<BankingTreasuryViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || user?.activeCompanyId || 1);

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
      setActiveCompanyId(companyId);
    }
  }, [companyId]);

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  const [activeTab, setActiveTab] = useState<BankingTreasuryTab>('accounts');

  const {
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    dashboard,
    accounts,
    movements,
    transfers,
    beneficiaries,
    conciliations,
    selectedAccountId,
    movementStatusFilter,
    setMovementStatusFilter,
    transferStatusFilter,
    setTransferStatusFilter,
    beneficiaryTypeFilter,
    setBeneficiaryTypeFilter,
    searchTerm,
    setSearchTerm,
    filteredAccounts,
    filteredMovements,
    filteredTransfers,
    filteredBeneficiaries,
    loadData,
  } = useBankingTreasuryData(selectedCompanyId);

  const operations = useBankingTreasuryOperations({
    selectedCompanyId,
    selectedAccountId,
    accounts,
    loadData,
    setLoading,
    setFeedbackMessage,
  });

  return (
    <VortexBlockShell
      blockId="blk-bankingtreasury"
      code="TRZ-02"
      title="Tesorería y Gestión Bancaria Corporativa"
      subtitle={t('Control de cuentas bancarias, traspasos con firma dual, dispersiones masivas CEP y conciliación automatizada con sello digital.')}
      businessRulesKey="Treasury.BankingTreasury"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-[var(--vtx-bgSurface)] p-6 rounded-xl shadow-sm border border-[var(--vtx-borderDefault)]">
          <div>
            <div className="flex items-center gap-3">
              <Landmark className="h-8 w-8 text-[var(--vtx-semanticCryoText)]" />
              <div>
                <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)]">
                  Gestión Integral de Bancos, Tesorería y Conciliación Automatizada
                </h1>
                <p className="text-sm text-[var(--vtx-textMuted)]">
                  Cuentas bancarias corporativas, conciliación heurística en dos pasos, layouts de dispersión masiva y traspasos con firma dual
                </p>
              </div>
            </div>

            <div className="flex flex-wrap gap-2 mt-3">
              <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
                Algoritmo Banxico CLABE [3,7,1]
              </span>
              <span className="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
                Folio de Control
              </span>
            </div>
          </div>

          <div className="flex flex-col sm:flex-row items-end sm:items-center gap-3">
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
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-lg border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || 'Empresa Activa'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              disabled={loading}
              loading={loading}
              icon={RefreshCw}
              title={t('Refrescar datos')}
            >
              
              {t('Actualizar')}
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              icon={ArrowRightLeft}
              onClick={() => operations.setShowTransferModal(true)}
            >
              Nuevo Traspaso
            </VortexButton>
          </div>
        </div>

        {feedbackMessage && (
          <div
            className={`p-4 rounded-xl flex items-center justify-between border ${
              feedbackMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-3">
              {feedbackMessage.type === 'success' ? (
                <CheckCircle2 className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="h-5 w-5 text-[var(--vtx-semanticCritText)]" />
              )}
              <span className="text-sm font-medium">{feedbackMessage.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setFeedbackMessage(null)}
              className="text-[var(--vtx-textMuted)] hover:text-[var(--vtx-textSecondary)] hover:text-[var(--vtx-textPrimary)] ml-4"
            >
              ✕
            </VortexButton>
          </div>
        )}

        <BankingTreasurySummaryCards dashboard={dashboard} />

        <div className="bg-[var(--vtx-bgSurface)] rounded-xl shadow-sm border border-[var(--vtx-borderDefault)] overflow-hidden">
          <VortexTabs
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as BankingTreasuryTab)}
            tabs={[
              { id: 'accounts', label: `Cuentas Bancarias (${accounts.length})`, icon: Landmark },
              { id: 'movements', label: `Movimientos (${movements.length})`, icon: Coins },
              { id: 'reconciliation', label: `Conciliación de Extractos (${conciliations.length})`, icon: FileCheck2 },
              { id: 'transfers', label: `Traspasos Propios (${transfers.length})`, icon: ArrowRightLeft },
              { id: 'beneficiariesAndLayouts', label: `Beneficiarios y Layouts (${beneficiaries.length})`, icon: Users },
            ]}
          />

          <div className="p-4 bg-[var(--vtx-bgSurface)] border-b border-[var(--vtx-borderDefault)] flex flex-wrap items-center justify-between gap-3">
            <div className="w-80">
              <VortexInput
                size="sm"
                placeholder={t('Buscar por banco, folio, CLABE, concepto, referencia o beneficiario...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                leadingIcon={Search}
              />
            </div>

            {activeTab === 'movements' && (
              <div className="w-52">
                <VortexSelect
                  size="sm"
                  value={movementStatusFilter}
                  onChange={(val) => setMovementStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'REGISTRADO', label: 'Registrado' },
                    { value: 'CONCILIADO', label: 'Conciliado' },
                    { value: 'CANCELADO', label: 'Cancelado' },
                  ]}
                />
              </div>
            )}

            {activeTab === 'transfers' && (
              <div className="w-56">
                <VortexSelect
                  size="sm"
                  value={transferStatusFilter}
                  onChange={(val) => setTransferStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'APLICADO', label: 'Aplicado' },
                    { value: 'PENDIENTE_AUTORIZACION', label: 'Pendiente Autorización' },
                    { value: 'BORRADOR', label: 'Borrador' },
                  ]}
                />
              </div>
            )}

            {activeTab === 'beneficiariesAndLayouts' && (
              <div className="w-52">
                <VortexSelect
                  size="sm"
                  value={beneficiaryTypeFilter}
                  onChange={(val) => setBeneficiaryTypeFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Tipos' },
                    { value: 'PROVEEDOR', label: 'Proveedores' },
                    { value: 'OPERADOR', label: 'Operadores' },
                    { value: 'EMPLEADO', label: 'Empleados' },
                    { value: 'ACREEDOR', label: 'Acreedores' },
                  ]}
                />
              </div>
            )}

            <div className="flex items-center gap-2">
              {activeTab === 'reconciliation' && (
                <>
                  <VortexButton
                    variant="secondary"
                    size="sm"
                    icon={Upload}
                    onClick={() => operations.setShowImportStatementModal(true)}
                  >
                    Importar Extracto
                  </VortexButton>

                  <VortexButton
                    variant="primary"
                    size="sm"
                    icon={FileCheck2}
                    disabled={loading}
                    loading={loading}
                    onClick={operations.handleAutoReconcile}
                  >
                    Auto-Conciliación IA
                  </VortexButton>

                  <VortexButton
                    variant="cryo"
                    size="sm"
                    icon={Lock}
                    onClick={() => operations.setShowCloseConciliationModal(true)}
                  >
                    Cierre con Sello Digital
                  </VortexButton>
                </>
              )}

              {activeTab === 'beneficiariesAndLayouts' && (
                <>
                  <VortexButton
                    variant="primary"
                    size="sm"
                    icon={Plus}
                    onClick={() => operations.setShowBeneficiaryModal(true)}
                  >
                    Nueva Cuenta Beneficiario
                  </VortexButton>

                  <VortexButton
                    variant="secondary"
                    size="sm"
                    icon={Download}
                    onClick={() => operations.setShowLayoutModal(true)}
                  >
                    Generar Layout Masivo
                  </VortexButton>
                </>
              )}
            </div>
          </div>

          <div className="p-6">
            {activeTab === 'accounts' && <BankingTreasuryAccountsTab accounts={filteredAccounts} />}
            {activeTab === 'movements' && <BankingTreasuryMovementsTab movements={filteredMovements} />}
            {activeTab === 'reconciliation' && <BankingTreasuryReconciliationTab conciliations={conciliations} />}
            {activeTab === 'transfers' && <BankingTreasuryTransfersTab transfers={filteredTransfers} />}
            {activeTab === 'beneficiariesAndLayouts' && <BankingTreasuryBeneficiariesTab beneficiaries={filteredBeneficiaries} />}
          </div>
        </div>

        <BankingTreasuryModals
          accounts={accounts}
          beneficiaries={beneficiaries}
          loading={loading}
          showTransferModal={operations.showTransferModal}
          setShowTransferModal={operations.setShowTransferModal}
          transferForm={operations.transferForm}
          setTransferForm={operations.setTransferForm}
          handleCreateTransfer={operations.handleCreateTransfer}
          showImportStatementModal={operations.showImportStatementModal}
          setShowImportStatementModal={operations.setShowImportStatementModal}
          importForm={operations.importForm}
          setImportForm={operations.setImportForm}
          handleImportStatement={operations.handleImportStatement}
          showAutoReconcileModal={operations.showAutoReconcileModal}
          setShowAutoReconcileModal={operations.setShowAutoReconcileModal}
          lastAutoReconcileResult={operations.lastAutoReconcileResult}
          showCloseConciliationModal={operations.showCloseConciliationModal}
          setShowCloseConciliationModal={operations.setShowCloseConciliationModal}
          closeConciliationForm={operations.closeConciliationForm}
          setCloseConciliationForm={operations.setCloseConciliationForm}
          handleCloseConciliation={operations.handleCloseConciliation}
          showBeneficiaryModal={operations.showBeneficiaryModal}
          setShowBeneficiaryModal={operations.setShowBeneficiaryModal}
          beneficiaryForm={operations.beneficiaryForm}
          setBeneficiaryForm={operations.setBeneficiaryForm}
          handleRegisterBeneficiary={operations.handleRegisterBeneficiary}
          showLayoutModal={operations.showLayoutModal}
          setShowLayoutModal={operations.setShowLayoutModal}
          layoutForm={operations.layoutForm}
          setLayoutForm={operations.setLayoutForm}
          toggleLayoutBeneficiary={operations.toggleLayoutBeneficiary}
          updateLayoutAmount={operations.updateLayoutAmount}
          updateLayoutConcept={operations.updateLayoutConcept}
          handleGenerateLayout={operations.handleGenerateLayout}
        />
      </div>
    </VortexBlockShell>
  );
};
