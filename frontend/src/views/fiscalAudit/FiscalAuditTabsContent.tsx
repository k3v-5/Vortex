import { api } from '../../api/client';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  SatDownloadRequestDto,
  FiscalReconciliationDto,
  SatBlacklistRecordDto,
  FiscalRiskAssessmentDto,
  FiscalReconciliationItemDto,
} from '../../types/modular-engine';
import { ShieldAlert, Plus } from 'lucide-react';
import { FiscalAuditTabId } from './types';
import {
  getReconciliationItemColumns,
  getSatDownloadRequestColumns,
  getSatBlacklistColumns,
} from './fiscalAuditColumns';

interface FiscalAuditTabsContentProps {
  activeTab: FiscalAuditTabId;
  isLoading: boolean;
  reconciliations: FiscalReconciliationDto[];
  activeReconciliation: FiscalReconciliationDto | null;
  setActiveReconciliation: (rec: FiscalReconciliationDto | null) => void;
  setSelectedItemDetail: (item: FiscalReconciliationItemDto | null) => void;
  downloadRequests: SatDownloadRequestDto[];
  setIsDownloadModalOpen: (open: boolean) => void;
  blacklistRecords: SatBlacklistRecordDto[];
  setIsBlacklistModalOpen: (open: boolean) => void;
  auditRfc: string;
  setAuditRfc: (val: string) => void;
  auditVendorName: string;
  setAuditVendorName: (val: string) => void;
  auditVendorResult: FiscalRiskAssessmentDto | null;
  handleRunReconciliation: () => void;
  handleEvaluatePolicy: () => void;
  handleAuditVendor: () => void;
}

