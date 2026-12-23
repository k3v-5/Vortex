import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  FileText,
  Package,
  DownloadCloud,
  Plus,
  ShieldCheck,
  FileCode,
  Building,
} from 'lucide-react';
import { CartaPorteAddendaViewProps, CartaPorteAddendaTab } from './types';
import { CartaPorteAddendaSummaryCards } from './CartaPorteAddendaSummaryCards';
import { useCartaPorteAddendaData } from './useCartaPorteAddendaData';
import { useCartaPorteAddendaOperations } from './useCartaPorteAddendaOperations';
import { CartaPorteAddendaTabsContent } from './CartaPorteAddendaTabsContent';
import { CartaPorteAddendaModals } from './CartaPorteAddendaModals';

export const CartaPorteAddendaView = ({
  companyId: propCompanyId = getActiveCompanyId(),
}: CartaPorteAddendaViewProps) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [activeTab, setActiveTab] = useState<CartaPorteAddendaTab>('cartas-porte');
  const [companyId, setCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || 1
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const data = useCartaPorteAddendaData(companyId);

  const operations = useCartaPorteAddendaOperations({
    companyId,
    selectedDocument: data.selectedDocument,
    setSelectedDocument: data.setSelectedDocument,
    loadData: data.loadData,
    userName: user?.fullName || user?.username || '',
  });

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === companyId)?.name ||
    'Vortex Transportes';

  return (
    <VortexBlockShell
      blockId="blk-cartaporteaddenda"
      code="BIL-04"
      title={t('Carta Porte 3.1 y Addendas Comerciales EDI')}
      subtitle={t('Emisión y timbrado CFDI 4.0 con complemento Carta Porte 3.1, mercancías HazMat, validación de retención 4% LIVA y addendas corporativas.')}
      businessRulesKey="Billing.CartaPorteAddenda"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner && availableCompanies && availableCompanies.length > 0 ? (
            <div className="w-80">
              <VortexSelect
                value={String(companyId)}
                onChange={(val) => handleCompanyChange(Number(val))}
                options={availableCompanies.map((c) => ({
                  value: String(c.id),
                  label: `${c.id} - ${c.name}`,
                }))}
                size="sm"
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-lg border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {activeCompanyName}
              </span>
            </div>
          )}

          <VortexButton
            size="sm"
            icon={Plus}
            onClick={() => operations.setShowCreateModal(true)}
          >
            Emitir Carta Porte
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {(data.error || operations.actionError) && (
          <VortexErrorState
            title={t('Error en Carta Porte 3.1 & Addendas')}
            message={data.error || operations.actionError || ''}
            onRetry={() => {
              data.setError(null);
              operations.setActionError(null);
              data.loadData();
            }}
          />
        )}
        {operations.successMessage && (
          <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] flex items-center justify-between text-sm">
            <span>{operations.successMessage}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => operations.setSuccessMessage(null)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}
        <CartaPorteAddendaSummaryCards dashboard={data.dashboard} />

        <VortexTabs
          tabs={[
            { id: 'cartas-porte', label: 'Bandeja Cartas Porte SAT 3.1', icon: FileText },
            { id: 'mercancias', label: 'Mercancías & HazMat NOM-002', icon: Package },
            { id: 'addendas', label: 'Motor de Addendas Corporativas EDI', icon: FileCode },
            { id: 'proveedores', label: 'Carta Porte Proveedores CxP (LIVA 4%)', icon: ShieldCheck },
            { id: 'descarga-masiva', label: 'Descarga Masiva & Auditoría SAT', icon: DownloadCloud },
          ]}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as CartaPorteAddendaTab)}
        />

        <CartaPorteAddendaTabsContent
          activeTab={activeTab}
          loading={data.loading}
          documents={data.documents}
          selectedDocument={data.selectedDocument}
          setSelectedDocument={data.setSelectedDocument}
          thirdPartyValidations={data.thirdPartyValidations}
          addendaLayouts={data.addendaLayouts}
          searchTerm={data.searchTerm}
          setSearchTerm={data.setSearchTerm}
          statusFilter={data.statusFilter}
          setStatusFilter={data.setStatusFilter}
          cfdiTypeFilter={data.cfdiTypeFilter}
          setCfdiTypeFilter={data.setCfdiTypeFilter}
          loadData={data.loadData}
          handleStamp={operations.handleStamp}
          handleApproveThirdParty={operations.handleApproveThirdParty}
          onOpenCancel={(doc) => {
            data.setSelectedDocument(doc);
            operations.setShowCancelModal(true);
          }}
          onOpenAddCargo={() => operations.setShowAddCargoModal(true)}
          onOpenAddStop={() => operations.setShowAddStopModal(true)}
          onOpenAddenda={() => operations.setShowAddendaModal(true)}
          onOpenValidateThirdParty={() => operations.setShowValidateModal(true)}
          onOpenMassDownload={() => operations.setShowDownloadModal(true)}
          downloadResult={operations.downloadResult}
        />

        <CartaPorteAddendaModals operations={operations} />
      </div>
    </VortexBlockShell>
  );
};
