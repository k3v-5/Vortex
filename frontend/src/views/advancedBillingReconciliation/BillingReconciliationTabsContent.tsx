import React from 'react';
import {
  UploadCloud,
  CheckCircle2,
  AlertTriangle,
  Plus,
  ShieldCheck,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { useVortexTheme } from '../../components/vortex/VortexThemeContext';
import {
  AdvancedBillingMasterInvoiceDto,
  XmlIngestionBatchPackageDto,
  PendingDocumentAuditAlertDto,
  PaymentReconciliationApplicationDto,
  CustomerDebitNoteItemDto,
  BillingFrequencyScheduleDto,
} from '../../types/modular-engine';
import { BillingReconciliationTabId } from './types';
import {
  createMasterInvoiceColumns,
  paymentReconciliationColumns,
} from './billingReconciliationColumns';

interface BillingReconciliationTabsContentProps {
  activeTab: BillingReconciliationTabId;
  activeCompanyId: number;
  masterInvoices: AdvancedBillingMasterInvoiceDto[];
  xmlBatches: XmlIngestionBatchPackageDto[];
  pendingAlerts: PendingDocumentAuditAlertDto[];
  reconciliations: PaymentReconciliationApplicationDto[];
  debitNotes: CustomerDebitNoteItemDto[];
  frequencies: BillingFrequencyScheduleDto[];
  onOpenInvoiceModal: () => void;
  onOpenXmlBatchModal: () => void;
  onOpenReconciliationModal: () => void;
  onOpenDebitNoteModal: () => void;
  onOpenFrequencyModal: () => void;
  onStampInvoice: (inv: AdvancedBillingMasterInvoiceDto) => void;
  onCancelInvoice: (inv: AdvancedBillingMasterInvoiceDto) => void;
  onResolveAlert: (id: number) => void;
  onApproveDebitNote: (id: number) => void;
}

export const BillingReconciliationTabsContent: React.FC<BillingReconciliationTabsContentProps> = ({
  activeTab,
  activeCompanyId,
  masterInvoices,
  xmlBatches,
  pendingAlerts,
  reconciliations,
  debitNotes,
  frequencies,
  onOpenInvoiceModal,
  onOpenXmlBatchModal,
  onOpenReconciliationModal,
  onOpenDebitNoteModal,
  onOpenFrequencyModal,
  onStampInvoice,
  onCancelInvoice,
  onResolveAlert,
  onApproveDebitNote,
}) => {
  const { t } = useVortexI18n();
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';

  const invoiceColumns = createMasterInvoiceColumns({
    onStamp: onStampInvoice,
    onCancel: onCancelInvoice,
  });

  return (
    <>
      {activeTab === 'facturas_master' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-01-MASTER"
            businessRulesKey="billing"
            title={t('Bandeja de Facturación Master y Consulta de Comprobantes Fiscales')}
            subtitle={t('Emisión consolidada de facturas, control de saldos insolutos y timbrado CFDI 4.0 ante el SAT')}
            headerExtra={
              <VortexButton
                variant="cryo"
                size="sm"
                onClick={onOpenInvoiceModal}
              >
                <Plus className="w-4 h-4 mr-1" />  {t('Registrar Factura')}
              </VortexButton>
            }
          >
            <div className="space-y-4">
              <DynamicBrowserGrid browserKey="reporte-facturacion-master-grid" companyId={activeCompanyId} />
              <div className="mt-4 border-t border-[var(--vtx-borderStrong)] pt-4">
                <h4 className="text-sm font-semibold mb-2">Desglose Fiscal Detallado de Facturas Master (V2 Completo)</h4>
                <DynamicBrowserGrid browserKey="reporte-factura-master-v2-grid" companyId={activeCompanyId} />
              </div>
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            code="BIL-01-ITEMS"
            title={t('Comprobantes Master Recientes en Proceso')}
            subtitle={t('Acciones rápidas de timbrado SAT PAC, visualización de saldo y cancelación controlada')}
          >
            <VortexDataTable
              data={masterInvoices}
              emptyMessage="No hay facturas cargadas en la vista actual."
              columns={invoiceColumns}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'carga_xml_cfdi' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-02-XML"
            title={t('Ingestión Masiva de Comprobantes Fiscales Digitales (XML CFDI 4.0)')}
            subtitle="Validación criptográfica SAT, extracción de conceptos, retenciones y control de duplicados"
            headerExtra={
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenXmlBatchModal}
              >
                <UploadCloud className="w-4 h-4 mr-1" /> Cargar Paquete XML
              </VortexButton>
            }
          >
            <DynamicBrowserGrid browserKey="subir-facturas-cfdi-grid" companyId={activeCompanyId} />
          </VortexBlockShell>

          <VortexBlockShell
            code="BIL-02-BATCHES"
            title={t('Lotes de Procesamiento Recientes')}
            subtitle={t('Control de ingestión por tipo (Ingreso de Clientes / Egreso de Proveedores)')}
          >
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              {xmlBatches.map((b) => (
                <div
                  key={b.id}
                  className={`p-4 rounded-xl border ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
                  } space-y-2.5 shadow-sm`}
                >
                  <div className="flex items-center justify-between">
                    <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">{b.batchFolio}</span>
                    <VortexStatusBadge status={b.processingStatus} size="sm" />
                  </div>
                  <div className="text-sm font-semibold truncate">{b.packageFileName}</div>
                  <div className="text-xs text-[var(--vtx-textMuted)] flex justify-between">
                    <span>{t('Tipo:')} {b.batchType}</span>
                    <span>Archivos: {b.totalFilesCount}</span>
                  </div>
                  <div className="pt-2 border-t border-[var(--vtx-borderStrong)] flex justify-between items-center text-xs">
                    <span className="text-[var(--vtx-textMuted)]">Monto Lote:</span>
                    <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
                      ${Number(b.totalBatchAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'doctos_pendientes' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-03-AUDIT"
            title={t('Bandeja de Facturación Pendiente R2 y Monitoreo de Documentos')}
            subtitle="Supervisión continua de Cartas Porte, facturas de anticipo y órdenes operativas no facturadas"
          >
            <div className="space-y-4">
              <DynamicBrowserGrid browserKey="facturacion-pendientes-r2-grid" companyId={activeCompanyId} />
              <div className="mt-4 border-t border-[var(--vtx-borderStrong)] pt-4">
                <h4 className="text-sm font-semibold mb-2">Monitoreo General de Documentos Pendientes con Alerta</h4>
                <DynamicBrowserGrid browserKey="monitoreo-doctos-pendientes-grid" companyId={activeCompanyId} />
              </div>
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            code="BIL-03-ALERTS"
            title={t('Alertas de Vencimiento de Emisión Fiscal')}
            subtitle={t('Documentos que superan el límite de tolerancia tolerado bajo política de empresa')}
          >
            <div className="space-y-3">
              {pendingAlerts.map((alt) => (
                <div
                  key={alt.id}
                  className={`p-3.5 rounded-lg border flex flex-col md:flex-row md:items-center justify-between gap-3 ${
                    alt.alertSeverity === 'CRITICO'
                      ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                      : 'bg-[var(--vtx-semanticWarnBg)] border-[var(--vtx-semanticWarnBorder)] text-[var(--vtx-semanticWarnText)]'
                  }`}
                >
                  <div className="flex items-center gap-3">
                    <AlertTriangle className="w-5 h-5 shrink-0" />
                    <div>
                      <div className="font-semibold text-sm">
                        {alt.sourceFolio} - {alt.customerName} ({alt.documentType})
                      </div>
                      <div className="text-xs opacity-80">
                        Días transcurridos: {alt.elapsedDays} días | Saldo pendiente: $
                        {Number(alt.pendingAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                      </div>
                    </div>
                  </div>
                  <div className="flex items-center gap-2">
                    <VortexStatusBadge status={alt.alertSeverity} size="sm" />
                    {!alt.isResolved && (
                      <VortexButton
                        variant="secondary"
                        size="sm"
                        onClick={() => onResolveAlert(alt.id)}
                      >
                        Solventar
                      </VortexButton>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'conciliacion_pagos' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-04-PAYMENTS"
            title={t('Conciliación de Pagos y Complementos de Recepción de Pagos (CFDI 4.0 REP 2.0)')}
            subtitle={t('Cruce bancario automático de cobros contra facturas master e historial de amortizaciones')}
            headerExtra={
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenReconciliationModal}
              >
                <CheckCircle2 className="w-4 h-4 mr-1" /> Aplicar Cobro
              </VortexButton>
            }
          >
            <DynamicBrowserGrid browserKey="facturas-pagadas-complemento-grid" companyId={activeCompanyId} />
          </VortexBlockShell>

          <VortexBlockShell
            code="BIL-04-APPLICATIONS"
            title={t('Cobros Aplicados Recientemente')}
            subtitle={t('Desglose de pagos con folio fiscal REP y saldo remanente insoluto')}
          >
            <VortexDataTable
              data={reconciliations}
              columns={paymentReconciliationColumns}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'notas_cargo' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-05-DEBIT"
            title={t('Gestión y Auditoría de Notas de Cargo a Clientes')}
            subtitle={t('Generación de cargos por demoras en carga/descarga, maniobras extraordinarias y diferencias de tarifa')}
            headerExtra={
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenDebitNoteModal}
              >
                <Plus className="w-4 h-4 mr-1" /> Nueva Nota de Cargo
              </VortexButton>
            }
          >
            <DynamicBrowserGrid browserKey="reporte-notas-cargo-grid" companyId={activeCompanyId} />
          </VortexBlockShell>

          <VortexBlockShell
            code="BIL-05-APPROVALS"
            title={t('Autorización Gerencial de Notas de Cargo')}
            subtitle="Notas que superan el umbral corporativo y requieren visto bueno antes de emisión"
          >
            <div className="space-y-3">
              {debitNotes.map((d) => (
                <div
                  key={d.id}
                  className={`p-3.5 rounded-xl border flex flex-col md:flex-row md:items-center justify-between gap-3 ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
                  }`}
                >
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{d.debitNoteFolio}</span>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                        {d.debitReasonCategory}
                      </span>
                      <VortexStatusBadge status={d.isApproved ? 'APROBADA' : 'PENDIENTE_AUTORIZACION'} size="sm" />
                    </div>
                    <div className="text-sm font-medium mt-1">
                      {d.customerName} {d.relatedInvoiceFolio ? `(Ref Factura: ${d.relatedInvoiceFolio})` : ''}
                    </div>
                    {d.justificationText && (
                      <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5 italic">{d.justificationText}</div>
                    )}
                  </div>
                  <div className="flex items-center gap-3">
                    <div className="text-right">
                      <div className="text-xs text-[var(--vtx-textMuted)]">Total Nota</div>
                      <div className="font-mono font-bold text-base text-[var(--vtx-semanticOkText)]">
                        ${Number(d.totalAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                      </div>
                    </div>
                    {!d.isApproved && (
                      <VortexButton
                        variant="cryo"
                        size="sm"
                        onClick={() => onApproveDebitNote(d.id)}
                      >
                        <ShieldCheck className="w-3.5 h-3.5 mr-1" />  {t('Aprobar')}
                      </VortexButton>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'frecuencia_config' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="BIL-06-FREQ"
            title={t('Frecuencias de Facturación, Plazos y Condiciones Comerciales')}
            subtitle={t('Definición de cortes periódicos (diario, semanal, quincenal, corte mensual) y días de crédito')}
            headerExtra={
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenFrequencyModal}
              >
                <Plus className="w-4 h-4 mr-1" /> Registrar Frecuencia
              </VortexButton>
            }
          >
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {frequencies.map((f) => (
                <div
                  key={f.id}
                  className={`p-4 rounded-xl border ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
                  } space-y-3 shadow-sm`}
                >
                  <div className="flex items-center justify-between">
                    <div className="font-semibold text-sm">{f.customerName}</div>
                    <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                      {f.frequencyCode}
                    </span>
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">{f.frequencyDescription}</div>
                  <div className="pt-2 border-t border-[var(--vtx-borderStrong)] text-xs space-y-1">
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">Día de Corte:</span>
                      <span className="font-mono font-medium">Día {f.cutoffDay}</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">Días de Crédito:</span>
                      <span className="font-mono font-medium">{f.paymentTermsDays} días</span>
                    </div>
                    <div className="flex justify-between">
                      <span className="text-[var(--vtx-textMuted)]">Método Preferido:</span>
                      <span className="font-mono font-medium">{f.preferredPaymentMethod} ({f.preferredPaymentForm})</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
