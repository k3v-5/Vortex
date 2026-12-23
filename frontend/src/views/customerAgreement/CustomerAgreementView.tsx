import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { Building, RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { CustomerAgreementViewProps } from './customerAgreementTypes';
import { useCustomerAgreementData } from './useCustomerAgreementData';
import { useCustomerAgreementOperations } from './useCustomerAgreementOperations';
import { CustomerAgreementSummaryCards } from './CustomerAgreementSummaryCards';
import { CustomerAgreementTabs } from './CustomerAgreementTabs';
import { CustomerAgreementModalsPart1 } from './CustomerAgreementModalsPart1';
import { CustomerAgreementModalsPart2 } from './CustomerAgreementModalsPart2';

export const CustomerAgreementView: React.FC<CustomerAgreementViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const dataState = useCustomerAgreementData(companyId);
  const operations = useCustomerAgreementOperations(dataState);

  const {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    agreements,
    partners,
    loadAllData,
  } = dataState;

  return (
    <PermissionGuard screenKey="Commercial.CommercialAgreementBrowser">
      <VortexBlockShell
        blockId="blk-customeragreement"
        code="BIL-09"
        title={t('Convenios Comerciales y Tarifas')}
        subtitle={t('Facturación y Comercial · Matriz Tarifaria, Convenios con Clientes, Aliados Transportistas y Liquidaciones B1')}
        businessRulesKey="Billing.CustomerAgreement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadAllData}
              disabled={loading}
            >
              <RefreshCw className={`w-3.5 h-3.5 mr-1 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {errorMsg && (
            <div className="mb-4 p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] rounded-lg text-sm flex justify-between items-center">
              <span>{errorMsg}</span>
              <VortexButton size="xs" variant="ghost" onClick={() => setErrorMsg(null)}>{t('Cerrar')}</VortexButton>
            </div>
          )}
          {successMsg && (
            <div className="mb-4 p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded-lg text-sm flex justify-between items-center">
              <span>{successMsg}</span>
              <VortexButton size="xs" variant="ghost" onClick={() => setSuccessMsg(null)}>{t('Cerrar')}</VortexButton>
            </div>
          )}

          <CustomerAgreementSummaryCards summary={summary} />

          <CustomerAgreementTabs
            dataState={dataState}
            operations={operations}
          />

          <CustomerAgreementModalsPart1
            operations={operations}
            agreements={agreements}
          />

          <CustomerAgreementModalsPart2
            operations={operations}
            partners={partners}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CustomerAgreementView;
