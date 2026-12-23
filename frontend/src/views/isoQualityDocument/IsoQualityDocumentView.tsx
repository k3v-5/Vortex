import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  FileText,
  Folder,
  Printer,
  UserCheck,
  ShieldCheck,
  RefreshCw,
  Plus,
  Building,
} from 'lucide-react';
import type { IsoQualityDocumentViewProps } from './types';
import { useIsoQualityDocumentData } from './useIsoQualityDocumentData';
import { useIsoQualityDocumentOperations } from './useIsoQualityDocumentOperations';
import { useIsoQualityDocumentColumns } from './IsoQualityDocumentColumns';
import { IsoQualityDocumentSummaryCards } from './IsoQualityDocumentSummaryCards';
import { IsoQualityDocumentTabs } from './IsoQualityDocumentTabs';
import { IsoQualityDocumentModals } from './IsoQualityDocumentModals';

export const IsoQualityDocumentView: React.FC<IsoQualityDocumentViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const data = useIsoQualityDocumentData(initialCompanyId);
  const ops = useIsoQualityDocumentOperations(
    data.selectedCompanyId,
    data.actorName,
    data.loadData,
    data.setDispatchEvaluation
  );
  const columns = useIsoQualityDocumentColumns(
    ops.openReviseModal,
    ops.handleValidateTripDocument
  );

  return (
    <PermissionGuard screenKey="Executive.IsoQualityDocumentManagement">
      <VortexBlockShell
        blockId="blk-isoqualitydocument"
        code="MST-10"
        title={t('Gestión Documental ISO 9001, Calidad y Expedientes Digitales')}
        subtitle={t('Calidad y Cumplimiento · Control de Información Documentada, Retención Legal, Checklists de Personal y Bóveda Digital')}
        businessRulesKey="Executive.IsoQualityDocument"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
            {data.isPlatformOwner && data.companyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.selectedCompanyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={data.companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {data.companyOptions.find(
                    (c) => c.value === String(data.selectedCompanyId)
                  )?.label || 'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              icon={RefreshCw}
              loading={data.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {data.activeTab === 'documentos' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowDocModal(true)}
                icon={Plus}
              >
                Nuevo Documento SGC
              </VortexButton>
            )}
            {data.activeTab === 'retencion' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowRetentionModal(true)}
                icon={Plus}
              >
                Nueva Regla
              </VortexButton>
            )}
            {data.activeTab === 'copias' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowCopyModal(true)}
                icon={Printer}
              >
                Emitir Copia
              </VortexButton>
            )}
            {data.activeTab === 'expedientes' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowAttachmentModal(true)}
                icon={Plus}
              >
                Adjuntar Expediente
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          {(data.error || ops.actionError) && (
            <VortexErrorState
              title={t('Error en Gestión Documental ISO')}
              message={data.error || ops.actionError || ''}
              onRetry={() => {
                data.setError(null);
                ops.setActionError(null);
                data.loadData();
              }}
            />
          )}

          <IsoQualityDocumentSummaryCards kpis={data.kpis} />

          <VortexTabs
            tabs={[
              { id: 'documentos', label: 'Matriz SGC ISO 9001', icon: FileText },
              { id: 'retencion', label: 'Retención y Disposición', icon: Folder },
              { id: 'copias', label: 'Copias No Controladas', icon: Printer },
              { id: 'checklists', label: 'Checklists de Personal', icon: UserCheck },
              { id: 'expedientes', label: 'Expedientes & Despacho', icon: ShieldCheck },
            ]}
            activeTab={data.activeTab}
            onChange={(tabId: any) => data.setActiveTab(tabId)}
          />

          <IsoQualityDocumentTabs
            activeTab={data.activeTab}
            searchTerm={data.searchTerm}
            setSearchTerm={data.setSearchTerm}
            statusFilter={data.statusFilter}
            setStatusFilter={data.setStatusFilter}
            filterEntityType={data.filterEntityType}
            setFilterEntityType={data.setFilterEntityType}
            documents={data.documents}
            retentionPolicies={data.retentionPolicies}
            uncontrolledCopies={data.uncontrolledCopies}
            checklists={data.checklists}
            checklistItems={data.checklistItems}
            tripDocuments={data.tripDocuments}
            attachments={data.attachments}
            dispatchEvaluation={data.dispatchEvaluation}
            columns={columns}
            ops={ops}
          />
        </div>

        <IsoQualityDocumentModals ops={ops} documents={data.documents} />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
