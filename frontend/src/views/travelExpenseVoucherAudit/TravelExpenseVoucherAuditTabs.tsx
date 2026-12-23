import React from 'react';
import {
  VortexTabs,
  VortexDataTable,
  VortexButton,
  VortexEmptyState,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import { Plus, FileText, Layers } from 'lucide-react';
import { TravelExpenseVoucherAuditState } from './useTravelExpenseVoucherAuditState';
import { TravelExpenseVoucherAuditVouchersTab } from './TravelExpenseVoucherAuditVouchersTab';
import {
  getAuditQueueColumns,
  batchesColumns,
  getExtraordinaryColumns,
} from './travelExpenseVoucherAuditColumns';
import {
  ExpenseVoucherAuditHeaderDto,
  ExpenseVoucherAuditDetailDto,
  ExtraordinaryExpenseAuthorizationDto,
} from '../../types/modular-engine';

interface TravelExpenseVoucherAuditTabsProps {
  state: TravelExpenseVoucherAuditState;
  onAuditDetail: (d: ExpenseVoucherAuditDetailDto) => void;
  onAuthorizeExtraordinary: (ex: ExtraordinaryExpenseAuthorizationDto) => void;
  onAuthorizeVoucher: (h: ExpenseVoucherAuditHeaderDto) => void;
  onFinalizeVerification: (h: ExpenseVoucherAuditHeaderDto) => void;
  onLoadAttachments: (headerId: number) => void;
}

export const TravelExpenseVoucherAuditTabs: React.FC<TravelExpenseVoucherAuditTabsProps> = ({
  state,
  onAuditDetail,
  onAuthorizeExtraordinary,
  onAuthorizeVoucher,
  onFinalizeVerification,
  onLoadAttachments,
}) => {
  const { t } = useVortexI18n();
  const auditQueueColumns = getAuditQueueColumns(onAuditDetail);
  const extraordinaryColumns = getExtraordinaryColumns(onAuthorizeExtraordinary);

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as any)}
        tabs={[
          { id: 'vouchers', label: `Solicitudes y Comprobaciones (${state.headers.length})` },
          { id: 'auditQueue', label: 'Mesa de Control y Auditoría Fiscal' },
          { id: 'attachments', label: 'Bóveda Digital CFDI & Anexos' },
          { id: 'consolidation', label: `Fusión & Consolidado Nómina / CXP (${state.batches.length})` },
          { id: 'extraordinary', label: `Gastos Extraordinarios (${state.extraordinaryExpenses.length})` },
        ]}
      />

      {state.activeTab === 'vouchers' && (
        <TravelExpenseVoucherAuditVouchersTab
          state={state}
          onAuditDetail={onAuditDetail}
          onAuthorizeVoucher={onAuthorizeVoucher}
          onFinalizeVerification={onFinalizeVerification}
          onLoadAttachments={onLoadAttachments}
        />
      )}

      {state.activeTab === 'auditQueue' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5 space-y-4">
          <div className="border-b border-[var(--vtx-borderDefault)] pb-3">
            <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
              Mesa de Validación Fiscal & Auditoría SAT (LISR Art. 28)
            </h3>
            <p className="text-xs text-[var(--vtx-textSecondary)]">
              Inspección de folios fiscales UUID, verificación en listas negras EFOS/EDOS y autorización de deducibilidad
            </p>
          </div>

          <VortexDataTable<ExpenseVoucherAuditDetailDto>
            data={state.details}
            columns={auditQueueColumns}
            emptyMessage="No hay partidas pendientes de auditar."
          />
        </div>
      )}

      {state.activeTab === 'attachments' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5 space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-3">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Bóveda de Evidencias Digitales & CFDI XML / PDF
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Almacenamiento inmutable con validación de integridad Control para auditorías SAT
              </p>
            </div>
            {state.selectedHeader && (
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => {
                  state.setAttachmentForm({
                    ...state.attachmentForm,
                    expenseHeaderId: state.selectedHeader!.id,
                  });
                  state.setIsUploadAttachmentModalOpen(true);
                }}
              >
                Cargar Anexo Digital
              </VortexButton>
            )}
          </div>

          {state.selectedHeaderAttachments.length === 0 ? (
            <VortexEmptyState
              title="Sin documentos anexos"
              description="La solicitud seleccionada no cuenta con archivos digitales anexados."
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {state.selectedHeaderAttachments.map((att) => (
                <div
                  key={att.id}
                  className="bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-lg p-4 space-y-3"
                >
                  <div className="flex items-start justify-between gap-2">
                    <div className="flex items-center gap-2">
                      <FileText className="w-5 h-5 text-[var(--vtx-accentPrimary)] shrink-0" />
                      <div>
                        <div className="text-sm font-semibold text-[var(--vtx-textPrimary)] truncate max-w-[200px]" title={att.fileName}>
                          {att.fileName}
                        </div>
                        <div className="text-[10px] text-[var(--vtx-textMuted)]">
                          {(att.fileSizeBytes / 1024).toFixed(1)} KB | {att.attachmentCategory}
                        </div>
                      </div>
                    </div>
                    <VortexStatusBadge
                      status={att.fileExtension.toLowerCase() === '.xml' ? 'OK' : 'DEFAULT'}
                      labelOverride={att.fileExtension.toLowerCase() === '.xml' ? 'CFDI XML' : 'Anexo'}
                    />
                  </div>

                  <div className="text-[10px] text-[var(--vtx-textMuted)] space-y-1">
                    <div>{t('Ruta:')} <span className="font-mono text-[var(--vtx-textSecondary)]">{att.storagePath}</span></div>
                    <div className="font-mono truncate" title={att.hashSha256}>
                      SHA256: {att.hashSha256}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}

      {state.activeTab === 'consolidation' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5 space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-3">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Lotes Consolidados para Nómina & Cuentas por Pagar
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Agrupación de múltiples folios de viáticos por operador para retenciones y liquidaciones semanales
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Layers}
              onClick={() => state.setIsConsolidateModalOpen(true)}
            >
              Consolidar Folios
            </VortexButton>
          </div>

          {state.batches.length === 0 ? (
            <VortexEmptyState
              title="Sin lotes consolidados"
              description="No hay lotes de comprobaciones fusionadas para nómina actualmente."
            />
          ) : (
            <VortexDataTable
              data={state.batches}
              columns={batchesColumns}
              emptyMessage="No hay lotes de comprobaciones fusionadas para nómina actualmente."
            />
          )}
        </div>
      )}

      {state.activeTab === 'extraordinary' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5 space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-3">
            <div>
              <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
                Autorización de Gastos Extraordinarios en Ruta
              </h3>
              <p className="text-xs text-[var(--vtx-textSecondary)]">
                Aprobación gerencial para contingencias, maniobras especiales, pernoctas forzadas y rescate carretero
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => state.setIsExtraordinaryModalOpen(true)}
            >
              Registrar Extraordinario
            </VortexButton>
          </div>

          {state.extraordinaryExpenses.length === 0 ? (
            <VortexEmptyState
              title="Sin gastos extraordinarios"
              description="No hay incidencias de gastos extraordinarios pendientes de dictaminar."
            />
          ) : (
            <VortexDataTable
              data={state.extraordinaryExpenses}
              columns={extraordinaryColumns}
              emptyMessage="No hay incidencias de gastos extraordinarios pendientes de dictaminar."
            />
          )}
        </div>
      )}
    </div>
  );
};
