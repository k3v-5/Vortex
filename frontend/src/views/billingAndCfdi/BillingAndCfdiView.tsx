import React, { useState, useEffect, useMemo } from 'react';
import {
  FileText,
  Truck,
  Ban,
  Receipt,
  BookOpen,
  Search,
  Plus,
  X,
  Building,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId as setGlobalActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { BillingAndCfdiTab, BillingAndCfdiViewProps } from './types';
import {
  createCfdiColumns,
  createCartaPorteColumns,
  createCancellationColumns,
  createRetentionColumns,
  createUsoCfdiColumns,
} from './billingAndCfdiColumns';
import { BillingAndCfdiSummaryCards } from './BillingAndCfdiSummaryCards';
import { BillingAndCfdiTabsContent } from './BillingAndCfdiTabsContent';
import { BillingAndCfdiModals } from './BillingAndCfdiModals';
import { useBillingAndCfdiData } from './useBillingAndCfdiData';
import { useBillingAndCfdiOperations } from './useBillingAndCfdiOperations';

export const BillingAndCfdiView: React.FC<BillingAndCfdiViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );
  const [activeCompanyId, setActiveCompanyId] = useState<number>(
    propCompanyId || getActiveCompanyId()
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(activeCompanyId), label: `Empresa ${activeCompanyId}` },
    ];
  }, [availableCompanies, activeCompanyId]);

  const currentCompany = useMemo(
    () => availableCompanies?.find((c) => c.id === activeCompanyId),
    [availableCompanies, activeCompanyId]
  );
  const companyRfc = currentCompany?.taxId || '';
  const companyLegalName = currentCompany?.name || '';

  useEffect(() => {
    if (propCompanyId && propCompanyId !== activeCompanyId) {
      setActiveCompanyId(propCompanyId);
      setGlobalActiveCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setActiveCompanyId(newCompanyId);
    setGlobalActiveCompanyId(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<BillingAndCfdiTab>('cfdis');

  const {
    loading,
    feedback,
    setFeedback,
    kpis,
    documents,
    cartaPorteList,
    retentionsList,
    cancellationsList,
    usoCfdiList,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    loadData,
  } = useBillingAndCfdiData(activeCompanyId);

  const ops = useBillingAndCfdiOperations(
    activeCompanyId,
    actorName,
    loadData,
    setFeedback,
    companyRfc,
    companyLegalName
  );

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    loadData();
  };

  const cfdiColumns = useMemo(
    () => createCfdiColumns(ops.handleStampCfdi, ops.openCancelModal),
    [ops.handleStampCfdi, ops.openCancelModal]
  );
  const cartaPorteColumns = useMemo(
    () => createCartaPorteColumns(ops.handleStampCartaPorte),
    [ops.handleStampCartaPorte]
  );
  const cancellationColumns = useMemo(
    () => createCancellationColumns(ops.handleProcessSatMock),
    [ops.handleProcessSatMock]
  );
  const retentionColumns = useMemo(
    () => createRetentionColumns(ops.handleStampRetention),
    [ops.handleStampRetention]
  );
  const usoCfdiColumns = useMemo(() => createUsoCfdiColumns(), []);

  return (
    <VortexBlockShell
      blockId="blk-billingandcfdi"
      code="BIL-02"
      title={t('Facturación Electrónica CFDI 4.0 & Carta Porte 3.1')}
      subtitle={t('Administración fiscal de CFDI 4.0, Carta Porte 3.1 con georreferenciación telemática, protocolo de cancelación y retenciones SAT.')}
      businessRulesKey="Billing.BillingAndCfdi"
      showBusinessRules={true}
      headerExtra={
        isPlatformOwner ? (
          <div className="w-80">
            <VortexSelect
              size="sm"
              value={String(activeCompanyId)}
              onChange={(val) => handleCompanyChange(Number(val))}
              options={companyOptions}
            />
          </div>
        ) : (
          <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
            <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            <span className="font-semibold text-[var(--vtx-textPrimary)]">
              {companyOptions.find((c) => c.value === String(activeCompanyId))?.label ||
                `Empresa ${activeCompanyId}`}
            </span>
          </div>
        )
      }
    >
      <div className="p-4 space-y-6">
        {feedback && (
          <div
            className={`mt-4 p-4 rounded-xl text-sm font-medium flex items-center justify-between ${
              feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            }`}
          >
            <span>{feedback.message}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setFeedback(null)}
              icon={X}
              title={t('Cerrar')}
            />
          </div>
        )}

        <BillingAndCfdiSummaryCards kpis={kpis} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as BillingAndCfdiTab)}
          tabs={[
            { id: 'cfdis', label: 'CFDIs Emitidos 4.0', icon: FileText },
            { id: 'carta-porte', label: 'Complementos Carta Porte 3.1', icon: Truck },
            { id: 'cancelaciones', label: 'Solicitudes de Cancelación SAT', icon: Ban },
            { id: 'retenciones', label: 'Retenciones e Información de Pagos', icon: Receipt },
            { id: 'uso-cfdi', label: 'Catálogo Uso CFDI', icon: BookOpen },
          ]}
        />

        <div className="flex flex-col sm:flex-row items-center justify-between gap-4 mt-6">
          <form onSubmit={handleSearch} className="flex items-center gap-2 w-full sm:w-auto">
            <div className="w-full sm:w-72">
              <VortexInput
                size="sm"
                placeholder={t('Buscar por folio, serie, UUID o RFC...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            {activeTab === 'cfdis' && (
              <div className="w-44">
                <VortexSelect
                  size="sm"
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estados' },
                    { value: 'PENDIENTE', label: 'PENDIENTE' },
                    { value: 'TIMBRADO', label: 'TIMBRADO' },
                    { value: 'CANCELADO', label: 'CANCELADO' },
                    { value: 'ERROR', label: 'ERROR' },
                  ]}
                />
              </div>
            )}
            <VortexButton
              type="submit"
              size="sm"
              variant="secondary"
              icon={Search}
              loading={loading}
              disabled={loading}
            >
              
              {t('Buscar')}
            </VortexButton>
          </form>

          <div className="flex items-center gap-2">
            {activeTab === 'cfdis' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewCfdiModal(true)}
              >
                Nuevo CFDI 4.0
              </VortexButton>
            )}
            {activeTab === 'carta-porte' && (
              <VortexButton
                variant="cryo"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewCartaPorteModal(true)}
              >
                Nueva Carta Porte 3.1
              </VortexButton>
            )}
            {activeTab === 'retenciones' && (
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowNewRetentionModal(true)}
              >
                Nueva Retención SAT
              </VortexButton>
            )}
          </div>
        </div>

        <BillingAndCfdiTabsContent
          activeTab={activeTab}
          loading={loading}
          documents={documents}
          cartaPorteList={cartaPorteList}
          cancellationsList={cancellationsList}
          retentionsList={retentionsList}
          usoCfdiList={usoCfdiList}
          cfdiColumns={cfdiColumns}
          cartaPorteColumns={cartaPorteColumns}
          cancellationColumns={cancellationColumns}
          retentionColumns={retentionColumns}
          usoCfdiColumns={usoCfdiColumns}
        />
      </div>

      <BillingAndCfdiModals ops={ops} />
    </VortexBlockShell>
  );
};