export const FiscalAuditTabsContent = ({
  activeTab,
  isLoading,
  reconciliations,
  activeReconciliation,
  setActiveReconciliation,
  setSelectedItemDetail,
  downloadRequests,
  setIsDownloadModalOpen,
  blacklistRecords,
  setIsBlacklistModalOpen,
  auditRfc,
  setAuditRfc,
  auditVendorName,
  setAuditVendorName,
  auditVendorResult,
  handleRunReconciliation,
  handleEvaluatePolicy,
  handleAuditVendor,
}: FiscalAuditTabsContentProps) => {
  const { t } = useVortexI18n();
  if (activeTab === 'reconciliation') {
    return (
      <div className="space-y-6">
        <div className="flex flex-wrap items-center justify-between gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
          <div className="flex items-center gap-4">
            {reconciliations.length > 0 && (
              <div className="w-64">
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
                  Historial de Corridas
                </label>
                <VortexSelect
                  value={activeReconciliation?.id?.toString() || ''}
                  onChange={async (val) => {
                    const id = Number(val);
                    if (id) {
                      const rec = await api.getFiscalReconciliationById(id);
                      setActiveReconciliation(rec);
                    }
                  }}
                  options={reconciliations.map((r) => ({
                    value: r.id.toString(),
                    label: `${r.folio} (${r.status})`,
                  }))}
                />
              </div>
            )}
          </div>
          <div className="flex items-center gap-2">
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={handleRunReconciliation}
              loading={isLoading} disabled={isLoading}
            >
              Nueva Corrida de Conciliación
            </VortexButton>
            {activeReconciliation && (
              <VortexButton
                variant="secondary"
                icon={ShieldAlert}
                onClick={handleEvaluatePolicy}
                loading={isLoading} disabled={isLoading}
              >
                Reevaluar Nivel de Riesgo
              </VortexButton>
            )}
          </div>
        </div>

        {activeReconciliation && (
          <>
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Registros SAT</span>
                <div className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1">
                  {activeReconciliation.totalSatRecords}
                </div>
                <span className="text-[11px] text-[var(--vtx-textMuted)]">Total comprobantes fiscales</span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Registros ERP</span>
                <div className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1">
                  {activeReconciliation.totalErpRecords}
                </div>
                <span className="text-[11px] text-[var(--vtx-textMuted)]">Pólizas y facturas registradas</span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Discrepancias Detectadas</span>
                <div className="text-2xl font-bold text-[var(--vtx-semanticWarnText)] mt-1">
                  {activeReconciliation.discrepanciesCount}
                </div>
                <span className="text-[11px] text-[var(--vtx-semanticWarnText)]">Diferencias de estatus o monto</span>
              </div>
              <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
                <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Riesgo Crítico</span>
                <div className="text-2xl font-bold text-[var(--vtx-semanticCritText)] mt-1">
                  {activeReconciliation.criticalRiskCount}
                </div>
                <span className="text-[11px] text-[var(--vtx-semanticCritText)]">Comprobantes cancelados / 69-B</span>
              </div>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden">
              <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
                <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">
                  Partidas de la Conciliación ({activeReconciliation.folio})
                </h3>
                <span className="text-xs font-semibold px-2.5 py-1 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                  Nivel de Riesgo Global: {activeReconciliation.overallRiskLevel}
                </span>
              </div>
              <VortexDataTable<FiscalReconciliationItemDto>
                data={activeReconciliation.items || []}
                rowKey="id"
                emptyMessage="No hay partidas discrepantes registradas en esta conciliación."
                columns={getReconciliationItemColumns(setSelectedItemDetail)}
              />
            </div>
          </>
        )}
      </div>
    );
  }

  if (activeTab === 'downloads') {
    return (
      <div className="space-y-4">
        <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
          <div>
            <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Paquetes de Descarga WebService SAT</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Solicitudes masivas autenticadas con FIEL / Certificados SAT
            </p>
          </div>
          <VortexButton variant="primary" icon={Plus} onClick={() => setIsDownloadModalOpen(true)}>
            Nueva Solicitud SAT
          </VortexButton>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden">
          <VortexDataTable<SatDownloadRequestDto>
            data={downloadRequests}
            rowKey="id"
            emptyMessage="No hay solicitudes de descarga activas."
            columns={getSatDownloadRequestColumns()}
          />
        </div>
      </div>
    );
  }

  if (activeTab === 'blacklist') {
    return (
      <div className="space-y-4">
        <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
          <div>
            <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">
              Padrón de Contribuyentes Art. 69 y 69-B del CFF
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Publicaciones del DOF y SAT (EFOS, No Localizados y Condonados)
            </p>
          </div>
          <VortexButton variant="danger" icon={Plus} onClick={() => setIsBlacklistModalOpen(true)}>
            Registrar en Lista Negra
          </VortexButton>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden">
          <VortexDataTable<SatBlacklistRecordDto>
            data={blacklistRecords}
            rowKey="id"
            emptyMessage="No hay registros en la lista negra cargados."
            columns={getSatBlacklistColumns()}
          />
        </div>
      </div>
    );
  }

  return (
    <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] space-y-6">
      <div>
        <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
          Evaluación Predictiva y Validación de Proveedor
        </h3>
        <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
          Verifica un RFC ante el padrón de listas negras (69/69-B) y revisa facturas canceladas en SAT con saldo vivo en el ERP.
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            RFC del Proveedor
          </label>
          <VortexInput
            placeholder="RFC a consultar (12 o 13 caracteres)"
            value={auditRfc}
            onChange={(val) => setAuditRfc(val.toUpperCase())}
            className="font-mono font-semibold"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] uppercase mb-1">
            
            {t('Razón Social')}
          </label>
          <VortexInput value={auditVendorName} onChange={setAuditVendorName} />
        </div>
        <div className="flex items-end">
          <VortexButton variant="primary" onClick={handleAuditVendor} className="w-full">
            Ejecutar Dictamen de Riesgo Fiscal
          </VortexButton>
        </div>
      </div>

      {auditVendorResult && (
        <div className="p-4 rounded-lg border bg-[var(--vtx-bgElevated)] space-y-3 mt-4">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textSecondary)]">
              Dictamen Fiscal ({auditVendorResult.policyApplied})
            </span>
            <span
              className={`px-3 py-1 rounded-full border font-bold text-xs ${
                auditVendorResult.isBlocked
                  ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
                  : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
              }`}
            >
              {auditVendorResult.isBlocked ? 'OPERACIÓN BLOQUEADA' : 'OPERACIÓN AUTORIZADA'}
            </span>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-xs pt-2 border-t border-[var(--vtx-borderDefault)]">
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Nivel de Riesgo:</span>
              <strong className="text-sm font-bold text-[var(--vtx-textPrimary)]">{auditVendorResult.riskLevel}</strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">CFDI Cancelados en SAT activos en ERP:</span>
              <strong className="text-sm font-bold text-[var(--vtx-semanticCritText)]">
                {auditVendorResult.activeSatCancelledInvoices} comprobante(s)
              </strong>
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block">Exposición Fiscal en Riesgo:</span>
              <strong className="text-sm font-bold text-[var(--vtx-semanticCritText)]">
                ${auditVendorResult.fiscalExposureAmount.toLocaleString('es-MX', {
                  minimumFractionDigits: 2,
                })}{' '}
                MXN
              </strong>
            </div>
          </div>

          <div className="text-xs bg-[var(--vtx-bgSurface)] p-3 rounded border border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
            <strong>Fundamento y Motivo:</strong> {auditVendorResult.blockingReason}
          </div>
        </div>
      )}
    </div>
  );
};
