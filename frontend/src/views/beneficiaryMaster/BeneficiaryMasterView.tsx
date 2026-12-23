import React, { useState, useEffect, useMemo } from 'react';
import { Building, Plus, RotateCcw } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type { BeneficiaryMasterTab, BeneficiaryMasterViewProps } from './types';
import {
  createBeneficiaryColumns,
  createBankAccountColumns,
  createDocumentColumns,
} from './beneficiaryMasterColumns';
import { BeneficiaryMasterSummaryCards } from './BeneficiaryMasterSummaryCards';
import { useBeneficiaryMasterData } from './useBeneficiaryMasterData';
import { useBeneficiaryMasterOperations } from './useBeneficiaryMasterOperations';
import { BeneficiaryPadronTab } from './BeneficiaryPadronTab';
import { BeneficiaryAccountsTab } from './BeneficiaryAccountsTab';
import { BeneficiaryDossierTab } from './BeneficiaryDossierTab';
import { BeneficiaryBrowsersTab } from './BeneficiaryBrowsersTab';
import { BeneficiaryLookupsTab } from './BeneficiaryLookupsTab';
import { BeneficiaryMasterModals } from './BeneficiaryMasterModals';

export const BeneficiaryMasterView: React.FC<BeneficiaryMasterViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || getActiveCompanyId()
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
      setActiveCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<BeneficiaryMasterTab>('padron');
  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  const {
    beneficiaries,
    loading,
    error,
    kpis,
    allBankAccounts,
    allDocuments,
    fetchBeneficiaries,
    refreshSelectedBeneficiary,
  } = useBeneficiaryMasterData(selectedCompanyId, searchTerm, statusFilter);

  const ops = useBeneficiaryMasterOperations(
    selectedCompanyId,
    fetchBeneficiaries,
    refreshSelectedBeneficiary
  );

  const beneficiaryColumns = useMemo(
    () =>
      createBeneficiaryColumns(tokens, (b) => {
        ops.setSelectedBeneficiary(b);
        ops.setIsDetailModalOpen(true);
      }),
    [tokens, ops]
  );

  const bankAccountColumns = useMemo(
    () =>
      createBankAccountColumns(tokens, (a) => {
        ops.setSelectedAccount(a);
        ops.setVerifyDecision('VERIFICADA');
        ops.setVerifyReason('');
        ops.setIsVerifyBankModalOpen(true);
      }),
    [tokens, ops]
  );

  const documentColumns = useMemo(() => createDocumentColumns(tokens), [tokens]);

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-beneficiary-master"
        code="MST-BEN-01"
        title="Padrón Maestro de Beneficiarios & Directorio CXP"
        subtitle={t('Administración corporativa de contratistas, validación interbancaria de cuentas CLABE para dispersión SPEI, expediente fiscal SAT y cumplimiento 32-D.')}
        businessRulesKey="Master.Beneficiaries"
        showBusinessRules={true}
        tokens={tokens}
        headerExtra={
          <div className="flex items-center gap-2 flex-wrap">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                  size="sm"
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                    `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton variant="cryo" size="sm" onClick={() => fetchBeneficiaries()}>
              <RotateCcw className="w-4 h-4 mr-1.5" />
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => ops.setIsNewBeneficiaryModalOpen(true)}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Beneficiario
            </VortexButton>
          </div>
        }
      >
        {(error || ops.actionError) && (
          <div className="p-4">
            <VortexErrorState
              title={t('Error en Padrón de Beneficiarios')}
              message={error || ops.actionError || ''}
              onRetry={() => fetchBeneficiaries()}
            />
          </div>
        )}

        <BeneficiaryMasterSummaryCards tokens={tokens} kpis={kpis} />

        <VortexTabs
          tokens={tokens}
          tabs={[
            { id: 'padron', label: 'Padrón de Beneficiarios' },
            { id: 'cuentas', label: 'Cuentas Bancarias CLABE' },
            { id: 'expediente', label: 'Expediente Digital SAT' },
            { id: 'browsers', label: 'Consultas Operativas (Browsers)' },
            { id: 'lookups', label: 'Catálogos y Selectores (Lookups)' },
          ]}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as BeneficiaryMasterTab)}
        />

        {activeTab === 'padron' && (
          <BeneficiaryPadronTab
            tokens={tokens}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            loading={loading}
            beneficiaries={beneficiaries}
            columns={beneficiaryColumns}
          />
        )}

        {activeTab === 'cuentas' && (
          <BeneficiaryAccountsTab
            tokens={tokens}
            loading={loading}
            accounts={allBankAccounts}
            columns={bankAccountColumns}
          />
        )}

        {activeTab === 'expediente' && (
          <BeneficiaryDossierTab
            tokens={tokens}
            loading={loading}
            documents={allDocuments}
            columns={documentColumns}
          />
        )}

        {activeTab === 'browsers' && (
          <BeneficiaryBrowsersTab tokens={tokens} selectedCompanyId={selectedCompanyId} />
        )}

        {activeTab === 'lookups' && <BeneficiaryLookupsTab tokens={tokens} />}
      </VortexBlockShell>

      <BeneficiaryMasterModals tokens={tokens} ops={ops} />
    </div>
  );
};
